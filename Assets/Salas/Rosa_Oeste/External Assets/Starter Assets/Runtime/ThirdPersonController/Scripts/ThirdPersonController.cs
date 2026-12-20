using UnityEngine;
using Unity.Cinemachine; //Para cambiar camara cuando apuntamos
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/* Nota: las animaciones se llaman desde el controlador tanto para el personaje como para la capsula comprobando si animator es null
 */

namespace StarterAssets
{
    [RequireComponent(typeof(CharacterController))]
#if ENABLE_INPUT_SYSTEM
    [RequireComponent(typeof(PlayerInput))]
#endif
    public class ThirdPersonController : MonoBehaviour
    {
        [Header("Player")]
        [Tooltip("Move speed of the character in m/s")]
        public float MoveSpeed = 2.0f;

        [Tooltip("Sprint speed of the character in m/s")]
        public float SprintSpeed = 5.335f;

        [Tooltip("How fast the character turns to face movement direction")]
        [Range(0.0f, 0.3f)]
        public float RotationSmoothTime = 0.12f;

        [Tooltip("Acceleration and deceleration")]
        public float SpeedChangeRate = 10.0f;

        public AudioClip LandingAudioClip;
        public AudioClip[] FootstepAudioClips;
        [Range(0, 1)] public float FootstepAudioVolume = 0.5f;

        [Space(10)]
        [Tooltip("The height the player can jump")]
        public float JumpHeight = 1.2f;

        [Tooltip("The character uses its own gravity value. The engine default is -9.81f")]
        public float Gravity = -15.0f;

        [Space(10)]
        [Tooltip("Time required to pass before being able to jump again. Set to 0f to instantly jump again")]
        public float JumpTimeout = 0.50f;

        [Tooltip("Time required to pass before entering the fall state. Useful for walking down stairs")]
        public float FallTimeout = 0.15f;

        [Header("Player Grounded")]
        [Tooltip("If the character is grounded or not. Not part of the CharacterController built in grounded check")]
        public bool Grounded = true;

        [Tooltip("Useful for rough ground")]
        public float GroundedOffset = -0.14f;

        [Tooltip("The radius of the grounded check. Should match the radius of the CharacterController")]
        public float GroundedRadius = 0.28f;

        [Tooltip("What layers the character uses as ground")]
        public LayerMask GroundLayers;

        [Header("Cinemachine")]
        [Tooltip("The follow target set in the Cinemachine Virtual Camera that the camera will follow")]
        public GameObject CinemachineCameraTarget;

        [Tooltip("How far in degrees can you move the camera up")]
        public float TopClamp = 70.0f;

        [Tooltip("How far in degrees can you move the camera down")]
        public float BottomClamp = -30.0f;

        [Tooltip("Additional degress to override the camera. Useful for fine tuning camera position when locked")]
        public float CameraAngleOverride = 0.0f;

        [Tooltip("For locking the camera position on all axis")]
        public bool LockCameraPosition = false;

        [Header("Configuracion de Raton y Ataque")]
        [SerializeField] private LayerMask _clickableLayers; // que capas detecta el rayo de apuntado
        [SerializeField] private GameObject _rocketPrefab;   // prefab del proyectil
        [SerializeField] private Transform _fireStartPos;    // punto de salida en el arma o mano
        private Vector2 _mousePos;                           // posicion 2D del cursor en pantalla
        private RaycastHit _hitMouse;                        // datos del impacto del rayo
        private Vector3 _lookAtPos;                          // punto 3D hacia donde apunta el jugador
        private bool _hasLookAtPos;                          // evita apuntar a (0,0,0) antes del primer raycast
        private bool _isAttack;                              // disparo pendiente
        private bool _isAiming;                              // Variable para saber si esta apuntando (pulsando botón derecho del ratón)
        public bool IsAiming => _isAiming;                   // El NPC lo consulta para saber si le estamos apuntando

        public float _timeBetweenFire;                       //Tiempo entre disparos (cadencia de fuego)
        private float _timeLastFire;                         //Instante en el que se disparo la ultima bala (privado porque el jugador no debe de poder modificarlo)

