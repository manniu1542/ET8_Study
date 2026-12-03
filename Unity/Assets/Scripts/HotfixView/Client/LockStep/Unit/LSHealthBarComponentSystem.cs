using UnityEngine;

namespace ET.Client
{
    [EntitySystemOf(typeof(LSHealthBarComponent))]
    [LSEntitySystemOf(typeof(LSHealthBarComponent))]
    [FriendOf(typeof(LSHealthBarComponent))]
    public static partial class LSHealthBarComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSHealthBarComponent self, Transform fill)
        {
            self.FillTransform = fill;
        }

        [EntitySystem]
        private static void Update(this LSHealthBarComponent self)
        {
            LSUnitView view = self.GetParent<LSUnitView>();
            LSUnit unit = view?.GetUnit();
            LSHealthComponent health = unit?.GetComponent<LSHealthComponent>();
            if (health == null || self.FillTransform == null || health.MaxHp <= 0)
            {
                return;
            }

            float ratio = (float)health.CurHp / health.MaxHp;
            if (Mathf.Abs(ratio - self.LastRatio) < 0.001f)
            {
                return;
            }
            self.LastRatio = ratio;
            Vector3 scale = self.FillTransform.localScale;
            scale.x = ratio;
            self.FillTransform.localScale = scale;
        }

        [LSEntitySystem]
        private static void LSRollback(this LSHealthBarComponent self)
        {
            self.LastRatio = -1f;
        }
    }
}
