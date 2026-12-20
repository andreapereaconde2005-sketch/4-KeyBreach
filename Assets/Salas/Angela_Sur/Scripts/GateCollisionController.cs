using UnityEngine;

public class GateCollisionController : MonoBehaviour
{
    bool hasRedKey = false;

    public void CollectRedKey()
    {
        hasRedKey = true;
    }

    /*private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || !hasRedKey) return;

        PlayerCollisionManager playerCollisionManager = FindAnyObjectByType<PlayerCollisionManager>();
        if (playerCollisionManager != null)
        {
            ScoreBoardManager scoreBoardManager = FindAnyObjectByType<ScoreBoardManager>();
            if (scoreBoardManager != null)
            {
                scoreBoardManager.SaveScore();
            }

            playerCollisionManager.LoadNextLevel();
        }
    }*/
}