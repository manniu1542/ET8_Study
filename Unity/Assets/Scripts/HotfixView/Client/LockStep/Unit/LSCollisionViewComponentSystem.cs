using UnityEngine;

namespace ET.Client
{
    [LSUnitComponentView("Collider")]
    [FriendOfAttribute(typeof(ET.LSUnitView))]
    public class LSCollisionViewComponentCreator : ALSUnitComponentViewCreator<LSCollisionViewComponent>
    {
        public override LSCollisionViewComponent CreateComponent(LSUnitView view)
        {
            GameObject collider = view.scrRC.Get<GameObject>("Renderer");
            LSUnit unit = view?.GetUnit();
            LSCollisionComponent collision = unit?.GetComponent<LSCollisionComponent>();

            return view.AddComponent<LSCollisionViewComponent, GameObject, LSCollisionComponent>(collider, collision,true);
        }
    }

    [EntitySystemOf(typeof(LSCollisionViewComponent))]
    [LSEntitySystemOf(typeof(LSCollisionViewComponent))]
    [FriendOf(typeof(LSCollisionViewComponent))]
    public static partial class LSCollisionViewComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSCollisionViewComponent self, GameObject collider, LSCollisionComponent collisionComponent)
        {
            self.renderGO = collider;
            self.Collider = collisionComponent;
            if (Define.IsEditor)
            {
                var scr = self.renderGO.GetComponent<DebugCollider>();
                scr._bounSdphere = collisionComponent.BoundSphere;
                scr._collider = collisionComponent.Collider;
            }
        }

        [EntitySystem]
        private static void Destroy(this LSCollisionViewComponent self)
        {
        }

        [LSEntitySystem]
        private static void LSRollback(this LSCollisionViewComponent self)
        {
            LSUnitView view = self.GetParent<LSUnitView>();
            LSUnit unit = view?.GetUnit();
            LSCollisionComponent collision = unit?.GetComponent<LSCollisionComponent>();
            if (collision == null)
            {
                return;
            }

            self.Collider = collision;
            if (Define.IsEditor)
            {
                var scr = self.renderGO.GetComponent<DebugCollider>();
                scr._bounSdphere = collision.BoundSphere;
                scr._collider = collision.Collider;
            }
        }
    }
}