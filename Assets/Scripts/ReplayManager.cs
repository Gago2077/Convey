using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReplayManager : MonoBehaviour
{
    public void ResetGame()
    {
        ItemsManager.instance.DestroyAllItems();
        ScoreManager.Instance.ScorePoints = 0;
        OrderSystemsManager.Instance?.ResetAllOrders();
    }
}