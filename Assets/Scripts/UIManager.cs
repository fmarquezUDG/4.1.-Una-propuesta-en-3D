using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text scoreText;
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;
    public TMP_Text highScoreText;
    public TMP_Text mensajeText;
    public GameObject btnSiguienteNivel;

    public void UpdateScore(int score)
    {
        scoreText.text = score.ToString();
    }

    public void ShowGameOver(bool show, int score = 0, int highScore = 0)
    {
        gameOverPanel.SetActive(show);
        if (btnSiguienteNivel != null) btnSiguienteNivel.SetActive(false);
        if (show)
        {
            finalScoreText.text = "Score: " + score;
            if (highScoreText != null)
                highScoreText.text = "High Score: " + highScore;
        }
    }

    public void MostrarMensaje(string mensaje)
    {
        if (mensajeText != null)
        {
            mensajeText.gameObject.SetActive(true);
            mensajeText.text = mensaje;
        }
    }

    public void MostrarBotonSiguienteNivel(bool show)
    {
        if (btnSiguienteNivel != null)
            btnSiguienteNivel.SetActive(show);
    }
}