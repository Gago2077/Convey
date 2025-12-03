using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    private TextMeshProUGUI textMesh;

    private void Start()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
        ScoreManager.Instance.OnScoreChanged += UpdateScoreText;

        UpdateScoreText(ScoreManager.Instance.ScorePoints);
    }

    private void OnDestroy()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnScoreChanged -= UpdateScoreText;
    }

    private void UpdateScoreText(int newScore)
    {
        textMesh.text = $"Score: {newScore}";
    }
}