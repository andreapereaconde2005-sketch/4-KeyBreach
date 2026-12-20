using UnityEngine;

public class SimplePuzzle : MonoBehaviour
{
    public GameObject[] targets; // Arrastra aquí los 3 target en orden: 0, 1, 2
    public GameObject keyObject; // La llave (empieza desactivada en la escena)

    private int step = 0;

    public void HitTarget(GameObject hit)
    {
        if (targets == null || targets.Length == 0)
        {
            Debug.LogWarning("SimplePuzzle: array targets vacío.");
            return;
        }

        if (step >= targets.Length) return;

        Debug.Log($"SimplePuzzle: hit='{hit.name}' | esperado='{targets[step].name}' | step={step}");

        if (hit == targets[step])
        {
            step++;
            if (step == targets.Length)
            {
                if (keyObject != null)
                {
                    keyObject.SetActive(true);
                    Debug.Log("SimplePuzzle: llave activada.");
                }
                else
                {
                    Debug.LogError("SimplePuzzle: falta asignar keyObject.");
                }
            }
        }
        else
        {
            step = 0; // Si fallas el orden, reinicia
        }
    }
}