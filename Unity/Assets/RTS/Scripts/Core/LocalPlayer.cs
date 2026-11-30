using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 本地玩家，负责资源、可建造建筑、单位/建筑列表。
/// </summary>
public class LocalPlayer : MonoBehaviour
{
    public static LocalPlayer Instance { get; private set; }

    [SerializeField] private Building[] availableBuildings = new Building[0];
    [SerializeField] private LayerMask buildingBlockLayer = new LayerMask();
    [SerializeField] private float buildingRangeLimit = 2.0f;
    [SerializeField] private int resources = 10000;
    [SerializeField] private Color teamColor = Color.blue;
    [SerializeField] private string displayName = "Player";

    public event Action<int> ClientOnResourcesUpdated;

    private readonly List<Unit> units = new List<Unit>();
    private readonly List<Building> buildings = new List<Building>();

    public string DisplayName { get { return displayName; } }
    public List<Unit> GetAllUnits() { return units; }
    public List<Building> GetAllBuildings() { return buildings; }
    public int GetResources() { return resources; }
    public Color GetTeamColor() { return teamColor; }
    public Building[] GetAvailableBuildings() { return availableBuildings; }

    private void Awake()
    {
        Instance = this;
        Unit.OnSpawned += HandleUnitSpawned;
        Unit.OnDespawned += HandleUnitDespawned;
        Building.OnSpawned += HandleBuildingSpawned;
        Building.OnDespawned += HandleBuildingDespawned;
    }

    private void Start()
    {
        Unit[] existingUnits = FindObjectsOfType<Unit>();
        for (int i = 0; i < existingUnits.Length; i++) AddUnit(existingUnits[i]);

        Building[] existingBuildings = FindObjectsOfType<Building>();
        for (int i = 0; i < existingBuildings.Length; i++) AddBuilding(existingBuildings[i]);

        ClientOnResourcesUpdated?.Invoke(resources);
    }

    private void OnDestroy()
    {
        Unit.OnSpawned -= HandleUnitSpawned;
        Unit.OnDespawned -= HandleUnitDespawned;
        Building.OnSpawned -= HandleBuildingSpawned;
        Building.OnDespawned -= HandleBuildingDespawned;
        if (Instance == this) Instance = null;
    }

    public void SetResources(int newResources)
    {
        if (resources == newResources) return;
        resources = Mathf.Max(0, newResources);
        ClientOnResourcesUpdated?.Invoke(resources);
    }

    public bool CanPlaceBuilding(BoxCollider buildingCollider, Vector3 point)
    {
        if (buildingCollider == null) return false;

        if (Physics.CheckBox(
                point + buildingCollider.center,
                buildingCollider.size / 2,
                Quaternion.identity,
                buildingBlockLayer))
        {
            return false;
        }

        foreach (Building building in buildings)
        {
            if ((point - building.transform.position).sqrMagnitude
                <= buildingRangeLimit * buildingRangeLimit)
            {
                return false;
            }
        }

        return true;
    }

    public bool TryPlaceBuilding(int buildingId, Vector3 point)
    {
        Building template = null;
        for (int i = 0; i < availableBuildings.Length; i++)
        {
            if (availableBuildings[i] != null && availableBuildings[i].GetId() == buildingId)
            {
                template = availableBuildings[i];
                break;
            }
        }

        if (template == null) return false;
        if (resources < template.GetPrice()) return false;

        BoxCollider buildingCollider = template.GetComponent<BoxCollider>();
        if (!CanPlaceBuilding(buildingCollider, point)) return false;

        GameObject instance = Instantiate(template.gameObject, point, template.transform.rotation);
        RTSEntity entity = instance.GetComponent<RTSEntity>();
        if (entity != null)
        {
            entity.SetFaction(RTSFaction.Player);
        }

        SetResources(resources - template.GetPrice());
        return true;
    }

    private void HandleUnitSpawned(Unit unit)
    {
        AddUnit(unit);
    }

    private void HandleUnitDespawned(Unit unit)
    {
        units.Remove(unit);
    }

    private void HandleBuildingSpawned(Building building)
    {
        AddBuilding(building);
    }

    private void HandleBuildingDespawned(Building building)
    {
        buildings.Remove(building);
    }

    private void AddUnit(Unit unit)
    {
        if (unit == null || unit.Faction != RTSFaction.Player || units.Contains(unit)) return;
        units.Add(unit);
    }

    private void AddBuilding(Building building)
    {
        if (building == null || building.Faction != RTSFaction.Player || buildings.Contains(building)) return;
        buildings.Add(building);
    }
}
