using UnityEngine;
using TMPro;
public class ScoreBoardManager : MonoBehaviour
{
    //private int score;
    [SerializeField] TMP_Text scoreBoardText;
    public int save_score = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreBoardText.text = GameSceneManager.Instance.score.ToString();
    }
    public void IncreaseScore(int amount)
    {
        GameSceneManager.Instance.score += amount;
        scoreBoardText.text = GameSceneManager.Instance.score.ToString();
    }
    public void SaveScore()
    {
        GameSceneManager.Instance.save_score = GameSceneManager.Instance.score;
    }

    public void RestartScore()
    {
        GameSceneManager.Instance.score = GameSceneManager.Instance.save_score;
        scoreBoardText.text = GameSceneManager.Instance.score.ToString();
    }

    public void Level1()
    {
        GameSceneManager.Instance.score = 0;
        GameSceneManager.Instance.save_score = 0;
        scoreBoardText.text = GameSceneManager.Instance.score.ToString();
    }
}
