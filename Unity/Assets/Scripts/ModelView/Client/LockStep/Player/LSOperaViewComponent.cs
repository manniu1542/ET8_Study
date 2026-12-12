using ET.Client;

namespace ET
{
    [ComponentOf(typeof(Room))]
    public class LSOperaViewComponent: Entity, IAwake, IUpdate
    {
        public EntityRef<LSClientUpdater>  lsClientUpdater;

    }
}