using UnityEngine;
using TMPro; // Importo esta libreria para controlar los textos de TextMeshPro en pantalla

public class GateFinalCollisionController : MonoBehaviour
{
    // Defino los puntos exactos que pido al jugador para poder superar el nivel 2
    public int puntosNecesarios = 32;

    [Header("Configuracion de Interfaz Final (UI)")] 
    [SerializeField] private GameObject canvaFinal;               // Casilla para arrastrar el panel final completo
    [SerializeField] private TextMeshProUGUI textoPuntuacionFinal;  // Texto donde mostrare los puntos totales
    [SerializeField] private TextMeshProUGUI textoMensajeFinal;     // Texto donde pondre el mensaje de felicitacion

    [Header("Aviso si faltan puntos")]
    [SerializeField] private TMP_Text textoAviso; // Texto grande que avisa si intenta salir sin los 32 puntos

    void Start()
    {
        // Al empezar el nivel me aseguro de que el panel final este apagado para que no moleste al jugar
        if (canvaFinal != null)
        {
            canvaFinal.SetActive(false);
        }

        // Tambien me aseguro de que el aviso de puerta cerrada empiece oculto
        if (textoAviso != null)
        {
            textoAviso.gameObject.SetActive(false);
        }
    }

    // Este metodo se ejecuta automaticamente cuando algun objeto choca fisicamente contra el collider solido de la puerta
    private void OnCollisionEnter(Collision collision)
    {
        // Primero compruebo si el objeto que ha chocado conmigo tiene la etiqueta Player
        if (collision.gameObject.CompareTag("Player"))
        {
            // Compruebo que existe mi GameSceneManager y que el jugador ha conseguido los 32 puntos
            if (GameSceneManager.Instance != null && GameSceneManager.Instance.points >= puntosNecesarios)
            {
                // Enciendo el panel final para mostrar la victoria en pantalla
                if (canvaFinal != null)
                {
                    canvaFinal.SetActive(true);
                }

                // Leo la puntuacion acumulada desde mi Singleton GameSceneManager
                int puntosTotales = GameSceneManager.Instance.points;

                // Muestro la puntuacion obtenida en su texto correspondiente
                if (textoPuntuacionFinal != null)
                {
                    textoPuntuacionFinal.text = "PUNTUACION FINAL: " + puntosTotales;
                }

                // Escribo el texto de felicitacion por haber completado el juego
                if (textoMensajeFinal != null)
                {
                    textoMensajeFinal.text = "Felicidades! Has completado todos los niveles";
                }

                // Pauso el tiempo del juego para que los enemigos dejen de disparar mientras el jugador lee su victoria
                Time.timeScale = 0f;
            }
            else
            {
                // Si aun no tiene los 32 puntos, muestro el aviso en pantalla
                if (textoAviso != null)
                {
                    textoAviso.text = "Puerta cerrada: necesitas " + puntosNecesarios + " puntos";
                    textoAviso.gameObject.SetActive(true);

                    // Cancelo cualquier ocultacion anterior y programo que desaparezca en 2.5 segundos
                    CancelInvoke(nameof(OcultarAviso));
                    Invoke(nameof(OcultarAviso), 2.5f);
                }
            }
        }
    }

    // Metodo auxiliar para apagar el texto de aviso cuando pasen los segundos
    private void OcultarAviso()
    {
        if (textoAviso != null)
        {
            textoAviso.gameObject.SetActive(false);
        }
    }
}