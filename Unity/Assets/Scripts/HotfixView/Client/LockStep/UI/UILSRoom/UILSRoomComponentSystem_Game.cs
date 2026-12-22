using System;
using Lockstep.Math;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ET.Client
{
    [FriendOf(typeof(LSClientUpdater))]
    public static partial class UILSRoomComponentSystem
    {
        public static void OnInit(this UILSRoomComponent self)
        {
            ReferenceCollector rc = self.GetParent<UI>().GameObject.GetComponent<ReferenceCollector>();

            self.FPSText = rc.Get<GameObject>("FPSText").GetComponent<Text>();
            self.RTTText = rc.Get<GameObject>("RTTText").GetComponent<Text>();
            self.ResText = rc.Get<GameObject>("ResText").GetComponent<Text>();

            self.RangeBuildingPrice = rc.Get<GameObject>("RangeBuildingPrice").GetComponent<TextMeshProUGUI>();
            self.MeleeBuildingPrice = rc.Get<GameObject>("MeleeBuildingPrice").GetComponent<TextMeshProUGUI>();
            self.ResBuildingPrice = rc.Get<GameObject>("ResBuildingPrice").GetComponent<TextMeshProUGUI>();

            self.ResourceGeneratorBuildingButton = rc.Get<GameObject>("ResourceGeneratorBuildingButton").GetComponent<Button>();
            self.MeleeSpawnerBuildingButton = rc.Get<GameObject>("MeleeSpawnerBuildingButton").GetComponent<Button>();
            self.RangedSpawnerBuildingButton = rc.Get<GameObject>("RangedSpawnerBuildingButton").GetComponent<Button>();

            self.WarnTip = rc.Get<GameObject>("WarnTip");
            if (self.WarnTip != null)
            {
                self.WarnTip.SetActive(false);
            }

            self.GOGameOver = rc.Get<GameObject>("GameOver");
            if (self.GOGameOver != null)
            {
                self.GOGameOver.SetActive(false);
            }

            self.FPSLastInterval = Time.realtimeSinceStartup;
            self.FPSFrames = 0;

            int groundMask = LayerMask.GetMask("Ground");
            if (groundMask != 0)
            {
                self.CurClickBuildingGroundMask = groundMask;
            }

            self.ResourceGeneratorBuildingButton.onClick.RemoveAllListeners();
            self.ResourceGeneratorBuildingButton.onClick.AddListener(() => self.OnClickUnit(4));

            self.MeleeSpawnerBuildingButton.onClick.RemoveAllListeners();
            self.MeleeSpawnerBuildingButton.onClick.AddListener(() => self.OnClickUnit(2));

            self.RangedSpawnerBuildingButton.onClick.RemoveAllListeners();
            self.RangedSpawnerBuildingButton.onClick.AddListener(() => self.OnClickUnit(3));
            self.RangeBuildingPrice.text = BuildConfigCategory.Instance.Get(3).CreateValue.ToString();
            self.MeleeBuildingPrice.text = BuildConfigCategory.Instance.Get(2).CreateValue.ToString();
            self.ResBuildingPrice.text = BuildConfigCategory.Instance.Get(4).CreateValue.ToString();

        }

        public static void OnClickUnit(this UILSRoomComponent self, int configID)
        {
            self.CancelBuildingPreview();

            UnitConfig config = UnitConfigCategory.Instance.Get(configID);

            GamePoolViewComponent loader = self.Room().GetComponent<GamePoolViewComponent>();
            GameObject preview = loader.CreateNewObject(config.Res);

            if (preview == null)
            {
                Debug.LogError($"建筑预览加载失败: {config.Res}");
                return;
            }

            self.CurClickBuildingPreviewRenderer = preview.GetComponent<ReferenceCollector>().Get<GameObject>("Renderer").GetComponent<Renderer>();
            self.CurClickBuildingPreview = preview;
            self.CurBuildConfig = BuildConfigCategory.Instance.Get(configID);
            preview.name = $"BuildingPreview_{config.Res}";
            preview.SetActive(false);
        }

        public static void CancelBuildingPreview(this UILSRoomComponent self)
        {
            if (self.CurClickBuildingPreview != null)
            {
                UnityEngine.Object.Destroy(self.CurClickBuildingPreview);
            }

            self.CurClickBuildingPreview = null;
            self.CurClickBuildingPreviewRenderer = null;
            self.CurBuildConfig = null;
        }

        [EntitySystem]
        private static void Destroy(this UILSRoomComponent self)
        {
            self.CancelBuildingPreview();
        }

        private static void UpdateBuildingPreview(this UILSRoomComponent self)
        {
            GameObject preview = self.CurClickBuildingPreview;
            if (preview == null || Camera.main == null || Mouse.current == null)
            {
                return;
            }

            LSMapComponent scrMap = self.Room().LSWorld?.GetComponent<LSMapComponent>();
            if (scrMap == null)
            {
                preview?.SetActive(false);
                return;
            }

            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                self.CancelBuildingPreview();
                return;
            }

            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, self.CurClickBuildingGroundMask))
            {
                self.CurClickBuildingPreviewRenderer.material.color = Color.red;
                return;
            }

            //根据 物体矫正 点击位置
            float x = Mathf.Round(hit.point.x);
            x = self.CurBuildConfig.scaleX % 2 == 0 ? x : x + 0.5f;
            float z = Mathf.Round(hit.point.z);
            z = self.CurBuildConfig.scaleZ % 2 == 0 ? z : z + 0.5f;

            Vector3 point = new Vector3(x, 0, z);
            LVector3 lv3Pos = point.ToLVector3();
            preview.transform.position = point;

            if (!preview.activeSelf)
            {
                preview.SetActive(true);
            }

            bool isGrid = scrMap.IsCreateBuild(lv3Pos, self.CurBuildConfig.Id);
            // Log.Error("格子检测："+isGrid);

            if (self.CurClickBuildingPreviewRenderer != null)
            {
                Color color = isGrid ? Color.green : Color.red;
                self.CurClickBuildingPreviewRenderer.material.color = color;
            }

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (self.CurBuildConfig == null)
                {
                    return;
                }
                //查看点击位置
                // using var cells = ListComponent<LVector2Int>.Create();
                // scrMap.GetBuildCells(lv3Pos, self.CurBuildConfig.Id, cells);
                // string tt = "点击位置：" + lv3Pos.ToVector3();
                // for (int i = 0; i < cells.Count; i++)
                // {
                //     tt += "占格子：" + cells[i].ToString() + ",";
                // }
                // Log.Error(tt);
                
                //获取创建位置
                self.Room().GetComponent<LSOperaViewComponent>().SubmitBuildUnitCMD(lv3Pos, self.CurBuildConfig.Id);
                self.CancelBuildingPreview();
            }
        }

        public static void RefreshResTxt(this UILSRoomComponent self, int count)
        {
            self.ResText.text = "资源量：" + count.ToString();
        }

        public static async ETTask ShowWarnTip(this UILSRoomComponent self, string text)
        {
            if (string.IsNullOrEmpty(text) || self.WarnTip == null)
            {
                return;
            }

            GameObject warnTip = UnityEngine.Object.Instantiate(self.WarnTip, self.WarnTip.transform.parent);
            warnTip.name = "WarnTip_" + text;
            warnTip.SetActive(true);

            Transform txtTransform = warnTip.transform.Find("txt");
            Text txt = txtTransform == null ? null : txtTransform.GetComponent<Text>();
            if (txt != null)
            {
                txt.text = text;
            }

            CanvasGroup canvasGroup = warnTip.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = warnTip.AddComponent<CanvasGroup>();
            }

            canvasGroup.alpha = 1f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            RectTransform rectTransform = warnTip.transform as RectTransform;
            Vector2 startAnchoredPosition = rectTransform == null ? Vector2.zero : rectTransform.anchoredPosition;
            Vector3 startLocalPosition = warnTip.transform.localPosition;

            const float duration = 1.2f;
            const float moveDistance = 90f;
            float elapsed = 0f;
            TimerComponent timer = self.Root().GetComponent<TimerComponent>();

            while (elapsed < duration && !self.IsDisposed && timer != null && !timer.IsDisposed && warnTip != null)
            {
                await timer.WaitFrameAsync();
                elapsed += Time.deltaTime;

                float progress = Mathf.Clamp01(elapsed / duration);
                if (rectTransform != null)
                {
                    rectTransform.anchoredPosition = startAnchoredPosition + Vector2.up * moveDistance * progress;
                }
                else
                {
                    warnTip.transform.localPosition = startLocalPosition + Vector3.up * moveDistance * progress;
                }

                canvasGroup.alpha = 1f - progress;
            }

            if (warnTip != null)
            {
                UnityEngine.Object.Destroy(warnTip);
            }
        }

        public static void Update_GameUI(this UILSRoomComponent self)
        {
            self.FPSFrames++;
            float timeNow = Time.realtimeSinceStartup;
            if (timeNow > self.FPSLastInterval + self.FPSUpdateInterval)
            {
                self.FPS = (float)(self.FPSFrames / (timeNow - self.FPSLastInterval));
                self.FPSFrames = 0;
                self.FPSLastInterval = timeNow;
            }

            self.FPSText.text = $"FPS：{self.FPS:0}";

            LockStepPingComponent ping = self.Room().GetComponent<LockStepPingComponent>();
            self.RTT = ping == null ? 0 : ping.RTT;
            self.RTTText.text = $"延迟：{self.RTT}ms";
        }

        public static void OnGameUpdate(this UILSRoomComponent self)
        {
            self.Update_GameUI();
            self.UpdateBuildingPreview();
        }
    }

    [Event(SceneType.Room)]
    public class LSWarnTip_ShowWarnTip : AEvent<Room, LSWarnTip>
    {
        protected override async ETTask Run(Room room, LSWarnTip args)
        {
            UIComponent uiComponent = room.GetComponent<UIComponent>();
            UI ui = uiComponent == null ? null : uiComponent.Get(UIType.UILSRoom);
            ui?.GetComponent<UILSRoomComponent>()?.ShowWarnTip(args.Text).Coroutine();

            await ETTask.CompletedTask;
        }
    }
}