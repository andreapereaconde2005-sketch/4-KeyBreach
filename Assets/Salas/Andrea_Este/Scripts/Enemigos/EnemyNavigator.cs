using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using StarterAssets;

public class EnemyNavigator : MonoBehaviour
{
    // VARIABLES ORIGINALES
    private NavMeshAgent _navMeshAgent;
    private ThirdPersonController _player;

    [Header("Configuracion del Proyectil")]
    [SerializeField] private float _fireRate = 2.0f;
    [SerializeField] private GameObject _rocketPrefab;
    [SerializeField] private Transform _rocketSpawnPoint;

    [Header("Efectos Visuales")]
    [SerializeField] private GameObject _enemyExplosionVFX;
    [SerializeField] private ParticleSystem _thrustPS;

    [Header("Practica 2.3 - Animaciones y Distancias")]
    private Animator _animator;
    private EnemyHealth _enemyHealth;
    [SerializeField] private float _umbralDeteccion = 14f;
    [SerializeField] private float _umbralInteraccion = 5f;
    [SerializeField] private Transform _puntoNidoHuida;

    // CAMBIO: velocidades y giro
    [Header("Movimiento")]
    [SerializeField] private float _velocidadPersecucion = 3.5f; // Velocidad al perseguir al jugador
    [SerializeField] private float _velocidadHuida = 7f;         // Velocidad al huir al nido
    [SerializeField] private float _velocidadGiro = 10f;         // Lo rapido que se gira

    private bool _isMoving = false;
    private bool _isFleeing = false;
    private bool _isInAir = false; // true mientras hace un salto (NavMeshLink)

    void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
        _enemyHealth = GetComponent<EnemyHealth>();

        // CAMBIO: el giro lo controlo yo desde el codigo, no el NavMeshAgent
        _navMeshAgent.updateRotation = false;
    }

    void Start()
    {
        _player = FindAnyObjectByType<ThirdPersonController>();
        StartCoroutine(FireRoutine());
    }

    void Update()
    {
        if (!_player) return;

        // 1. GESTION DEL SALTO Y CAIDA (Estados: jump, in_air, land)
        bool tocandoSuelo = _navMeshAgent.isOnNavMesh && !_navMeshAgent.isOnOffMeshLink;

        if (_navMeshAgent.isOnOffMeshLink && !_isInAir)
        {
            _isInAir = true;
            if (_animator != null) _animator.SetTrigger("Jump");
        }
        else if (tocandoSuelo && _isInAir)
        {
            _isInAir = false;
        }

        // CAMBIO: "cayendo" = en el aire SIN haber empezado un salto
        // Asi Any State -> in_air no interrumpe la animacion de jump
        bool cayendo = !tocandoSuelo && !_isInAir;

        if (_animator != null)
        {
            _animator.SetBool("isGrounded", tocandoSuelo);
            _animator.SetBool("isFalling", cayendo);
        }

        // 2. CRITERIO DE HUIDA (Estado: walk_away)
        // CAMBIO: si mi vida baja del 33%, huyo; no salgo de la huida hasta regenerarme al 75%
        if (_enemyHealth != null)
        {
            float porcentajeVida = _enemyHealth.GetHealthPercentage();
            if (porcentajeVida < 0.40f) //con dos disparos ya entro en huida (con 33% no funciona)
            {
                _isFleeing = true;
            }
            else if (_isFleeing && porcentajeVida >= 0.75f)
            {
                _isFleeing = false;
            }
        }

        if (_isFleeing)
        {
            if (_animator != null)
            {
                _animator.SetBool("isWalkingAway", true);
                _animator.SetBool("isWalking", false);
                _animator.SetBool("isInteracting", false);
            }

            _navMeshAgent.isStopped = false;
            _navMeshAgent.speed = _velocidadHuida; // CAMBIO: huye corriendo
            if (_puntoNidoHuida != null) _navMeshAgent.SetDestination(_puntoNidoHuida.position);

            // CAMBIO: mira hacia donde corre (antes corria de espaldas)
            if (_navMeshAgent.velocity.sqrMagnitude > 0.01f)
            {
                MirarHacia(transform.position + _navMeshAgent.velocity);
            }

            if (_enemyHealth != null) _enemyHealth.RegenerateHealth(0.4f * Time.deltaTime);

            _isMoving = true;
            UpdateThrustPS();
            return; // No puedo salir de walk_away hasta curarme
        }
        else if (_animator != null)
        {
            _animator.SetBool("isWalkingAway", false);
        }

        // 3. COMPORTAMIENTO NORMAL (Estados: idle, walk_to_player, interact_player)
        float distancia = Vector3.Distance(transform.position, _player.transform.position);

        if (distancia <= _umbralInteraccion)
        {
            // Muy cerca: me paro, miro al jugador y ataco (interact_player)
            _navMeshAgent.isStopped = true;
            MirarHacia(_player.transform.position); // CAMBIO

            if (_animator != null)
            {
                _animator.SetBool("isInteracting", true);
                _animator.SetBool("isWalking", false);
            }
        }
        else if (distancia <= _umbralDeteccion)
        {
            // En rango: lo persigo (walk_to_player)
            _navMeshAgent.isStopped = false;
            _navMeshAgent.speed = _velocidadPersecucion; // CAMBIO
            _navMeshAgent.SetDestination(_player.transform.position);
            MirarHacia(_player.transform.position); // CAMBIO

            if (_animator != null)
            {
                _animator.SetBool("isWalking", true);
                _animator.SetBool("isInteracting", false);
            }
        }
        else
        {
            // Lejos: idle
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

    // CAMBIO: gira la arana suavemente hacia un punto.
    // El modelo de la arana mira hacia atras (por eso antes habia un Rotate de 180),
    // asi que usamos la direccion invertida.
    private void MirarHacia(Vector3 objetivo)
    {
        Vector3 direccion = objetivo - transform.position;
        direccion.y = 0f;
        if (direccion.sqrMagnitude < 0.001f) return;

        Quaternion rotacionObjetivo = Quaternion.LookRotation(-direccion);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, _velocidadGiro * Time.deltaTime);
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
        while (_player)
        {
            yield return new WaitForSeconds(_fireRate);

            float distancia = Vector3.Distance(transform.position, _player.transform.position);
            if (!_isFleeing && distancia <= _umbralDeteccion && _rocketPrefab != null && _rocketSpawnPoint != null)
            {
                GameObject proyectilObj = Instantiate(_rocketPrefab, _rocketSpawnPoint.position, Quaternion.identity);
                Vector3 objetivoPecho = _player.transform.position + Vector3.up * 1.0f;
                proyectilObj.transform.LookAt(objetivoPecho);
            }
        }
    }
}