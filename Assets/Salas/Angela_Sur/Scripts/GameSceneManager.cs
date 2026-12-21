using UnityEngine;

public class GameSceneManager : MonoBehaviour
{
    public static GameSceneManager Instance;
    public bool hasRedKey = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            hasRedKey = false;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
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
        hasRedKey = false;
    }
}