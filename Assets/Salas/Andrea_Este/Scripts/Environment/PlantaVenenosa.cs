using UnityEngine;

public class PlantaVenenosa : MonoBehaviour
{
    public int puntosNecesarios = 15; // Pon 15 para la Piedra 2 y 30 para la Piedra 3 (o los puntos de tus recompensas)
    public ControladorNivelBosque gestorNivel;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Comprueba los puntos directamente en tu Singleton GameSceneManager
            if (GameSceneManager.Instance != null && GameSceneManager.Instance.points < puntosNecesarios)
            {
                if (gestorNivel != null)
                {
                    gestorNivel.MostrarAdvertencia("¡VENENO MORTAL! Necesitas " + puntosNecesarios + " puntos para resistirlo.");
                    gestorNivel.MatarJugador();
                }
            }
            else
            {
                if (gestorNivel != null)
                {
                    gestorNivel.MostrarAdvertencia("Resistencia al veneno activa (" + puntosNecesarios + " pts).");
                }
            }
        }
    }
}
