using Lockstep.Math;
using UnityEngine;
using UnityEngine.UI;

namespace ET.Client
{
    [LSUnitComponentView("SpawnerUnit")]
    [FriendOfAttribute(typeof(ET.LSUnitView))]
    public class LSProductionViewComponentCreator : ALSUnitComponentViewCreator<LSProductionViewComponent>
    {
        public override LSProductionViewComponent CreateComponent(LSUnitView view)
        {
            return view.AddComponent<LSProductionViewComponent>();
        }
    }

    [EntitySystemOf(typeof(LSProductionViewComponent))]
    [LSEntitySystemOf(typeof(LSProductionViewComponent))]
    [FriendOf(typeof(LSProductionViewComponent))]
    [FriendOfAttribute(typeof(ET.LSUnitView))]
    public static partial class LSProductionViewComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSProductionViewComponent self)
        {
            LSUnitView view = self.GetParent<LSUnitView>();
            self.CountDownCanvas = view.scrRC.Get<GameObject>("CountDownCanvas");
            self.TimerImage = view.scrRC.Get<GameObject>("TimerImage")?.GetComponent<Image>();
            self.RemainingUnitsText = view.scrRC.Get<GameObject>("RemainingUnitsText")?.GetComponent<Text>();
            self.GatherPoint = view.scrRC.Get<GameObject>("GatherPoint");

            if (self.CountDownCanvas != null)
            {
                self.CountDownCanvas.SetActive(false);
            }
        }

        [EntitySystem]
        private static void Destroy(this LSProductionViewComponent self)
        {
            self.CountDownCanvas = null;
            self.TimerImage = null;
            self.RemainingUnitsText = null;
            self.GatherPoint = null;
        }

        /// <summary>每帧按逻辑组件数据刷新队列数量、计时进度与集结点表现。</summary>
        [EntitySystem]
        private static void Update(this LSProductionViewComponent self)
        {
            self.SyncFromLogic();
        }

        /// <summary>帧同步回滚后重新拉取逻辑数据，保证表现与快照一致。</summary>
        [LSEntitySystem]
        private static void LSRollback(this LSProductionViewComponent self)
        {
            self.SyncFromLogic();
        }

        private static void SyncFromLogic(this LSProductionViewComponent self)
        {
            LSUnitView view = self.GetParent<LSUnitView>();
            LSUnit unit = view?.GetUnit();
            LSSpawnerUnitComponent spawnerUnit = unit?.GetComponent<LSSpawnerUnitComponent>();
            if (spawnerUnit == null)
            {
                self.QueueCount = 0;
                self.TimerFrame = 0;
                self.ProduceIntervalFrame = 0;
                self.ProduceConfigId = 0;
                self.RefreshView();
                return;
            }

            self.QueueCount = spawnerUnit.QueueCount;
            self.TimerFrame = spawnerUnit.TimerFrame;
            self.ProduceIntervalFrame = spawnerUnit.ProduceIntervalFrame;
            self.ProduceConfigId = spawnerUnit.ProduceConfigId;
            self.GatherPointPos = spawnerUnit.GatherPoint;
            self.RefreshView();
        }

        private static void RefreshView(this LSProductionViewComponent self)
        {
            if (self.CountDownCanvas != null)
            {
                self.CountDownCanvas.SetActive(self.QueueCount > 0);
            }

            if (self.RemainingUnitsText != null)
            {
                self.RemainingUnitsText.text = self.QueueCount.ToString();
            }

            if (self.TimerImage != null)
            {
                self.TimerImage.fillAmount = self.ProduceIntervalFrame > 0
                    ? (float)self.TimerFrame / self.ProduceIntervalFrame
                    : 0f;
            }

            if (self.GatherPoint != null)
            {
                self.GatherPoint.transform.position = self.GatherPointPos.ToVector3();
            }
        }
    }
}
