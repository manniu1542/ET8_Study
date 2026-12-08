using System;
using Lockstep.Math;

namespace ET
{

    [EntitySystemOf(typeof(LSPlayerComponent))]
    [LSEntitySystemOf(typeof(LSPlayerComponent))]
    public static partial class LSPlayerComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSPlayerComponent self)
        {
          
        }

        [EntitySystem]
        private static void Destroy(this LSPlayerComponent self)
        {
           
        }
        
        
      
     
    }
}
