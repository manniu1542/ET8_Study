using System;

namespace ET
{
    /// <summary>
    /// UnitConfig.arrScr 中的脚本名与 LSUnit 组件创建器的对应关系。
    /// DependsOn 用于声明挂载顺序依赖，避免配置表顺序影响初始化。
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class LSUnitComponentAttribute : BaseAttribute
    {
        public string Name { get; }

        public string[] DependsOn { get; }

        public LSUnitComponentAttribute(string name, params string[] dependsOn)
        {
            this.Name = name;
            this.DependsOn = dependsOn ?? Array.Empty<string>();
        }
    }

    /// <summary>根据创建数据为一个 LSUnit 挂载并初始化组件。</summary>
    public interface ILSUnitComponentCreator
    {
        void Create(LSUnit unit, LSUnitCreateInfo info);
    }

    [EnableClass]
    public abstract class ALSUnitComponentCreator<T> : ILSUnitComponentCreator where T : LSEntity
    {
        public virtual void InitBuild(T cpt, LSUnitCreateInfo info, BuildConfig config)
        {
            Log.Error($"错误的建筑类型：{info.ConfigId}");
        }

        public virtual void InitSoldier(T cpt, LSUnitCreateInfo info, SoldierConfig config)
        {
            Log.Error($"错误的士兵类型：{info.ConfigId}");
        }

        public virtual void InitBullet(T cpt, LSUnitCreateInfo info, BulletConfig config, LSUnit parent)
        {
            Log.Error($"错误的子弹类型：{info.ConfigId}");
        }

        public abstract T CreateComponent(LSUnit unit, LSUnitCreateInfo info);

        public void Create(LSUnit unit, LSUnitCreateInfo info)
        {
            LSUnitType type = (LSUnitType)UnitConfigCategory.Instance.Get(info.ConfigId).Type;
            if (type == LSUnitType.Bullet && info.ParentUnitId > 0)
            {
                LSUnitComponent unitCpt = unit.GetParent<LSUnitComponent>();
                var parent = unitCpt.GetChild<LSUnit>(info.ParentUnitId);
                if (parent != null)
                {
                    T cpt = CreateComponent(unit, info);
                    this.InitBullet(cpt, info, BulletConfigCategory.Instance.Get(info.ConfigId),parent);
                }
                
            }
            else if (type == LSUnitType.Soloder)
            {
                T cpt = CreateComponent(unit, info);
                this.InitSoldier(cpt, info, SoldierConfigCategory.Instance.Get(info.ConfigId));
            }
            else
            {
                T cpt = CreateComponent(unit, info);
                this.InitBuild(cpt, info, BuildConfigCategory.Instance.Get(info.ConfigId));
            }
        }
    }
}