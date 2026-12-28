using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class WaveUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI enemiesText;
    [SerializeField] private TextMeshProUGUI scoreText;

    private int score = 0;
    public void UpdateWave(int waveNumber)
    {
        waveText.text = "Wave " + waveNumber;
    }

    public void UpdateEnemies(int enemiesLeft)
    {
        enemiesText.text = "Enemies Left: " + enemiesLeft;
    }
    public void AddScore(int points)
    {
        score += points;
        UpdateScore();
    }

    private void UpdateScore()
    {
        scoreText.text = "Score: " + score;
    }

    public int GetScore()
    {
        return score;
    }
}