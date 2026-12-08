using Lockstep.Math;
using UnityEngine;

namespace ET.Client
{
    [EntitySystemOf(typeof(LSMoveViewComponent))]
    [LSEntitySystemOf(typeof(LSMoveViewComponent))]
    [FriendOf(typeof(LSMoveViewComponent))]
    [FriendOf(typeof(LSUnitView))]
    public static partial class LSMoveViewComponentSystem
    {
        [LSUnitComponentView("Move")]
        public class LSMoveViewComponentViewCreator : ALSUnitComponentViewCreator<LSMoveViewComponent>
        {
            public override LSMoveViewComponent CreateComponent(LSUnitView view)
            {
                return view.AddComponent<LSMoveViewComponent, Transform>(view.Transform);
            }
        }

        [EntitySystem]
        private static void Awake(this LSMoveViewComponent self, Transform transform)
        {
            self.Transform = transform;
            self.Position = transform.position;
            self.Rotation = transform.rotation;
            self.t = 0;
            self.totalTime = 0;
        }

        [LSEntitySystem]
        private static void LSRollback(this LSMoveViewComponent self)
        {
            LSUnitView unitView = self.GetParent<LSUnitView>();
            LSUnit unit = unitView.GetUnit();
            if (unit == null)
            {
                return;
            }

            LSTransformComponent lsTransform = unit.GetComponent<LSTransformComponent>();
            if (lsTransform == null)
            {
                return;
            }

            self.Transform.position = lsTransform.Position.ToVector3();
            self.Transform.rotation = lsTransform.Rotation.ToQuaternion();
            self.Position = self.Transform.position;
            self.Rotation = self.Transform.rotation;
            self.t = 0;
            self.totalTime = 0;
        }

        [EntitySystem]
        private static void Update(this LSMoveViewComponent self)
        {
            LSUnitView unitView = self.GetParent<LSUnitView>();
            LSUnit unit = unitView.GetUnit();
            if (unit == null)
            {
                return;
            }

            LSTransformComponent lsTransform = unit.GetComponent<LSTransformComponent>();
            if (lsTransform == null)
            {
                return;
            }

            UnityEngine.Vector3 unitPos = lsTransform.Position.ToVector3();
            const float speed = 6f;

            if (unitPos != self.Position)
            {
                float distance = (unitPos - self.Position).magnitude;
                self.totalTime = distance / speed;
                self.t = 0;
                self.Position = unitPos;
                self.Rotation = lsTransform.Rotation.ToQuaternion();
            }

            self.t += UnityEngine.Time.deltaTime;
            if (self.totalTime > 0)
            {
                self.Transform.rotation = UnityEngine.Quaternion.Lerp(self.Transform.rotation, self.Rotation, self.t / 1f);
                self.Transform.position = UnityEngine.Vector3.Lerp(self.Transform.position, self.Position, self.t / self.totalTime);
            }
            else
            {
                self.Transform.position = self.Position;
                self.Transform.rotation = self.Rotation;
            }
        }
    }
}