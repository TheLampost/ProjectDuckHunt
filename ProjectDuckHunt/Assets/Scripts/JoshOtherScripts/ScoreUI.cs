using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_Text currentScoreText;
    [SerializeField] private TMP_Text highScoreText;

    private void Start()
    {
        currentScoreText.text = ScoreManager.Instance.CurrentScore.ToString();
        highScoreText.text = ScoreManager.Instance.HighScore.ToString();

        ScoreManager.Instance.OnScoreChanged += UpdateScore;
        ScoreManager.Instance.OnNewHighScore += UpdateHighScore;
    }

    private void OnDestroy()
    {
        if (ScoreManager.Instance == null)
            return;

        ScoreManager.Instance.OnScoreChanged -= UpdateScore;
        ScoreManager.Instance.OnNewHighScore -= UpdateHighScore;
    }

    private void UpdateScore(int newScore)
    {
        currentScoreText.text = newScore.ToString();
    }

    private void UpdateHighScore(int newHighScore)
    {
        highScoreText.text = newHighScore.ToString();
    }
}
