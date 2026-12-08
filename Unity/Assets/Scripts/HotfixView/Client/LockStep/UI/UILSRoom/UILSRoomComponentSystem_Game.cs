using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ET.Client
{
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

            self.FPSLastInterval = Time.realtimeSinceStartup;
            self.FPSFrames = 0;
        }

        public static void RefreshResTxt(this UILSRoomComponent self,int count)
        {
            self.ResText.text ="资源量："+ count.ToString();
        }
        public static void OnGameUpdate(this UILSRoomComponent self)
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
            self.RTT = ping == null ? 0 : ping.Ping;
            self.RTTText.text = $"延迟：{self.RTT}ms";
        }
        
    }
}