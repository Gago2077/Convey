using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OrderSystem : MonoBehaviour
{
    public Order ActiveOrder;

    [Header("UI References")]
    [SerializeField] private Transform orderDisplayParent; 
    [SerializeField] private GameObject orderItemIconPrefab; 

    [Header("Gameplay References")]
    [SerializeField] private TakeZone takeZone;
    [SerializeField] private Timer timer;

    private readonly List<GameObject> currentDisplayIcons = new();

    private void Start()
    {
        GenerateNewOrder();
    }

    public void GenerateNewOrder()
    {
        ActiveOrder = new Order();
        ActiveOrder.InitializeOrder(maxSize: 3);
        takeZone.DestroyItemsOnPlate();
        ClearDisplay();
        DisplayOrderItems();

        timer.TimerReset();
    }

    private void DisplayOrderItems()
    {
        foreach (var item in ActiveOrder.orderItems)
        {
            int itemId = item.Key;
            int itemCount = item.Value;

            ItemData data = ItemsManager.instance.GetItemData(itemId);
            

            // Instantiate the sprite icon as many times as needed
            for (int i = 0; i < itemCount; i++)
            {
                GameObject icon = Instantiate(orderItemIconPrefab, orderDisplayParent);
                Image image = icon.GetComponent<Image>();
                image.sprite = data.sprite;

                currentDisplayIcons.Add(icon);
            }
        }
    }


    private void ClearDisplay()
    {
        foreach (var icon in currentDisplayIcons)
            if (icon != null) Destroy(icon);

        currentDisplayIcons.Clear();
    }

    public void CompleteOrder()
    {
        ScoreManager.Instance.ScorePoints += 20;
        takeZone.DestroyItemsOnPlate();
        GenerateNewOrder();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
            CompleteOrder();
    }
}