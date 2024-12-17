using System.Collections;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
public class GunEnemy : EnemyParent
{
    [Header("Bullet")]
    [SerializeField] private GameObject bullet;

    private Transform bulletSpawn;
    private Transform gunTransform; 
    private Coroutine gettingHit;
    private bool hit = false;

    private void Awake()
    {
        bulletSpawn = transform.Find("Gun/ShootingPoint");
        gunTransform = GetComponentInChildren<Transform>();
    }
    private void Update()
    {
        if (!hit)
            MovementConditions();
    }
    private void FixedUpdate()
    {
        if(!hit)
            MovementConditions();
    }
    private void MovementConditions()
    {
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, playerLayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, playerLayer);
        playerIsInFleeRange = Physics.CheckSphere(transform.position, fleeRange, playerLayer);
    }
    private void MoveEnemy()
    {
        if (!playerInSightRange && !playerInAttackRange) Patroling();
        else if (playerInSightRange && !playerInAttackRange) ChasePlayer();
        else if (playerInSightRange && playerInAttackRange && !playerIsInFleeRange) AttackPlayer();
        else if (playerInSightRange && playerInAttackRange && playerIsInFleeRange) FleeFromPlayer();
    }
    private void Patroling()
    {
        if (!walkPointSet) SearchWalkPoint();
        else if (walkPointSet) agent.destination = walkPoint;

        agent.speed = baseSpeed * patrolSpeedFactor;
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
        agent.speed = baseSpeed * chaseSpeedFactor;
        agent.destination = target.position;
    }
    private void AttackPlayer()
    {
        agent.speed = baseSpeed * attackSpeedFactor;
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
        agent.speed = baseSpeed * fleeSpeedFactor;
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
            rb.GameObject().GetComponent<Bullet>().ModdifyDamage(attackDamage);
            Vector3 bulletDirection = (target.position - bulletSpawn.position).normalized;
            rb.AddForce(bulletDirection * 32f, ForceMode.Impulse);
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }
    public void GotHit(Vector3 _force)
    {
        if (IsBeeingHit())
        {
            StartCoroutine(ApplyStagger(_force));
        }
    }
    private bool IsBeeingHit()
    {
        if (gettingHit != null)
        {
            StopCoroutine(gettingHit);
        }
        gettingHit = StartCoroutine(ResetHitTimer());
        return hit;
    }
    private IEnumerator ResetHitTimer()
    {
        hit = true;
        agent.isStopped = true;
        yield return new WaitForSeconds(1.5f);
        agent.isStopped = false;
        hit = false;
        gettingHit = null;
    }
    private IEnumerator ApplyStagger(Vector3 force)
    {
        float staggerDuration = 0.2f;
        float elapsedTime = 0f;

        while (elapsedTime < staggerDuration)
        {
            transform.position += force * Time.deltaTime;
            elapsedTime += Time.deltaTime;
            yield return null;
        }
    }
}