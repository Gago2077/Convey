using System;
using UnityEngine;

public class DestroyZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<ItemIdentifier>()!=null)
        {
            ItemsManager.instance.spawnedItems.Remove(other.gameObject);
            ScoreManager.Instance.ScorePoints -= 20;
            Destroy(other.gameObject);
        }
    }
}
