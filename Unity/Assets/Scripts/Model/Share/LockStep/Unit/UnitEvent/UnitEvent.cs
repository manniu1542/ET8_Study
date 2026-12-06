

namespace ET
{
    public struct UnitEvent_Create
    {
        public long playerId;
        public long unitId;
        public LSUnitType type;
    }
    public struct UnitEvent_Destroy
    {
        public long unitId;
    }
    public struct UnitEvent_AddDestroy
    {
        public long unitId;
    }
    public struct UnitEvent_Collision
    {
        public LSCollisionType type;
        public long unitAId;
        public long unitBId;
    }
   
}