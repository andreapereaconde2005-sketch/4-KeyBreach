using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    [Header("Configuracion de Movimiento")]
    [SerializeField] private float speed;
    private Vector2 move;
    private float directionX;
    private float directionZ;

    [Header("Configuracion de Salto")]
    [SerializeField] private float thrustForce;
    private bool jump;
    private Rigidbody rb;

    [Header("Configuracion de Raton y Ataque")]
    [SerializeField] private LayerMask _clickableLayers; // Que capas detecta el raton (ej. la capa "suelo")
    [SerializeField] private GameObject _rocketPrefab;   // El molde (Prefab) del proyectil que vamos a disparar
    [SerializeField] private Transform _fireStartPos;    // El punto exacto (punta del arma) desde donde salen los disparos
    private Vector2 mousePos;                            // Posicion 2D del cursor en la pantalla
    private RaycastHit _hitMouse;                        // Guarda los datos del punto exacto donde choca el rayo del raton
    private Vector3 _lookAtPos;                          // Coordenadas 3D en el mundo hacia donde mirara y disparara el jugador
    private bool _isAttack;                             

    //Es un filtro de capas (Layers) que indica que objetos puede detectar el rayo del raton (normalmente solo el suelo), 
    // ignorando al propio jugador, los enemigos o los proyectiles para que el apuntado no falle.

    private bool isGrounded;
    private Animator anim; 

    void Start()
    {
        // Obtengo el Rigidbody del jugador para poder aplicarle fuerza al saltar
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>(); 
    }

    void Update() //cuidado con lo que ponemos aqui
    {

        if (jump)
        {
            Jump();
        }

        Move();

        if (_isAttack)
        {
            Fire(); // True o false si el boton esta pulsado o no.
        }
    }

    private void Move()
    {
        directionX = move.x;
        directionZ = move.y;
    
        // Uso Space.World para que el movimiento no se desvie cuando giro el personaje con el raton
        transform.Translate(new Vector3(directionX, 0, directionZ) * speed * Time.deltaTime, Space.World);

        if (anim != null)
        {
            anim.SetBool("isWalking", move.sqrMagnitude > 0.01f);
        }
    }

    private void Fire()
    {
        RocketMover newProjectile = Instantiate(_rocketPrefab, _fireStartPos.position, this.transform.rotation).GetComponent<RocketMover>();
        // Ajusto la altura Y a la del punto de disparo para que el proyectil no salga inclinado hacia el suelo
        Vector3 targetPos = new Vector3(_lookAtPos.x, _fireStartPos.position.y, _lookAtPos.z);
        newProjectile.transform.LookAt(targetPos);

        // Pongo _isAttack a false para disparar una sola vez por clic y no una rafaga infinita por frame
        _isAttack = false;
    }

    private void Jump()
    {
        Debug.Log("Jumping!");
        rb.AddForce(Vector3.up * thrustForce, ForceMode.Impulse);
        jump = false;
        isGrounded = false; // Marco que ya no toco el suelo hasta que vuelva a caer

        if (anim != null)
        {
            anim.SetTrigger("Jump");
        }
    }

    // Unity llama automaticamente a este metodo cuando pulso WASD o las flechas
    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    // Unity llama automaticamente a este metodo cuando pulso Espacio
    public void OnJump(InputValue value)
    {
        if(isGrounded)
        {
            jump = value.isPressed;
        }
    }

    //trigger del suelo para que salte SOLO si toca el suelo
    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.tag == "Suelo")
        {
            isGrounded = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject.tag == "Suelo")
        {
            isGrounded = false;
        }
    }

    // cuando pulse el boton correspondiente el codigo llega aqui (da igual de que tipo es el boton)
    public void OnAttack(InputValue value)
    {
        _isAttack = value.isPressed; // True o false si el boton esta pulsado o no.
    }

    public void OnMouseMove(InputValue value) // porque la accion la he llamado MouseMove
    {
        Vector2 input = value.Get<Vector2>();
        mousePos = input; // Guardo la posicion del mouse en coordenadas de pantalla en un Vector 2D
        UpdateMousePosInWorld(); // Tengo que convertir las coordenadas de pantalla (en 2D, X e Y), a coordenadas 3D (X, Y, Z) del mundo.
    }

    private void UpdateMousePosInWorld()
    {
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        
        //Con esta línea lanzo un rayo invisible desde la cámara a través del ratón con un alcance de 100 metros. Uso una máscara de capas para que 
        // solo choque con el suelo y me guardo en _hitMouse las coordenadas 3D exactas del impacto para que mi personaje mire hacia allí.
        
        if (Physics.Raycast(ray, out _hitMouse, 100, _clickableLayers)) // _clickableLayers es la mascara de la Layer que quiero considerar
        {
            _lookAtPos = new Vector3(_hitMouse.point.x, this.transform.position.y, _hitMouse.point.z); // esta es la posicion 3D que quiero guardar
            transform.LookAt(_lookAtPos);
        }
    }

     // Unity llama automaticamente a este metodo para dibujar ayudas visuales en la ventana Scene
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.aquamarine;
        if (_fireStartPos)
        {
            // Pinto una linea desde el punto de disparo hasta donde apunto con el raton
            Gizmos.DrawLine(_fireStartPos.position, _lookAtPos);
        }

        // Pinto una esfera en la posicion 3D del mundo donde detecto el raton
        Gizmos.DrawWireSphere(_lookAtPos, 0.10f);
    }



    // ray: no deja de ser una linea recta
    // camera tiene sus metodos tambien --> camera.main
    // al final el rayo no deja de ser una colision --> en vez de definir un collider que choca con un objeto yo programo un rayo
    // out: significa que es un parametro de salida
    // cambiar 1000 por 100 y funiona igual
    // _clickableLayers --> configurar mas arriba (SUELO POR EJEMPLO)
    // _hitMouse tendra el primer objeto que tenga ese tipo de colision --> el punto tridimensional del suelo que queremos
    // nuevamente haciendo esto, no se inclina el proyectil --> this.transform.position.y
}
