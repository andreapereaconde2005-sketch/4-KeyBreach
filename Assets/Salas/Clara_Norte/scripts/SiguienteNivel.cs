using UnityEngine;

public class SiguienteNivel : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")){
            LevelController lc = FindAnyObjectByType<LevelController>();
            if (lc != null) lc.LoadNextLevel();
        }
    }
}
