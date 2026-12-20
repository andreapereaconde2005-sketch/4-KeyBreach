using UnityEngine;

public class RedKeyPickup : MonoBehaviour
{
    [SerializeField] GateCollisionController gateController;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        GateCollisionController gate = gateController != null
            ? gateController
            : FindAnyObjectByType<GateCollisionController>();

        if (gate != null)
        {
            gate.CollectRedKey();
            Destroy(gameObject);
        }
    }
}