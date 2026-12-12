using UnityEngine;

namespace ET
{
    [ChildOf(typeof(LSUnitViewComponent))]
    public class LSUnitView : Entity, IAwake<LSUnit>, IDestroy
    {
        public ReferenceCollector scrRC;
        public GameObject GameObject { get; set; }
        public Transform Transform { get; set; }
        public EntityRef<LSUnit> Unit;

        public long playerId;
        public UnitConfig Config;

        public LSUnitType Type => (LSUnitType)this.Config.Type;
    }
}