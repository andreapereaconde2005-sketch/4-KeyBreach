using UnityEngine;
using TMPro;
using System.Collections;

public class ControladorNivelBosque : MonoBehaviour
{
    [Header("Progreso de Piedras Mágicas")]
    public int piedrasConseguidas = 0;
    public int piedrasTotales = 3;
    public GameObject llavePicoMontana;
    public bool llaveConseguida = false;

    [Header("Puntos al entrar al nivel")]
    // Guardo cuantos puntos traia el jugador de Oasis y Fuego al empezar mi nivel
    public int puntosAlEntrar = 0;

    [Header("Referencias de Canvas / UI")]
    public TMP_Text textoPiedrasHUD;
    public TMP_Text textoAviso;
    public GameObject panelInicialMision;

    private LevelController levelController;

    void Start()
    {
        levelController = FindAnyObjectByType<LevelController>();

        // Guardo los puntos que ya tenia el jugador en el Singleton nada mas entrar al Bosque
        if (GameSceneManager.Instance != null)
        {
            puntosAlEntrar = GameSceneManager.Instance.points;
        }

        if (llavePicoMontana != null) llavePicoMontana.SetActive(false);
        if (textoAviso != null) textoAviso.gameObject.SetActive(false);
        ActualizarHUD();

        if (panelInicialMision != null)
        {
            panelInicialMision.SetActive(true);
            Invoke(nameof(CerrarPanelInicial), 6f);
        }
    }

    public void CerrarPanelInicial()
    {
        if (panelInicialMision != null) panelInicialMision.SetActive(false);
    }

    public void RecogerPiedra()
    {
        piedrasConseguidas++;
        ActualizarHUD();

        if (piedrasConseguidas >= piedrasTotales)
        {
            if (llavePicoMontana != null) llavePicoMontana.SetActive(true);
            MostrarAdvertencia("¡3 Piedras reunidas! La Llave Este ha aparecido en el Pico de la Montaña.");
        }
        else
        {
            MostrarAdvertencia("Piedra Mágica conseguida (" + piedrasConseguidas + " / " + piedrasTotales + ")");
        }
    }

    void ActualizarHUD()
    {
        if (textoPiedrasHUD != null)
            textoPiedrasHUD.text = "Piedras: " + piedrasConseguidas + " / " + piedrasTotales;
    }

    public void MostrarAdvertencia(string mensaje)
    {
        if (textoAviso == null) return;
        StopAllCoroutines();
        StartCoroutine(RutinaAdvertencia(mensaje));
    }

    IEnumerator RutinaAdvertencia(string msg)
    {
        textoAviso.text = msg;
        textoAviso.gameObject.SetActive(true);
        yield return new WaitForSeconds(3f);
        textoAviso.gameObject.SetActive(false);
    }

    public void MatarJugador()
    {
        // Congelo el movimiento del jugador para que no siga andando mientras lee el aviso
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
        }

        // Espero 2 segundos para que se lea el cartel de veneno antes de llamar al LevelController
        Invoke(nameof(ReiniciarTrasVeneno), 2f);
    }

    private void ReiniciarTrasVeneno()
    {
        if (levelController != null)
        {
            levelController.TriggerReloadLevel();
        }
    }

}
