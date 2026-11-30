using UnityEngine;

public class Projectile : RTSEntity
{
    [SerializeField] private Rigidbody rb = null;
    [SerializeField] private float lifetime = 5.0f;
    [SerializeField] private float attackDamage = 10.0f;
    [SerializeField] private bool lookVelocityDir = true;
    [SerializeField] private bool deleteAfterTrigger = true;

    private Vector3 velocity;
    private RTSFaction ownerFaction = RTSFaction.Player;

    private void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (rb != null) rb.velocity = velocity;
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        if (lookVelocityDir && rb != null && rb.velocity.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(rb.velocity);
        }
    }

    public void SetVelocity(Vector3 newVelocity, RTSFaction newOwnerFaction)
    {
        velocity = newVelocity;
        ownerFaction = newOwnerFaction;
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (rb != null) rb.velocity = velocity;
    }

    private void OnTriggerEnter(Collider other)
    {
        RTSEntity hitEntity = other.GetComponentInParent<RTSEntity>();
        if (hitEntity != null && hitEntity.Faction == ownerFaction) return;

        Health health = other.GetComponentInParent<Health>();
        if (health != null)
        {
            health.Damage(attackDamage);
        }

        if (deleteAfterTrigger) Destroy(gameObject);
        else
        {
            Collider ownCollider = GetComponent<Collider>();
            if (ownCollider != null) ownCollider.enabled = false;
        }
    }
}
