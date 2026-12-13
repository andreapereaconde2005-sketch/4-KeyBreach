using UnityEngine;
using TMPro;
using System.Collections;

public class ControladorNivelBosque : MonoBehaviour
{
    [Header("Progreso de Piedras Mágicas")]
    public int piedrasConseguidas = 0;
    public int piedrasTotales = 3;
    public GameObject llavePicoMontana; // Arrastra aquí la Llave Este (empieza desactivada)

    [Header("Referencias de Canvas / UI")]
    public TMP_Text textoPiedrasHUD;
    public TMP_Text textoAviso; // Usa el mismo estilo de textoAviso que en GateCollisionControler
    public GameObject panelInicialMision;

    private LevelController levelController;

    void Start()
    {
        levelController = FindAnyObjectByType<LevelController>();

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
        // Usa tu método oficial de LevelController para recargar el nivel con retraso
        if (levelController != null)
        {
            levelController.TriggerReloadLevel();
        }
    }
}
