using UnityEngine;

// GESTOR GLOBAL DEL JUEGO (versión común de Andrea y Angela)
// Patrón Singleton: solo existe UNA instancia durante toda la partida y no se destruye
// al cambiar de escena, así que aquí guardamos lo que Unity debe recordar entre niveles.
public class GameSceneManager : MonoBehaviour
{
    // Referencia a la única instancia de esta clase (Singleton)
    public static GameSceneManager Instance;

    // ---- Datos que se conservan entre escenas ----
    public int points;                  // (Andrea) Puntos acumulados por el jugador
    public bool hasRedKey = false;      // (Angela) Indica si el jugador ya tiene la llave roja

    // Awake se ejecuta una sola vez, antes incluso que Start
    void Awake()
    {
        // PATRÓN SINGLETON
        if (Instance == null) // Solo estará vacío la primera vez
        {
            Instance = this;                // Esta es la instancia que se queda
            points = 0;                     // (Andrea) Inicializamos los puntos
            hasRedKey = false;              // (Angela) Al empezar no se tiene la llave roja
            DontDestroyOnLoad(gameObject);  // No destruir este objeto al cambiar de escena
        }
        else
        {
            // Si ya existe una instancia (venimos de otra escena), destruimos esta copia
            Destroy(gameObject);
        }
    }

    // ---- Llave roja (Angela) ----

    // Se llama al recoger la llave roja
    public void CollectRedKey()
    {
        hasRedKey = true;
        Debug.Log("Llave roja guardada en GameSceneManager.");
    }

    // Quita la llave roja (por ejemplo, al reiniciar el nivel)
    public void ResetRedKey()
    {
        hasRedKey = false;
    }

    // Reinicia los datos de progreso de Angela.
    // Solo reinicia la llave roja, como en su versión original; no toca los puntos.
    public void ResetAllStats()
    {
        hasRedKey = false;
    }
}