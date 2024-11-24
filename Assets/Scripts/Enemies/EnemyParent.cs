using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

public abstract class EnemyParent : MonoBehaviour
{
    [Header("References")]
    public LayerMask playerLayer;
    public LayerMask environmentLayer;
    public NavMeshAgent agent;
    public Transform target;

    [Header("Attributes")]
    public float health;
    public float baseSpeed = 3f;
    public float timeBetweenAttacks;

    [Header("Speed Factors")]
    public float patrolSpeedFactor = 0.3f;
    public float chaseSpeedFactor = 1f;
    public float attackSpeedFactor = 0.8f;
    public float fleeSpeedFactor = 0.6f;

    [Header("Range Attributes")]
    public float fleeWalkpointTimer = 2f;
    public float walkPointRange = 20f;
    public float sightRange = 30f;
    public float attackRange = 15f;
    public float fleeRange = 8f;

    [NonSerialized] public GameObject player;
    [NonSerialized] public bool alreadyAttacked = false;
    [NonSerialized] public int hitIndex;
    [NonSerialized] public Vector3 walkPoint;
    [NonSerialized] public bool walkPointSet;
    [NonSerialized] public bool playerInSightRange, playerInAttackRange, playerIsInFleeRange;
    [NonSerialized] public float timer;

    private Coroutine gettingHit;
    private bool hit = true;
    private float originalSpeed;

    private void Awake()
    {
        originalSpeed = baseSpeed;
        target = GameObject.Find("Player/Player Orientation").transform;
        agent = GetComponent<NavMeshAgent>();
    }
    public void ResetAttack()
    {
        alreadyAttacked = false;
    }
    public void TakeDamage(int dmg)
    {
        health -= dmg;
        if (health <= 0)
            DestroyEnemy();
    }
    public void DestroyEnemy()
    {
        Destroy(gameObject);
    }
    public bool HasBeenHit(int _hitIndex)
    {
        if(_hitIndex > hitIndex)
        {
            hitIndex = _hitIndex;
            return false;
        }
        else return true;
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
    public bool IsBeeingHit()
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
