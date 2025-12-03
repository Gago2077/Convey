using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [SerializeField] private float totalSeconds = 15f;
    [SerializeField] private OrderSystem orderSystem;
    private float elapsedTime = 0f;
    [SerializeField] private Image _image;

    private void Start()
    {
        _image.fillAmount = 1f;
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;

        _image.fillAmount = Mathf.Clamp01(1f - (elapsedTime / totalSeconds));

        if (elapsedTime >= totalSeconds)
        {
            elapsedTime = 0f;
            orderSystem.GenerateNewOrder();
            ScoreManager.Instance.ScorePoints -= 20;
        }
    }

    public void TimerReset()
    {
        elapsedTime = 0f;
        _image.fillAmount = 1f;
    }
}

