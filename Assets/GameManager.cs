using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject gameOverPanel;
    public Text scoreResultText;
    public Text highScoreText;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        gameOverPanel.SetActive(false);
    }

    public void GameOver()
{
    gameOverPanel.SetActive(true);

    int score = ScoreManager.Instance.GetScore();
    scoreResultText.text = "Score: " + score;

    int highScore = PlayerPrefs.GetInt("HighScore", 0);

    if (score > highScore)
    {
        highScore = score;
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save(); // mobil için önemli
    }

    highScoreText.text = "High Score: " + highScore;

    Time.timeScale = 0f;
}


    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}
