using UnityEngine;
using UnityEngine.UI;

public class ButtonManager : MonoBehaviour
{
    [SerializeField] private GameObject buttonPrefab;
    private void Start()
    {
        foreach (var itemData in ItemsManager.instance.items)
        {
            GameObject buttonObj = Instantiate(buttonPrefab, transform);
            Image buttonImage = buttonObj.GetComponent<Image>();
            buttonImage.sprite = itemData.sprite;

            Button btn = buttonObj.GetComponent<Button>();
            int id = itemData._id;
            btn.onClick.AddListener(() => ItemsManager.instance.SpawnItem(id));
        }
    }
}