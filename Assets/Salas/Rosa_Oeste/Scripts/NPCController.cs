using UnityEngine;
using StarterAssets;

[RequireComponent(typeof(CharacterController))]
public class NPCController : MonoBehaviour
{
    // Estados de la lógica. Los números coinciden con el parámetro "State" del Animator
    public enum NPCState { Idle = 0, WalkToPlayer = 1, InteractPlayer = 2, WalkAway = 3 }

    [Header("Referencias")]
    [SerializeField] Transform _player;      // Arrastrar PlayerArmature
    [SerializeField] Transform _pointTarget; // NUEVO: la palmera a la que señala

    [Header("Umbrales de distancia")]
    [SerializeField] float _detectionDistance = 10f;  // umbral_detección
    [SerializeField] float _interactionDistance = 3f; // umbral_interacción

    [Header("Movimiento")]
    [SerializeField] float _walkSpeed = 1.5f;
    [SerializeField] float _walkAwaySpeed = 3.5f;
    [SerializeField] float _rotationSpeed = 8f;

    [Header("Salto y gravedad")]
    [SerializeField] float _jumpHeight = 1.2f;
    [SerializeField] float _gravity = -15f;
    [SerializeField] float _fallTimeout = 0.15f;

    private CharacterController _controller;
    private Animator _animator;
    private ThirdPersonController _playerController;

    private NPCState _state = NPCState.Idle; // El NPC comienza en idle
    private float _distanceToPlayer;
    private float _verticalVelocity;
    private bool _isJumping;
    private float _airTime;
    private bool _playerWasGrounded = true;
    private bool _hasTalked = false; // NUEVO: ya ha terminado de dar la pista

    private int _animIDState;
    private int _animIDJump;
    private int _animIDGrounded;
    private int _animIDFreeFall;

    void Start()
    {
        _controller = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();

        if (_player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null) _player = playerObject.transform;
        }

        if (_player != null)
        {
            _playerController = _player.GetComponent<ThirdPersonController>();
        }

        _animIDState = Animator.StringToHash("State");
        _animIDJump = Animator.StringToHash("Jump");
        _animIDGrounded = Animator.StringToHash("Grounded");
        _animIDFreeFall = Animator.StringToHash("FreeFall");
    }

    void Update()
    {
        if (_player == null) return;

        bool grounded = _controller.isGrounded;
        _distanceToPlayer = Vector3.Distance(transform.position, _player.position);

        CheckConversationFinished(); // NUEVO
        UpdateState();
        HandleJump(grounded);
        Move(grounded);
        UpdateAnimator(grounded);
    }

    // NUEVO: comprueba en el Animator si la animación de señalar ha terminado
    private void CheckConversationFinished()
    {
        if (_hasTalked || _state != NPCState.InteractPlayer) return;

        AnimatorStateInfo info = _animator.GetCurrentAnimatorStateInfo(0);

        // normalizedTime >= 1 significa que la animación ha llegado al final
        if (info.IsName("pointing") && info.normalizedTime >= 1f && !_animator.IsInTransition(0))
        {
            _hasTalked = true;
            Debug.Log("El NPC ha dado la pista y se va corriendo");
        }
    }

    // CRITERIO DE WALK_AWAY (NUEVO): ya ha dado la pista, o el jugador le apunta, estando cerca
    private bool WalkAwayCriterion()
    {
        bool playerIsAiming = _playerController != null && _playerController.IsAiming;
        return (_hasTalked || playerIsAiming) && _distanceToPlayer < _detectionDistance;
    }

    // MÁQUINA DE ESTADOS
    private void UpdateState()
    {
        // walk_away: se entra desde cualquier estado si se cumple el criterio
        if (WalkAwayCriterion())
        {
            _state = NPCState.WalkAway;
            return;
        }

        // Solo se sale de walk_away cuando el criterio deja de cumplirse
        if (_state == NPCState.WalkAway)
        {
            _state = NPCState.Idle;
        }

        switch (_state)
        {
            case NPCState.Idle:
                if (_distanceToPlayer < _interactionDistance) _state = NPCState.InteractPlayer;
                else if (_distanceToPlayer < _detectionDistance) _state = NPCState.WalkToPlayer;
                break;

            case NPCState.WalkToPlayer:
                if (_distanceToPlayer < _interactionDistance) _state = NPCState.InteractPlayer;
                else if (_distanceToPlayer >= _detectionDistance) _state = NPCState.Idle;
                break;

            case NPCState.InteractPlayer:
                // NUEVO: si te alejas a mitad de la conversación, vuelve a seguirte
                if (_distanceToPlayer >= _interactionDistance) _state = NPCState.WalkToPlayer;
                break;
        }
    }

    // SALTO: el NPC imita al jugador
    private void HandleJump(bool grounded)
    {
        if (_playerController == null) return;

        bool playerGrounded = _playerController.Grounded;
        bool playerJustJumped = _playerWasGrounded && !playerGrounded;
        _playerWasGrounded = playerGrounded;

        // NUEVO: solo salta estando quieto o andando (no corta la conversación ni la huida)
        bool canJump = grounded && !_isJumping
                    && (_state == NPCState.Idle || _state == NPCState.WalkToPlayer)
                    && _distanceToPlayer < _detectionDistance;

        if (playerJustJumped && canJump)
        {
            _verticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
            _isJumping = true;
            _animator.SetTrigger(_animIDJump);
        }

        if (_isJumping && grounded && _verticalVelocity <= 0f)
        {
            _isJumping = false;
        }
    }

    // MOVIMIENTO
    private void Move(bool grounded)
    {
        if (grounded && _verticalVelocity < 0f) _verticalVelocity = -2f;
        _verticalVelocity += _gravity * Time.deltaTime;

        Vector3 toPlayer = _player.position - transform.position;
        toPlayer.y = 0f;

        Vector3 moveDirection = Vector3.zero;
        float speed = 0f;

        if (_state == NPCState.WalkToPlayer)
        {
            moveDirection = toPlayer.normalized;
            speed = _walkSpeed;
        }
        else if (_state == NPCState.WalkAway)
        {
            moveDirection = -toPlayer.normalized;
            speed = _walkAwaySpeed;
        }

        // NUEVO: hacia dónde mira según lo que esté haciendo
        Vector3 lookDirection = moveDirection;
        if (_state == NPCState.InteractPlayer)
        {
            // Mientras señala mira a la palmera; mientras habla, al jugador
            bool isPointing = _animator.GetCurrentAnimatorStateInfo(0).IsName("pointing");

            if (isPointing && _pointTarget != null)
            {
                lookDirection = _pointTarget.position - transform.position;
                lookDirection.y = 0f;
            }
            else
            {
                lookDirection = toPlayer;
            }
        }

        if (lookDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
        }

        Vector3 motion = moveDirection * speed + Vector3.up * _verticalVelocity;
        _controller.Move(motion * Time.deltaTime);
    }

    // ANIMATOR
    private void UpdateAnimator(bool grounded)
    {
        _airTime = grounded ? 0f : _airTime + Time.deltaTime;
        bool freeFall = !_isJumping && _airTime > _fallTimeout;

        _animator.SetInteger(_animIDState, (int)_state);
        _animator.SetBool(_animIDGrounded, grounded);
        _animator.SetBool(_animIDFreeFall, freeFall);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _detectionDistance);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, _interactionDistance);
    }
}