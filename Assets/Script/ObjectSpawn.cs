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

    public T GetObjectSpawned()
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

    public void ReturnObject(T prefab)
    {
        prefab.gameObject.SetActive(false);
        objectPooling.Enqueue(prefab);
    }

    public void SpawnObject(Vector2Int positionSpawn)
    {
        T objectSpawn = GetObjectSpawned();
        objectSpawn.transform.position = new Vector3(positionSpawn.x, positionSpawn.y, 0);
    }
}
