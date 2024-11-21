using UnityEngine;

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

    private Transform closestEnemy;
    private bool isMovingToTarget = false;

    private void Update()
    {
        Inputs();
    }
    private void FixedUpdate()
    {
        if (isMovingToTarget && closestEnemy != null)
        {
            RotateTowardsTarget();
            MoveTowardTargetIfNeeded();
        }
    }

    private void Inputs()
    {
        if (Input.GetKeyDown(attackKey))
        {
            DetectAndTargetEnemy();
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
            Debug.Log("Targeting enemy: " + closestEnemy.name);
            RotateTowardsTarget();
        }
        else
        {
            Debug.Log("No enemies in range.");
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
            Debug.Log("Reached target!");
            isMovingToTarget = false;
            closestEnemy = null;
        }
    }

    private void MoveTowardTarget()
    {
        Vector3 direction = (closestEnemy.position - transform.position).normalized;
        transform.position += moveSpeed * Time.deltaTime * new Vector3(direction.x,0,direction.z);
        Debug.Log("Moving toward: " + closestEnemy.name);
    }

    private void RotateTowardsTarget()
    {
        if (closestEnemy == null) return;

        Vector3 direction = (closestEnemy.position - transform.position).normalized;
        direction.y = 0;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        playerVisuals.rotation = Quaternion.Slerp(playerVisuals.rotation, targetRotation, Time.deltaTime * rotationSpeed);
        Debug.Log("Rotating towards: " + closestEnemy.name);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            if (other.gameObject.GetComponent<EnemyParent>().HasBeenHit(PlayerAnimations.instance.hitIndex))
                other.gameObject.GetComponent<EnemyParent>().TakeDamage(attackDamage);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + Vector3.up, attackRange);
    }
}
