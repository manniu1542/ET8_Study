using UnityEngine;
using UnityEngine.UI;

namespace ET.Client
{
    [Event(SceneType.Room)]
    [FriendOfAttribute(typeof(ET.LSUnitView))]
    [FriendOfAttribute(typeof(ET.LSResGeneratorViewComponent))]
    public class LSBuildResAdd_ShowResAdd : AEvent<Room, LSBuildResAdd>
    {
        protected override async ETTask Run(Room room, LSBuildResAdd args)
        {
            LSUnitViewComponent viewComponent = room?.GetComponent<LSUnitViewComponent>();
            LSUnitView unitView = viewComponent?.GetChild<LSUnitView>(args.unitId);
            if (unitView == null)
            {
                return;
            }

            LSPlayerComponentView playerView = room?.GetComponent<LSPlayerComponentView>();
            if (playerView == null || !playerView.IsLocal(unitView.playerId))
            {
                return;
            }

            LSResGeneratorViewComponent resGeneratorView = unitView.GetComponent<LSResGeneratorViewComponent>();
            if (resGeneratorView == null || resGeneratorView.go == null || resGeneratorView.txt == null)
            {
                return;
            }

            await resGeneratorView.ShowResAdd(args.addResCount);
        }
    }

    [LSUnitComponentView("ResGenerator")]
    [FriendOfAttribute(typeof(ET.LSUnitView))]
    public class LSResGeneratorViewComponentCreator : ALSUnitComponentViewCreator<LSResGeneratorViewComponent>
    {
        public override LSResGeneratorViewComponent CreateComponent(LSUnitView view)
        {
           
            return view.AddComponent<LSResGeneratorViewComponent>();
        }
    }

    [EntitySystemOf(typeof(LSResGeneratorViewComponent))]
    [LSEntitySystemOf(typeof(LSResGeneratorViewComponent))]
    [FriendOf(typeof(LSResGeneratorViewComponent))]
    [FriendOfAttribute(typeof(ET.LSUnitView))]
    public static partial class LSResGeneratorViewComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSResGeneratorViewComponent self)
        {
            var lsUnivew = self.GetParent<LSUnitView>();
            self.go = lsUnivew.scrRC.Get<GameObject>("AddResCanvas");
            self.txt = lsUnivew.scrRC.Get<GameObject>("AddResText").GetComponent<Text>();
            self.go.SetActive(false);
        }

        [EntitySystem]
        private static void Destroy(this LSResGeneratorViewComponent self)
        {
            self.HideResToken?.Cancel();
            self.HideResToken = null;
        }

        public static async ETTask ShowResAdd(this LSResGeneratorViewComponent self, int count)
        {
            ETCancellationToken token = new();
            ETCancellationToken lastToken = self.HideResToken;
            self.HideResToken = token;
            lastToken?.Cancel();

            self.go.SetActive(true);
            self.txt.text = "+"+count.ToString();

            TimerComponent timer = self.Root()?.GetComponent<TimerComponent>();
            if (timer == null)
            {
                return;
            }

            await timer.WaitAsync(1000, token);
            if (self.IsDisposed || self.HideResToken != token)
            {
                return;
            }

            self.go.SetActive(false);
        }

        [LSEntitySystem]
        private static void LSRollback(this LSResGeneratorViewComponent self)
        {

        }
    }
}
