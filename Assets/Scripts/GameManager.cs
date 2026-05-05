using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("References")]
    public BallController ball;
    public PlatformSpawner spawner;
    public UIManager ui;

    [Header("Settings")]
    public Vector3 ballStartPosition = new Vector3(0, 8, 0);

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
    }

    public void OnBallDied()
    {
        if (isGameOver) return;
        isGameOver = true;
        ui.ShowGameOver(true);
    }

    public void RestartGame()
    {
        StartGame();
    }
}