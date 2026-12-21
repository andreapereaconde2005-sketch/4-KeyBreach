using UnityEngine;
using System.Collections;
using StarterAssets;

public class EnemyNavigatorEye : MonoBehaviour
{
    UnityEngine.AI.NavMeshAgent _navMeshAgent;
    Animator _animator;
    StarterAssetsInputs _playerInputs;
    Transform _playerTransform;

    public float _fireRate = 2f;
    public float _winkDelay = 0.15f;
    public float _aimHeightOffset = 1.0f;
    public float _projectileSpeed = 20f;
    public GameObject _rocketPrefab;
    public Transform _rocketSpawnPoint;

    void Awake()
    {
        _navMeshAgent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        _animator = GetComponent<Animator>();
    }

    void Start()
    {
        _playerInputs = FindAnyObjectByType<StarterAssetsInputs>();
        if (_playerInputs != null)
        {
            _playerTransform = _playerInputs.transform;
            if (_navMeshAgent != null && _navMeshAgent.isOnNavMesh)
            {
                _navMeshAgent.SetDestination(_playerTransform.position);
            }
        }
        StartCoroutine(FireRoutine());
    }

    void Update()
    {
        if (_playerTransform == null)
            return;

        if (_navMeshAgent != null && _navMeshAgent.isOnNavMesh)
        {
            _navMeshAgent.SetDestination(_playerTransform.position);
        }

        transform.LookAt(new Vector3(
            _playerTransform.position.x,
            transform.position.y,
            _playerTransform.position.z
        ));
    }

    IEnumerator FireRoutine()
    {
        while (_playerTransform != null)
        {
            yield return new WaitForSeconds(_fireRate);

            if (_playerTransform == null) yield break;

            if (_animator != null)
            {
                _animator.Play("ojo_guiño", 0, 0f);
            }

            yield return new WaitForSeconds(_winkDelay);

            if (_playerTransform == null || _rocketPrefab == null || _rocketSpawnPoint == null) continue;

            Vector3 targetPos = _playerTransform.position + Vector3.up * _aimHeightOffset;
            Vector3 dir = (targetPos - _rocketSpawnPoint.position).normalized;
            if (dir.sqrMagnitude < 0.0001f)
                dir = transform.forward;

            Quaternion aimRot = Quaternion.LookRotation(dir);
            GameObject ball = Instantiate(_rocketPrefab, _rocketSpawnPoint.position, aimRot);

            Rigidbody rb = ball.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.useGravity = false;
                rb.linearVelocity = aimRot * Vector3.forward * _projectileSpeed;
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Wall"))
        {
            Destroy(this.gameObject);
        }
    }
}