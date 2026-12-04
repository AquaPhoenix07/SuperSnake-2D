using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawn<T> where T : Component
{
    private Queue<T> objectPooling;
    private T objectPrefab;

    public ObjectSpawn(T objectPrefab, int poolSize)
    {
        this.objectPrefab = objectPrefab;
        objectPooling = new Queue<T>(poolSize);
        
        for (int i = 0; i < poolSize; i++)
        {
            T prefab = UnityEngine.Object.Instantiate(objectPrefab);
            prefab.gameObject.SetActive(false);
            objectPooling.Enqueue(prefab);
        }
    }

    private T GetObjectSpawned()
    {
        if (objectPooling.Count > 0)
        {
            T prefab = objectPooling.Dequeue();
            prefab.gameObject.SetActive(true);
            return prefab;
        }
        else
        {
            T prefab = Object.Instantiate(objectPrefab);
            return prefab;
        }
    }

    private void ReturnObject(T prefab)
    {
        prefab.gameObject.SetActive(false);
        objectPooling.Enqueue(prefab);
    }
}
