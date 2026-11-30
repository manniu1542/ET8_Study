using UnityEngine;

public class Attack : MonoBehaviour
{
    [SerializeField] protected Targeter targeter = null;
    [SerializeField] protected Transform attackOrigin = null;
    [SerializeField] protected float attackSpeed = 1.0f;
    [SerializeField] protected float attackRange = 1.0f;
    [SerializeField] protected float rotationSpeed = 10.0f;

    protected float lastAttackTime;

    protected Targeter GetTargeter() { return targeter; }
    protected Transform GetAttackOrigin() { return attackOrigin != null ? attackOrigin : transform; }

    private void Start()
    {
        lastAttackTime = -1.0f;
        if (targeter == null) targeter = GetComponent<Targeter>();
    }

    protected virtual void Update()
    {
        if (GameState.IsOver || targeter == null) return;

        Targetable target = targeter.GetTarget();
        if (target == null || !InRange(target)) return;

        Quaternion targetRot = Quaternion.LookRotation(target.transform.position - transform.position);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRot,
            rotationSpeed * Time.deltaTime);

        if (CanAttack())
        {
            DoAttack(target);
            lastAttackTime = Time.time;
        }
    }

    protected virtual void DoAttack(Targetable target) { }

    private bool InRange(Targetable target)
    {
        return (target.transform.position - transform.position).sqrMagnitude
            <= attackRange * attackRange;
    }

    private bool CanAttack()
    {
        if (attackSpeed <= 0f) return false;
        return Time.time > (1f / attackSpeed) + lastAttackTime;
    }
}
