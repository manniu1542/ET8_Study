using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using MemoryPack;
using Random = Lockstep.Math.Random;

namespace ET
{
    public static class LSWorldSystem
    {
        public static LSWorld LSWorld(this LSEntity entity)
        {
            return entity.IScene as LSWorld;
        }

        public static long GetId(this LSEntity entity)
        {
            return entity.LSWorld().GetId();
        }

        public static Lockstep.Math.Random GetRandom(this LSEntity entity)
        {
            return entity.LSWorld().Random;
        }
        public static void SetRandom(this LSEntity entity,Random random)
        {
             entity.LSWorld().Random = random;
        }
        public static void InitRandomSeed(this LSWorld world,uint randomSeed = 100)
        {
            world.Random = new Random(randomSeed);
        }
    }

    /// <summary>
    /// 帧同步的世界组件可以在他下面添加LSEntity进行驱动,并且支持 帧快照这个 组件下的所有子级组件以及他们的子级组件
    /// </summary>
    [EnableMethod]
    [ChildOf]
    [MemoryPackable]
    public partial class LSWorld : Entity, IAwake, IScene
    {
        [MemoryPackConstructor]
        public LSWorld()
        {
        }

        public LSWorld(SceneType sceneType)
        {
            this.Id = this.GetId();

            this.SceneType = sceneType;
        }
        /// <summary>
        /// 帧同步世界的驱动器。
        /// </summary>
        private readonly LSUpdater updater = new();

        [BsonIgnore]
        [MemoryPackIgnore]
        public Fiber Fiber { get; set; }
        //id生成器 这个会被序列化。在这个帧世界中
        [BsonElement]
        [MemoryPackInclude]
        private long idGenerator;

        public long GetId()
        {
            return ++this.idGenerator;
        }

        /// <summary>
        ///   帧同步世界中的TrueSync 的确定随机数
        /// </summary>
        public Lockstep.Math.Random Random { get; set; }

        [BsonIgnore]
        [MemoryPackIgnore]
        public SceneType SceneType { get; set; }
        /// <summary>
        /// 当前世界帧 （逻辑执行完毕后才会帧数+1）
        /// </summary>
        public int Frame { get; set; }

        public void Update()
        {
            
            this.updater.Update();
            //TODO:1.注册物理驱动  2.物理世界更新。 3.将物理世界的更新应用于逻辑世界 4.注销物理驱动
            
   

            
            
            ++this.Frame;
        }
        /// <summary>
        /// LSEntity注册到帧同步系统的回调方法
        /// </summary>
        /// <param name="entity"></param>
        public void RegisterSystem(LSEntity entity)
        {
            this.updater.Add(entity);
        }
      
        public new K AddComponent<K>(bool isFromPool = false) where K : LSEntity, IAwake, new()
        {
            return this.AddComponentWithId<K>(this.GetId(), isFromPool);
        }

        public new K AddComponent<K, P1>(P1 p1, bool isFromPool = false) where K : LSEntity, IAwake<P1>, new()
        {
            return this.AddComponentWithId<K, P1>(this.GetId(), p1, isFromPool);
        }

        public new K AddComponent<K, P1, P2>(P1 p1, P2 p2, bool isFromPool = false) where K : LSEntity, IAwake<P1, P2>, new()
        {
            return this.AddComponentWithId<K, P1, P2>(this.GetId(), p1, p2, isFromPool);
        }

        public new K AddComponent<K, P1, P2, P3>(P1 p1, P2 p2, P3 p3, bool isFromPool = false) where K : LSEntity, IAwake<P1, P2, P3>, new()
        {
            return this.AddComponentWithId<K, P1, P2, P3>(this.GetId(), p1, p2, p3, isFromPool);
        }

        public new T AddChild<T>(bool isFromPool = false) where T : LSEntity, IAwake
        {
            return this.AddChildWithId<T>(this.GetId(), isFromPool);
        }

        public new T AddChild<T, A>(A a, bool isFromPool = false) where T : LSEntity, IAwake<A>
        {
            return this.AddChildWithId<T, A>(this.GetId(), a, isFromPool);
        }

        public new T AddChild<T, A, B>(A a, B b, bool isFromPool = false) where T : LSEntity, IAwake<A, B>
        {
            return this.AddChildWithId<T, A, B>(this.GetId(), a, b, isFromPool);
        }

        public new T AddChild<T, A, B, C>(A a, B b, C c, bool isFromPool = false) where T : LSEntity, IAwake<A, B, C>
        {
            return this.AddChildWithId<T, A, B, C>(this.GetId(), a, b, c, isFromPool);
        }

        protected override long GetLongHashCode(Type type)
        {
            return LSEntitySystemSingleton.Instance.GetLongHashCode(type);
        }
    }
}