using UnityEngine;

public class PlantaVenenosa : MonoBehaviour
{
    // Puntos extra que debe ganar el jugador DENTRO del bosque para resistir esta planta
    public int puntosNecesarios = 15;
    public ControladorNivelBosque gestorNivel;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameSceneManager.Instance != null && gestorNivel != null)
            {
                // Calculo cuantos puntos nuevos ha ganado el jugador desde que entro en mi nivel
                int puntosGanadosEnBosque = GameSceneManager.Instance.points - gestorNivel.puntosAlEntrar;

                // Si los puntos necesarios son mayores que los que ha ganado aqui, el veneno lo mata
                if (puntosNecesarios > puntosGanadosEnBosque)
                {
                    int faltan = puntosNecesarios - puntosGanadosEnBosque;
                    gestorNivel.MostrarAdvertencia("¡VENENO MORTAL! Te faltan " + faltan + " puntos en este bosque para resistirlo.");
                    gestorNivel.MatarJugador();
                }
                else
                {
                    gestorNivel.MostrarAdvertencia("Resistencia al veneno activa (" + puntosGanadosEnBosque + " / " + puntosNecesarios + " pts del bosque).");
                }
            }
        }
    }
}
