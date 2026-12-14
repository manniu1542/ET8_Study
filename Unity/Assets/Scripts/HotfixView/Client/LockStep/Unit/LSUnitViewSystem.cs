using Lockstep.Math;
using UnityEngine;

namespace ET.Client
{
    [EntitySystemOf(typeof(LSUnitView))]
    [FriendOf(typeof(LSUnitView))]
    [FriendOfAttribute(typeof(ET.Client.BSceneRegistryViewComponent))]
    public static partial class LSUnitViewSystem
    {
        [EntitySystem]
        private static void Awake(this LSUnitView self, LSUnit unit)
        {
            var bscene = self.Room().GetComponent<BSceneRegistryViewComponent>();
        
            GameObject go = self.Room().GetComponent<GamePoolViewComponent>()
                    .CreateNewObject(unit.Config.Res, bscene.rc.Get<GameObject>("Map").transform);
            self.scrRC = go.GetComponent<ReferenceCollector>();
            self.GameObject = go;
            self.Transform = go.transform;

            self.Transform.position = unit.GetComponent<LSTransformComponent>().Position.ToVector3();

            self.Transform.rotation = unit.GetComponent<LSTransformComponent>().Rotation.ToQuaternion();

            self.Unit = unit;
            self.Config = unit.Config;
            self.playerId = unit.PlayerId;
        }

        [EntitySystem]
        private static void Destroy(this LSUnitView self)
        {
            self.Room().GetComponent<GamePoolViewComponent>().Recovery(self.GameObject);
            self.Config = null;
            self.GameObject = null;
            self.Transform = null;
            self.Unit = null;
        }

        public static LSUnit GetUnit(this LSUnitView self)
        {
            LSUnit unit = self.Unit;
            if (unit != null)
            {
                return unit;
            }

            self.Unit = self.Room().LSWorld.GetComponent<LSUnitComponent>().GetChild<LSUnit>(self.Id);
            return self.Unit;
        }
    }
}