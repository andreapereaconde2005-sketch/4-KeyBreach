using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using StarterAssets;

public class EnemyNavigator : MonoBehaviour
{
    // VARIABLES
    private NavMeshAgent _navMeshAgent; // Referencia al componente que calcula rutas y esquiva obstaculos.
    private ThirdPersonController _player; // Referencia al script del jugador para saber donde esta en cada momento.

    [Header("Configuracion del Proyectil")]
    [SerializeField] private float _fireRate = 2.0f; // Tiempo entre disparos.
    [SerializeField] private GameObject _rocketPrefab; // El Prefab del misil (pongo desde el editor el prefab de la bolita).
    [SerializeField] private Transform _rocketSpawnPoint; // El punto (canon) desde donde nace el misil.

    [Header("Efectos Visuales")]
    // Muestro este campo en el Inspector para asignar el prefab de la explosion que creare al morir
    [SerializeField] private GameObject _enemyExplosionVFX;
    // Muestro este campo en el Inspector para controlar el sistema de particulas de mi propulsor
    [SerializeField] private ParticleSystem _thrustPS;
    
    // Variable interna para saber si me estoy desplazando
    private bool _isMoving = false;

    // Se ejecuta antes de Start, incluso si el script esta desactivado. Ideal para obtener referencias propias del objeto.
    void Awake()
    {
        // Busca y guarda el componente NavMeshAgent que esta pegado a este mismo enemigo.
        _navMeshAgent = GetComponent<NavMeshAgent>();
    }

    // Se ejecuta una sola vez al iniciar la escena, justo antes del primer fotograma (Update).
    void Start()
    {
        // Busca en toda la escena el unico objeto que tenga el script PlayerInputController y lo guarda.
        _player = FindAnyObjectByType<ThirdPersonController>();

        // Comprueba que el jugador existe (no es null) y le ordena al agente caminar hacia su posicion inicial.
        if (_player) _navMeshAgent.SetDestination(_player.transform.position);

        // Arranca la corrutina de disparo en paralelo para que el enemigo empiece a disparar cada cierto tiempo.
        StartCoroutine(FireRoutine()); 
    }

    // Se ejecuta constantemente en cada fotograma del juego (decenas de veces por segundo).
    void Update()
    {
        // Compruebo si mi NavMeshAgent tiene velocidad para saber si me estoy moviendo
        _isMoving = _navMeshAgent.velocity.sqrMagnitude > 0.01f;
        
        // Actualizo el estado de las particulas del propulsor segun si me muevo o no
        UpdateThrustPS();

        // Si el jugador sigue existiendo, actualiza el destino de persecucion y hacia donde miro.
        if (_player) 
        {
            _navMeshAgent.SetDestination(_player.transform.position);
            // Rota todo el cuerpo del enemigo para que siempre mire directamente hacia la posicion del jugador.
            this.transform.LookAt(_player.transform.position);
        }
    }

    // Metodo que enciende o apaga las particulas de mi motor segun mi movimiento
    private void UpdateThrustPS()
    {
        // Si no tengo asignado un sistema de particulas, salgo del metodo para evitar errores
        if (_thrustPS == null) return;

        // Si no me estoy moviendo, detengo el sistema de particulas
        if (!_isMoving) _thrustPS.Stop();
        // Si me muevo y las particulas aun no se estan reproduciendo, las activo
        else if (!_thrustPS.isPlaying) _thrustPS.Play();
    }

    // Se ejecuta automaticamente cuando otro objeto entra en el Collider de este enemigo (si tiene marcada la casilla "Is Trigger").
    void OnTriggerEnter(Collider other)
    {
        // Comprueba si el objeto que acaba de chocar tiene la etiqueta (Tag) "Player".
        if (other.CompareTag("Player"))
        {
            // Creo el efecto visual de explosion exactamente en mi posicion actual y sin rotacion
            if (_enemyExplosionVFX != null)
            {
                Instantiate(_enemyExplosionVFX, transform.position, Quaternion.identity);
            }

            // Destruye (elimina) de la escena a este enemigo por completo.
            Destroy(this.gameObject);
        }
    }

    // Corrutina que gestiona el bucle de disparo del enemigo en segundo plano.
    IEnumerator FireRoutine()
    {
        while(_player) // Mientras el jugador exista y siga vivo en la escena, este bucle se repetira sin fin.
        {
            yield return new WaitForSeconds(_fireRate); // Detiene la ejecucion aqui durante los segundos indicados en _fireRate antes de continuar.
            
            // Instancia (clona) el misil en la posicion/rotacion del canon y extrae inmediatamente su script RocketMover.
            RocketMover newProjectile = Instantiate(_rocketPrefab, _rocketSpawnPoint.position, this.transform.rotation).GetComponent<RocketMover>();
            
            // Modifica la rotacion del misil recien creado para que mire al jugador en X y Z, manteniendo la altura Y del enemigo (recto).
            newProjectile.transform.LookAt(new Vector3(_player.transform.position.x, this.transform.position.y, _player.transform.position.z));
        }
    }
}

//APUNTES
    //Si son cosas que ya estaban en el editor de Unity lo puedo poner en Awake, es decir 
    // no tengo que esperar a iniciar la escena para poder inicializar

    //convencion variable de la clase --> _navMeshAgent

    //me traigo cualquier objeto de la escena --> FindAnyObjectByType<PlayerInputController>
    //script solo del jugador, univoco --> FindAnyObjectByType<PlayerInputController>unity recorre
    // todos los objetos de la escena 
            // quien de vosotros tiene un script de player? 
            // jugador : yo (solo el)

    //.SetDestination recibe vector 3D --> destino al que mando al enemigo. 
    // if (_player) _navMeshAgent.SetDestination(_player.transform.position); --> actualiza posicion
    //this.transform.LookAt(_player.transform.position); --> actualiza direccion a la que mira
