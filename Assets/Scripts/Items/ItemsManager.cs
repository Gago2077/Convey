using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ItemsManager : MonoBehaviour
{
    [SerializeField] private Transform spawnPointLeft;
    [SerializeField] private Transform spawnPointRight;
    [SerializeField] private float delay = 2f;
    private float _passedTime = 5f;
    private readonly Dictionary<int, ItemData> itemDictionary = new();
    public static ItemsManager instance;
    public List<ItemData> items = new();
    public List<GameObject> spawnedItems = new();
    
    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
        BuildDictionary();
    }
    public void DestroyAllItems()
    {
        foreach (var item in spawnedItems)
        {
            Destroy(item);
        }
        spawnedItems.Clear();
    }
    private void BuildDictionary()
    {
        itemDictionary.Clear();
        foreach (var item in items)
        {
            if (!itemDictionary.ContainsKey(item._id))
                itemDictionary.Add(item._id, item);
            else
                Debug.LogWarning($"Duplicate Item ID detected: {item._id}");
        }
    }

    public ItemData GetItemData(int id)
    {
        if (itemDictionary.TryGetValue(id, out var data))
            return data;

        Debug.LogWarning($"Item with ID {id} not found in ItemsManager.");
        return default;
    }

    public List<ItemData> GetAllItems() => items;

    private void Update()
    {
        _passedTime += Time.deltaTime;
    }

    public void SpawnItem(int id)
    {
        if (_passedTime < delay)
            return;

        _passedTime = 0f;
        
        float randomZ = Random.Range(spawnPointLeft.position.z, spawnPointRight.position.z);
        Vector3 randomPos = new Vector3(spawnPointLeft.position.x, spawnPointLeft.position.y, randomZ);

        GameObject prefabToSpawn = items[id]._obj;
        Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        GameObject spawnedObject = Instantiate(prefabToSpawn, randomPos, rotation);
        spawnedItems.Add(spawnedObject);
    }

   
}