using UnityEngine;

public class GateCollisionController : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameSceneManager.Instance == null || !GameSceneManager.Instance.hasRedKey)
        {
            return;
        }

        LevelController levelController = FindAnyObjectByType<LevelController>();
        if (levelController != null)
        {
            GameSceneManager.Instance.ResetRedKey();
            levelController.LoadNextLevel();
        }
    }
}