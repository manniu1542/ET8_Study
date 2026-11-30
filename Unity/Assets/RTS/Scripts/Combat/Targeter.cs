using UnityEngine;

public class Targeter : MonoBehaviour
{
    [SerializeField] private Targetable target = null;

    public Targetable GetTarget()
    {
        return target;
    }

    public void SetTarget(Targetable newTarget)
    {
        target = newTarget;
    }

    public void ClearTarget()
    {
        target = null;
    }

    private void Update()
    {
        if (GameState.IsOver)
        {
            ClearTarget();
            return;
        }

        if (target == null) return;

        Health health = target.GetComponentInParent<Health>();
        if (health != null && health.CurrentHealth <= 0f)
        {
            ClearTarget();
        }
    }
}
