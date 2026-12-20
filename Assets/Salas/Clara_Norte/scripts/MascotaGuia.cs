using UnityEngine;
using UnityEngine.AI;

public class MascotaGuia : MonoBehaviour
{
    [Header("Referencias")]
    public Transform objetivoCastillo; // Arrastra aquí el castillo abierto de este Hub
    public float distanciaDeteccion = 14f;
    public float distanciaInteraccion = 5f;
    public float vidaParaHuir = 30f; // Criterio simple para walk_away (o déjalo fijo si es guía)

    private NavMeshAgent agent;
    private Animator anim;
    private Transform player;
    private bool enSalto;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null || agent == null || anim == null) return;

        if (!agent.isOnNavMesh) return;

        float distPlayer = Vector3.Distance(transform.position, player.position);

        // Si el jugador está cerca, guía hacia el castillo (walk_away = irse al objetivo)
        if (objetivoCastillo != null && distPlayer <= distanciaInteraccion)
        {
            agent.SetDestination(objetivoCastillo.position);
            anim.SetBool("walk_away", false);
            anim.SetBool("walk_to_player", false);
            anim.SetBool("interact_player", true);
            return;
        }


        if (distPlayer <= distanciaDeteccion)
        {
            agent.SetDestination(player.position);
            anim.SetBool("walk_to_player", false);
            anim.SetBool("interact_player", false);
            anim.SetBool("walk_away", true);
        }
        else
        {
            agent.SetDestination(player.position);
            anim.SetBool("walk_to_player", true);
            anim.SetBool("interact_player", false);
            anim.SetBool("walk_away", false);
        }
    }
}