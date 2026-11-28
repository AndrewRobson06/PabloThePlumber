using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class Enemy : MonoBehaviour
{
  [Range(0,50)] [SerializeField]  float attackRange = 5, sightRange = 20 , timeBetweenAttacks = 3;

  [Range(0,20)][SerializeField] int attackPower;

    private NavMeshAgent thisEnemy;
    private Transform playerPos;

    private bool isAttacking; // if the enemy is currently attacking

    private void Start()
    {
        thisEnemy = GetComponent<NavMeshAgent>();
        playerPos = FindObjectOfType<PabloHealth>().transform;
    }

    private void Update()
    {
       float distanceToPlayer = Vector3.Distance(playerPos.position, this.transform.position); // The distance between the player and the enemy
        if (distanceToPlayer <= sightRange && distanceToPlayer > attackRange && !PabloHealth.isDead)
        {
            isAttacking = false;
            StopAllCoroutines();
            thisEnemy.isStopped = false;
            ChasePlayer();
        }
        
        if (distanceToPlayer <= attackRange && !isAttacking && !PabloHealth.isDead)
        { 
            thisEnemy.isStopped = true; //stop moving when attacking
            StartCoroutine(AttackPlayer()); //start attacking the player
        }


        if (PabloHealth.isDead)
        {
            thisEnemy.isStopped = true; //stop moving when the player is dead
            StopAllCoroutines(); //stop attacking when the player is dead
        }
    }

    private void ChasePlayer()
    {
        thisEnemy.SetDestination(playerPos.position); // Move towards the player
    }

    private IEnumerator AttackPlayer()
    {
        isAttacking = true;

        yield return new WaitForSeconds(timeBetweenAttacks); // Wait for the attack cooldown

        FindObjectOfType<PabloHealth>().TakeDamage(attackPower); // Deal damage to the player

        isAttacking = false; // Reset the attacking state after the attack is done
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(this.transform.position, sightRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(this.transform.position, attackRange);
    }

}
