using UnityEngine;

public class Base : RTSEntity
{
    [SerializeField] private Health health = null;

    private void Start()
    {
        if (health != null) health.OnDie += HandleDie;
    }

    private void OnDestroy()
    {
        if (health != null) health.OnDie -= HandleDie;
    }

    private void HandleDie()
    {
        if (Faction == RTSFaction.Player)
        {
            GameState.TriggerPlayerDefeated();
        }
        else
        {
            GameState.TriggerEnemyDefeated();
        }

        Destroy(gameObject);
    }
}
