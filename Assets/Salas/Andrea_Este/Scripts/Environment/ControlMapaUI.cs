using UnityEngine;
using UnityEngine.InputSystem;
using StarterAssets;

public class ControlMapaUI : MonoBehaviour
{
    public GameObject panelMapa;
    private bool mapaAbierto = false;
    private StarterAssetsInputs playerInputs;

    void Start()
    {
        if (panelMapa != null) panelMapa.SetActive(false);
        playerInputs = FindAnyObjectByType<StarterAssetsInputs>();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame)
        {
            AlternarMapa();
        }
    }

    public void AlternarMapa()
    {
        mapaAbierto = !mapaAbierto;
        if (panelMapa != null) panelMapa.SetActive(mapaAbierto);

        Time.timeScale = mapaAbierto ? 0f : 1f;

        // Evita que Starter Assets vuelva a bloquear el raton mientras el mapa esta abierto
        if (playerInputs != null)
        {
            playerInputs.cursorLocked = !mapaAbierto;
            playerInputs.cursorInputForLook = !mapaAbierto;
        }

        Cursor.lockState = mapaAbierto ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = mapaAbierto;
    }
}
