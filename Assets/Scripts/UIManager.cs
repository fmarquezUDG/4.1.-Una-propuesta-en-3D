using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text scoreText;
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;

    public void UpdateScore(int score)
    {
        scoreText.text = score.ToString();
    }

    public void ShowGameOver(bool show)
    {
        gameOverPanel.SetActive(show);
        if (show && finalScoreText != null)
        {
            int current = int.Parse(scoreText.text);
            finalScoreText.text = "Score: " + current;
        }
    }
}