using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
public class EnemyNavigationBehaviour : EnemyParent
{
    [Header("References")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private LayerMask environmentLayer;
    [SerializeField] private GameObject bullet;

    [Header("Attributes")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float walkPointRange;
    [SerializeField] private float sightRange, attackRange, fleeRange;
    [SerializeField] private float fleeWalkpointTimer = 2f;

    private Transform bulletSpawn;
    private Transform gunTransform;
    private Vector3 walkPoint;
    private bool walkPointSet;
    private bool playerInSightRange, playerInAttackRange, playerIsInFleeRange;
    private float timer;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        bulletSpawn = transform.Find("Gun/ShootingPoint");
        target = GameObject.Find("Player/Player Orientation").transform;
        gunTransform = GetComponentInChildren<Transform>();
    }
    private void FixedUpdate()
    {
        MovementConditions();
    }

    private void MovementConditions()
    {
        agent.speed = speed;
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, playerLayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, playerLayer);
        playerIsInFleeRange = Physics.CheckSphere(transform.position, fleeRange, playerLayer);
        if (!playerInSightRange && !playerInAttackRange) Patroling();
        else if (playerInSightRange && !playerInAttackRange) ChasePlayer();
        else if (playerInSightRange && playerInAttackRange && !playerIsInFleeRange) AttackPlayer();
        else if (playerInSightRange && playerInAttackRange && playerIsInFleeRange) FleeFromPlayer();
    }
    private void Patroling()
    {
        if (!walkPointSet) SearchWalkPoint();
        else if (walkPointSet) agent.destination = walkPoint;

        agent.speed = speed * 0.5f;
        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        if (distanceToWalkPoint.magnitude < 1f)
            walkPointSet = false;
    }
    private void SearchWalkPoint()
    {
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        if (Physics.Raycast(walkPoint, -transform.up, 2f, environmentLayer))
            walkPointSet = true;
    }
    private void ChasePlayer()
    {
        agent.destination = target.position;
    }
    private void AttackPlayer()
    {
        agent.destination = target.position;
        AttackHandler();
    }
    private void FleeFromPlayer()
    {
        timer += Time.deltaTime;
        if (timer >= fleeWalkpointTimer)
        {
            SearchWalkPoint();
            timer = 0f;
        }
        agent.speed = speed * 0.8f;
        agent.destination = walkPoint;
        AttackHandler();
    }
    private void AttackHandler()
    {
        Quaternion lookRotation = Quaternion.LookRotation((target.position - transform.position).normalized);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
        gunTransform.LookAt(target);

        if (!alreadyAttacked)
        {
            Rigidbody rb = Instantiate(bullet, bulletSpawn.position, bulletSpawn.rotation).GetComponent<Rigidbody>();
            Vector3 bulletDirection = (target.position - bulletSpawn.position).normalized;
            rb.AddForce(bulletDirection * 32f, ForceMode.Impulse);
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }
}