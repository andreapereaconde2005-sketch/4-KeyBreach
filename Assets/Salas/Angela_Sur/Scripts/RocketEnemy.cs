using UnityEngine;

public class RocketEnemy : MonoBehaviour
{
    Rigidbody _rigidbody;

    [SerializeField] float _speed = 20f;
    [SerializeField] float _lifeTime = 5f;
    [SerializeField] float _damage = 1f;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    void Start()
    {
        if (_rigidbody != null && _rigidbody.linearVelocity.sqrMagnitude < 0.01f)
        {
            _rigidbody.linearVelocity = transform.forward * _speed;
        }

        Destroy(gameObject, _lifeTime);
    }

    void OnTriggerEnter(Collider other)
    {
        bool esJugador = other.CompareTag("Player")
            || other.transform.root.CompareTag("Player")
            || other.GetComponentInParent<StarterAssets.StarterAssetsInputs>() != null
            || other.GetComponent<CharacterController>() != null;

        if (esJugador)
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth == null)
            {
                playerHealth = other.GetComponentInParent<PlayerHealth>();
            }

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(_damage);
            }
            else
            {
                Debug.LogWarning("RocketEnemy golpeó al jugador, pero no encontró el script PlayerHealth.");
            }

            Destroy(gameObject);
            return;
        }

        if (other.CompareTag("Wall") || other.transform.root.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}