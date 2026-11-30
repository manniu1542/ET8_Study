using UnityEngine;

public class Targetable : MonoBehaviour
{
    [SerializeField] private Transform targetPoint = null;

    public Transform GetTargetPoint()
    {
        return targetPoint != null ? targetPoint : transform;
    }

    public RTSEntity GetOwnerEntity()
    {
        return GetComponentInParent<RTSEntity>();
    }
}
