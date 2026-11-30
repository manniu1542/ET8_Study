using UnityEngine;

public class ResourceGenerator : MonoBehaviour
{
    [SerializeField] private Health health = null;
    [SerializeField] private int resourcesPerInterval = 10;
    [SerializeField] private float interval = 2f;

    private float timer;

    private void Start()
    {
        timer = interval;
        if (health != null) health.OnDie += HandleDie;
    }

    private void OnDestroy()
    {
        if (health != null) health.OnDie -= HandleDie;
    }

    private void Update()
    {
        if (GameState.IsOver || LocalPlayer.Instance == null || interval <= 0f) return;

        RTSEntity entity = GetComponentInParent<RTSEntity>();
        if (entity != null && entity.Faction != RTSFaction.Player) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        LocalPlayer.Instance.SetResources(
            LocalPlayer.Instance.GetResources() + resourcesPerInterval);
        timer += interval;
    }

    private void HandleDie()
    {
        Destroy(gameObject);
    }
}
