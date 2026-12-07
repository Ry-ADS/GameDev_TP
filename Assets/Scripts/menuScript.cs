using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class menuScript : MonoBehaviour
{
    private const string HighScoreKey = "HighScore";
    public AudioClip audioClip;

    public Text highScoreDisplay;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        int highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        highScoreDisplay.text = $"High Score: {highScore}";

        audioSource.clip = audioClip;
        audioSource.Play();
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }
}
