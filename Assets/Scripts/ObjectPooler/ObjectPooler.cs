using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    public static ObjectPooler Instance;
    public List<GameObject> objectsToPool;
    public int amountToPool;
    private Dictionary<int, List<GameObject>> _poolDictionary;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        InitializePool();
    }

    public void InitializePool()
    {
        _poolDictionary = new Dictionary<int, List<GameObject>>();

        foreach (GameObject obj in objectsToPool)
        {
            List<GameObject> objectPool = new List<GameObject>();

            for (int i = 0; i < amountToPool; i++)
            {
                GameObject pooledObj = Instantiate(obj);
                pooledObj.SetActive(false);
                objectPool.Add(pooledObj);
            }

            _poolDictionary.Add(obj.GetInstanceID(), objectPool);
        }
    }

    public GameObject GetPooledObject(GameObject prefab)
    {
        int id = prefab.GetInstanceID();
        if (_poolDictionary != null && _poolDictionary.ContainsKey(id))
        {
            List<GameObject> pool = _poolDictionary[id];
            foreach (GameObject obj in pool)
            {
                if (!obj.activeInHierarchy)
                {
                    return obj;
                }
            }

            // Expand pool if no inactive object found
            GameObject newObj = Instantiate(prefab);
            newObj.SetActive(false);
            pool.Add(newObj);
            return newObj;
        }
        
        return null;
    }
}
