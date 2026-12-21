using Lockstep.Math;

namespace ET
{
    [EntitySystemOf(typeof(LSProjectileComponent))]
    [FriendOf(typeof(LSTransformComponent))]
    [FriendOf(typeof(LSAttackComponent))]
    public static partial class LSProjectileComponentSystem
    {
        [LSUnitComponent("Projectile")]
        public class LSProjectileComponentCreator : ALSUnitComponentCreator<LSProjectileComponent>
        {
            public override LSProjectileComponent CreateComponent(LSUnit unit, LSUnitCreateInfo info)
            {
             
                return unit.AddComponent<LSProjectileComponent>();
            }

            public override void InitBullet(LSProjectileComponent cpt, LSUnitCreateInfo info, BulletConfig config, LSUnit parent)
            {
                LSTransformComponent parentTransform = parent.GetComponent<LSTransformComponent>();
                if (parentTransform == null)
                {
                    return;
                }

                LSAttackComponent attack = parent.GetComponent<LSAttackComponent>();
                cpt.Damage = attack != null ? attack.Damage : config.HP;
                cpt.OwnerUnitId = info.ParentUnitId;
                cpt.TargetUnitId = info.TargetUnitId;
                cpt.MoveSpeed = new LFloat(config.MoveSpeed);
                cpt.Progress = LFloat.zero;

                // 发射点：父级中心正前方 1 个单位
                LVector3 start = parentTransform.GetCenter() + parentTransform.forward * LFloat.one;
                // 目标点：目标单位当前位置，取不到则用指令携带的目标坐标
                LVector3 target = info.V3TargetPos;
                if (info.TargetUnitId > 0)
                {
                    LSUnitComponent unitComponent = parent.GetParent<LSUnitComponent>();
                    LSUnit targetUnit = unitComponent?.GetUnit(info.TargetUnitId);
                    LSTransformComponent targetTransform = targetUnit?.GetComponent<LSTransformComponent>();
                    if (targetTransform != null)
                    {
                        target = targetTransform.Position;
                    }
                }

                cpt.StartPos = start;
                cpt.TargetPos = target;

                LVector3 delta = target - start;
                delta.y = LFloat.zero;
                cpt.TotalDistance = delta.magnitude;
                //高度
                cpt.Height =  LFloat.one + cpt.TotalDistance / new LFloat(3);

               
                // 同步子弹初始位置到发射点
                LSUnit self = cpt.GetParent<LSUnit>();
                LSTransformComponent selfTransform = self?.GetComponent<LSTransformComponent>();
                if (selfTransform != null)
                {
                    selfTransform.Position = start;
                    selfTransform.Rotation = parentTransform.Rotation;
                }
            }
        }

        [EntitySystem]
        private static void Awake(this LSProjectileComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this LSProjectileComponent self)
        {
            self.Damage = 0;
            self.OwnerUnitId = 0;
            self.TargetUnitId = 0;
            self.StartPos = LVector3.zero;
            self.TargetPos = LVector3.zero;
            self.MoveSpeed = LFloat.zero;
            self.TotalDistance = LFloat.zero;
            self.Height = LFloat.zero;
            self.Progress = LFloat.zero;
        }
    }
}
