using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class GuardPatrol : MonoBehaviour
{
    private enum GuardState { Patrol, Chase }

    [Header("Patrouille")]
    [SerializeField] private List<Transform> targets;
    [SerializeField] private float patrolSpeed = 3.5f;

    [Header("Vision (Lampe torche)")]
    [SerializeField] private Transform player;
    [SerializeField] private float viewDistance = 8f;
    [SerializeField] private float viewAngle = 60f;

    [Header("Poursuite")]
    [SerializeField] private float chaseSpeed = 5.5f;
    [SerializeField] private float loseSightDuration = 3f;
    [SerializeField] private float maxChaseDistance = 14f;
    [SerializeField] private float catchDistance = 1.2f;

    private NavMeshAgent agent;
    private GameOverController gameOverController;
    private GuardState currentState = GuardState.Patrol;
    private int index = 0;
    private float loseSightTimer = 0f;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        gameOverController = FindAnyObjectByType<GameOverController>();

        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindGameObjectWithTag("Player");
            if (foundPlayer != null) player = foundPlayer.transform;
        }
        StartPatrol();
    }

    private void Update()
    {
        switch (currentState)
        {
            case GuardState.Patrol:
                UpdatePatrol();
                if (CanSeePlayer())
                {
                    StartChase();
                }
                break;

            case GuardState.Chase:
                UpdateChase();
                break;
        }
    }

    private void StartPatrol()
    {
        currentState = GuardState.Patrol;
        agent.speed = patrolSpeed;

        if (targets != null && targets.Count > 0)
        {
            agent.SetDestination(targets[index].position);
        }
    }

    private void UpdatePatrol()
    {
        if (targets == null || targets.Count == 0) return;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            index = (index + 1) % targets.Count;
            agent.SetDestination(targets[index].position);
        }
    }

    private void StartChase()
    {
        currentState = GuardState.Chase;
        agent.speed = chaseSpeed;
        loseSightTimer = 0f;
    }

    private void UpdateChase()
    {
        if (player == null)
        {
            StartPatrol();
            return;
        }

        // Met à jour la destination vers la position actuelle du joueur
        agent.SetDestination(player.position);

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // Attrape le joueur si le garde est suffisamment proche
        if (distanceToPlayer <= catchDistance)
        {
            if (gameOverController != null)
            {
                gameOverController.TriggerGameOver();
            }
            return;
        }

        if (CanSeePlayer())
        {
            loseSightTimer = 0f;
        }
        else
        {
            loseSightTimer += Time.deltaTime;
        }

        // Abandonne la poursuite si le joueur est perdu depuis trop longtemps ou trop loin
        if (loseSightTimer >= loseSightDuration || distanceToPlayer > maxChaseDistance)
        {
            StartPatrol();
        }
    }

    private bool CanSeePlayer()
    {
        if (player == null) return false;

        Vector3 eyeOrigin = transform.position + Vector3.up * 1.2f;
        Vector3 playerTarget = player.position + Vector3.up * 0.5f;
        Vector3 dirToPlayer = (playerTarget - eyeOrigin).normalized;
        float distanceToPlayer = Vector3.Distance(eyeOrigin, playerTarget);

        // 1. Vérification de la portée
        if (distanceToPlayer > viewDistance) return false;

        // 2. Vérification de l'angle du cône (moitié de l'angle total de chaque côté)
        if (Vector3.Angle(transform.forward, dirToPlayer) > viewAngle * 0.5f) return false;

        // 3. Vérification de ligne de vue (un mur bloque le rayon)
        if (Physics.Raycast(eyeOrigin, dirToPlayer, out RaycastHit hit, distanceToPlayer))
        {
            if (hit.transform == player || hit.transform.IsChildOf(player))
            {
                return true;
            }
        }

        return false;
    }

    // Affiche le cône de détection en jaune dans la vue Scene quand le Guard est sélectionné
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 origin = transform.position + Vector3.up * 1.2f;
        Vector3 leftLimit = Quaternion.Euler(0, -viewAngle * 0.5f, 0) * transform.forward;
        Vector3 rightLimit = Quaternion.Euler(0, viewAngle * 0.5f, 0) * transform.forward;

        Gizmos.DrawRay(origin, leftLimit * viewDistance);
        Gizmos.DrawRay(origin, rightLimit * viewDistance);
    }
}