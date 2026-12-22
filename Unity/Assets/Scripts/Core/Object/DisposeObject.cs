using System;
using System.ComponentModel;
using MongoDB.Bson.Serialization.Attributes;

namespace ET
{
    public abstract class DisposeObject: Object, IDisposable, ISupportInitialize
    {
        public virtual void Dispose()
        {
        }
        /// <summary>
        /// 开始序列化成字节流前的调用
        /// </summary>
        public virtual void BeginInit()
        {
        }
        /// <summary>
        /// 反序列化开始的调用
        /// </summary>
        public virtual void EndInit()
        {
        }
    }

    public interface IPool
    {
        bool IsFromPool
        {
            get;
            set;
        }
    }
}