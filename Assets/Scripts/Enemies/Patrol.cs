using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Patrol : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform[] patrolPoints; // Array of patrol points for the enemy to move between

    [Header("Settings")]
    [SerializeField] private float patrolWaitTime  = 2f;
    [SerializeField] private float stopAtDistance = 0.5f; // Distance at which the enemy stops moving towards the patrol point]


    private NavMeshAgent _agent;
    private int _currentPatrolIndex;
    private bool _isWaiting;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        GoToNextPatrolPoint();
    }

    private void Update()
    {
        Patrolling();
    }

    private void Patrolling()
    {
        if (_isWaiting) return;
        if(!_agent.pathPending && _agent.remainingDistance <= stopAtDistance)
        {
            StartCoroutine(WaitAtPatrolPoint());
        }
    }


    private IEnumerator WaitAtPatrolPoint()
    {
        _isWaiting = true;
        _agent.isStopped = true;

        yield return new WaitForSeconds(patrolWaitTime); // Wait for the initial patrol wait time

        _agent.isStopped = false;
        GoToNextPatrolPoint();
        _isWaiting = false;
    }

    private void GoToNextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;
        _agent.SetDestination(patrolPoints[_currentPatrolIndex].position);
        _currentPatrolIndex = (_currentPatrolIndex + 1) % patrolPoints.Length; // Loops back to the first point
    }
}
