using System;
using UnityEngine;

public class Building : Selectable
{
    [SerializeField] private Sprite icon = null;
    [SerializeField] private int id = -1;
    [SerializeField] private int price = 100;
    [SerializeField] private GameObject buildingPreview = null;
    [SerializeField] private GameObject vision = null;

    public static event Action<Building> OnSpawned;
    public static event Action<Building> OnDespawned;

    public Sprite GetIcon() { return icon; }
    public int GetId() { return id; }
    public int GetPrice() { return price; }
    public GameObject GetBuildingPreview() { return buildingPreview; }

    private void Start()
    {
        if (vision != null) vision.SetActive(Faction == RTSFaction.Player);
        OnSpawned?.Invoke(this);
    }

    private void OnDestroy()
    {
        OnDespawned?.Invoke(this);
    }
}
