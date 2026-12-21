using System;
using Lockstep.Math;
using MemoryPack;
using UnityEngine;
using ZHFSM;

namespace ET.Client
{
    [Event(SceneType.LockStepClient)]
    public class LSUnitViewComponentUnitEvent_Create : AEvent<LSWorld, UnitEvent_Create>
    {
        protected override async ETTask Run(LSWorld root, UnitEvent_Create args)
        {
            LSLog.Error(root,"客户端收到创建单位！");
            Room room = root.Parent?.Room();
            LSUnitViewComponent uvcpt = room?.GetComponent<LSUnitViewComponent>();
            if (uvcpt == null)
            {
                return; // 初始单位在 Room.Init 阶段创建，此时 View 组件尚未挂载，InitAsync 会补齐
            }
          
            uvcpt.AddNewLSUnit(args.unitId);
            await ETTask.CompletedTask;
        }
    }
    [Event(SceneType.LockStepClient)]
    public class LSUnitViewComponentUnitEvent_Destroy : AEvent<LSWorld, UnitEvent_Destroy>
    {
        protected override async ETTask Run(LSWorld root, UnitEvent_Destroy args)
        {
            LSLog.Error(root,"客户端收到销毁单位！");
            Room room = root.Parent?.Room();
            LSUnitViewComponent uvcpt = room?.GetComponent<LSUnitViewComponent>();
            if (uvcpt == null)
            {
                return; // 初始单位在 Room.Init 阶段创建，此时 View 组件尚未挂载，InitAsync 会补齐
            }
          
            uvcpt.DeleteLSUnit(args.unitId);
            await ETTask.CompletedTask;
        }
    }
    [EntitySystemOf(typeof(LSUnitViewComponent))]
    [FriendOfAttribute(typeof(ET.LSUnitViewComponent))]
    public static partial class LSUnitViewComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSUnitViewComponent self)
        {
            self.dicCreators = new();

            foreach (Type type in CodeTypes.Instance.GetTypes(typeof(LSUnitComponentViewAttribute)))
            {
                if (type.ContainsGenericParameters)
                {
                    Log.Error($"LSUnitComponentViewCreator {type.Name} 不能是未封闭的泛型类型");
                    continue;
                }

                if (Activator.CreateInstance(type) is not ILSUnitComponentViewCreator creator)
                {
                    Log.Error($"LSUnitComponentViewCreator {type.Name} 需要继承 ILSUnitComponentViewCreator");
                    continue;
                }

                foreach (object attribute in type.GetCustomAttributes(typeof(LSUnitComponentViewAttribute), false))
                {
                    if (attribute is not LSUnitComponentViewAttribute attr)
                    {
                        continue;
                    }

                    if (self.dicCreators.ContainsKey(attr.Name))
                    {
                        Log.Error($"LSUnitView 组件创建器重复注册: {attr.Name}");
                        continue;
                    }

                    self.dicCreators.Add(attr.Name, creator);
                }
            }
        }

        [EntitySystem]
        private static void Destroy(this LSUnitViewComponent self)
        {
            self.dicCreators.Clear();
        }

        public static async ETTask InitAsync(this LSUnitViewComponent self)
        {
            Room room = self.Room();
            LSUnitComponent lsUnitComponent = room.LSWorld.GetComponent<LSUnitComponent>();

            foreach (var unitKV in lsUnitComponent.Children)
            {
                self.AddNewLSUnit(unitKV.Key);
            }
        }

        public static void AddNewLSUnit(this LSUnitViewComponent self, long unitId)
        {
            LSUnitComponent lsUnitComponent = self.Room().LSWorld.GetComponent<LSUnitComponent>();
            LSUnit LSUnit = lsUnitComponent.GetUnitNotDeath(unitId);
            if(LSUnit==null)return;
            LSUnitView lsview = self.AddChildWithId<LSUnitView, LSUnit>(unitId, LSUnit, true);
             
            foreach (string scr in LSUnit.Config.arrViewScr)
            {
                if (self.dicCreators.TryGetValue(scr, out ILSUnitComponentViewCreator create))
                {
                    create.Create(lsview);
                }
                else
                {
                    Log.Error("缺少组件"+scr);
                }
       
            }
        }

        public static void DeleteLSUnit(this LSUnitViewComponent self, long unitId)
        {
            // LSUnitComponent lsUnitComponent = self.Room().LSWorld.GetComponent<LSUnitComponent>();
            // LSUnit LSUnit = lsUnitComponent.GetUnit(unitId);
            self.RemoveChild(unitId);
            
        }

    }
}