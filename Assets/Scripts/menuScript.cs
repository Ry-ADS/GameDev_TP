using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class menuScript : MonoBehaviour
{
    private const string HighScoreKey = "HighScore";

    public Text highScoreDisplay;

    void Start()
    {
        int highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        highScoreDisplay.text = $"High Score: {highScore}";
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }
}
