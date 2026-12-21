using Lockstep.Math;

namespace ET.Client
{
    /// <summary>
    /// 客户端操作视图系统：所有玩家主动指令都通过这里写入 LSClientUpdater.Input，
    /// 由帧同步模块在下一帧打包发送；回放模式不会挂载该组件。
    /// </summary>
    [EntitySystemOf(typeof(LSOperaViewComponent))]
    [FriendOf(typeof(LSClientUpdater))]
    [FriendOfAttribute(typeof(ET.LSOperaViewComponent))]
    public static partial class LSOperaViewComponentSystem
    {
        /// <summary>初始化帧同步输入组件引用。</summary>
        [EntitySystem]
        private static void Awake(this ET.LSOperaViewComponent self)
        {
            self.lsClientUpdater = self.GetParent<Room>().GetComponent<LSClientUpdater>();
        }

        /// <summary>预留的每帧更新入口；当前输入由事件和选择管理器主动提交。</summary>
        [EntitySystem]
        private static void Update(this LSOperaViewComponent self)
        {

        }

        /// <summary>
        /// 提交建造命令。
        /// </summary>
        /// <param name="self">操作组件</param>
        /// <param name="pos">建造位置（世界坐标）</param>
        /// <param name="configBuildId">建筑配置 Id</param>
        public static void SubmitBuildUnitCMD(this LSOperaViewComponent self, LVector3 pos, int configBuildId)
        {
            self.SubmitCommand(new OneInput()
            {
                CommandType = LSCommandType.CreateUnit,
                ConfigID = configBuildId,
                V3Position = pos
            });
        }

        /// <summary>
        /// 提交选中单位向目标点移动的命令。
        /// </summary>
        /// <param name="self">操作组件</param>
        /// <param name="unitIds">被指挥的己方单位 Id 列表</param>
        /// <param name="targetPosition">目标世界坐标（锁步定点数向量）</param>
        public static void SubmitMoveCMD(this LSOperaViewComponent self, long[] unitIds, LVector3 targetPosition)
        {
            self.SubmitCommand(new OneInput()
            {
                CommandType = LSCommandType.Move,
                UnitIds = unitIds,
                V3TargetPos = targetPosition
            });
        }

        /// <summary>
        /// 提交选中单位停止当前指令的命令。
        /// </summary>
        /// <param name="self">操作组件</param>
        /// <param name="unitIds">被指挥的己方单位 Id 列表</param>
        public static void SubmitStopCMD(this LSOperaViewComponent self, long[] unitIds)
        {
            self.SubmitCommand(new OneInput()
            {
                CommandType = LSCommandType.Stop,
                UnitIds = unitIds
            });
        }

        /// <summary>
        /// 提交选中单位攻击指定目标的命令。
        /// </summary>
        /// <param name="self">操作组件</param>
        /// <param name="unitIds">被指挥的己方单位 Id 列表</param>
        /// <param name="targetUnitId">目标单位 Id</param>
        public static void SubmitAttackCMD(this LSOperaViewComponent self, long[] unitIds, long targetUnitId)
        {
            self.SubmitCommand(new OneInput()
            {
                CommandType = LSCommandType.Attack,
                UnitIds = unitIds,
                TargetUnitId = targetUnitId
            });
        }

        /// <summary>
        /// 提交生产命令：为单个己方生产建筑排队生产一个单位。
        /// </summary>
        /// <param name="self">操作组件</param>
        /// <param name="parentUnitId">生产建筑的逻辑单位 Id</param>
        /// <param name="configId">要生产的单位配置 Id（BuildConfig.SpawnerUnit）</param>
        /// <param name="position">建筑当前位置（世界坐标）</param>
        /// <param name="targetPos">出生单位的集结点（世界坐标）</param>
        public static void SubmitProduceUnitCMD(this LSOperaViewComponent self, long parentUnitId, int configId, LVector3 position, LVector3 targetPos)
        {
            self.SubmitCommand(new OneInput()
            {
                CommandType = LSCommandType.ProduceUnit,
                ParentUnitId = parentUnitId,
                ConfigID = configId,
                V3Position = position,
                V3TargetPos = targetPos
            });
        }

        /// <summary>
        /// 提交取消一次生产命令：按建筑 Id 返还队列并退还费用。
        /// </summary>
        /// <param name="self">操作组件</param>
        /// <param name="parentUnitId">生产建筑的逻辑单位 Id</param>
        public static void SubmitCancelProductionCMD(this LSOperaViewComponent self, long parentUnitId)
        {
            self.SubmitCommand(new OneInput()
            {
                CommandType = LSCommandType.CancelProduction,
                ParentUnitId = parentUnitId
            });
        }

        /// <summary>
        /// 统一写入客户端帧同步输入通道；输入组件缺失时直接忽略，避免空引用。
        /// </summary>
        private static void SubmitCommand(this LSOperaViewComponent self, OneInput one)
        {
            LSClientUpdater lsClientUpdater = self.lsClientUpdater;
            if (lsClientUpdater == null)
            {
                return;
            }

            lsClientUpdater.Input.Add(one);
        }
    }
}
