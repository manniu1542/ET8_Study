using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 本地预置敌方阵营。首版不包含 AI，只维护场景中预置的敌方单位/建筑。
/// </summary>
public class EnemyFaction : MonoBehaviour
{
    public static EnemyFaction Instance { get; private set; }

    [SerializeField] private string displayName = "Enemy";

    private readonly List<Unit> units = new List<Unit>();
    private readonly List<Building> buildings = new List<Building>();

    public string DisplayName { get { return displayName; } }
    public List<Unit> GetAllUnits() { return units; }
    public List<Building> GetAllBuildings() { return buildings; }

    private void Awake()
    {
        Instance = this;
        RTSEntity.Spawned += HandleEntitySpawned;
        RTSEntity.Despawned += HandleEntityDespawned;
    }

    private void Start()
    {
        Unit[] existingUnits = FindObjectsOfType<Unit>();
        for (int i = 0; i < existingUnits.Length; i++)
        {
            AddUnit(existingUnits[i]);
        }

        Building[] existingBuildings = FindObjectsOfType<Building>();
        for (int i = 0; i < existingBuildings.Length; i++)
        {
            AddBuilding(existingBuildings[i]);
        }
    }

    private void OnDestroy()
    {
        RTSEntity.Spawned -= HandleEntitySpawned;
        RTSEntity.Despawned -= HandleEntityDespawned;
        if (Instance == this) Instance = null;
    }

    private void HandleEntitySpawned(RTSEntity entity)
    {
        if (entity == null || entity.Faction != RTSFaction.Enemy) return;

        Unit unit = entity as Unit;
        if (unit != null)
        {
            AddUnit(unit);
            return;
        }

        Building building = entity as Building;
        if (building != null)
        {
            AddBuilding(building);
        }
    }

    private void HandleEntityDespawned(RTSEntity entity)
    {
        if (entity == null) return;

        Unit unit = entity as Unit;
        if (unit != null)
        {
            units.Remove(unit);
            return;
        }

        Building building = entity as Building;
        if (building != null)
        {
            buildings.Remove(building);
        }
    }

    private void AddUnit(Unit unit)
    {
        if (unit == null || unit.Faction != RTSFaction.Enemy || units.Contains(unit)) return;
        units.Add(unit);
    }

    private void AddBuilding(Building building)
    {
        if (building == null || building.Faction != RTSFaction.Enemy || buildings.Contains(building)) return;
        buildings.Add(building);
    }

    public Base GetBase()
    {
        Base[] bases = FindObjectsOfType<Base>();
        for (int i = 0; i < bases.Length; i++)
        {
            RTSEntity entity = bases[i].GetComponent<RTSEntity>();
            if (entity != null && entity.Faction == RTSFaction.Enemy) return bases[i];
        }
        return null;
    }
}
