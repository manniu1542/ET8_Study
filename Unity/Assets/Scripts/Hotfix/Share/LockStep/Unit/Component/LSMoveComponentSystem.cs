using System.Collections.Generic;
using Lockstep.Math;

namespace ET
{
    [EntitySystemOf(typeof(LSMoveComponent))]
    public static partial class LSMoveComponentSystem
    {
        [LSUnitComponent("Move")]
        public class LSMoveComponentCreator : ALSUnitComponentCreator<LSMoveComponent>
        {
            public override LSMoveComponent CreateComponent(LSUnit unit, LSUnitCreateInfo info)
            {
                return unit.AddComponent<LSMoveComponent>();
            }

            public override void InitSoldier(LSMoveComponent cpt, LSUnitCreateInfo info, SoldierConfig config)
            {
                cpt.MoveSpeed = new LFloat(string.Empty, config.MoveSpeed);
                cpt.TargetPosition = LVector3.zero;
                cpt.HasTarget = false;
                cpt.IsMoving = false;
                cpt.Path = new List<LVector3>();
                cpt.PathIndex = 0;
            }
        }

        [EntitySystem]
        private static void Awake(this LSMoveComponent self)
        {
            self.Path = new List<LVector3>();
        }

        [EntitySystem]
        private static void Destroy(this LSMoveComponent self)
        {
            self.MoveSpeed = LFloat.zero;
            self.TargetPosition = LVector3.zero;
            self.HasTarget = false;
            self.IsMoving = false;
            self.Path?.Clear();
            self.Path = null;
            self.PathIndex = 0;
        }
    }
}