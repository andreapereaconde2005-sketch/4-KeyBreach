using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExitDoor : MonoBehaviour
{
    [SerializeField] string _nextSceneName; // Nombre exacto de la escena del siguiente nivel

    void OnTriggerEnter(Collider other)
    {
        if (!other.transform.root.CompareTag("Player")) return;

        LevelObjectivesController objectives = FindAnyObjectByType<LevelObjectivesController>();

        if (objectives != null && objectives.HasKey)
        {
            Debug.Log("¡Nivel completado!");
            SceneManager.LoadScene(_nextSceneName);
        }
        else
        {
            Debug.Log("La puerta está cerrada. Necesitas la llave.");
        }
    }
}