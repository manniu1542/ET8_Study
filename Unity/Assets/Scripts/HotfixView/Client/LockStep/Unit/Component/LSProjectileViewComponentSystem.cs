using Lockstep.Math;
using UnityEngine;

namespace ET.Client
{
    [LSUnitComponentView("Projectile")]
    public class LSProjectileViewComponentViewCreator : ALSUnitComponentViewCreator<LSProjectileViewComponent>
    {
        public override LSProjectileViewComponent CreateComponent(LSUnitView view)
        {
            return view.AddComponent<LSProjectileViewComponent, Transform>(view.Transform);
        }
    }

    [EntitySystemOf(typeof(LSProjectileViewComponent))]
    [LSEntitySystemOf(typeof(LSProjectileViewComponent))]
    [FriendOf(typeof(LSProjectileViewComponent))]
    [FriendOf(typeof(LSUnitView))]
    public static partial class LSProjectileViewComponentSystem
    {
        private const float FollowSpeed = 30f;

        [EntitySystem]
        private static void Awake(this LSProjectileViewComponent self, Transform transform)
        {
            self.Transform = transform;
            self.Position = transform.position;
            self.Rotation = transform.rotation;
            self.t = 0;
            self.totalTime = 0;
        }

        [LSEntitySystem]
        private static void LSRollback(this LSProjectileViewComponent self)
        {
            LSUnitView unitView = self.GetParent<LSUnitView>();
            LSUnit unit = unitView?.GetUnit();
            LSTransformComponent logicTransform = unit?.GetComponent<LSTransformComponent>();
            if (logicTransform == null)
            {
                return;
            }

            self.Transform.position = logicTransform.Position.ToVector3();
            self.Transform.rotation = logicTransform.Rotation.ToQuaternion();
            self.Position = self.Transform.position;
            self.Rotation = self.Transform.rotation;
            self.t = 0;
            self.totalTime = 0;
        }

        [EntitySystem]
        private static void Update(this LSProjectileViewComponent self)
        {
            LSUnitView unitView = self.GetParent<LSUnitView>();
            LSUnit unit = unitView?.GetUnit();
            LSTransformComponent logicTransform = unit?.GetComponent<LSTransformComponent>();
            if (logicTransform == null)
            {
                return;
            }

            // 逻辑位置已含抛物线拱高，按固定速度插值跟随即可复现抛物线表现。
            Vector3 target = logicTransform.Position.ToVector3();
            float distance = (target - self.Position).magnitude;
            if (distance > 0.0001f)
            {
                self.totalTime = distance / FollowSpeed;
                self.t = 0;
                self.Position = target;
                self.Rotation = logicTransform.Rotation.ToQuaternion();
            }

            self.t += Time.deltaTime;
            if (self.totalTime > 0)
            {
                float alpha = self.t / self.totalTime;
                if (alpha > 1f)
                {
                    alpha = 1f;
                }
                self.Transform.position = Vector3.Lerp(self.Transform.position, self.Position, alpha);
                self.Transform.rotation = Quaternion.Lerp(self.Transform.rotation, self.Rotation, alpha);
            }
            else
            {
                self.Transform.position = self.Position;
                self.Transform.rotation = self.Rotation;
            }
        }
    }
}
