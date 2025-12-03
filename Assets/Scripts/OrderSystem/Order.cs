using System.Collections.Generic;
using UnityEngine;

public class Order
{
    public Dictionary<int,int> orderItems = new();

    public void InitializeOrder(int maxSize = 3)
    {
        orderItems.Clear();

        var allItems = ItemsManager.instance.GetAllItems();
        

        int orderSize = Random.Range(1, maxSize+1);

        for (int i = 0; i < orderSize; i++)
        {
            int randomIndex = Random.Range(0, allItems.Count);
            if (orderItems.ContainsKey(randomIndex))
            {
                orderItems[randomIndex]++;
            }
            else
            {
                orderItems.Add(randomIndex, 1);
            }
        }
    }

    public int GetItemsCount()
    {
        int sum = 0;
        foreach (var item in orderItems)
        {
            sum += item.Value;
        }
        return sum;
        
    }
}