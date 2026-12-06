namespace ET
{
    public static partial class LSPlayerFactory
    {
        public static LSPlayer Init(LSWorld lsWorld, LockStepPlayerInfo unitInfo,int order)
        {
	        LSPlayerComponent lsPlayerComponent = lsWorld.GetComponent<LSPlayerComponent>();
	    
	        LSPlayer lsPlayer = lsPlayerComponent.AddChildWithId<LSPlayer,int,int,bool>(unitInfo.PlayerId, unitInfo.ResourcesCount,order,unitInfo.IsAlive);

	        long updateOrder = LSUpdaterOrlderConst.PlayerInput + order;
			lsPlayer.AddComponentWithId<LSInputComponent>(updateOrder);
			
			
			
            return lsPlayer;
        }
    }
}
