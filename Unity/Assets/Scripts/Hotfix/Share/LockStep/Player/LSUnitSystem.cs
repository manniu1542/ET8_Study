using System;
using Lockstep.Math;

namespace ET
{

    [EntitySystemOf(typeof(LSPlayer))]
    [LSEntitySystemOf(typeof(LSPlayer))]
    public static partial class LSUnitSystem
    {
        [EntitySystem]
        private static void Awake(this LSPlayer self)
        {
          
        }

        [EntitySystem]
        private static void Destroy(this LSPlayer self)
        {
           
        }

    }
}