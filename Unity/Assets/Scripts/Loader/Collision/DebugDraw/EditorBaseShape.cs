using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
using Lockstep.Math;

namespace Lockstep.Collision
{
    public static class ShapeGizmoExtensions
    {
        public static void OnDrawGizmos(this BaseShape shape, bool isGizmo, Color color)
        {
            if (shape == null)
                return;

            switch (shape)
            {
                case AABB aabb:
                    aabb.OnDrawGizmos(isGizmo, color);
                    break;
                case OBB obb:
                    obb.OnDrawGizmos(isGizmo, color);
                    break;
                case Sphere sphere:
                    sphere.OnDrawGizmos(isGizmo, color);
                    break;
                case Capsule capsule:
                    capsule.OnDrawGizmos(isGizmo, color);
                    break;
            }
        }

        public static void OnDrawGizmos(this AABB aabb, bool isGizmo, Color color)
        {
#if UNITY_EDITOR
            DebugExtension.DebugLocalCube(
                Matrix4x4.TRS(aabb.c.ToVector3(), Quaternion.identity, Vector3.one),
                aabb.r.ToVector3(), color);
#endif
        }

        public static void OnDrawGizmos(this OBB obb, bool isGizmo, Color color)
        {
#if UNITY_EDITOR
            DebugExtension.DebugLocalCube(
                Matrix4x4.TRS(
                    obb.c.ToVector3(),
                    Quaternion.LookRotation(obb.u.z.ToVector3(), obb.u.y.ToVector3()),
                    Vector3.one),
                obb.e.ToVector3() * 2, color);
#endif
        }

        public static void OnDrawGizmos(this Sphere sphere, bool isGizmo, Color color)
        {
#if UNITY_EDITOR
            DebugExtension.DebugWireSphere(sphere.c.ToVector3(), color, sphere.r.ToFloat());
#endif
        }

        public static void OnDrawGizmos(this Capsule capsule, bool isGizmo, Color color)
        {
#if UNITY_EDITOR
            DebugExtension.DrawCapsule(
                capsule.a.ToVector3() - (capsule.hDir.normalized.ToVector3() * capsule.r.ToFloat()),
                capsule.b.ToVector3() + (capsule.hDir.normalized.ToVector3() * capsule.r.ToFloat()),
                color,
                capsule.r.ToFloat());
#endif
        }
    }
}
