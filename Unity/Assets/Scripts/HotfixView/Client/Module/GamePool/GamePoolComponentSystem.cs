using System.Collections.Generic;
using UnityEngine;

namespace ET
{
    [EntitySystemOf(typeof(GamePoolViewComponent))]
    [LSEntitySystemOf(typeof(GamePoolViewComponent))]
    [FriendOf(typeof(GamePoolViewComponent))]
    public static partial class GamePoolComponentSystem
    {
        [EntitySystem]
        private static void Awake(this GamePoolViewComponent self)
        {
            self.PoolRoot = new GameObject("PoolRoot").transform;
            self.PoolRoot.SetParent(null);
        }

        [EntitySystem]
        private static void Destroy(this GamePoolViewComponent self)
        {
            UnityEngine.Object.Destroy(self.PoolRoot.gameObject);
            self.PoolRoot = null;
            self.ClearAll();
        
        }

        /// <summary>增加</summary>
        private static void Add(this GamePoolViewComponent self, string key, GameObject go)
        {
            if (!self.DicObject.ContainsKey(key))
            {
                self.DicObject.Add(key, new Queue<GameObject>());
            }

            self.DicObject[key].Enqueue(go);
        }

        /// <summary>回收</summary>
        public static void Recovery(this GamePoolViewComponent self, GameObject destoryGo)
        {
            if (self == null) return;

            if (destoryGo != null)
            {
                destoryGo.SetActive(false);
                destoryGo.transform.SetParent(self.PoolRoot);
                if (self.DicObjectKey.ContainsKey(destoryGo))
                {
                    self.Add(self.DicObjectKey[destoryGo], destoryGo);
                    self.DicObjectKey.Remove(destoryGo);
                }
            }
        }

        /// <summary>取出可用的物体</summary>
        private static GameObject FindUsable(this GamePoolViewComponent self, string key)
        {
            if (self.DicObject.ContainsKey(key))
            {
                if (self.DicObject[key].Count == 1)
                {
                    GameObject go = self.DicObject[key].Peek();
                    var tempGo = GameObject.Instantiate(go);
                    tempGo.name = key;
                    tempGo.transform.position = Vector3.zero;
                    tempGo.transform.rotation = Quaternion.identity;
                    return tempGo;
                }

                if (self.DicObject[key].Count > 0)
                {
                    GameObject go = self.DicObject[key].Dequeue();
                    return go;
                }
            }

            return null;
        }

        /// <summary>创建实例</summary>
        public static ETTask<GameObject> CreateObject(this GamePoolViewComponent self, string key)
        {
            return self.CreateObject(key, null, Vector3.zero, Quaternion.identity);
        }

        /// <summary>创建实例</summary>
        public static ETTask<GameObject> CreateObject(this GamePoolViewComponent self, string key, Transform parent)
        {
            return self.CreateObject(key, parent, Vector3.zero, Quaternion.identity);
        }

        /// <summary>创建实例</summary>
        public static ETTask<GameObject> CreateObject(this GamePoolViewComponent self, string key, Vector3 position)
        {
            return self.CreateObject(key, null, position, Quaternion.identity);
        }

        /// <summary>创建实例</summary>
        public static ETTask<GameObject> CreateObject(this GamePoolViewComponent self, string key, Transform parent, Vector3 position)
        {
            return self.CreateObject(key, parent, position, Quaternion.identity);
        }

        ///<summary>创建一个New GameObject</summary>
        public static GameObject CreateNewObject(this GamePoolViewComponent self, string key)
        {
            return self.CreateNewObject(key, null);
        }

        ///<summary>创建一个New GameObject</summary>
        public static GameObject CreateNewObject(this GamePoolViewComponent self, string key, Transform parent)
        {
            GameObject tempGo = self.FindUsable(key);
            if (tempGo == null)
            {
                tempGo = new GameObject(key);
            }

            if (parent == null)
            {
                tempGo.transform.SetParent(null, false);
                tempGo.transform.position = Vector3.zero;
                tempGo.transform.rotation = Quaternion.identity;
            }
            else
            {
                tempGo.transform.SetParent(parent, false);
                tempGo.transform.localPosition = Vector3.zero;
                tempGo.transform.localRotation = Quaternion.identity;
            }

            self.SetCache(key, tempGo);
            return tempGo;
        }

        /// <summary>创建实例</summary>
        public static async ETTask<GameObject> CreateObject(this GamePoolViewComponent self, string key, Transform parent, Vector3 position,
        Quaternion quaternion)
        {
            GameObject tempGo = self.FindUsable(key);
            if (tempGo == null)
            {
                var go = await ResourcesComponent.Instance.LoadAssetAsync<GameObject>(key);
                tempGo = UnityEngine.Object.Instantiate(go);
            }

            if (parent == null)
            {
                tempGo.transform.SetParent(null, false);
                tempGo.transform.position = position;
                tempGo.transform.rotation = quaternion;
            }
            else
            {
                tempGo.transform.SetParent(parent, false);
                tempGo.transform.localPosition = position;
                tempGo.transform.localRotation = quaternion;
            }

            self.SetCache(key, tempGo);
            return tempGo;
        }

        ///<summary>设置缓存</summary>
        private static void SetCache(this GamePoolViewComponent self, string key, GameObject tempGo)
        {
            tempGo.SetActive(true);
            self.DicObjectKey.Add(tempGo, key);
        }

        /// <summary>清空某类游戏对象</summary>
        public static void Clear(this GamePoolViewComponent self, string key, bool remove = true)
        {
            if (self.DicObject.ContainsKey(key))
            {
                Queue<GameObject> queue = self.DicObject[key];
                int count = queue.Count;
                for (int i = 0; i < count; i++)
                {
                    GameObject go = queue.Dequeue();
                    if (self.DicObjectKey.ContainsKey(go))
                        self.DicObjectKey.Remove(go);
                    UnityEngine.Object.Destroy(go);
                }

                if (remove)
                    self.DicObject.Remove(key);
            }
        }

        ///<summary>释放游戏场景Key</summary>
        public static async ETTask UnLoadGameScenKey(this GamePoolViewComponent self)
        {
            self.ClearAll();
        }

        /// <summary>清空池中所有游戏对象</summary>
        public static void ClearAll(this GamePoolViewComponent self)
        {
            foreach (var item in self.DicObject)
            {
                self.Clear(item.Key, false);
            }

            self.DicObject.Clear();
            self.DicObjectKey.Clear();
        }
    }
}