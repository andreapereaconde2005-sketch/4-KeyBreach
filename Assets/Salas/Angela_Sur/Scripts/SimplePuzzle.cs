using UnityEngine;

public class SimplePuzzle : MonoBehaviour
{
    public GameObject[] targets; // Arrastra aquí los 3 target en orden: 0, 1, 2
    public GameObject keyObject; // La llave (empieza desactivada en la escena)

    private int step = 0;

    public void HitTarget(GameObject hit)
    {
        if (step >= targets.Length) return;

        if (hit == targets[step])
        {
            step++;
            if (step == targets.Length)
                keyObject.SetActive(true);
        }
        else
        {
            step = 0; // Si fallas el orden, reinicia
        }
    }
}
