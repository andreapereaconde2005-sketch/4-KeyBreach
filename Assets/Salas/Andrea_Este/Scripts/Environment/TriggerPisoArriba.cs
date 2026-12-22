using UnityEngine;

public class TriggerPisoArriba : MonoBehaviour
{
    public PortalEmboscada portalArriba; // Puertaenemigos

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && portalArriba != null)
        {
            portalArriba.ActivarPortal();
            gameObject.SetActive(false); // Desactiva el trigger para que no se repita
        }
    }
}
