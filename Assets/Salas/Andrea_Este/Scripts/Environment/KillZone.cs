using UnityEngine;

public class KillZone : MonoBehaviour
{
    // Este metodo se dispara automaticamente cuando cualquier objeto con Rigidbody entra en mi collider Trigger
    private void OnTriggerEnter(Collider other)
    {
        // Si el que cae en la zona mortal soy yo (el jugador)
        if (other.CompareTag("Player"))
        {
            // Busco el controlador del nivel en la escena y, si lo encuentro, reinicio la partida directamente
            LevelController lc = FindAnyObjectByType<LevelController>();
            if (lc != null) lc.TriggerReloadLevel();
        }
        // Si el que se cae al vacio es un enemigo
        else if (other.CompareTag("Enemy"))
        {
            // Lo elimino de la escena para que no se quede cayendo al infinito consumiendo memoria
            Destroy(other.gameObject);
        }
    }
}
