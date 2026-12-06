using Lockstep.Collision;
using UnityEngine;

public class DebugCollider : MonoBehaviour
{
    public Sphere _bounSdphere;

    public BaseShape _collider;

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
       
        _bounSdphere?.OnDrawGizmos(true, Color.green);
        _collider?.OnDrawGizmos(true, Color.red);
    }
#endif
}