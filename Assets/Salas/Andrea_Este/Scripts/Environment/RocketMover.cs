using UnityEngine;

public class RocketMover : MonoBehaviour 
{ 
    // Guardo la referencia al Rigidbody para mover el proyectil usando fisicas
    private Rigidbody _rigidbody; 
    
    // Variables publicas para ajustar velocidad y daño desde el inspector
    public float _speed = 20f; 
    public int _damage = 1; 
    
    // Con este interruptor reutilizo el mismo script para el jugador (true) y los enemigos (false)
    public bool isPlayerProjectile = true; 

    void Awake() 
    { 
        // Obtengo el componente Rigidbody nada mas instanciarse el objeto
        _rigidbody = GetComponent<Rigidbody>(); 
    } 

    void Start() 
    { 
        // Aplico la velocidad inicial hacia adelante desde el primer instante
        _rigidbody.linearVelocity = transform.forward * _speed; 
        
        // Destruyo el proyectil a los 3 segundos si no choca con nada para no llenar la escena de basura
        Destroy(gameObject, 3f); 
    } 

    void OnTriggerEnter(Collider other) 
    { 
        // Logica si el disparo es mio (del jugador)
        if (isPlayerProjectile) 
        { 
            // Ignoro la colision si choco conmigo mismo o contra otro trigger (como otros proyectiles)
            if (other.CompareTag("Player") || other.isTrigger) return; 

            // Si impacto contra un enemigo, busco su script de salud y le resto vida
            if (other.CompareTag("Enemy")) 
            { 
                EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>(); 
                if (enemyHealth != null) enemyHealth.TakeDamage(_damage); 
            } 

            // Destruyo el cohete al chocar contra el enemigo o contra cualquier pared del escenario
            Destroy(gameObject); 
        } 
        // Logica si el disparo lo hizo un enemigo
        else 
        { 
            // Ignoro la colision si choca contra otro enemigo o contra un trigger
            if (other.CompareTag("Enemy") || other.isTrigger) return; 

            // Si me da a mi (el jugador), busco mi script de vida y me aplico el dano
            if (other.CompareTag("Player")) 
            { 
                PlayerHealth playerHealth = other.GetComponent<PlayerHealth>(); 
                if (playerHealth != null) playerHealth.TakeDamage(_damage); 
            } 

            // Destruyo el proyectil enemigo tras el impacto
            Destroy(gameObject); 
        } 
    } 
}
