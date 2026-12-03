using Lockstep.Math;

namespace ET
{
    [FriendOf(typeof(LSUnitComponent))]
    [FriendOf(typeof(LSMoveComponent))]
    [EntitySystemOf(typeof(LSMoveSystemComponent))]
    [LSEntitySystemOf(typeof(LSMoveSystemComponent))]
    public static partial class LSMoveSystem
    {
        [EntitySystem]
        private static void Awake(this LSMoveSystemComponent self)
        {
        }

        [LSEntitySystem]
        private static void LSUpdate(this LSMoveSystemComponent self)
        {
            LSUnitComponent unitComponent = self.LSWorld().GetComponent<LSUnitComponent>();
            if (unitComponent == null)
            {
                return;
            }

            foreach (long id in unitComponent.Children.Keys)
            {
                LSArmyUnit unit = unitComponent.GetChild<LSArmyUnit>(id);
                if (unit == null)
                {
                    continue;
                }
                LSMoveComponent move = unit.GetComponent<LSMoveComponent>();
                TransformComponent transform = unit.GetComponent<TransformComponent>();
                if (move == null || transform == null || !move.HasTarget)
                {
                    continue;
                }

                LVector3 delta = move.TargetPosition - transform.Position;
                delta.y = LFloat.zero;
                LFloat distance = delta.magnitude;
                LFloat step = move.MoveSpeed;

                if (distance <= step)
                {
                    transform.Position = move.TargetPosition;
                    move.HasTarget = false;
                    move.IsMoving = false;
                }
                else
                {
                    transform.Position += delta.normalized * step;
                    move.IsMoving = true;
                }
            }
        }
    }
}
