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
           
            self.listBuildIds =  new List<long>();
            self.listSoldierIds = new List<long>();
            self.listBulletIds = new List<long>();
        }

        [EntitySystem]
        private static void Destroy(this LSUnitComponent self)
        {
            self.listBuildIds?.Clear();
            self.listSoldierIds?.Clear();
            self.listBulletIds?.Clear();
         
        }

        public static LSUnit AddUnit(this LSUnitComponent self, long playerId, int configId, LSUnitType type)
        {
            LSUnit tmp = self.AddChild<LSUnit, long, int>(playerId, configId, true);
            AddToTypeSet(self, tmp.Id, type);

            return tmp;
        }

        /// <summary>从容器中移除并销毁子级 Unit，同步清理按类型维护的 Id 集合。</summary>
        public static void RemoveUnit(this LSUnitComponent self, long unitId)
        {
            LSUnit unit = self.GetChild<LSUnit>(unitId);
            if (unit == null)
            {
                return;
            }

            RemoveFromTypeSet(self, unitId, unit.Type);
            unit.Dispose();
        }

        public static LSUnit GetUnit(this LSUnitComponent self, long unitId)
        {
            return self.GetChild<LSUnit>(unitId);
        }
        public static LSUnit GetUnitNotDeath(this LSUnitComponent self, long unitId)
        {
            LSUnit lsUnit = self.GetChild<LSUnit>(unitId);
            if (lsUnit != null && !lsUnit.IsDead)
                return lsUnit;
            return null;
        }
        private static void AddToTypeSet(this LSUnitComponent self, long unitId, LSUnitType type)
        {
            switch (type)
            {
                case LSUnitType.Build:
                    (self.listBuildIds ??= new List<long>()).Add(unitId);
                    break;
                case LSUnitType.Soloder:
                    (self.listSoldierIds ??= new List<long>()).Add(unitId);
                    break;
                case LSUnitType.Bullet:
                    (self.listBulletIds ??= new List<long>()).Add(unitId);
                    break;
            }
        }

        private static void RemoveFromTypeSet(this LSUnitComponent self, long unitId, LSUnitType type)
        {
            switch (type)
            {
                case LSUnitType.Build:
                    self.listBuildIds?.Remove(unitId);
                    break;
                case LSUnitType.Soloder:
                    self.listSoldierIds?.Remove(unitId);
                    break;
                case LSUnitType.Bullet:
                    self.listBulletIds?.Remove(unitId);
                    break;
            }
        }
        public static List<long> GetAllTypeUnitFromType(this LSUnitComponent self,  LSUnitType type)
        {
         
            switch (type)
            {
                case LSUnitType.Build:
                   return self.listBuildIds;
                case LSUnitType.Soloder:
                    return self.listSoldierIds;
                case LSUnitType.Bullet:
                    return self.listBulletIds;
            }

            return null;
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