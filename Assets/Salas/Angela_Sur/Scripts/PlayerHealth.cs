using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] Image[] _livesBar;
    [Range(0, 3)] public int _lives = 3;

    void Start()
    {
        UpdateLivesBar();
    }

    void UpdateLivesBar()
    {
        for (int i = 0; i < _livesBar.Length; i++)
        {
            if (i < _lives)
            {
                _livesBar[i].gameObject.SetActive(true);
            }
            else
            {
                _livesBar[i].gameObject.SetActive(false);
            }
        }
    }

    public void TakeDamage(float damage)
    {
        _lives--;
        if (_lives < 0) _lives = 0;
        UpdateLivesBar();

        if (_lives == 0)
        {
            LevelController levelController = FindAnyObjectByType<LevelController>();

            if (levelController != null)
            {
                levelController.TriggerReloadLevel();
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }
}