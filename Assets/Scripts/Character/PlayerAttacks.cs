using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

public class PlayerAttacks : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private Transform playerVisuals;

    [Header("Attributes")]
    public KeyCode attackKey = KeyCode.Mouse0;
    [SerializeField] private float rotationSpeed = 1f;
    [SerializeField] private float attackRange = 5f;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float stopDistance = 1f;
    [SerializeField] private int attackDamage = 10;

    [NonSerialized] public bool isMoving = false;
    [NonSerialized] public bool isMovingToTarget = false;

    private PlayerMovement playerMovement;
    private Transform closestEnemy;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }
    private void Update()
    {
        if(PlayerAnimations.instance.swordHitBox.enabled)
            DetectAndTargetEnemy();
    }
    private void FixedUpdate()
    {
        if (PlayerAnimations.instance.swordHitBox.enabled)
        {
            if (isMovingToTarget && closestEnemy != null)
            {
                RotateTowardsTarget();
                MoveTowardTargetIfNeeded();
            }
            MoveForwards();
        }
    }

    private void DetectAndTargetEnemy()
    {
        Collider[] enemiesInRange = Physics.OverlapSphere(transform.position + Vector3.up, attackRange, enemyLayer);

        if (enemiesInRange.Length > 0)
        {
            float shortestDistance = Mathf.Infinity;
            Transform nearestEnemy = null;

            foreach (Collider enemy in enemiesInRange)
            {
                float distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);

                if (distanceToEnemy < shortestDistance)
                {
                    shortestDistance = distanceToEnemy;
                    nearestEnemy = enemy.transform;
                }
            }
            closestEnemy = nearestEnemy;
            isMovingToTarget = true;
            RotateTowardsTarget();
        }
        else
        {
            closestEnemy = null;
            isMovingToTarget = false;
        }
    }
    private void MoveTowardTargetIfNeeded()
    {
        if (Vector3.Distance(transform.position, closestEnemy.position) > stopDistance)
        {
            MoveTowardTarget();
        }
        else
        {
            isMovingToTarget = false;
            closestEnemy = null;
        }
    }
    private void MoveTowardTarget()
    {
        Vector3 direction = (closestEnemy.position - transform.position).normalized;
        transform.position += moveSpeed * Time.deltaTime * new Vector3(direction.x,0,direction.z);
    }
    private void RotateTowardsTarget()
    {
        if (closestEnemy == null) return;

        Vector3 direction = (closestEnemy.position - transform.position).normalized;
        direction.y = 0;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        playerVisuals.rotation = Quaternion.Slerp(playerVisuals.rotation, targetRotation, Time.deltaTime * rotationSpeed);
    }
    private void MoveForwards()
    {
        if (isMoving) return;
        isMoving = true;

        playerMovement.rb.AddForce(moveSpeed * 3f * playerVisuals.transform.forward, ForceMode.Impulse);
    }
    private IEnumerator AttackStopTime()
    {
        Time.timeScale = .1f;
        yield return new WaitForSeconds(0.04f);
        Time.timeScale = 1f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("GunEnemy"))
        {
            EnemyParent enemy = other.gameObject.GetComponent<EnemyParent>();
            if (!enemy.HasBeenHit(PlayerAnimations.instance.hitIndex))
            {
                StartCoroutine(AttackStopTime());
                enemy.TakeDamage(attackDamage);
                enemy.GetComponent<GunEnemy>().GotHit(moveSpeed * 1.75f * playerVisuals.transform.forward);
            }
        }
        if (other.gameObject.CompareTag("SwordEnemy"))
        {
            EnemyParent enemy = other.gameObject.GetComponent<EnemyParent>();
            if (!enemy.HasBeenHit(PlayerAnimations.instance.hitIndex))
            {
                StartCoroutine(AttackStopTime());
                enemy.TakeDamage(attackDamage);
                enemy.GetComponent<SwordEnemy>().GotHit(moveSpeed * 1.75f * playerVisuals.transform.forward);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + Vector3.up, attackRange);
    }
}
