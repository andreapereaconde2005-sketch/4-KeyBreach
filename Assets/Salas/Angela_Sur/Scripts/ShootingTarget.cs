using UnityEngine;

public class ShootingTarget : MonoBehaviour
{
    [SerializeField] SimplePuzzle puzzle;
    [SerializeField] string bulletTag = "Bullet"; // Cambia si tu bala usa otro tag o déjalo vacío para probar

    void Awake()
    {
        if (puzzle == null)
        {
            puzzle = FindAnyObjectByType<SimplePuzzle>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!string.IsNullOrEmpty(bulletTag) && !other.CompareTag(bulletTag)) return;
        NotifyPuzzle();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!string.IsNullOrEmpty(bulletTag) && !collision.collider.CompareTag(bulletTag)) return;
        NotifyPuzzle();
    }

    void NotifyPuzzle()
    {
        if (puzzle == null)
        {
            puzzle = FindAnyObjectByType<SimplePuzzle>();
        }

        if (puzzle != null)
        {
            puzzle.HitTarget(gameObject);
        }
        else
        {
            Debug.LogWarning("ShootingTarget: no se encontró SimplePuzzle en la escena.");
        }
    }
}