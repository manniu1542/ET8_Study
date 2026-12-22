using System.Collections.Generic;
using Lockstep.Math;
using MemoryPack;

namespace ET
{
    ///<summary>地图
    ///1.初始化地图。
    ///2.添加障碍，移除障碍
    /// </summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class LSMapComponent : LSEntity, IAwake<int>, ISerializeToEntity, IDestroy,IDeserialize
    {
        //静态的障碍物
        [MemoryPackIgnore]
        public HashSet<LVector2Int> hsStaticBlocked = new HashSet<LVector2Int>();
        //动态的障碍物
        public HashSet<LVector2Int> hsDynamicBlocked = new HashSet<LVector2Int>();

        /// <summary>
        /// 当前地图的配置数据
        /// </summary>
        [MemoryPackIgnore]
        public MapConfig mapConfig;

        public int MapConfigID;
        /// <summary>
        /// 寻路查询接口。（寻路地图的初始化。动态修改节点数据，获取寻路的路径信息,更新动态障碍格子类型）
        /// 实际实现为挂在 MapComponent 上的 AStarPathComponent 子组件。
        /// </summary>
        [MemoryPackIgnore]
        public  EntityRef<AStarPathComponent> _pathFinding;
        [MemoryPackIgnore]
        public AStarPathComponent pathFinding
        {
            get
            {
                return this._pathFinding;
            }
            set
            {
                this._pathFinding = value;
            }
        }

        public long ScrPathFindingID;
    }
}
