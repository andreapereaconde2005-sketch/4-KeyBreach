using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExitDoor : MonoBehaviour
{

    void OnTriggerEnter(Collider other)
    {
        if (!other.transform.root.CompareTag("Player")) return;

        LevelObjectivesController objectives = FindAnyObjectByType<LevelObjectivesController>(); //Comprueba objetivos
        LevelController levelController = FindAnyObjectByType<LevelController>(); //Pasa al siguiente nivel

        if (objectives != null && objectives.HasKey)
        {
            Debug.Log("¡Nivel completado!");
            levelController.LoadNextLevel();
        }
        else
        {
            Debug.Log("La puerta está cerrada. Necesitas la llave.");
        }
    }
}