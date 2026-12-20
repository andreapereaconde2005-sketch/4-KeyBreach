using UnityEngine;

public class RedKeyPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameSceneManager.Instance != null)
        {
            GameSceneManager.Instance.CollectRedKey();
            Destroy(gameObject);
        }
        else
        {
            Debug.LogError("Falta GameSceneManager en la escena");
        }
    }
}