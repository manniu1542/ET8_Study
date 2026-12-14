using UnityEngine;

namespace ET.Client
{
    [FriendOf(typeof(BSceneRegistryViewComponent))]
    [EntitySystemOf(typeof(BSceneRegistryViewComponent))]
    public static partial class BSceneRegistryViewComponentSystem
    {
        [EntitySystem]
        public static void Awake(this BSceneRegistryViewComponent self)
        {
            self.rc = GameObject.Find("RootRC").GetComponent<ReferenceCollector>();
            self.Map =  self.rc.Get<GameObject>("Map").transform;
            self.StaticOb =  self.rc.Get<GameObject>("StaticOb").transform;
            self.VisionProjections =  self.rc.Get<GameObject>("VisionProjections").transform;
            self.Gameplay =  self.rc.Get<GameObject>("Gameplay").transform;
        }
    }
}