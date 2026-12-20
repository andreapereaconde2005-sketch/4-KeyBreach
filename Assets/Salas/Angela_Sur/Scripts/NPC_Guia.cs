using UnityEngine;
using UnityEngine.AI;

public class NPC_Guia : MonoBehaviour
{
    public enum EstadoNPC { idle, walk_to_player, interact_player, walk_away }
    public EstadoNPC estadoActual = EstadoNPC.idle;

    [Header("Referencias")]
    public Transform player;
    public Animator animator;
    public GameObject bocadilloUI;
    private NavMeshAgent agent;
    private Vector3 puntoInicial;

    [Header("Umbrales de Distancia")]
    public float umbralDeteccion = 10f;
    public float umbralInteraccion = 3f;
    public float distanciaLlegadaCasa = 0.5f;

    [Header("Criterio de walk_away")]
    public KeyCode teclaDespedida = KeyCode.E;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (player == null) player = GameObject.FindGameObjectWithTag("Player").transform;

        puntoInicial = transform.position;
        if (bocadilloUI != null) bocadilloUI.SetActive(false);

        CambiarEstado(EstadoNPC.idle);
    }

    void Update()
    {
        if (player == null) return;

        float distancia = Vector3.Distance(transform.position, player.position);

        // Pulsar E activa walk_away desde CUALQUIER estado
        if (Input.GetKeyDown(teclaDespedida) && estadoActual != EstadoNPC.walk_away)
        {
            CambiarEstado(EstadoNPC.walk_away);
        }

        switch (estadoActual)
        {
            case EstadoNPC.idle:
                if (distancia < umbralInteraccion) CambiarEstado(EstadoNPC.interact_player);
                else if (distancia < umbralDeteccion) CambiarEstado(EstadoNPC.walk_to_player);
                break;

            case EstadoNPC.walk_to_player:
                if (agent != null && agent.isOnNavMesh)
                {
                    agent.isStopped = false;
                    agent.SetDestination(player.position);
                }
                if (distancia < umbralInteraccion) CambiarEstado(EstadoNPC.interact_player);
                break;

            case EstadoNPC.interact_player:
                Vector3 dir = (player.position - transform.position).normalized;
                dir.y = 0;
                if (dir != Vector3.zero)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 5f);

                if (distancia >= umbralInteraccion) CambiarEstado(EstadoNPC.walk_to_player);
                break;

            case EstadoNPC.walk_away:
                if (agent != null && agent.isOnNavMesh)
                {
                    agent.isStopped = false;
                    agent.SetDestination(puntoInicial);
                }
                if (Vector3.Distance(transform.position, puntoInicial) <= distanciaLlegadaCasa)
                    CambiarEstado(EstadoNPC.idle);
                break;
        }

        // El bocadillo mira siempre a tu cámara
        if (bocadilloUI != null && bocadilloUI.activeSelf && Camera.main != null)
        {
            bocadilloUI.transform.LookAt(Camera.main.transform);
            bocadilloUI.transform.Rotate(0, 180, 0);
        }
    }

    void CambiarEstado(EstadoNPC nuevoEstado)
    {
        estadoActual = nuevoEstado;

        animator.SetBool("isWalking", false);
        animator.SetBool("isInteracting", false);
        animator.SetBool("isWalkingAway", false);
        if (bocadilloUI != null) bocadilloUI.SetActive(false);

        switch (estadoActual)
        {
            case EstadoNPC.idle:
                if (agent != null && agent.isOnNavMesh) agent.isStopped = true;
                break;
            case EstadoNPC.walk_to_player:
                animator.SetBool("isWalking", true);
                break;
            case EstadoNPC.interact_player:
                if (agent != null && agent.isOnNavMesh) agent.isStopped = true;
                animator.SetBool("isInteracting", true);
                if (bocadilloUI != null) bocadilloUI.SetActive(true);
                break;
            case EstadoNPC.walk_away:
                animator.SetBool("isWalkingAway", true);
                break;
        }
    }
}