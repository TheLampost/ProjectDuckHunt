using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public int CurrentScore { get; private set; }
    public int HighScore { get; private set; }

    public event Action<int> OnScoreChanged;
    public event Action<int> OnNewHighScore;

    private const string HighScoreKey = "HighScore";

    private void Awake()
    {
        // Make sure there is only one ScoreManager.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Keep the ScoreManager alive when changing scenes.
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        LoadHighScore();
    }

    public void AddScore(int amount)
    {
        if (amount <= 0)
            return;

        CurrentScore += amount;

        OnScoreChanged?.Invoke(CurrentScore);

        CheckForNewHighScore();
    }

    public void ResetScore()
    {
        CurrentScore = 0;

        OnScoreChanged?.Invoke(CurrentScore);
    }

    private void CheckForNewHighScore()
    {
        if (CurrentScore <= HighScore)
            return;

        HighScore = CurrentScore;

        SaveHighScore();

        OnNewHighScore?.Invoke(HighScore);
    }

    private void LoadHighScore()
    {
        HighScore = SaveManager.Instance.LoadInt(HighScoreKey, 0);
    }

    private void SaveHighScore()
    {
        SaveManager.Instance.SaveInt(HighScoreKey, HighScore);
    }
}
