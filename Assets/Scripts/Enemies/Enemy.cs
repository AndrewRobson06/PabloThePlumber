using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using TMPro;

public class Enemy : MonoBehaviour
{
  [Range(0,50)] [SerializeField]  float attackRange = 5, sightRange = 20 , timeBetweenAttacks = 3;

  [Range(0,20)][SerializeField] int attackPower;



    [Header("Health")]
    [SerializeField, Min(1)] private int health = 2;

    [Header("References")]
    [SerializeField] private Transform[] patrolPoints; // Array of patrol points for the enemy to move between

    [Header("Settings")]
    [SerializeField] private float patrolWaitTime = 1f;
    [SerializeField] private float stopAtDistance = 0.5f; // Distance at which the enemy stops moving towards the patrol point]
    [SerializeField] private float viewAngle = 90f; // Field of view angle for detecting the player
    [SerializeField] private float losePlayerTime = 3f; // Time to lose the player after losing sight

  
    private NavMeshAgent _agent;
    private Animator _animator;
    private int _currentPatrolIndex;
    private bool _isWaiting;

    private NavMeshAgent thisEnemy;
    private Transform playerPos;
    private float _timeSinceLastSeenPlayer;

    private bool isAttacking; // if the enemy is currently attacking

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();

        _animator.applyRootMotion = false;
        _agent.stoppingDistance = stopAtDistance;
    }

    private void Start()
    {
        thisEnemy = GetComponent<NavMeshAgent>();
        playerPos = FindObjectOfType<PabloHealth>().transform;
        GoToNextPatrolPoint();
        
    }

    private void Update()
    {
        UpdateAnimations();

        if (PabloHealth.isDead)
        {
            _agent.isStopped = true;
            return;
        }

        float distanceToPlayer =
            Vector3.Distance(playerPos.position, transform.position);

        if (distanceToPlayer <= attackRange)
        {
            _agent.isStopped = true;

            if (!isAttacking)
            {
                StartCoroutine(AttackPlayer());
            }
        }
        else if (distanceToPlayer <= sightRange)
        {
            _agent.stoppingDistance = attackRange;
            _agent.isStopped = false;

            ChasePlayer();
        }
        else
        {
            _agent.stoppingDistance = stopAtDistance;
            _agent.isStopped = false;

            Patrolling();
        }
    }

    public void TakeDamage(int damage)
    {
        if (health <= 0 || damage <= 0)
        {
            return;
        }

        health = Mathf.Max(0, health - damage);
        if (health == 0)
        {
            // Stop enemy actions now. Unity removes the object at the end of the frame.
            AudioManager.Instance.Play(AudioManager.SoundType.EnemyKill);
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }

    private void ChasePlayer()
    {
        _agent.isStopped = false;
        _agent.SetDestination(playerPos.position);
    }

    private IEnumerator AttackPlayer()
    {
        isAttacking = true;

        // Reset the trigger in case it was left active
        _animator.ResetTrigger("Attack");

        // Play attack animation
        _animator.SetTrigger("Attack");

        // Wait for the attack to connect
        yield return new WaitForSeconds(0.5f);

        if (!PabloHealth.isDead)
        {
            FindObjectOfType<PabloHealth>().TakeDamage(attackPower);
        }

        // Wait for remaining cooldown
        yield return new WaitForSeconds(timeBetweenAttacks - 0.5f);

        isAttacking = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(this.transform.position, sightRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(this.transform.position, attackRange);
    }

    private void Patrolling()
    {
        if (_isWaiting) return;

        if (!_agent.pathPending &&
            _agent.hasPath &&
            _agent.remainingDistance <= stopAtDistance)
        {
            StartCoroutine(WaitAtPatrolPoint());
        }
    }


    private IEnumerator WaitAtPatrolPoint()
    {
        _isWaiting = true;
        _agent.isStopped = true;

        yield return new WaitForSeconds(patrolWaitTime);

        _agent.isStopped = false;

        GoToNextPatrolPoint();

        _isWaiting = false;
    }

    private void GoToNextClosestPoint()
    {
        if (patrolPoints.Length == 0) return;
        var closestIndex = 0;
        var closestDistance = float.MaxValue;

        for (var i = 0; i< patrolPoints.Length; i++)
        {
            var distance = Vector3.Distance(transform.position, patrolPoints[i].position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }
        _currentPatrolIndex = closestIndex;
        _agent.SetDestination(patrolPoints[_currentPatrolIndex].position);
    }

    private void GoToNextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;
        _agent.SetDestination(patrolPoints[_currentPatrolIndex].position);
        _currentPatrolIndex = (_currentPatrolIndex + 1) % patrolPoints.Length; // Loops back to the first point
    }

    private void UpdateAnimations()
    {
        var isWalking = _agent.velocity.magnitude > 0.01f;
        _animator.SetBool("isWalking", isWalking);
    }

    private bool CanSeePlayer()
    {
        return IsFacingPlayer() &&  HasClearPathToPlayer();
    }

    private bool IsFacingPlayer()
    {
        Vector3 directionToPlayer = (playerPos.position - transform.position).normalized;
        var angle = Vector3 .Angle(transform.forward, directionToPlayer);
        return angle <= viewAngle / 2f;
    }

    private bool HasClearPathToPlayer()
    {
        Vector3 directionToPlayer = playerPos.position - transform.position;
        if (Physics.Raycast(transform.position, directionToPlayer.normalized, out RaycastHit hit, directionToPlayer.magnitude))
        {
            return hit.transform == playerPos; // Check if the raycast hit the player
        }
        return true; // No obstacles in the way
    }

}
