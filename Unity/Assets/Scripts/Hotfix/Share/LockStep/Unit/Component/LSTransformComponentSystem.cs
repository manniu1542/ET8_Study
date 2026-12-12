using Lockstep.Math;

namespace ET
{
    [EntitySystemOf(typeof(LSTransformComponent))]
    public static partial class LSTransformComponentSystem
    {
        [LSUnitComponent("Transform")]
        public class LSTransformComponentCreator : ALSUnitComponentCreator<LSTransformComponent>
        {
            public override LSTransformComponent CreateComponent(LSUnit unit, LSUnitCreateInfo info)
            {
                var tfc = unit.AddComponent<LSTransformComponent>();
                tfc.Position = info.V3Pos;
                tfc.Rotation = LQuaternion.identity;
                tfc.HeightHalf = LFloat.half;
                return tfc;
            }

            public override void InitBuild(LSTransformComponent cpt, LSUnitCreateInfo info, BuildConfig config)
            {
                cpt.HeightHalf = new LFloat(config.scaleY) * LFloat.half;
            }
        }

        public static LVector3 GetCenter(this LSTransformComponent self)
        {
            return new LVector3(self.Position.x, self.Position.y + self.HeightHalf, self.Position.z);
        }

        [EntitySystem]
        public static void Awake(this LSTransformComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this LSTransformComponent self)
        {
            self.Position = LVector3.zero;
            self.Rotation = LQuaternion.identity;
        }
    }
}