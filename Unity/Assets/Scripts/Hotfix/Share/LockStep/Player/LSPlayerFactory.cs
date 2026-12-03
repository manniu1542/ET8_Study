namespace ET
{
    public static partial class LSPlayerFactory
    {
        public static LSPlayer Init(LSWorld lsWorld, LockStepPlayerInfo unitInfo)
        {
	        LSPlayerComponent lsPlayerComponent = lsWorld.GetComponent<LSPlayerComponent>();
	        LSPlayer lsPlayer = lsPlayerComponent.AddChildWithId<LSPlayer>(unitInfo.PlayerId);
	        lsPlayer.ResourcesCount = unitInfo.ResourcesCount;
	   

			lsPlayer.AddComponent<LSInputComponent>();
            return lsPlayer;
        }
    }
}
