using UnityEngine;

public class LlaveVerdePico : MonoBehaviour
{
    [Header("Animacion visual")]
    public float velocidadGiro = 90f;
    public float alturaFlotacion = 0.25f;
    public float velocidadFlotacion = 2.5f;

    [Header("Puerta que aparece al cogerla")]
    public GameObject puertaSalida; // Arrastra aqui la puerta de salida que estara al lado
    public ControladorNivelBosque gestorNivel;

    private Vector3 posicionInicial;

    void Start()
    {
        posicionInicial = transform.position;

        // Me aseguro de que la puerta empieza oculta al iniciar el nivel
        if (puertaSalida != null)
        {
            puertaSalida.SetActive(false);
        }
    }

    void Update()
    {
        // Gira y flota suavemente en lo alto de la montana
        transform.Rotate(Vector3.up, velocidadGiro * Time.deltaTime, Space.World);
        float nuevoY = posicionInicial.y + Mathf.Sin(Time.time * velocidadFlotacion) * alturaFlotacion;
        transform.position = new Vector3(posicionInicial.x, nuevoY, posicionInicial.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Guardo en el controlador del nivel que ya tengo la llave
            if (gestorNivel != null)
            {
                gestorNivel.llaveConseguida = true;
                gestorNivel.MostrarAdvertencia("¡Llave Verde conseguida! Cruza la puerta que ha aparecido para volver a la nieve.");
            }

            // Hago que aparezca la puerta de salida justo al lado
            if (puertaSalida != null)
            {
                puertaSalida.SetActive(true);
            }

            // Destruyo la llave porque ya la he recogido
            Destroy(gameObject);
        }
    }
}
