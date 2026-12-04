using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public enum ItemType
{
    Apple, 
    Potion,
}
public class GridSystem
{
    //BASIC GRID INFORMATION
    private readonly int leftGrid = -9;
    private readonly int rightGrid = 8;
    private readonly int topGrid = 5;
    private readonly int bottomGrid = -5;
    //LIST FOR ITEM
    private Dictionary<Vector2Int, ItemType> itemListDictionary = new Dictionary<Vector2Int, ItemType>();
    //EVENT
    public event Action<Vector2Int> AppleSpawn;
    public event Action<Vector2Int> ItemRemove;
    public event Action OnSnakeCollision;
    //SPAWNER
    
    private bool IsWithinGridSystem(Vector2Int snakePosition){
        if (snakePosition.x > rightGrid || snakePosition.x < leftGrid || snakePosition.y > topGrid ||
            snakePosition.y < bottomGrid)
        {
            return false;
        }

        return true;
    }
    

    private void SpawnApple(HashSet<Vector2Int> snakeOccupied)
    {
        Vector2Int spawnLocation = new Vector2Int(Random.Range(leftGrid, rightGrid), Random.Range(bottomGrid, topGrid));
        itemListDictionary.Add(spawnLocation, ItemType.Apple);
        AppleSpawn?.Invoke(spawnLocation);
    }

    public void RemoveItem(Vector2Int position)
    {
        itemListDictionary.Remove(position);
        ItemRemove?.Invoke(position);
    }
    
    //Check next Snake position contains any Item
    public bool TryGetItem(Vector2Int position, out ItemType item)
    {
        return itemListDictionary.TryGetValue(position, out item);
    }
    
    //Check Empty Position
    private IEnumerable<Vector2Int> GetEmptyPosition(HashSet<Vector2Int> snakeOccupied)
    {
        for (int i = leftGrid; i <= rightGrid; i++)
        {
            for (int j = bottomGrid; j <= topGrid; j++)
            {
                Vector2Int currentPosition = new Vector2Int(i, j);
                if (snakeOccupied.Contains(currentPosition) || itemListDictionary.ContainsKey(currentPosition))
                {
                    continue;
                }
                else
                {
                    yield return currentPosition;
                }
            }
        }
    }
    


}
