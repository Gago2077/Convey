using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TakeZone : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private OrderSystem orderSystem;
    [SerializeField] private Transform plateCenter; 
    [SerializeField] private float itemSpacing = 0.8f; 
    [SerializeField] private int maxPerRow = 2; 
    private readonly Dictionary<int, List<GameObject>> ItemsOnPlate = new();

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out ItemIdentifier identifier))
            return;

        int itemId = identifier.id;
        
        if (!orderSystem.ActiveOrder.orderItems.ContainsKey(itemId))
            return;

        int currentCount = ItemsOnPlate.ContainsKey(itemId) ? ItemsOnPlate[itemId].Count : 0;
        int requiredCount = orderSystem.ActiveOrder.orderItems[itemId];

        if (currentCount >= requiredCount)
            return;

        if (!ItemsOnPlate.ContainsKey(itemId))
            ItemsOnPlate[itemId] = new List<GameObject>();

        ItemsOnPlate[itemId].Add(other.gameObject);

        PlaceItemOnPlate(other.transform);

        if (other.attachedRigidbody)
        {
            other.attachedRigidbody.isKinematic = true;
            other.attachedRigidbody.detectCollisions = false;
        }

        // Check if order is complete
        if (IsOrderComplete())
            orderSystem.CompleteOrder();
    }

    private void PlaceItemOnPlate(Transform item)
    {
        int totalCount = 0;
        foreach (var list in ItemsOnPlate.Values)
            totalCount += list.Count;

        int row = (totalCount - 1) / maxPerRow;
        int col = (totalCount - 1) % maxPerRow;

        Vector3 offset = new Vector3(
            (col - (maxPerRow - 1) / 2f) * itemSpacing,
            0f,
            (row * -itemSpacing)
        );

        item.position = plateCenter.position + offset;
        item.rotation = Quaternion.identity;
    }

    public void DestroyItemsOnPlate()
    {
        foreach (var kvp in ItemsOnPlate)
        {
            foreach (var item in kvp.Value)
            {
                if (item)
                    Destroy(item);
            }
        }
        ItemsOnPlate.Clear();
    }

    private bool IsOrderComplete()
    {
        foreach (var required in orderSystem.ActiveOrder.orderItems)
        {
            int itemId = required.Key;
            int requiredCount = required.Value;

            if (!ItemsOnPlate.ContainsKey(itemId) || ItemsOnPlate[itemId].Count < requiredCount)
                return false;
        }

        return true;
    }
}
