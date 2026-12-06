using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lockstep.Math;

namespace ET
{
    [FriendOf(typeof(Room))]
    [FriendOfAttribute(typeof(ET.LSMapComponent))]
    public static partial class RoomSystem
    {
        public static Room Room(this Entity entity)
        {
            return entity.IScene as Room;
        }

        public static void Init(this Room self, List<LockStepPlayerInfo> unitInfos, long startTime, int frame = -1)
        {
            //初始 开始时间，初始帧数，
            self.StartTime = startTime;
            self.AuthorityFrame = frame;
            self.MaxPredictionCount = LSConstValue.DefaultMaxPredictionCount;
            self.PredictionFrame = frame;
            self.Replay.UnitInfos = unitInfos;
            //帧缓存的（运行时缓存，数据快照，比对哈希）
            self.FrameBuffer = new FrameBuffer(frame);
            //让同步更加平缓的计时器
            self.FixedTimeCounter = new FixedTimeCounter(self.StartTime, 0, LSConstValue.UpdateInterval);
            //初始化同步世界
            LSWorld lsWorld = self.LSWorld;
            lsWorld.InitRandomSeed();
            lsWorld.Frame = frame + 1;
            //同步世界添加同步Unit的组件
            lsWorld.AddComponent<LSPlayerComponent>();

            //玩家网络信息，开始初始化玩家
            unitInfos.Sort((a, b) => (int)(a.PlayerId - b.PlayerId));
            for (int i = 0; i < unitInfos.Count; ++i)
            {
                LockStepPlayerInfo unitInfo = unitInfos[i];
                LSPlayerFactory.Init(lsWorld, unitInfo, i);
                self.PlayerIds.Add(unitInfo.PlayerId);
            }

            // 创建loading界面
            var mapCpt = lsWorld.AddComponent<LSMapComponent, string>(self.Name);

            // 同步前的准备工作：帧同步组件挂载（挂在 LSWorld，参与帧快照与回滚）
            lsWorld.AddComponent<BuffComponent>();
            lsWorld.AddComponent<SkillComponent>();
            lsWorld.AddComponentWithId<FrameTimerComponent>(LSUpdaterOrlderConst.FrameTimerComponent);
            lsWorld.AddComponentWithId<LSWorldCollisionComponent>(LSUpdaterOrlderConst.WorldCollisionComponent);

            // RTS 战场实体容器 + 创建/销毁组件 + 世界级驱动系统（按固定 Id 保证帧更新顺序）
            lsWorld.AddComponent<LSUnitComponent>();
            var lsUnitCreate = lsWorld.AddComponentWithId<LSUnitCreatorComponent>(LSUpdaterOrlderConst.LSUnitCreatorComponent);
            lsWorld.AddComponentWithId<LSProductionSystemComponent>(LSUpdaterOrlderConst.LSProductionSystemComponent);
            lsWorld.AddComponentWithId<LSResourceSystemComponent>(LSUpdaterOrlderConst.LSResourceSystemComponent);
            lsWorld.AddComponentWithId<LSMoveSystemComponent>(LSUpdaterOrlderConst.LSMoveSystemComponent);
            lsWorld.AddComponentWithId<LSCombatSystemComponent>(LSUpdaterOrlderConst.LSCombatSystemComponent);
            lsWorld.AddComponentWithId<LSProjectileSystemComponent>(LSUpdaterOrlderConst.LSProjectileSystemComponent);
            lsWorld.AddComponentWithId<LSGameStateSystemComponent>(LSUpdaterOrlderConst.LSGameStateSystemComponent);
            lsWorld.AddComponentWithId<LSUnitDestroyComponent>(LSUpdaterOrlderConst.LSUnitDestroyComponent);

            //初始化玩家所有角色
            for (int i = 0; i < unitInfos.Count; ++i)
            {
                LockStepPlayerInfo unitInfo = unitInfos[i];
                lsUnitCreate.CreateUnit(new LSUnitCreateInfo()
                {
                    ConfigId = 1,
                    PlayerId = unitInfo.PlayerId,
                    V3Pos = new LVector3(mapCpt.mapConfig.PlayerInitPos[0], 1L, mapCpt.mapConfig.PlayerInitPos[1]),
                },true);
                lsUnitCreate.CreateUnit(new LSUnitCreateInfo()
                {
                    ConfigId = 1,
                    PlayerId = unitInfo.PlayerId,
                    V3Pos = new LVector3(mapCpt.mapConfig.PlayerInitPos[0], 1L, mapCpt.mapConfig.PlayerInitPos[1]),
                },true);
            }
        }

