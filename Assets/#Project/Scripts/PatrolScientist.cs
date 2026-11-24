using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MoveToTarget : MonoBehaviour
{
    [SerializeField] private List<Transform> targets = new List<Transform>();
    private int index = 0;
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // Sécurité : on vérifie qu'il y a bien au moins 1 point dans la liste
        if (targets.Count > 0)
        {
            agent.SetDestination(targets[index].position);
        }
    }

    void Update()
    {
        if (targets.Count == 0) return;

        // !agent.pathPending vérifie que Unity a fini de calculer le chemin
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            // Le modulo (%) permet de revenir automatiquement à 0 après le dernier point
            index = (index + 1) % targets.Count;
            agent.SetDestination(targets[index].position);
        }
    }
}