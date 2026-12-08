namespace ET
{
    [ComponentOf(typeof(Room))]
    public class LSPlayerComponentView : Entity, IAwake, IDestroy, ILSRollback
    {
        // private EntityRef<LSPlayerView> _localPlayer;
        //
        // public LSPlayerView LocalPlayer
        // {
        //     get => this._localPlayer;
        //     set => this._localPlayer = value;
        // }

        public long PlayerID;

    }
}