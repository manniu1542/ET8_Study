using UnityEngine;

/// <summary>
/// 单机游戏入口：初始化地图、重置本地状态、按帧处理命令队列。
/// 后续改为帧同步时，可以在这里把输入命令换成网络命令并保持同样的执行顺序。
/// </summary>
public class RTSGame : MonoBehaviour
{
    public static RTSGame Instance { get; private set; }

    [SerializeField] private RTSGridMap gridMap = null;
    [SerializeField] private LocalPlayer localPlayer = null;
    [SerializeField] private EnemyFaction enemyFaction = null;

    public RTSGridMap GridMap { get { return gridMap; } }
    public LocalPlayer LocalPlayer { get { return localPlayer; } }
    public EnemyFaction EnemyFaction { get { return enemyFaction; } }

    private void Awake()
    {
        Instance = this;
        GameState.Reset();
        RTSCommandBus.Clear();
        RTSCommandBus.SetAccepting(true);
    }

    private void Start()
    {
        if (gridMap == null) gridMap = FindObjectOfType<RTSGridMap>();
        if (localPlayer == null) localPlayer = FindObjectOfType<LocalPlayer>();
        if (enemyFaction == null) enemyFaction = FindObjectOfType<EnemyFaction>();

        if (gridMap != null)
        {
            gridMap.Initialize();
        }
        else
        {
            Debug.LogError("RTSGame: 场景中缺少 RTSGridMap");
        }

        GameState.OnGameOver += HandleGameOver;
    }

    private void Update()
    {
        RTSCommandBus.ProcessAll();
    }

    private void OnDestroy()
    {
        GameState.OnGameOver -= HandleGameOver;
        if (Instance == this) Instance = null;
    }

    private void HandleGameOver(RTSGameResult result)
    {
        RTSCommandBus.SetAccepting(false);
    }
}
