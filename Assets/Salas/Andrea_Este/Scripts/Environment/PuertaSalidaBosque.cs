using UnityEngine;

public class PuertaSalidaBosque : MonoBehaviour
{
    // Se ejecuta automaticamente cuando el jugador choca fisicamente contra el collider de la puerta
    private void OnTriggerEnter(Collider other)
    {
        // Compruebo si el objeto que ha chocado conmigo tiene la etiqueta Player
        if (other.CompareTag("Player"))
        {
            // Busco mi LevelController en la escena para pasar a la siguiente pantalla (nieve final)
            LevelController levelController = FindAnyObjectByType<LevelController>();

            if (levelController != null)
            {
                levelController.LoadNextLevel();
            }
        }
    }
}
