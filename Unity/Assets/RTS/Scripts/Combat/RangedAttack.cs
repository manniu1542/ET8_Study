using UnityEngine;

public class RangedAttack : Attack
{
    [SerializeField] private GameObject projectilePrefab = null;
    [Range(20.0f, 75.0f)] public float launchAngle = 30.0f;
    [SerializeField] private bool isMeleeProjectile = false;

    protected override void DoAttack(Targetable target)
    {
        if (projectilePrefab == null || target == null) return;

        Transform origin = GetAttackOrigin();
        Vector3 lookDir = target.GetTargetPoint().position - origin.position;
        if (isMeleeProjectile) lookDir.y = 0f;
        if (lookDir.sqrMagnitude < 0.0001f) return;

        Quaternion projectileRot = Quaternion.LookRotation(lookDir);
        GameObject projectileInstance = Instantiate(projectilePrefab, origin.position, projectileRot);

        Vector3 velocity = isMeleeProjectile ? Vector3.zero : ComputeLaunchVelocity(target, origin);
        RTSEntity owner = GetComponentInParent<RTSEntity>();
        RTSFaction ownerFaction = owner != null ? owner.Faction : RTSFaction.Player;

        Projectile projectile = projectileInstance.GetComponent<Projectile>();
        if (projectile != null)
        {
            projectile.SetVelocity(velocity, ownerFaction);
        }
    }

    private Vector3 ComputeLaunchVelocity(Targetable target, Transform origin)
    {
        Transform targetPoint = target.GetTargetPoint();

        Vector3 projectileXZPos = new Vector3(origin.position.x, 0f, origin.position.z);
        Vector3 targetXZPos = new Vector3(targetPoint.position.x, 0f, targetPoint.position.z);

        Vector3 lookAt = targetXZPos;
        lookAt.y = transform.position.y;
        transform.LookAt(lookAt);

        float range = Vector3.Distance(projectileXZPos, targetXZPos);
        float gravity = Physics.gravity.y;
        float tanAlpha = Mathf.Tan(launchAngle * Mathf.Deg2Rad);
        float height = targetPoint.position.y - origin.position.y;

        float denominator = 2f * (height - range * tanAlpha);
        if (range < 0.001f || Mathf.Abs(denominator) < 0.001f) return Vector3.zero;

        float verticalSpeedZ = Mathf.Sqrt(gravity * range * range / denominator);
        if (float.IsNaN(verticalSpeedZ)) return Vector3.zero;

        float verticalSpeedY = tanAlpha * verticalSpeedZ;
        Vector3 localVelocity = new Vector3(0f, verticalSpeedY, verticalSpeedZ);
        return transform.TransformDirection(localVelocity);
    }
}
