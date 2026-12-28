using UnityEngine;
using System;   
using System.Collections.Generic;

namespace Hwang
{
    public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
    {
        private static T instance;
        public static T Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<T>();
                    if (instance == null)
                    {
                        GameObject obj = new GameObject(typeof(T).Name + " (Singleton)");
                        instance = obj.AddComponent<T>();
                    }
                }
                return instance;
            }
        }

        protected bool IsSingletonInstance => instance == this;
        protected virtual void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = (T)this;
            DontDestroyOnLoad(gameObject);
        }
        protected virtual void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }
    }

    public class ObjectPool<T> where T : Component
    {
        private readonly T prefab;
        private readonly Transform parent;

        private readonly Queue<T> pool = new Queue<T>();
        private readonly HashSet<T> activeObjects = new HashSet<T>();

        public int PoolCount => pool.Count;
        public int ActiveCount => activeObjects.Count;

        public ObjectPool(T prefab, int poolSize, Transform parent)
        {
            this.prefab = prefab;
            this.parent = parent;

            if (prefab == null)
            {
                Debug.LogError("ObjectPool: Prefab is null!");
                return;
            }
            for (int i = 0; i < poolSize; i++)
            {
                CreateObject();
            }
        }

        private T CreateObject()
        {
            T obj = UnityEngine.Object.Instantiate(prefab, parent);
            obj.gameObject.SetActive(false);
            pool.Enqueue(obj);
            return obj;
        }

        public T GetObject()
        {
            T obj = null;
            while (pool.Count > 0 && obj == null)
            {
                obj = pool.Dequeue();
            }
            if (obj == null)
            {
                obj = UnityEngine.Object.Instantiate(prefab, parent);
            }
            activeObjects.Add(obj);
            obj.gameObject.SetActive(true);
            return obj;
        }

        public void ReturnObject(T obj)
        {
            if (obj == null) return;
            if (!activeObjects.Remove(obj))
            {
                Debug.LogWarning("Object already returned!");
                return;
            }
            obj.gameObject.SetActive(false);
            obj.transform.SetParent(parent);
            pool.Enqueue(obj);
        }

        public void ReturnAllObjects()
        {
            foreach (T obj in activeObjects)
            {
                if (obj == null)continue;
                obj.gameObject.SetActive(false);
                obj.transform.SetParent(parent);
                pool.Enqueue(obj);
            }

            activeObjects.Clear();
        }
    }

}
