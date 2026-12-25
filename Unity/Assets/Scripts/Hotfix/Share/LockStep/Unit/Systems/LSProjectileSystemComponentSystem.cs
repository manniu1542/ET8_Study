using Lockstep.Math;

namespace ET
{
    [FriendOf(typeof(LSUnitComponent))]
    [FriendOf(typeof(LSProjectileComponent))]
    [FriendOf(typeof(LSTransformComponent))]
    [EntitySystemOf(typeof(LSProjectileSystemComponent))]
    [LSEntitySystemOf(typeof(LSProjectileSystemComponent))]
    public static partial class LSProjectileSystemComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSProjectileSystemComponent self)
        {
        }

        [LSEntitySystem]
        private static void LSUpdate(this LSProjectileSystemComponent self)
        {
            
            LSUnitComponent unitComponent = self.scrLSUnitCpt;
            if (unitComponent == null)
            {
                return;
            }

            var bulletIds = unitComponent.GetAllTypeUnitFromType(LSUnitType.Bullet);
            if (bulletIds == null)
            {
                return;
            }
            foreach (long id in bulletIds)
            {
                LSUnit projectile = unitComponent.GetUnitNotDeath(id);
                if (projectile == null )
                {
                    continue;
                }

                LSProjectileComponent comp = projectile.GetComponent<LSProjectileComponent>();
                LSTransformComponent transform = projectile.GetComponent<LSTransformComponent>();
                if (comp == null || transform == null)
                {
                    continue;
                }

                // 非退化距离按速度推进进度；退化距离直接抵达终点。
                if (comp.TotalDistance > LFloat.zero && comp.MoveSpeed > LFloat.zero)
                {
                    comp.Progress += comp.MoveSpeed / comp.TotalDistance;
                    if (comp.Progress > LFloat.one)
                    {
                        comp.Progress = LFloat.one;
                    }
                }
                else
                {
                    comp.Progress = LFloat.one;
                }

                LFloat t = comp.Progress;
                LFloat x = comp.StartPos.x + (comp.TargetPos.x - comp.StartPos.x) * t;
                LFloat z = comp.StartPos.z + (comp.TargetPos.z - comp.StartPos.z) * t;
                // 两端高度线性过渡，叠加抛物线拱高：4*H*t*(1-t)   
                LFloat baseY = comp.StartPos.y + (comp.TargetPos.y - comp.StartPos.y) * t;
                LFloat arc = new LFloat(4) * comp.Height * t * (LFloat.one - t);
                transform.Position = new LVector3(x, baseY + arc, z);

                // 旋转跟随抛物线切线方向（对位置公式求导）
                LVector3 dir = new LVector3(
                    comp.TargetPos.x - comp.StartPos.x,
                    comp.TargetPos.y - comp.StartPos.y + new LFloat(4) * comp.Height * (LFloat.one - new LFloat(2) * t),
                    comp.TargetPos.z - comp.StartPos.z);
                if (dir != LVector3.zero)
                {
                    transform.Rotation = LQuaternion.LookRotation(dir.normalized);
                }
                
                //检测存活组件
                LSLifeTimeComponent lefeTime = projectile.GetComponent<LSLifeTimeComponent>();
                lefeTime?.CheckLife();

            }
        }

  
        
        
    }
}
