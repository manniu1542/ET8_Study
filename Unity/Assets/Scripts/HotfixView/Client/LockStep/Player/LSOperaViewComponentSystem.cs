using Lockstep.Math;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ET.Client
{
    [EntitySystemOf(typeof(LSOperaViewComponent))]
    [FriendOf(typeof(LSClientUpdater))]
    [FriendOfAttribute(typeof(ET.LSOperaViewComponent))]
    public static partial class LSOperaViewComponentSystem
    {
        [EntitySystem]
        private static void Awake(this ET.LSOperaViewComponent self)
        {
            self.lsClientUpdater = self.GetParent<Room>().GetComponent<LSClientUpdater>();
        }

        [EntitySystem]
        private static void Update(this LSOperaViewComponent self)
        {

          
            
        }
        /// <summary>
        /// 提交建造命令
        /// </summary>
        /// <param name="self"></param>
        /// <param name="pos"></param>
        /// <param name="configBuildId"></param>
        public static void SubmitBuildUnitCMD(this LSOperaViewComponent self, LVector3 pos, int configBuildId)
        {
            LSClientUpdater lsClientUpdater = self.lsClientUpdater;
            lsClientUpdater.Input.Add(new OneInput()
            {
                CommandType = LSCommandType.CreateUnit,
                ConfigID =  configBuildId,
                V3Position =  pos
            });
        }
    }
}