using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ET.Client
{
    [ComponentOf(typeof(UI))]
    public class UILSRoomComponent: Entity, IAwake, IUpdate,IDestroy
    {
        public Button saveReplay;
        public InputField saveName;
        public Text totalFrame;
        public Text frameText;
        public Text predictFrameText;
        public InputField jumpToField;
        public Button jump;
        public Button replaySpeed;
        public int frame;
        public int predictFrame;

        public Text FPSText;
        public Text RTTText;
        public Text ResText;
        public TextMeshProUGUI RangeBuildingPrice;
        public TextMeshProUGUI MeleeBuildingPrice;
        public TextMeshProUGUI ResBuildingPrice;
        public Button ResourceGeneratorBuildingButton;
        public Button MeleeSpawnerBuildingButton;
        public Button RangedSpawnerBuildingButton;
        public GameObject WarnTip;
        public float FPSUpdateInterval = 1F;
        public double FPSLastInterval;
        public int FPSFrames;
        public float FPS;
        public long RTT;
        
        /// <summary>
        /// 当前点击预展现的物体
        /// </summary>
        public GameObject CurClickBuildingPreview;
        public Renderer CurClickBuildingPreviewRenderer;
        public LayerMask CurClickBuildingGroundMask = 1 << 8;
        public BuildConfig CurBuildConfig;

        public Minimap scrMinimap; 
        
        public GameObject GOGameOver;
        

    }
}