using UnityEngine;
using TMPro; // Importo esta libreria para poder controlar textos de TextMeshPro en pantalla

public class GateCollisionControler : MonoBehaviour
{
    // Defino los puntos minimos que pido al jugador para poder abrir la puerta
    public int puntosNecesarios = 20;

    [Header("Aviso en Pantalla")]
    // Guardo aqui la referencia al texto grande del Canvas que avisa si la puerta sigue cerrada
    public TMP_Text textoAviso;

    // Este metodo se ejecuta automaticamente cuando algun objeto entra en el trigger de la puerta
    private void OnTriggerEnter(Collider other)
    {
        // Primero compruebo si el objeto que me ha tocado tiene la etiqueta Player
        if (other.gameObject.CompareTag("Player"))
        {
            // Verifico que mi GameSceneManager exista y que los puntos acumulados lleguen al minimo pedido
            if (GameSceneManager.Instance != null && GameSceneManager.Instance.points >= puntosNecesarios)
            {
                // Busco el controlador de niveles en la escena para poder cambiar de pantalla
                LevelController levelController = FindAnyObjectByType<LevelController>();

                // Si lo encuentro, llamo al metodo que carga el siguiente nivel
                if (levelController != null)
                {
                    levelController.LoadNextLevel();
                }
            }
            else
            {
                // Si el jugador aun no tiene suficientes puntos, compruebo que tengo asignado el texto de aviso
                if (textoAviso != null)
                {
                    // Escribo el mensaje indicando cuantos puntos hacen falta y activo el texto en pantalla
                    textoAviso.text = "Puerta cerrada: necesitas " + puntosNecesarios + " puntos";
                    textoAviso.gameObject.SetActive(true);

                    // Cancelo cualquier cuenta atras anterior por si el jugador choca varias veces seguidas
                    CancelInvoke(nameof(OcultarAviso));

                    // Programo que el mensaje se oculte solo pasados 2.5 segundos
                    Invoke(nameof(OcultarAviso), 2.5f);
                }
            }
        }
    }

    // Creo este metodo auxiliar para volver a apagar el texto de aviso cuando pase el tiempo
    private void OcultarAviso()
    {
        // Si el texto sigue existiendo, lo desactivo para limpiar la pantalla
        if (textoAviso != null)
        {
            textoAviso.gameObject.SetActive(false);
        }
    }
}