        // cinemachine
        private float _cinemachineTargetYaw;
        private float _cinemachineTargetPitch;
        //Dos camaras, una para cuando camina normal y otra para cuando apunta
        [SerializeField] private CinemachineCamera normalCamera;
        [SerializeField] private CinemachineCamera aimCamera;

        [SerializeField] [Range(0.1f, 3f)] private float _lookSensitivity = 0.5f; //Variable para controlar la sesibilidad del raton (lo rapido que se mueve la camara)

        // jugador
        private float _speed;
        private float _animationBlend;
        private float _targetRotation = 0.0f;
        private float _rotationVelocity;
        private float _verticalVelocity;
        private float _terminalVelocity = -53.0f;

        // temporizadores con deltatime
        private float _jumpTimeoutDelta;
        private float _fallTimeoutDelta;

        // IDs de animacion
        private int _animIDSpeed;
        private int _animIDGrounded;
        private int _animIDJump;
        private int _animIDFreeFall;
        private int _animIDMotionSpeed;
        private int _animIDAiming; //Para que el jugador haga la animacion de apuntar
        [SerializeField] private float _aimYawOffset = 200f; //Controlar rotacion del cuerpo al hacer la animacion

#if ENABLE_INPUT_SYSTEM
        private PlayerInput _playerInput;
#endif
        private Animator _animator;
        private CharacterController _controller;
        private StarterAssetsInputs _input;
        private GameObject _mainCamera;

        private const float _threshold = 0.01f;

        private bool _hasAnimator;

