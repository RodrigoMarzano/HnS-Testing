using System.Collections;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.Rendering.DebugUI;
public class SwordEnemy : EnemyParent
{
    [Header("References")]
    [SerializeField]private Collider sword;

    private Coroutine gettingHit;
    private bool hit = true;
    private float originalSpeed;
    private Animator anim;

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        originalSpeed = baseSpeed;
        sword.enabled = false;
    }
    private void FixedUpdate()
    {
        //MovementConditions();
    }
    private void MovementConditions()
    {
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
    }
    private void FleeFromPlayer()
    {
        Vector3 direction = (transform.position - target.position).normalized;
        Vector3 targetPosition = target.position + direction * fleeRange;
        agent.SetDestination(targetPosition);
        AttackHandler();
    }
    private void AttackHandler()
    {
        Quaternion lookRotation = Quaternion.LookRotation((target.position - transform.position).normalized);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);

        if (!alreadyAttacked)
        {
            alreadyAttacked = true;
            anim.CrossFade("Swing Sword", 0f);
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
            StartCoroutine(SwordHitBoxHandler(anim.GetCurrentAnimatorStateInfo(0).length * 0.4f));
        }
    }
    private IEnumerator SwordHitBoxHandler(float time)
    {
        sword.enabled = true;
        yield return new WaitForSeconds(time);
        sword.enabled = false;
    }
    public void GotHit(Vector3 _force)
    {
        if (IsBeeingHit())
        {
            baseSpeed = 0f;
            alreadyAttacked = true;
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
        yield return new WaitForSeconds(1f);
        baseSpeed = originalSpeed;
        alreadyAttacked = false;
        hit = false;
        gettingHit = null;
    }
    private IEnumerator ApplyStagger(Vector3 _force)
    {
        float staggerDuration = 0.2f;
        float elapsedTime = 0f;

        while (elapsedTime < staggerDuration)
        {
            transform.position += _force * Time.deltaTime;
            elapsedTime += Time.deltaTime;
            yield return null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PlayerVisuals"))
        {
            other.gameObject.GetComponentInParent<PlayerAnimations>().PlayHurtAnimation();
            other.gameObject.GetComponentInParent<PlayerHealth>().LoseHealth(attackDamage);
        }
    }
}