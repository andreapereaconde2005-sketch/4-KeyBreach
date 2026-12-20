using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCollisionManager : MonoBehaviour
{
    // public GameObject winText;
    // public GameObject gameoverText;
    // public GameObject objectiveText;
    public float tiempo;
    private bool isGameOver = false;

    void Start()
    {
        // if (winText != null) winText.SetActive(false);
        // if (gameoverText != null) gameoverText.SetActive(false);

        // if (objectiveText != null)
        // {
        //     objectiveText.SetActive(true);
        //     Invoke(nameof(HideObjectiveText), 4f); // Se oculta tras 4 segundos
        // }
    }

    // void HideObjectiveText()
    // {
    //     if (objectiveText != null)
    //     {
    //         objectiveText.SetActive(false);
    //     }
    // }

    void Update()
    {
        // if (gameoverText.activeSelf && Time.unscaledTime - tiempo >= 1f)
        if (isGameOver && Time.unscaledTime - tiempo >= 1f)
        {
            Time.timeScale = 1f;
            RestartScore();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Lava"))
        {
            GameOver();
        }
    }

    public void RestartScore()
    {
        ScoreBoardManager scoreBoardManager = FindAnyObjectByType<ScoreBoardManager>();
        if (scoreBoardManager)
        {
            scoreBoardManager.RestartScore();
        }
    }

    public void LoadNextLevel()
    {
        int CurrentScene = SceneManager.GetActiveScene().buildIndex;

        if (CurrentScene == 0)
        {
            ScoreBoardManager scoreBoardManager = FindAnyObjectByType<ScoreBoardManager>();
            if (scoreBoardManager)
            {
                scoreBoardManager.SaveScore();
            }
        }
        SceneManager.LoadScene((CurrentScene + 1) % SceneManager.sceneCountInBuildSettings);
    }

    public void GameOver()
    {
        // gameoverText.SetActive(true);
        isGameOver = true;
        tiempo = Time.unscaledTime;
    }

    public void Win()
    {
        // winText.SetActive(true);
        Time.timeScale = 0f;
    }
}