        private bool IsCurrentDeviceMouse
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                return _playerInput.currentControlScheme == "KeyboardMouse";
#else
                return false;
#endif
            }
        }

        private void Awake()
        {
            // obtener referencia a la camara principal
            if (_mainCamera == null)
            {
                _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
            }
        }

        private void Start()
        {
            _cinemachineTargetYaw = CinemachineCameraTarget.transform.rotation.eulerAngles.y;

            _hasAnimator = TryGetComponent(out _animator);
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<StarterAssetsInputs>();
#if ENABLE_INPUT_SYSTEM
            _playerInput = GetComponent<PlayerInput>();
#else
            Debug.LogError("Starter Assets package is missing dependencies. Please use Tools/Starter Assets/Reinstall Dependencies to fix it");
#endif

            AssignAnimationIDs();

            // reiniciar los temporizadores al iniciar
            _jumpTimeoutDelta = JumpTimeout;
            _fallTimeoutDelta = FallTimeout;
        }

        private void Update()
        {
            _hasAnimator = TryGetComponent(out _animator);

            JumpAndGravity();
            GroundedCheck();

            //Actualizar el punto al que apunta el centro de la camara
            UpdateMousePosInWorld();

            //Movimiento normal
            Move();
           
           //Apuntamos al objetivo
            if(_isAiming)
            {
                AimRotation();
            }

            //Disparamos al objetivo (la cadencia de disparo dependera de lo que indiquemos en Unity)
            if (_isAttack && (Time.time - _timeLastFire) >= _timeBetweenFire)
            {
                Fire();
                _timeLastFire = Time.time; //Actualizamos valor de ultimo disparo
            }

            //NOTA: es importante mantener el orden en el metodo Update(): primero apuntar y luego disparar
            
        }

        private void LateUpdate()
        {
            CameraRotation();
        }

        private void AssignAnimationIDs()
        {
            _animIDSpeed = Animator.StringToHash("Speed");
            _animIDGrounded = Animator.StringToHash("Grounded");
            _animIDJump = Animator.StringToHash("Jump");
            _animIDFreeFall = Animator.StringToHash("FreeFall");
            _animIDMotionSpeed = Animator.StringToHash("MotionSpeed");
            _animIDAiming = Animator.StringToHash("Aiming"); //Para animacion de apuntar
        }

        private void GroundedCheck()
        {
            // definir posicion de la esfera con desplazamiento
            Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - GroundedOffset,
                transform.position.z);
            Grounded = Physics.CheckSphere(spherePosition, GroundedRadius, GroundLayers,
                QueryTriggerInteraction.Ignore);

            // actualizar animator si se usa personaje
            if (_hasAnimator)
            {
                _animator.SetBool(_animIDGrounded, Grounded);
            }
        }

        private void CameraRotation()
        {
            // si hay entrada y la posicion de la camara no esta fija
            if (_input.look.sqrMagnitude >= _threshold && !LockCameraPosition)
            {
                // no multiplicar la entrada del raton por Time.deltaTime
                float deltaTimeMultiplier = _input.lookFromTouch ? Time.deltaTime : 1.0f;

                _cinemachineTargetYaw += _input.look.x * deltaTimeMultiplier * _lookSensitivity; //Multiplicamos por lookSensitivity para controlar lo rápido que se mueve la cámara
                _cinemachineTargetPitch += _input.look.y * deltaTimeMultiplier * _lookSensitivity;
            }

            // limitar las rotaciones para acotar los valores a 360 grados
            _cinemachineTargetYaw = ClampAngle(_cinemachineTargetYaw, float.MinValue, float.MaxValue);
            _cinemachineTargetPitch = ClampAngle(_cinemachineTargetPitch, BottomClamp, TopClamp);

            // Cinemachine seguira este objetivo
            CinemachineCameraTarget.transform.rotation = Quaternion.Euler(_cinemachineTargetPitch + CameraAngleOverride,
                _cinemachineTargetYaw, 0.0f);
        }

        private void Move()
        {
            // definir velocidad objetivo segun velocidad normal, esprint y si se pulsa esprintar
            float targetSpeed = _input.sprint ? SprintSpeed : MoveSpeed;

            // aceleracion y desaceleracion simples pensadas para quitar, reemplazar o iterar facil

            // nota: el operador == de Vector2 usa aproximacion, evita errores de coma flotante y cuesta menos que magnitude
            // si no hay entrada, poner la velocidad objetivo en 0
            if (_input.move == Vector2.zero) targetSpeed = 0.0f;

            // referencia a la velocidad horizontal actual del jugador
            float currentHorizontalSpeed = new Vector3(_controller.velocity.x, 0.0f, _controller.velocity.z).magnitude;

            float speedOffset = 0.1f;
            float inputMagnitude = _input.analogMovement ? _input.move.magnitude : 1f;

            // acelerar o desacelerar hacia la velocidad objetivo
            if (currentHorizontalSpeed < targetSpeed - speedOffset ||
                currentHorizontalSpeed > targetSpeed + speedOffset)
            {
                // crea una curva en lugar de un cambio lineal para una velocidad mas organica
                // nota: T en Lerp va limitado, asi que no hace falta limitar la velocidad
                _speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed * inputMagnitude,
                    Time.deltaTime * SpeedChangeRate);

                // redondear la velocidad a 3 decimales
                _speed = Mathf.Round(_speed * 1000f) / 1000f;
            }
            else
            {
                _speed = targetSpeed;
            }

            _animationBlend = Mathf.Lerp(_animationBlend, targetSpeed, Time.deltaTime * SpeedChangeRate);
            if (_animationBlend < 0.01f) _animationBlend = 0f;

            // normalizar la direccion de entrada
            Vector3 inputDirection = new Vector3(_input.move.x, 0.0f, _input.move.y).normalized;

            // nota: el operador != de Vector2 usa aproximacion, evita errores de coma flotante y cuesta menos que magnitude
            // si hay entrada de movimiento, rotar al jugador cuando se mueve
            if (_input.move != Vector2.zero && !_isAiming)
            {
                _targetRotation = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg +
                                _mainCamera.transform.eulerAngles.y;

                /*float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y, _targetRotation, ref _rotationVelocity,
                    RotationSmoothTime);

                transform.rotation = Quaternion.Euler(0.0f, rotation, 0.0f);*/ //SUSTITUIDO POR LO DE ABAJO
                
                //Solo giramos el cuerpo hacia donde andamos si NO estamos apuntando 
                //(Al apuntar, el giro lo controla AinRotarion)
                if(!_isAiming)
                {
                    float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y, _targetRotation, ref _rotationVelocity,
                    RotationSmoothTime);

                    transform.rotation = Quaternion.Euler(0.0f, rotation, 0.0f);
                }
            }

            Vector3 targetDirection = Quaternion.Euler(0.0f, _targetRotation, 0.0f) * Vector3.forward;

            // mover al jugador
            _controller.Move(targetDirection.normalized * (_speed * Time.deltaTime) +
                             new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);

            // actualizar animator si se usa personaje
            if (_hasAnimator)
            {
                _animator.SetFloat(_animIDSpeed, _animationBlend);
                _animator.SetFloat(_animIDMotionSpeed, inputMagnitude);
            }
        }

        private void JumpAndGravity()
        {
            if (Grounded)
            {
                // reiniciar el temporizador de espera de caida
                _fallTimeoutDelta = FallTimeout;

                // actualizar animator si se usa personaje
                if (_hasAnimator)
                {
                    _animator.SetBool(_animIDJump, false);
                    _animator.SetBool(_animIDFreeFall, false);
                }

                // evitar que la velocidad baje sin limite al tocar el suelo
                if (_verticalVelocity < 0.0f)
                {
                    _verticalVelocity = -2f;
                }

                // salto
                if (_input.jump && _jumpTimeoutDelta <= 0.0f)
                {
                    // raiz cuadrada de H * -2 * G = velocidad necesaria para alcanzar la altura deseada
                    _verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);

                    // actualizar animator si se usa personaje
                    if (_hasAnimator)
                    {
                        _animator.SetBool(_animIDJump, true);
                    }
                }

                // espera de salto
                if (_jumpTimeoutDelta >= 0.0f)
                {
                    _jumpTimeoutDelta -= Time.deltaTime;
                }
            }
            else
            {
                // reiniciar el temporizador de espera de salto
                _jumpTimeoutDelta = JumpTimeout;

                // espera de caida
                if (_fallTimeoutDelta >= 0.0f)
                {
                    _fallTimeoutDelta -= Time.deltaTime;
                }
                else
                {
                    // actualizar animator si se usa personaje
                    if (_hasAnimator)
                    {
                        _animator.SetBool(_animIDFreeFall, true);
                    }
                }

                // si no toca el suelo, no saltar
                _input.jump = false;
            }

            // aplicar gravedad con el tiempo si supera la velocidad terminal (multiplicar por deltaTime dos veces acelera linealmente)
            if (_verticalVelocity > _terminalVelocity)
            {
                _verticalVelocity += Gravity * Time.deltaTime;
            }
        }

