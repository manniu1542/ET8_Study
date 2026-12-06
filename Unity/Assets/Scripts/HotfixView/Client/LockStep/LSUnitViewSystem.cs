using System;
using Lockstep.Math;
using UnityEngine;

namespace ET.Client
{
    [EntitySystemOf(typeof(LSUnitView))]
    [LSEntitySystemOf(typeof(LSUnitView))]
    [FriendOf(typeof(LSUnitView))]
    public static partial class LSUnitViewSystem
    {
        [EntitySystem]
        private static void Awake(this LSUnitView self, GameObject go)
        {
            self.GameObject = go;
            self.Transform = go.transform;
        }

        [LSEntitySystem]
        private static void LSRollback(this LSUnitView self)
        {
            LSUnit unit = self.GetUnit();
            if (unit == null)
            {
                return;
            }
            LSTransformComponent lsTransform = unit.GetComponent<LSTransformComponent>();
            if (lsTransform == null)
            {
                return;
            }

            self.Transform.position = lsTransform.Position.ToVector3();
            self.Transform.rotation = lsTransform.Rotation.ToQuaternion();
            self.Position = self.Transform.position;
            self.Rotation = self.Transform.rotation;
            self.t = 0;
            self.totalTime = 0;
        }

        [EntitySystem]
        private static void Update(this LSUnitView self)
        {
            LSUnit unit = self.GetUnit();
            if (unit == null)
            {
                return;
            }
            LSTransformComponent lsTransform = unit.GetComponent<LSTransformComponent>();
            if (lsTransform == null)
            {
                return;
            }

            UnityEngine.Vector3 unitPos = lsTransform.Position.ToVector3();
            const float speed = 6f;

            if (unitPos != self.Position)
            {
                float distance = (unitPos - self.Position).magnitude;
                self.totalTime = distance / speed;
                self.t = 0;
                self.Position = unitPos;
                self.Rotation = lsTransform.Rotation.ToQuaternion();
            }

            self.t += UnityEngine.Time.deltaTime;
            if (self.totalTime > 0)
            {
                self.Transform.rotation = UnityEngine.Quaternion.Lerp(self.Transform.rotation, self.Rotation, self.t / 1f);
                self.Transform.position = UnityEngine.Vector3.Lerp(self.Transform.position, self.Position, self.t / self.totalTime);
            }
            else
            {
                self.Transform.position = self.Position;
                self.Transform.rotation = self.Rotation;
            }

            // Vector3 unitPos = unit.Position.ToVector3();
            // const float speed = 6f;
            // float speed2 = speed; // * self.Room().SpeedMultiply;
            //
            // if (unitPos != self.Position)
            // {
            //     float distance = (unitPos - self.Position).magnitude;
            //     self.totalTime = distance / speed2;
            //     self.t = 0; 
            //     self.Position = unit.Position.ToVector3();
            //     self.Rotation = unit.Rotation.ToQuaternion();
            // }
            //
            // LSInput input = unit.GetComponent<LSInputComponent>().LSInput;
            // //动画移动表现
            // if (input.V != LVector2.zero)
            // {
            //     // self.GetComponent<LSAnimatorComponent>().SetFloatValue("Speed", speed2);
            // }
            // else
            // {
            //     // self.GetComponent<LSAnimatorComponent>().SetFloatValue("Speed", 0);
            // }
            //
            // self.t += Time.deltaTime;
            // self.Transform.rotation = Quaternion.Lerp(self.Transform.rotation, self.Rotation, self.t / 1f);
            // self.Transform.position = Vector3.Lerp(self.Transform.position, self.Position, self.t / self.totalTime);
        }

        public static LSUnit GetUnit(this LSUnitView self)
        {
            LSUnit unit = self.Unit;
            if (unit != null)
            {
                return unit;
            }

            self.Unit = (self.IScene as Room).LSWorld.GetComponent<LSUnitComponent>().GetChild<LSUnit>(self.Id);
            return self.Unit;
        }
    }
}