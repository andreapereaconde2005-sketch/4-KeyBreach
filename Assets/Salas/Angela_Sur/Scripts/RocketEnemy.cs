using UnityEngine;

public class RocketEnemy : MonoBehaviour
{
    Rigidbody _rigidbody;

    [SerializeField] float _speed = 20f;
    [SerializeField] float _lifeTime = 5f;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    void Start()
    {
        Debug.Log("EL SCRIPT ROCKET ENEMY ESTÁ FUNCIONANDO");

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
            Destroy(gameObject);
            return;
        }

        if (other.CompareTag("Wall") || other.transform.root.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}