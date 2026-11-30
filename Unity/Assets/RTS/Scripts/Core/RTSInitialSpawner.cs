using UnityEngine;

/// <summary>
/// 在本地场景中生成玩家和预置敌方的初始单位/基地。
/// 不接网络、不做 AI，只用于完整单人玩法测试。
/// </summary>
public class RTSInitialSpawner : MonoBehaviour
{
    [SerializeField] private Base playerBasePrefab = null;
    [SerializeField] private Base enemyBasePrefab = null;
    [SerializeField] private Unit playerUnitPrefab = null;
    [SerializeField] private Unit enemyUnitPrefab = null;

    [SerializeField] private Vector3 playerBasePosition = new Vector3(-30f, 0f, -30f);
    [SerializeField] private Vector3 enemyBasePosition = new Vector3(30f, 0f, 30f);
    [SerializeField] private int playerUnitCount = 4;
    [SerializeField] private int enemyUnitCount = 3;
    [SerializeField] private float unitRingRadius = 5f;

    private void Start()
    {
        SpawnSide(playerBasePrefab, playerUnitPrefab, RTSFaction.Player,
            playerBasePosition, playerUnitCount, 0);
        SpawnSide(enemyBasePrefab, enemyUnitPrefab, RTSFaction.Enemy,
            enemyBasePosition, enemyUnitCount, 100);
    }

    private void SpawnSide(Base basePrefab, Unit unitPrefab, RTSFaction faction,
        Vector3 basePosition, int unitCount, int seedOffset)
    {
        if (basePrefab != null)
        {
            Base baseInstance = Instantiate(basePrefab, basePosition, Quaternion.identity);
            SetFactionOnAll(baseInstance.gameObject, faction);
        }

        if (unitPrefab == null || unitCount <= 0) return;

        for (int i = 0; i < unitCount; i++)
        {
            float angle = (i / (float)unitCount) * Mathf.PI * 2f + seedOffset * 0.01f;
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * unitRingRadius;
            Unit unit = Instantiate(unitPrefab, basePosition + offset, Quaternion.identity);
            SetFactionOnAll(unit.gameObject, faction);
        }
    }

    private static void SetFactionOnAll(GameObject instance, RTSFaction faction)
    {
        if (instance == null) return;
        RTSEntity[] entities = instance.GetComponents<RTSEntity>();
        for (int i = 0; i < entities.Length; i++)
        {
            entities[i].SetFaction(faction);
        }
    }
}
