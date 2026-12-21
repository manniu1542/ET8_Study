

using Lockstep.Math;

namespace ET
{
 
    public struct LSPlayerResChanged
    {
        public long PlayerId;
        public int ResourcesCount;
    }

    public struct LSWarnTip
    {
        public string Text;
    }
    public struct LSBuildResAdd
    {
        public long unitId;
        public int addResCount;
    }
    public struct UnitEvent_Create
    {
        public long TeamId;
        public long unitId;
        public LSUnitType type;
        public LVector3 V3Pos;
        public int ConfigId;
    }
    public struct UnitEvent_Destroy
    {
        public long TeamId;
        public long unitId;
        public LSUnitType type;
        public LVector3 V3Pos;
        public int ConfigId;
    }
    public struct UnitEvent_AddDestroy
    {
        public long unitId;
    }
    public struct UnitEvent_HpChange
    {
        public long unitId;
        public int MaxHp;
        public int CurHp;
    }
    public struct UnitEvent_Collision
    {
        public LSCollisionType type;
        public long unitAId;
        public long unitBId;
    }
   
}