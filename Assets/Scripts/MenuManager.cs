using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    void Start()
    {
        int hs = PlayerPrefs.GetInt("HighScore", 0);
        var hsText = GameObject.Find("HighScore")?.GetComponent<TMPro.TMP_Text>();
        if (hsText != null) hsText.text = "High Score: " + hs;
    }

    public void JugarFacil()
    {
        GameConfig.dificultad = 0;
        SceneManager.LoadScene("SampleScene");
    }

    public void JugarMedio()
    {
        GameConfig.dificultad = 1;
        SceneManager.LoadScene("SampleScene");
    }

    public void JugarDificil()
    {
        GameConfig.dificultad = 2;
        SceneManager.LoadScene("SampleScene");
    }

    public void Salir()
    {
        Application.Quit();
    }
}