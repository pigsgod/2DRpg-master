#region

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;
using Object = UnityEngine.Object;

#endregion

[Serializable]
public class ObjectPool {
    public string PrefabName;
    public GameObject Prefab;

    public int InitialSize;

    // [HideInInspector]
    public List<GameObject> generatedPrefabs = new();

    private readonly Queue<GameObject> instances = new();

    private Transform FatherTransform;

    public void SetPrefab(GameObject prefab) {
        Prefab = prefab;
    }


    public void SetFatherTransform(Transform fatherTransform) {
        FatherTransform = fatherTransform;
    }

    public void Initialize() {
        for (int i = 0; i < InitialSize; i++) {
            GameObject obj = CreateInstance();
            obj.SetActive(false);
            instances.Enqueue(obj);
        }
    }

    private GameObject CreateInstance() {
        GameObject obj = Object.Instantiate(Prefab);
        PooledObject pooledObject = obj.AddComponent<PooledObject>();
        pooledObject.Pool = this;
        obj.transform.SetParent(FatherTransform);
        generatedPrefabs.Add(obj);
        return obj;
    }


    public GameObject GetObject() {
        GameObject obj = instances.Count > 0 ? instances.Dequeue() : CreateInstance();
        obj.SetActive(true);
        return obj;
    }

    public void ReturnObject(GameObject obj) {
        PooledObject pooledObject = obj.GetComponent<PooledObject>();
        Assert.IsNotNull(pooledObject);
        Assert.IsTrue(pooledObject.Pool == this);

        obj.SetActive(false);
        obj.transform.SetParent(FatherTransform);
        obj.transform.position = Vector3.zero;
        obj.transform.Rotate(Vector3.zero);
        if (!instances.Contains(obj)) instances.Enqueue(obj);
    }

    public void Reset() {
        foreach (GameObject prefab in generatedPrefabs)
            if (prefab != null && prefab.activeSelf) {
                prefab.GetComponent<PooledObject>().Pool.ReturnObject(prefab);
            }

        generatedPrefabs.Clear();
    }

    /// <summary>
    /// 回收全部对象到对象池中
    /// 只回收 不清空对象池
    /// </summary>
    public void RecoveryAll() {
        foreach (GameObject prefab in generatedPrefabs)
            if (prefab != null && prefab.activeSelf) {
                prefab.GetComponent<PooledObject>().Pool.ReturnObject(prefab);
            }
    }
}

public class PooledObject : MonoBehaviour {
    public ObjectPool Pool;
}