using Lockstep.Collision;
using Lockstep.Math;

namespace ET
{
    [FriendOf(typeof(LSCollisionComponent))]
    [FriendOf(typeof(LSTransformComponent))]
    [EntitySystemOf(typeof(LSCollisionComponent))]
    [LSEntitySystemOf(typeof(LSCollisionComponent))]
    public static partial class LSCollisionComponentSystem
    {
        [FriendOf(typeof(LSCollisionComponent))]
        [LSUnitComponent("Collider")]
        public class LSTransformComponentCreator : ALSUnitComponentCreator<LSCollisionComponent>
        {
            public override LSCollisionComponent CreateComponent(LSUnit unit, LSUnitCreateInfo info)
            {
                var self = unit.AddComponent<LSCollisionComponent>();
                self.IsEnabled = true;
                return self;
            }

            public override void InitBuild(LSCollisionComponent cpt, LSUnitCreateInfo info, BuildConfig config)
            {
                cpt.IsStatic = true;
                cpt.IsTriggerCB = false;
                OBB obb = new OBB();
                
                obb.c = cpt.LsTransform.GetCenter();
                LVector3 scale =  new LVector3(config.scaleX,config.scaleY, config.scaleZ) ;
                obb.e = scale * new LFloat(string.Empty, 500);
                obb.u = new LAxis3D(cpt.LsTransform.right, cpt.LsTransform.up, cpt.LsTransform.forward);
                cpt.Collider = obb;
                cpt.BoundSphere = cpt.Collider.GetBoundSphere();
            }

            public override void InitSoldier(LSCollisionComponent cpt, LSUnitCreateInfo info, SoldierConfig config)
            {
                cpt.IsStatic = false;
                cpt.IsTriggerCB = false;
                OBB obb = new OBB();
                obb.c = cpt.LsTransform.GetCenter();
                LVector3 scale = LVector3.one;
                obb.e = scale * new LFloat(string.Empty, 500);
                obb.u = new LAxis3D(cpt.LsTransform.right, cpt.LsTransform.up, cpt.LsTransform.forward);
                cpt.Collider = obb;
                cpt.BoundSphere = cpt.Collider.GetBoundSphere();
            }

            public override void InitBullet(LSCollisionComponent cpt, LSUnitCreateInfo info, BulletConfig config, LSUnit parent)
            {
                cpt.IsStatic = false;
                cpt.IsTriggerCB = true;
                Sphere sphere = new Sphere();
                sphere.c =  cpt.LsTransform.GetCenter();
                sphere.r = new LFloat(string.Empty, 500);
                cpt.Collider = sphere;
                cpt.BoundSphere = sphere;
            }
        }

        [EntitySystem]
        private static void Awake(this LSCollisionComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this LSCollisionComponent self)
        {
            self.IsStatic = false;
            self.BoundSphere = null;
            self.Collider = null;
            self.OnTriggers.Clear();
            self.FrameOnTriggers.Clear();
            self.IsTriggerCB = false;
        }
        ///<summary>设置位置信息</summary>
        public static void SetEnable(this LSCollisionComponent self,bool isEnable)
        {
            self.IsEnabled = isEnable;
        }

        ///<summary>设置位置信息</summary>
        public static void SetTransform(this LSCollisionComponent self)
        {
            if (!self.IsStatic)
            {
                LVector3 v = self.LsTransform.GetCenter();

                self.BoundSphere.c = v;
                self.Collider.UpdatePosition(v);
                self.Collider.UpdateRotation(self.LsTransform.forward, self.LsTransform.up);
            }
        }

        ///<summary>添加触发</summary>
        public static void AddTrigger(this LSCollisionComponent self, LSCollisionComponent lsCollision)
        {
            if (!self.IsTriggerCB) return;
            long unitId = lsCollision.Parent.Id;
            if (!self.OnTriggers.Contains(unitId))
            {
                self.OnTriggers.Add(unitId);
                self.OnTriggerEnter(unitId);
            }

            self.FrameOnTriggers.Add(unitId);
        }

        ///<summary>设置触发逻辑</summary>
        public static void SetTrigger(this LSCollisionComponent self)
        {
            if (!self.IsTriggerCB) return;
            for (int i = self.OnTriggers.Count - 1; i >= 0; i--)
            {
                if (self.FrameOnTriggers.Contains(self.OnTriggers[i]))
                {
                    self.OnTriggerStay(self.OnTriggers[i]);
                }
                else
                {
                    self.OnTriggerExit(self.OnTriggers[i]);
                    self.OnTriggers.RemoveAt(i);
                }
            }

            self.FrameOnTriggers.Clear();
        }

        ///<summary>设置缩放</summary>
        public static void SetVolumeChange(this LSCollisionComponent self, LVector3 fishScale)
        {
            if (self.Collider is OBB)
            {
                OBB obb = (OBB)self.Collider;
                obb.e = fishScale * new LFloat(true, 500);
                self.BoundSphere = self.Collider.GetBoundSphere();
            }
            else
            {
                Sphere sphere = (Sphere)self.Collider;
                sphere.r = fishScale.x;
            }
        }

        public static void OnTriggerEnter(this LSCollisionComponent self, long UnitID)
        {
            EventSystem.Instance.Publish(self.LSWorld(), new UnitEvent_Collision
            {
                type =  LSCollisionType.Enter,
                unitAId = self.Parent.Id,
                unitBId = UnitID
            });
        }

        public static void OnTriggerStay(this LSCollisionComponent self, long UnitID)
        {
            EventSystem.Instance.Publish(self.LSWorld(), new UnitEvent_Collision
            {
                type =  LSCollisionType.Stay,
                unitAId = self.Parent.Id,
                unitBId =UnitID
            });
        }

        public static void OnTriggerExit(this LSCollisionComponent self, long UnitID)
        {
            EventSystem.Instance.Publish(self.LSWorld(), new UnitEvent_Collision
            {
                type =  LSCollisionType.Exit,
                unitAId = self.Parent.Id,
                unitBId = UnitID
            });
        }
    }
}