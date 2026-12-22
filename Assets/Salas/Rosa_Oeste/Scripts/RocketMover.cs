using UnityEngine;
using UnityEngine.Rendering;

public class RocketMover : MonoBehaviour
{
    private Rigidbody _rigidbody;
    public float _speed;
    public bool isPlayerProjectile; //Variable para saber si el proyectil es del jugador o no

    [SerializeField] int _damage = 100; //Variable que indica el daño que infringen los proyectiles

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rigidbody.linearVelocity = transform.forward * _speed;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

   void OnTriggerEnter(Collider other)
    {
        Debug.Log("Proyectil ha tocado: " + other.name);

        // Logica si el disparo es mio (del jugador)
        if (isPlayerProjectile)
        {
            // Ignoro la colision si choco conmigo mismo
            if (other.CompareTag("Player")) return;

            // Si el trigger es un objetivo del puzzle, avisamos y destruimos el cohete
            ShootingTarget target = other.GetComponentInParent<ShootingTarget>();
            if (target != null)
            {
                SimplePuzzle puzzle = FindAnyObjectByType<SimplePuzzle>();
                if (puzzle != null)
                {
                    puzzle.HitTarget(target.gameObject);
                }

                Destroy(gameObject);
                return;
            }

            // Ignoro otros triggers (como zonas o proyectiles)
            if (other.isTrigger) return;

            // Si impacto contra un enemigo, busco su script de salud y le resto vida
            if (other.CompareTag("Enemy"))
            {
                EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
                if (enemyHealth != null) enemyHealth.TakeDamage(_damage);
            }

            // Impacto contra otro objeto y busco si tiene el script de vida (la hucha del dinero lo tiene)
            ObjectiveObjectHealth objectiveObject = other.GetComponent<ObjectiveObjectHealth>(); //Obtengo el objeto
            if (objectiveObject != null) //Si lo he encontrado
            {
                objectiveObject.TakeDamage(_damage);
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
                Debug.Log("La bala ha detectado al jugador");

                PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

                Debug.Log("Se ha encontrado PlayerHealth");

                if (playerHealth != null) playerHealth.TakeDamage(_damage);
                Debug.Log("Se ha encontrado PlayerHealth");
            }

            // Destruyo el proyectil enemigo tras el impacto
            Destroy(gameObject);
        }
    }
}
