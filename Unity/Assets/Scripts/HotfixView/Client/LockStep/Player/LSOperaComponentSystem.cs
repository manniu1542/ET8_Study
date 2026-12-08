using Lockstep.Math;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ET.Client
{
    [EntitySystemOf(typeof(LSOperaComponent))]
    [FriendOf(typeof(LSClientUpdater))]
    [FriendOfAttribute(typeof(ET.LSOperaComponent))]
    public static partial class LSOperaComponentSystem
    {
        [EntitySystem]
        private static void Awake(this ET.LSOperaComponent self)
        {
            self.lsClientUpdater = self.GetParent<Room>().GetComponent<LSClientUpdater>();
        }

        [EntitySystem]
        private static void Update(this LSOperaComponent self)
        {

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                self.AddBuildUnit(new Vector3(0,0,0),1);
            }
            
        }

        private static void AddBuildUnit(this LSOperaComponent self, Vector3 pos, int configBuildId)
        {
            LSClientUpdater lsClientUpdater = self.lsClientUpdater;
            lsClientUpdater.Input.Add(new OneInput()
            {
                CommandType = LSCommandType.CreateUnit,
                ConfigID =  configBuildId,
                V3Position =  pos.ToLVector3()
            });
        }
    }
}