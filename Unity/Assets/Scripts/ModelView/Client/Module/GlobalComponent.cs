using UnityEngine;

namespace ET.Client
{
 
    
    [ComponentOf()]
    public partial class BSceneRegistryViewComponent: Entity, IAwake
    {
        public Transform Map;
        public Transform StaticOb;
        public ReferenceCollector rc;
    }
}