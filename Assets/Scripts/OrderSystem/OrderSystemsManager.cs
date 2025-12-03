using System.Collections.Generic;
using UnityEngine;

public class OrderSystemsManager : MonoBehaviour
{
    public static OrderSystemsManager Instance { get; private set; }

    public List<OrderSystem> _orderSystems = new List<OrderSystem>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

   

    public void ResetAllOrders()
    {
        foreach (var os in _orderSystems)
            os.GenerateNewOrder();
    }
}