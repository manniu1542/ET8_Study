using System;

namespace ET
{
    /// <summary>
    /// LSUnitView 组件创建器标记，Name 用于唯一标识。
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class LSUnitComponentViewAttribute : BaseAttribute
    {
        public string Name { get; }

        public LSUnitComponentViewAttribute(string name)
        {
            this.Name = name;
        }
    }

    /// <summary>根据 LSUnitView 挂载视图组件。</summary>
    public interface ILSUnitComponentViewCreator
    {
        void Create(LSUnitView view);
    }

    [EnableClass]
    public abstract class ALSUnitComponentViewCreator<T> : ILSUnitComponentViewCreator where T : Entity
    {
        public abstract T CreateComponent(LSUnitView view);

        public void Create(LSUnitView view)
        {
            this.CreateComponent(view);
        }
    }
}
