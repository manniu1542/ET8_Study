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
        public static void SubmitMoveCMD(this LSOperaViewComponent self, int[] unitIds, LVector3 targetPosition)
        {
            self.SubmitCommand(new OneInput()
            {
                CommandType = LSCommandType.Move,
                UnitIds = unitIds,
                V3Position = targetPosition
            });
        }

        /// <summary>
        /// 提交选中单位攻击指定目标的命令。
        /// </summary>
        /// <param name="self">操作组件</param>
        /// <param name="unitIds">被指挥的己方单位 Id 列表</param>
        /// <param name="targetUnitId">目标单位 Id</param>
        public static void SubmitAttackCMD(this LSOperaViewComponent self, int[] unitIds, int targetUnitId)
        {
            self.SubmitCommand(new OneInput()
            {
                CommandType = LSCommandType.Attack,
                UnitIds = unitIds,
                TargetUnitId = targetUnitId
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
