using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using StarterAssets;

public class EnemyNavigator : MonoBehaviour
{
    // VARIABLES ORIGINALES
    private NavMeshAgent _navMeshAgent; // Referencia al componente que calcula rutas y esquiva obstaculos.
    private ThirdPersonController _player; // Referencia al script del jugador para saber donde esta en cada momento.

    [Header("Configuracion del Proyectil")]
    [SerializeField] private float _fireRate = 2.0f; // Tiempo entre disparos.
    [SerializeField] private GameObject _rocketPrefab; // El Prefab del misil (pongo desde el editor el prefab de la bolita).
    [SerializeField] private Transform _rocketSpawnPoint; // El punto (canon) desde donde nace el misil.

    [Header("Efectos Visuales")]
    [SerializeField] private GameObject _enemyExplosionVFX;
    [SerializeField] private ParticleSystem _thrustPS;

    [Header("Practica 2.3 - Animaciones y Distancias")]
    // Guardo aqui la referencia al Animator de mi arana para cambiar sus estados
    private Animator _animator;
    // Guardo una referencia a mi script de vida para saber cuando me queda poca salud y debo huir
    private EnemyHealth _enemyHealth;
    // Defino la distancia a la que detecto al jugador para empezar a perseguirlo
    [SerializeField] private float _umbralDeteccion = 14f;
    // Defino la distancia cercana a la que me detengo a interactuar/disparar al jugador
    [SerializeField] private float _umbralInteraccion = 5f;
    // Punto seguro del mapa al que corro cuando activo mi estado de huida (walk_away)
    [SerializeField] private Transform _puntoNidoHuida;

    // Banderas internas para controlar el estado de huida y si estoy en el aire
    private bool _isMoving = false;
    private bool _isFleeing = false;
    private bool _isInAir = false;

    void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        // Busco el Animator y el script de vida que tengo puestos en este mismo objeto
        _animator = GetComponent<Animator>();
        _enemyHealth = GetComponent<EnemyHealth>();
    }

    void Start()
    {
        _player = FindAnyObjectByType<ThirdPersonController>();

        // Arranco mi rutina de disparo en segundo plano
        StartCoroutine(FireRoutine()); 
    }

    void Update()
    {
        if (!_player) return;

        // 1. GESTION DEL SALTO Y CAIDA (Estados: jump, in_air, land)
        // Compruebo si estoy apoyado en el NavMesh y no estoy cruzando un enlace de salto
        bool tocandoSuelo = _navMeshAgent.isOnNavMesh && !_navMeshAgent.isOnOffMeshLink;
        if (_animator != null) _animator.SetBool("isGrounded", tocandoSuelo);

        // Si entro en un NavMeshLink (salto un tronco o desnivel), activo el trigger Jump
        if (_navMeshAgent.isOnOffMeshLink && !_isInAir)
        {
            _isInAir = true;
            if (_animator != null) _animator.SetTrigger("Jump");
        }
        else if (tocandoSuelo && _isInAir)
        {
            _isInAir = false;
        }

        // 2. CRITERIO DE HUIDA (Estado: walk_away)
        // Si mi vida baja del 35%, activo la huida y no salgo de ella hasta regenerarme al 75%
        if (_enemyHealth != null)
        {
            float porcentajeVida = _enemyHealth.GetHealthPercentage();
            if (porcentajeVida < 0.35f)
            {
                _isFleeing = true;
            }
            else if (_isFleeing && porcentajeVida >= 0.75f)
            {
                _isFleeing = false;
            }
        }

        // Si estoy huyendo, corro hacia mi nido, recupero vida poco a poco y bloqueo el resto de estados
        if (_isFleeing)
        {
            if (_animator != null)
            {
                _animator.SetBool("isWalkingAway", true);
                _animator.SetBool("isWalking", false);
                _animator.SetBool("isInteracting", false);
            }

            _navMeshAgent.isStopped = false;
            if (_puntoNidoHuida != null) _navMeshAgent.SetDestination(_puntoNidoHuida.position);
            
            // Voy regenerando mi salud mientras huyo hasta dejar de cumplir el criterio
            if (_enemyHealth != null) _enemyHealth.RegenerateHealth(0.4f * Time.deltaTime);

            _isMoving = true;
            UpdateThrustPS();
            return; // Salgo del Update para no poder salir de walk_away hasta curarme
        }
        else if (_animator != null)
        {
            _animator.SetBool("isWalkingAway", false);
        }

        // 3. COMPORTAMIENTO NORMAL (Estados: idle, walk_to_player, interact_player)
        // Calculo la distancia real que me separa del jugador
        float distancia = Vector3.Distance(transform.position, _player.transform.position);

        if (distancia <= _umbralInteraccion)
        {
            // Estoy muy cerca: me detengo, miro al jugador y activo interact_player
            _navMeshAgent.isStopped = true;
            transform.LookAt(new Vector3(_player.transform.position.x, transform.position.y, _player.transform.position.z));
            transform.Rotate(0, 180, 0);
            
            if (_animator != null)
            {
                _animator.SetBool("isInteracting", true);
                _animator.SetBool("isWalking", false);
            }
        }
        else if (distancia <= _umbralDeteccion)
        {
            // El jugador esta dentro de mi rango: lo persigo y activo walk_to_player
            _navMeshAgent.isStopped = false;
            _navMeshAgent.SetDestination(_player.transform.position);
            transform.LookAt(new Vector3(_player.transform.position.x, transform.position.y, _player.transform.position.z));
            transform.Rotate(0, 180, 0);

            if (_animator != null)
            {
                _animator.SetBool("isWalking", true);
                _animator.SetBool("isInteracting", false);
            }
        }
        else
        {
            // El jugador esta lejos: me quedo quieto en mi estado inicial idle
            _navMeshAgent.isStopped = true;

            if (_animator != null)
            {
                _animator.SetBool("isWalking", false);
                _animator.SetBool("isInteracting", false);
            }
        }

        _isMoving = _navMeshAgent.velocity.sqrMagnitude > 0.01f;
        UpdateThrustPS();
    }

    private void UpdateThrustPS()
    {
        if (_thrustPS == null) return;
        if (!_isMoving) _thrustPS.Stop();
        else if (!_thrustPS.isPlaying) _thrustPS.Play();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (_enemyExplosionVFX != null)
            {
                Instantiate(_enemyExplosionVFX, transform.position, Quaternion.identity);
            }
            Destroy(this.gameObject);
        }
    }

    IEnumerator FireRoutine()
    {
        while(_player)
        {
            yield return new WaitForSeconds(_fireRate);
            
            float distancia = Vector3.Distance(transform.position, _player.transform.position);
            // Solo dispara si esta en rango de deteccion y no esta huyendo
            if (!_isFleeing && distancia <= _umbralDeteccion && _rocketPrefab != null && _rocketSpawnPoint != null)
            {
                GameObject proyectilObj = Instantiate(_rocketPrefab, _rocketSpawnPoint.position, Quaternion.identity);
                // Apunta directo al centro del cuerpo del jugador (1 metro por encima de sus pies)
                Vector3 objetivoPecho = _player.transform.position + Vector3.up * 1.0f;
                proyectilObj.transform.LookAt(objetivoPecho);
            }
        }
    }

}
