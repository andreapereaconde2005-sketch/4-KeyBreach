using UnityEngine;

public class Pickup : MonoBehaviour
{
    public enum PickupType { Coconut, Key }

    [SerializeField] PickupType _type; // Coco o llave

    void OnTriggerEnter(Collider other)
    {
        // Solo lo recoge el jugador (o cualquier hijo suyo)
        if (!other.transform.root.CompareTag("Player")) return;

        LevelObjectivesController objectives = FindAnyObjectByType<LevelObjectivesController>();
        if (objectives == null) return;

        if (_type == PickupType.Coconut) //Hemos recodigo el coco
        {
            objectives.CoconutCollected();
        }
        else if (_type == PickupType.Key) //Hemos recogido la llave
        {
            objectives.KeyCollected();
        }

        Destroy(gameObject); // El objeto desaparece al recogerlo
    }
}