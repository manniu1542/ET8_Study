using UnityEngine;
using UnityEngine.UI;

namespace ET.Client
{
    [EntitySystemOf(typeof(LSHealthViewComponent))]
    [LSEntitySystemOf(typeof(LSHealthViewComponent))]
    [FriendOf(typeof(LSHealthViewComponent))]
    public static partial class LSHealthViewComponentSystem
    {
        [LSUnitComponentView("Health")]
        public class LSHealthViewComponentCreator : ALSUnitComponentViewCreator<LSHealthViewComponent>
        {
            public override LSHealthViewComponent CreateComponent(LSUnitView view)
            {
                Transform fill = view.Transform.Find("HealthBarCanvas/HealthBar");
                return view.AddComponent<LSHealthViewComponent, Transform>(fill);
            }
        }

        [EntitySystem]
        private static void Awake(this LSHealthViewComponent self, Transform fill)
        {
            self.FillTransform = fill.GetComponent<Image>();
        }

       

        [LSEntitySystem]
        private static void LSRollback(this LSHealthViewComponent self)
        {
            LSUnitView view = self.GetParent<LSUnitView>();
            LSUnit unit = view?.GetUnit();
            LSHealthComponent health = unit?.GetComponent<LSHealthComponent>();
            if (health == null || self.FillTransform == null || health.MaxHp <= 0)
            {
                return;
            }

            self.UpdateHp(health.CurHp,health.MaxHp);
        }

        public static void UpdateHp(this LSHealthViewComponent self, int cur, int maxhp)
        {
            self.FillTransform.fillAmount = (float)cur / maxhp;
        }
    }
}