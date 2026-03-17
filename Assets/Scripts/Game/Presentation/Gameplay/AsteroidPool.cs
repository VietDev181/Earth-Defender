using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AsteroidPool : MonoBehaviour
{
    public static AsteroidPool Instance;

    [System.Serializable]
    public class Pool
    {
        public string tag;
        public GameObject prefab;
        public int size;
    }

    public List<Pool> pools;

    private Dictionary<string, Queue<GameObject>> poolDictionary;

    private void Awake()
    {
        Instance = this;
        poolDictionary = new Dictionary<string, Queue<GameObject>>();

        foreach (Pool pool in pools)
        {
            Queue<GameObject> objectPool = new Queue<GameObject>();

            for (int i = 0; i < pool.size; i++)
            {
                GameObject obj = Instantiate(pool.prefab);
                obj.SetActive(false);
                objectPool.Enqueue(obj);
            }

            poolDictionary.Add(pool.tag, objectPool);
        }
    }

    public GameObject SpawnFromPool(string tag, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogError("Pool không tồn tại: " + tag);
            return null;
        }

        GameObject obj;

        if (poolDictionary[tag].Count > 0)
        {
            obj = poolDictionary[tag].Dequeue();
        }
        else
        {
            GameObject prefab = GetPrefab(tag);
            if (prefab == null)
            {
                Debug.LogError("Prefab không tồn tại cho tag: " + tag);
                return null;
            }

            obj = Instantiate(prefab);
        }

        obj.SetActive(true);
        obj.transform.position = position;
        obj.transform.rotation = rotation;

        return obj;
    }

    public void ReturnToPool(string tag, GameObject obj)
    {
        obj.SetActive(false);

        // reset state
        obj.transform.localScale = Vector3.one;
        obj.transform.rotation = Quaternion.identity;

        poolDictionary[tag].Enqueue(obj);
    }

    private GameObject GetPrefab(string tag)
    {
        foreach (var pool in pools)
        {
            if (pool.tag == tag)
                return pool.prefab;
        }
        return null;
    }
}
