using UnityEngine;

public class PiedraMagica : MonoBehaviour
{
    public ControladorNivelBosque gestorNivel;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (gestorNivel != null)
            {
                gestorNivel.RecogerPiedra();
            }

            Destroy(gameObject);
        }
    }
}
