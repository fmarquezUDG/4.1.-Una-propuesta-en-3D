using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("References")]
    public BallController ball;
    public PlatformSpawner spawner;
    public UIManager ui;

    [Header("Settings")]
    public Vector3 ballStartPosition = new Vector3(1.8f, 0, 0);
    public int plataformasParaGanar = 20;

    private int score = 0;
    private bool isGameOver = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        StartGame();
    }

    public void StartGame()
    {
        score = 0;
        isGameOver = false;
        ball.ResetBall(ballStartPosition);
        spawner.SpawnAll();
        ui.UpdateScore(score);
        ui.ShowGameOver(false);
    }

    public void OnPassedPlatform()
    {
        if (isGameOver) return;
        score++;
        ui.UpdateScore(score);

        if (score >= plataformasParaGanar)
            NivelCompletado();
    }

    void NivelCompletado()
    {
        isGameOver = true;
        int siguienteDificultad = GameConfig.dificultad + 1;

        if (siguienteDificultad > 2)
        {
            int highScore = PlayerPrefs.GetInt("HighScore", 0);
            if (score > highScore)
            {
                PlayerPrefs.SetInt("HighScore", score);
                PlayerPrefs.Save();
            }
            ui.ShowGameOver(true, score, PlayerPrefs.GetInt("HighScore", 0));
            ui.MostrarMensaje("¡Juego completado!");
        }
        else
        {
            GameConfig.dificultad = siguienteDificultad;
            ui.MostrarMensaje("¡Nivel completado!");
            ui.MostrarBotonSiguienteNivel(true);
        }
    }

    public void SiguienteNivel()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void OnBallDied()
    {
        if (isGameOver) return;
        isGameOver = true;

        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();
        }

        ui.ShowGameOver(true, score, PlayerPrefs.GetInt("HighScore", 0));
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void IrAlMenu()
    {
        GameConfig.dificultad = 0;
        SceneManager.LoadScene("MenuScene");
    }
}