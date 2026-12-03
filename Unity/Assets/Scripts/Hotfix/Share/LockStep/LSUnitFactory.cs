namespace ET
{
    public static partial class LSUnitFactory
    {
        public static LSPlayer Init(LSWorld lsWorld, LockStepUnitInfo unitInfo)
        {
	        LSPlayerComponent lsPlayerComponent = lsWorld.GetComponent<LSPlayerComponent>();
	        LSPlayer lsPlayer = lsPlayerComponent.AddChildWithId<LSPlayer>(unitInfo.PlayerId);
	        lsPlayer.ResourcesCount = unitInfo.ResourcesCount;
	   

			lsPlayer.AddComponent<LSInputComponent>();
            return lsPlayer;
        }
    }
}