        /// <summary>
        /// 被帧同步的同步器所调用，获取网络输入的消息来驱动玩家表现。获取帧同步世界。帧同步世界下面的Unit管理组件。获取每个玩家的输入组件。输入网络消息驱动
        /// </summary>
        /// <param name="self"></param>
        /// <param name="oneFrameInputs"></param>
        public static void Update(this Room self, OneFrameInputs oneFrameInputs)
        {
            LSWorld lsWorld = self.LSWorld;
            int frame = lsWorld.Frame;
            // 设置输入到每个LSUnit身上
            LSPlayerComponent playerComponent = lsWorld.GetComponent<LSPlayerComponent>();
            foreach (var kv in oneFrameInputs.Inputs)
            {
                LSPlayer lsPlayer = playerComponent.GetChild<LSPlayer>(kv.Key);
                LSInputComponent lsInputComponent = lsPlayer.GetComponent<LSInputComponent>();
                lsInputComponent.LSInput = kv.Value;
            }

            if (!self.IsReplay)
            {
                // 保存当前帧场景数据
                self.SaveLSWorld();
                self.Record(self.LSWorld.Frame);
            }

            lsWorld.Update();

            if (LockStepTrace.Enabled)
            {
                LockStepTrace.Log(LockStepTrace.EvFrameEnd,
                    frame,
                    hash: self.IsReplay ? 0 : self.FrameBuffer.GetHash(frame),
                    authorityFrame: self.AuthorityFrame,
                    predictionFrame: self.PredictionFrame,
                    inputs: LockStepTrace.InputsJson(oneFrameInputs),
                    units: LockStepTrace.UnitsJson(self));
            }
        }

        /// <summary>
        /// 获取某一帧的 场景数据
        /// </summary>
        /// <param name="self"></param>
        /// <param name="sceneType"></param>
        /// <param name="frame"></param>
        /// <returns></returns>
        public static LSWorld GetLSWorld(this Room self, SceneType sceneType, int frame)
        {
            MemoryBuffer memoryBuffer = self.FrameBuffer.Snapshot(frame);
            memoryBuffer.Seek(0, SeekOrigin.Begin);
            LSWorld lsWorld = MemoryPackHelper.Deserialize(typeof(LSWorld), memoryBuffer) as LSWorld;
            lsWorld.SceneType = sceneType;
            memoryBuffer.Seek(0, SeekOrigin.Begin);
            return lsWorld;
        }

        /// <summary>
        /// 保存当前帧的所有输入汇总的哈希值到 帧缓存中
        /// </summary>
        /// <param name="self"></param>
        private static void SaveLSWorld(this Room self)
        {
            int frame = self.LSWorld.Frame;
            //取得对应帧的内存缓存区
            MemoryBuffer memoryBuffer = self.FrameBuffer.Snapshot(frame);
            //充值缓存区的位置以及长度
            memoryBuffer.Seek(0, SeekOrigin.Begin);
            memoryBuffer.SetLength(0);

            MemoryPackHelper.Serialize(self.LSWorld, memoryBuffer);
            memoryBuffer.Seek(0, SeekOrigin.Begin);
            //计算这个缓存区的哈希值
            long hash = memoryBuffer.GetBuffer().Hash(0, (int)memoryBuffer.Length);

            self.FrameBuffer.SetHash(frame, hash);
        }

        // 记录需要存档的数据 ， 记录某一帧的所有操作数据
        public static void Record(this Room self, int frame)
        {
            if (frame > self.AuthorityFrame)
            {
                return;
            }

            //每一帧的输入都被记录
            OneFrameInputs oneFrameInputs = self.FrameBuffer.FrameInputs(frame);
            OneFrameInputs saveInput = OneFrameInputs.Create();
            oneFrameInputs.CopyTo(saveInput);
            self.Replay.FrameInputs.Add(saveInput);
            // 间隔一定的帧。记录帧快照的 数据再回放时使用
            if (frame % LSConstValue.SaveLSWorldFrameCount == 0)
            {
                MemoryBuffer memoryBuffer = self.FrameBuffer.Snapshot(frame);
                byte[] bytes = memoryBuffer.ToArray();
                self.Replay.Snapshots.Add(bytes);
            }
        }

        /// <summary>
        /// 动态计算最大预测帧数,根据网络往返延迟时间
        /// </summary>
        /// <param name="self"></param>
        /// <param name="frame"></param>
        public static void DynamicCalculateMaxPredictionCount(this Room self, int RTT)
        {
            //较高延迟
            if (RTT > 200)
            {
                self.MaxPredictionCount = 0;
            } //高延迟
            else if (RTT > 100)
            {
                self.MaxPredictionCount = 1;
            } //低延迟
            else if (RTT > 50)
            {
                self.MaxPredictionCount = (int)(LSConstValue.DefaultMaxPredictionCount * 0.5f);
            } //极低延迟
            else
            {
                self.MaxPredictionCount = LSConstValue.DefaultMaxPredictionCount;
            }
        }
    }
}