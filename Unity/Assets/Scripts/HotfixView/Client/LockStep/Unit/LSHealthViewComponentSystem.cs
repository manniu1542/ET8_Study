using UnityEngine;
using UnityEngine.UI;

namespace ET.Client
{
    [LSUnitComponentView("Health")]
    [FriendOfAttribute(typeof(ET.LSUnitView))]
    public class LSHealthViewComponentCreator : ALSUnitComponentViewCreator<LSHealthViewComponent>
    {
        public override LSHealthViewComponent CreateComponent(LSUnitView view)
        {
            Transform fill = view.scrRC.Get<GameObject>("HealthBar").transform;
            return view.AddComponent<LSHealthViewComponent, Transform>(fill);
        }
    }
    

    [EntitySystemOf(typeof(LSHealthViewComponent))]
    [LSEntitySystemOf(typeof(LSHealthViewComponent))]
    [FriendOf(typeof(LSHealthViewComponent))]
    public static partial class LSHealthViewComponentSystem
    {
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

            self.UpdateHp(health.CurHp, health.MaxHp);
        }

        public static void UpdateHp(this LSHealthViewComponent self, int cur, int maxhp)
        {
            self.FillTransform.fillAmount = (float)cur / maxhp;
        }
    }
}