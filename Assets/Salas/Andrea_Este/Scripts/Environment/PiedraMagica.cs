using UnityEngine;

public class PiedraMagica : MonoBehaviour
{
    public ControladorNivelBosque gestorNivel;
    public int puntosBonus = 10;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Suma puntos usando tu ScoreBoardManager (que actualiza GameSceneManager.Instance.points y el HUD)
            ScoreBoardManager scoreManager = FindAnyObjectByType<ScoreBoardManager>();
            if (scoreManager != null)
            {
                scoreManager.IncreaseScore(puntosBonus);
            }

            if (gestorNivel != null)
            {
                gestorNivel.RecogerPiedra();
            }

            Destroy(gameObject);
        }
    }
}
