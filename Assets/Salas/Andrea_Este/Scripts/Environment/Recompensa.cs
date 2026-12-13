using UnityEngine;

// Gestiono el comportamiento de las recompensas que el jugador puede recoger en el nivel
public class Recompensa : MonoBehaviour
{
    [Header("Configuracion de la recompensa")]
    [SerializeField] private int _coinValue; // Defino cuantos puntos sumare al marcador al ser recogida
    
    private ScoreBoardManager _scoreManager; // Guardo la referencia al gestor de puntuacion de la escena

    void Start()
    {
        // Busco automaticamente el gestor de puntuacion al iniciar la escena para poder enviarle los puntos
        _scoreManager = FindAnyObjectByType<ScoreBoardManager>();
    }

    // Detecto cuando un objeto entra en mi zona de colision (Trigger)
    private void OnTriggerEnter(Collider other)
    {
        // Compruebo si el objeto que me toco tiene la etiqueta del jugador
        if (other.CompareTag("Player"))
        {
            // Me aseguro de haber encontrado el marcador antes de intentar sumar los puntos
            if (_scoreManager != null)
            {
                _scoreManager.IncreaseScore(_coinValue);
            }
            
            // Me destruyo de la escena para simular que el jugador me ha recogido
            Destroy(gameObject);
        }
    }
}
