using ET.Client;

namespace ET
{
    [ComponentOf(typeof(Room))]
    public class LSOperaComponent: Entity, IAwake, IUpdate
    {
        public EntityRef<LSClientUpdater>  lsClientUpdater;

    }
}