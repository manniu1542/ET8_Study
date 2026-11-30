using System;
using UnityEngine;

public class Unit : Selectable
{
    [SerializeField] private UnitMovement unitMovement = null;
    [SerializeField] private Targeter targeter = null;
    [SerializeField] private Health health = null;
    [SerializeField] private int price = 100;
    [SerializeField] private GameObject vision = null;

    public static event Action<Unit> OnSpawned;
    public static event Action<Unit> OnDespawned;

    public UnitMovement GetUnitMovement() { return unitMovement; }
    public Targeter GetTargeter() { return targeter; }
    public Health GetHealth() { return health; }
    public int GetPrice() { return price; }

    private void Start()
    {
        if (health != null) health.OnDie += HandleDie;
        if (vision != null) vision.SetActive(Faction == RTSFaction.Player);
        OnSpawned?.Invoke(this);
    }

    private void OnDestroy()
    {
        if (health != null) health.OnDie -= HandleDie;
        OnDespawned?.Invoke(this);
    }

    public void IssueMove(Vector3 worldPosition)
    {
        if (unitMovement != null) unitMovement.MoveTo(worldPosition);
    }

    public void IssueAttack(Targetable target)
    {
        if (targeter != null) targeter.SetTarget(target);
    }

    private void HandleDie()
    {
        Destroy(gameObject);
    }
}
