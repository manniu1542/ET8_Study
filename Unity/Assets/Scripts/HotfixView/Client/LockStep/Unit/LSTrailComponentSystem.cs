using Lockstep.Math;
using UnityEngine;

namespace ET.Client
{
    [EntitySystemOf(typeof(LSTrailComponent))]
    [LSEntitySystemOf(typeof(LSTrailComponent))]
    [FriendOf(typeof(LSTrailComponent))]
    public static partial class LSTrailComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSTrailComponent self, Transform trail)
        {
            self.TrailTransform = trail;
        }

        [EntitySystem]
        private static void Update(this LSTrailComponent self)
        {
            LSUnitView view = self.GetParent<LSUnitView>();
            LSUnit unit = view?.GetUnit();
            LSProjectileComponent projectile = unit?.GetComponent<LSProjectileComponent>();
            if (projectile == null || self.TrailTransform == null)
            {
                return;
            }
            Vector3 dir = (projectile.TargetPos - projectile.StartPos).ToVector3();
            if (dir.sqrMagnitude > 0.0001f)
            {
                self.TrailTransform.rotation = Quaternion.LookRotation(dir);
            }
        }

        [LSEntitySystem]
        private static void LSRollback(this LSTrailComponent self)
        {
        }
    }
}
