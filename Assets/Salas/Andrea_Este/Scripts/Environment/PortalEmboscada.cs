using System.Collections;
using UnityEngine;

public class PortalEmboscada : MonoBehaviour
{
    // Guardo aqui el prefab de mi enemigo de ajedrez para poder clonarlo
    public GameObject prefabEnemigoAjedrez;
    public int cantidadEnemigos = 2;
    public float tiempoEntreEnemigos = 1.5f;

    // Uso esta variable bandera para asegurarme de que la trampa solo se active una vez
    private bool activado = false;

    // Creo este metodo publico para llamarlo desde el trigger cuando el jugador suba
    public void ActivarPortal()
    {
        // Si la trampa ya se activo antes, salgo del metodo para no repetirla
        if (activado) return;

        // Marco la trampa como activada para bloquear futuras activaciones
        activado = true;

        // Arranco la corrutina que ira generando los enemigos poco a poco
        StartCoroutine(GenerarEnemigos());
    }

    // Declaro una corrutina porque necesito pausar el codigo unos segundos sin congelar el juego
    IEnumerator GenerarEnemigos()
    {
        // Abro un bucle for para repetir la creacion tantas veces como indique cantidadEnemigos
        for (int i = 0; i < cantidadEnemigos; i++)
        {
            // Clono mi prefab directamente en la posicion y rotacion de este mismo objeto puerta
            Instantiate(prefabEnemigoAjedrez, transform.position, transform.rotation);

            // Detengo la corrutina los segundos de tiempoEntreEnemigos antes de sacar al siguiente
            yield return new WaitForSeconds(tiempoEntreEnemigos);
        }
    }
}
