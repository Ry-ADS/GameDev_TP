using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LogicScript : MonoBehaviour
{
    private const string HighScoreKey = "HighScore";
    private static bool hasShownTutorialThisSession;

    public Text inGameScoreDisplay;
    public Text menuScoreDisplay;
    public Text highScoreDisplay;
    public AudioClip flapSoundClip;
    public AudioClip scoreSoundClip;
    public AudioClip deathSoundClip;
    public Button pauseButton;
    public GameObject gameOverScreen;
    public GameObject pauseScreen;
    public GameObject tutorial;
    [SerializeField, Min(0f)] private float tutorialDisplayDuration = 2.5f;
    private int playerScore = 0;
    private AudioSource soundEffectsSource;
    private bool birdIsAlive = true;

    void Awake()
    {
        soundEffectsSource = GetComponent<AudioSource>();
        if (soundEffectsSource == null)
        {
            soundEffectsSource = gameObject.AddComponent<AudioSource>();
        }

        soundEffectsSource.playOnAwake = false;
        soundEffectsSource.spatialBlend = 0f;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetTutorialSessionState()
    {
        hasShownTutorialThisSession = false;
    }

    void Start()
    {
        if (tutorial == null)
        {
            Debug.LogError("TUTORIAL OBJECT MISSING", this);
            return;
        }

        if (hasShownTutorialThisSession)
        {
            tutorial.SetActive(false);
            return;
        }

        hasShownTutorialThisSession = true;
        tutorial.SetActive(true);
        StartCoroutine(HideTutorialAfterDelay());
    }

    private IEnumerator HideTutorialAfterDelay()
    {
        yield return new WaitForSecondsRealtime(tutorialDisplayDuration);
        tutorial.SetActive(false);
    }

    [ContextMenu("Add Score")]
    public void AddScore()
    {
        if (birdIsAlive)
        {
            playerScore++;
            inGameScoreDisplay.text = playerScore.ToString();
            PlaySound(scoreSoundClip);
            PipeScript pipe = GameObject.FindGameObjectWithTag("Pipe")?.GetComponent<PipeScript>();
            if (pipe == null)
            {
                Debug.LogError("PIPE SCRIPT MISSING", this);
                return;
            }

            pipe.addSpeed(playerScore);
        }
    }

    public void PlayFlapSound()
    {
        PlaySound(flapSoundClip);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void PauseGame()
    {
        pauseScreen.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        pauseScreen.SetActive(false);
        Time.timeScale = 1f;
    }

    public void GameOver()
    {
        birdIsAlive = false;
        PlaySound(deathSoundClip);
        menuScoreDisplay.text = $"Score: {playerScore}";
        int highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        if (playerScore > highScore)
        {
            highScore = playerScore;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }

        highScoreDisplay.text = $"High Score: {highScore}";
        gameOverScreen.SetActive(true);
        inGameScoreDisplay.enabled = false;
        pauseButton.enabled = false;
        pauseButton.gameObject.SetActive(false);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogError("A sound clip is not assigned.", this);
            return;
        }

        if (soundEffectsSource == null)
        {
            Debug.LogError("SOUND EFFECTS AUDIO SOURCE MISSING", this);
            return;
        }

        soundEffectsSource.PlayOneShot(clip);
    }

    public float getPlayerScore()
    {
        return playerScore;
    }
}

