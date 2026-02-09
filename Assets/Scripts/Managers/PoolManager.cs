using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public enum PoolType { army_1, army_2 }

public class PoolObject
{
    public Queue<GameObject> queue;
    public byte capacity;
    public byte currentAmount;
    public bool isAutoExpand;

    public PoolObject(byte capacity = 0, bool isAutoExpand = false)
    {
        this.queue = new Queue<GameObject>();
        this.currentAmount = 0;
        this.capacity = capacity;
        this.isAutoExpand = isAutoExpand;
    }
}

public class PoolManager : MonoBehaviour
{
    public GameObject unitPrefab;

    private Dictionary<PoolType, PoolObject> poolsDictionary = new Dictionary<PoolType, PoolObject>();

    public void RegisterNewPool(PoolType poolType, byte capacity, bool isAutoExpand = false)
    {
        if (poolsDictionary.ContainsKey(poolType))
        {
            Debug.Log($"Пул для ключа {poolType} уже зарегистрирован");
        }
        else
        {
            var newPool = new PoolObject(capacity, isAutoExpand);
            poolsDictionary[poolType] = newPool;
            Debug.Log($"Создан новый пул для ключа: {poolType}");
        }
    }

    public GameObject GetUnit(PoolType poolType, Transform parentTransform, out bool isInstantiated)
    {
        if (!poolsDictionary.TryGetValue(poolType, out var pool))
        {
            throw new Exception($"Пул для ключа '{poolType}' не найден.");
        }

        if (pool.queue.TryDequeue(out var availableObj))
        {
            availableObj.SetActive(true);
            isInstantiated = false;
            return availableObj;
        }
        else
        {
            if (pool.isAutoExpand)
            {
                isInstantiated = true;
                return InstantiateNewObject(parentTransform);
            }
            else
            {
                if (pool.currentAmount < pool.capacity)
                {
                    pool.currentAmount++;
                    isInstantiated = true;
                    return InstantiateNewObject(parentTransform);
                }
                else
                {
                    throw new Exception($"Пул не содержит свободных объектов и больше не может расширяться.");
                }
            }
        }
    }

    private GameObject InstantiateNewObject(Transform parentTransform)
    {
        var newObj = Instantiate(unitPrefab);

        newObj.SetActive(true);
        newObj.transform.SetParent(parentTransform);

        return newObj;
    }

    public void ReturnUnit(PoolType poolType, GameObject obj)
    {
        if (!poolsDictionary.TryGetValue(poolType, out var pool))
        {
            Debug.LogWarning($"Пул для типа {poolType} не найден при возврате объекта.");
            return;
        }

        obj.SetActive(false);
        pool.queue.Enqueue(obj);
    }

    public void TerminateUnit(GameObject obj)
    {
        Destroy(obj);
    }
}