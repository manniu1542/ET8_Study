using System.Collections.Generic;

namespace ET
{
    [FriendOf(typeof(LSUnitComponent))]
     [EntitySystemOf(typeof(LSUnitComponent))]
    [LSEntitySystemOf(typeof(LSUnitComponent))]
    public static partial class LSUnitComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSUnitComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this LSUnitComponent self)
        {
        }
        public static LSUnit AddUnit(this LSUnitComponent self, long unitId)
        {
            return self.GetChild<LSUnit>(unitId);
        }
        public static LSUnit GetUnit(this LSUnitComponent self, long unitId)
        {
            return self.GetChild<LSUnit>(unitId);
        }

        /// <summary>按派生类型收集实体（LSEntity 本身的派生类型即身份）。</summary>
        public static void Collect<T>(this LSUnitComponent self, List<T> result) where T : LSUnit
        {
            result.Clear();
            foreach (long id in self.Children.Keys)
            {
                LSUnit unit = self.GetChild<LSUnit>(id);
                if (unit is T typed)
                {
                    result.Add(typed);
                }
            }
        }
    }
}
