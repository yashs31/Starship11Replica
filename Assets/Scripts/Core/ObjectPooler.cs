using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    [Serializable]
    private struct PoolEntry
    {
        public GameObject prefab;
        public int initialCount;
    }

    public static ObjectPooler Instance { get; private set; }
    [SerializeField] private PoolEntry[] initialPools;
    private readonly Dictionary<GameObject, List<GameObject>> pools = new();
    private void Awake()
    {
        Instance = this;
        foreach (PoolEntry entry in initialPools)
        {
            var list = new List<GameObject>();
            for (int i = 0; i < entry.initialCount; i++)
            {
                GameObject obj = Instantiate(entry.prefab, transform);
                obj.SetActive(false);
                list.Add(obj);
            }
            pools[entry.prefab] = list;
        }
    }

    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!pools.TryGetValue(prefab, out List<GameObject> list))
        {
            list = new List<GameObject>();
            pools[prefab] = list;
        }

        foreach (GameObject obj in list)
        {
            if (!obj.activeInHierarchy)
            {
                obj.transform.SetPositionAndRotation(position, rotation);
                obj.SetActive(true);
                return obj;
            }
        }

        GameObject newObj = Instantiate(prefab, position, rotation, transform);
        list.Add(newObj);
        return newObj;
    }
}
