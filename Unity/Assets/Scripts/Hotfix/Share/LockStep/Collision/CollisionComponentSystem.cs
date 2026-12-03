using Lockstep.Collision;
using Lockstep.Math;

namespace ET
{
    [FriendOf(typeof(CollisionComponent))]
    [FriendOf(typeof(TransformComponent))]
    [EntitySystemOf(typeof(CollisionComponent))]
    [LSEntitySystemOf(typeof(CollisionComponent))]
    public static partial class CollisionComponentSystem
    {
        [EntitySystem, EnableAccessEntiyChild]
        private static void Awake(this CollisionComponent self, CollisionInfo a, bool b, LVector3 c)
        {
            self.Transform = self.Parent.GetComponent<TransformComponent>();
            self.IsStatic = b;
            self.IsChild = a.IsChild;
            self.Local = a.Local;
            self.Type = a.Type;
            switch (a.Type)
            {
                case 1:
                    OBB obb = new OBB();
                    obb.c = self.IsChild ? c + self.Local : c;
                    obb.e = a.Scale * new LFloat(true, 500);
                    obb.u = new LAxis3D(self.Transform.right, self.Transform.up, self.Transform.forward);
                    self.Collider = obb;
                    self.BoundSphere = self.Collider.GetBoundSphere();
                    break;
                case 2:
                    Sphere sphere = new Sphere();
                    sphere.c = self.IsChild ? c + self.Local : c;
                    sphere.r = a.Radius;
                    self.Collider = sphere;
                    self.BoundSphere = sphere;
                    break;
            }
            self.IsEnabled = true;
        }

        [EntitySystem]
        private static void Destroy(this CollisionComponent self)
        {
            self.IsStatic = false;
            self.IsChild = false;
            self.Local = LVector3.zero;
            self.BoundSphere = null;
            self.Collider = null;
            self.OnTriggers.Clear();
            self.FrameOnTriggers.Clear();
            self.Callbacks.OnTriggerEnter = null;
            self.Callbacks.OnTriggerStay = null;
            self.Callbacks.OnTriggerExit = null;
        }

        ///<summary>设置位置信息</summary>
        public static void SetTransform(this CollisionComponent self)
        {
            if (!self.IsStatic)
            {
                LVector3 v = self.IsChild ? self.Transform.Position + self.Local : self.Transform.Position;
                self.BoundSphere.c = v;
                self.Collider.UpdatePosition(v);
                self.Collider.UpdateRotation(self.Transform.forward, self.Transform.up);
            }
        }

        ///<summary>设置触发逻辑</summary>
        public static void SetTrigger(this CollisionComponent self)
        {
            for (int i = self.OnTriggers.Count - 1; i >= 0; i--)
            {
                if (self.FrameOnTriggers.Contains(self.OnTriggers[i]))
                {
                    self.Callbacks.OnTriggerStay?.Invoke(self, self.OnTriggers[i]);
                }
                else
                {
                    self.Callbacks.OnTriggerExit?.Invoke(self, self.OnTriggers[i]);
                    self.OnTriggers.RemoveAt(i);
                }
            }
            self.FrameOnTriggers.Clear();
        }

        ///<summary>设置缩放</summary>
        public static void SetVolumeChange(this CollisionComponent self, LVector3 fishScale)
        {
            switch (self.Type)
            {
                case 1:
                    OBB obb = (OBB)self.Collider;
                    obb.e = fishScale * new LFloat(true, 500);
                    self.BoundSphere = self.Collider.GetBoundSphere();
                    break;
                case 2:
                    Sphere sphere = (Sphere)self.Collider;
                    sphere.r = fishScale.x;
                    break;
            }
        }

        ///<summary>添加触发</summary>
        public static void AddTrigger(this CollisionComponent self, CollisionComponent collision)
        {
            if (!self.OnTriggers.Contains(collision))
            {
                self.OnTriggers.Add(collision);
                self.Callbacks.OnTriggerEnter?.Invoke(self, collision);
            }
            self.FrameOnTriggers.Add(collision);
        }
    }
}
