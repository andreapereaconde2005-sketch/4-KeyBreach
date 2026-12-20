using UnityEngine;

public class GameSceneManager : MonoBehaviour
{
    public static GameSceneManager Instance;

    public int score;
    public int save_score = 0;
    public int robotsEliminated = 0;
    public bool hasRedKey = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            score = 0;
            robotsEliminated = 0;
            hasRedKey = false;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddRobotKill(int amount = 1)
    {
        robotsEliminated += amount;
    }

    public void CollectRedKey()
    {
        hasRedKey = true;
        Debug.Log("Llave roja guardada en GameSceneManager.");
    }

    public void ResetRedKey()
    {
        hasRedKey = false;
    }

    public void ResetAllStats()
    {
        score = 0;
        save_score = 0;
        robotsEliminated = 0;
        hasRedKey = false;
    }
}