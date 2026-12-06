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
                LSUnit unit = unitComponent.GetChild<LSUnit>(id);
                if (unit == null)
                {
                    continue;
                }
                LSMoveComponent move = unit.GetComponent<LSMoveComponent>();
                LSTransformComponent lsTransform = unit.GetComponent<LSTransformComponent>();
                if (move == null || lsTransform == null || !move.HasTarget)
                {
                    continue;
                }

                LVector3 delta = move.TargetPosition - lsTransform.Position;
                delta.y = LFloat.zero;
                LFloat distance = delta.magnitude;
                LFloat step = move.MoveSpeed;

                if (distance <= step)
                {
                    lsTransform.Position = move.TargetPosition;
                    move.HasTarget = false;
                    move.IsMoving = false;
                }
                else
                {
                    lsTransform.Position += delta.normalized * step;
                    move.IsMoving = true;
                }
            }
        }
    }
}