#if ENABLE_INPUT_SYSTEM

        //Metodo para apuntar
        public void OnAim(InputValue value)
        {
            _isAiming = value.isPressed; //Si se ha pulsado click derecho del ratón (apuntar), la variabe de apuntado se pone a true

            //Si se apunta, cambiamos prioridad de camara de apuntado
            if(_isAiming)
            {
                aimCamera.Priority = 15;
            }
            else
            {
                aimCamera.Priority = 5;
            }

            //Avisamos al animador de si estamos apuntando
            if(_hasAnimator)
            {
                _animator.SetBool(_animIDAiming, _isAiming);
            }
        
        }

        // accion Attack en el Input Actions del PlayerInput
        public void OnAttack(InputValue value)
        {
            
            if(value.isPressed)
            {
                _isAttack = true; //Si estamos pulsando click izquierdo, ponemos is_attack a true
            }
        }

        // accion MouseMove en el Input Actions del PlayerInput
        public void OnMouseMove(InputValue value)
        {
            _mousePos = value.Get<Vector2>();
            UpdateMousePosInWorld();
        }
#endif

        //Metodo para actualizar posicion del raton en el juego
        private void UpdateMousePosInWorld()
        {
            Camera cam = Camera.main;

            if (cam == null) return;

            //Obtener el centro de la pantalla
            Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);

            // Lanzar un rayo desde la camara
            Ray ray = cam.ScreenPointToRay(screenCenter); //Antes iba (aimScreenPosition)

            // Si detectamos un objeto, guardamos el punto de impacto
            if (Physics.Raycast(
                ray,
                out _hitMouse,
                1000f,
                _clickableLayers,
                QueryTriggerInteraction.Ignore))
            {
                _lookAtPos = _hitMouse.point;
            }
            else
            {
                // Si no detectamos nada, utilizamos un punto lejano del rayo
                _lookAtPos = ray.GetPoint(100f);
            }

            _hasLookAtPos = true;

        }

        //Metodo para disparar proyectiles
        private void Fire()
        {
            if (_rocketPrefab == null || _fireStartPos == null)
            {
                _isAttack = false;
                return;
            }

            if (!_hasLookAtPos)
            {
                _isAttack = false;
                return;
            }

            // Calcular direccion hacia el objetivo (punto de apuntado)
            Vector3 shotDirection = _lookAtPos - _fireStartPos.position;

            if (shotDirection.sqrMagnitude < 0.001f)
            {
                _isAttack = false;
                return;
            }

            // Calcular rotacion del disparo
            Quaternion shotRotation = Quaternion.LookRotation(shotDirection);

            // Orientar al personaje hacia donde dispara
            //transform.rotation = shotRotation;

            // Crear proyectil con la misma orientacion
            GameObject newProjectile = Instantiate(
                _rocketPrefab,
                _fireStartPos.position,
                shotRotation
            );

            // Un disparo por pulsacion
            _isAttack = false;
        }

        //METODO PARA APUNTAR CUANDO VAYAMOS A DISPARAR
        private void AimRotation()
        {
            if (!_hasLookAtPos) return;

            Vector3 directionToTarget = _lookAtPos - transform.position;
            directionToTarget.y = 0f; //El personaje solo gira horizontalmente

            if (directionToTarget.sqrMagnitude > 0.001f)
            {
                //Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
                Quaternion targetRotation = Quaternion.LookRotation(directionToTarget) * Quaternion.Euler(0f, _aimYawOffset, 0f); 

                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    Time.deltaTime * 10f
                );
            }
        }

        private static float ClampAngle(float lfAngle, float lfMin, float lfMax)
        {
            if (lfAngle < -360f) lfAngle += 360f;
            if (lfAngle > 360f) lfAngle -= 360f;
            return Mathf.Clamp(lfAngle, lfMin, lfMax);
        }

        private void OnDrawGizmosSelected()
        {
            Color transparentGreen = new Color(0.0f, 1.0f, 0.0f, 0.35f);
            Color transparentRed = new Color(1.0f, 0.0f, 0.0f, 0.35f);

            if (Grounded) Gizmos.color = transparentGreen;
            else Gizmos.color = transparentRed;

            // al seleccionar, dibujar un gizmo en la posicion y con el radio de deteccion de suelo
            Gizmos.DrawSphere(
                new Vector3(transform.position.x, transform.position.y - GroundedOffset, transform.position.z),
                GroundedRadius);

            if (_hasLookAtPos)
            {
                Gizmos.color = Color.cyan;
                if (_fireStartPos != null)
                {
                    Gizmos.DrawLine(_fireStartPos.position, _lookAtPos);
                }

                Gizmos.DrawWireSphere(_lookAtPos, 0.10f);
            }
        }

        private void OnFootstep(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorClipInfo.weight > 0.5f)
            {
                if (FootstepAudioClips.Length > 0)
                {
                    var index = Random.Range(0, FootstepAudioClips.Length);
                    AudioSource.PlayClipAtPoint(FootstepAudioClips[index], transform.TransformPoint(_controller.center), FootstepAudioVolume);
                }
            }
        }

        private void OnLand(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorClipInfo.weight > 0.5f)
            {
                AudioSource.PlayClipAtPoint(LandingAudioClip, transform.TransformPoint(_controller.center), FootstepAudioVolume);
            }
        }
    }
}