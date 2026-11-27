using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAi : MonoBehaviour
{
   public enum AIState
    {
        Idle,
        Patrol,
        Chase,
        Attack
    }



    [Header("AI Settings")]
    public AIState currentState = AIState.Idle;
    public float chaseRange = 10f;
    public float attackRange = 2f;
    public float waypointThreshold = 1f;
    public float patrolSpeed = 3.5f;
    public float chaseSpeed = 6f;

    [Header("References")]
    public Transform player;
    public List<Transform> waypoints = new List<Transform>();

    private NavMeshAgent agent;
    private int currentWaypointIndex = 0;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindGameObjectWithTag("Player");
            if (foundPlayer != null)
            {
                player = foundPlayer.transform;
            }
        }
    }

    private void Update()
    {
        if (agent == null || player == null)
            {
                return;
            }
            UpdateStateTransition();
            switch (currentState)
            {
                case AIState.Idle:
                    agent.isStopped = true;
                    break;
                case AIState.Patrol:
                    HandlePatrol();
                    break;
                case AIState.Chase:
                    HandleChase();
                    break;
                case AIState.Attack:
                    Attack();
                    break;
            }
    }

    private void UpdateStateTransition()
    {
      if (player == null)
        {
            currentState = AIState.Idle;
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange)
        {
            currentState = AIState.Attack;
        }
        else if (distanceToPlayer <= chaseRange)
        {
            currentState = AIState.Chase;
        }
        else
        {
            currentState = AIState.Patrol;
        }
    }

    private void HandlePatrol()
    {
        agent.isStopped = false;
        agent.speed = patrolSpeed;
        if (waypoints == null || waypoints.Count == 0)
        {
            return;
        }
        Transform targetWaypoint = waypoints[currentWaypointIndex];
        if (targetWaypoint == null)
        {
            return;
        }
        agent.SetDestination(targetWaypoint.position);
        if (!agent.pathPending && agent.remainingDistance <= waypointThreshold)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Count;
        }
    }

    private void HandleChase()
    {
        agent.isStopped = false;
        agent.speed = chaseSpeed;
        if (player != null)
        {
            agent.SetDestination(player.position);
        }
    }

    private void Attack()
    {
        agent.isStopped = true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
    }

}