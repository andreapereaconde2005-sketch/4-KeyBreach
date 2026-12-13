using UnityEngine;

public class MensajeInicio : MonoBehaviour
{
    public float duracionSegundos = 5f;

    void Start()
    {
        // Oculta el panel automáticamente tras 5 segundos
        Invoke(nameof(OcultarMensaje), duracionSegundos);
    }

    void OcultarMensaje()
    {
        gameObject.SetActive(false);
    }
}
