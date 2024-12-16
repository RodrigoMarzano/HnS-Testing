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
    public int attackDamage = 0;
    public float timeBetweenAttacks;

    [Header("Speed Factors")]
    [Range(0f,1f)]
    public float patrolSpeedFactor = 0.3f;
    [Range(0f, 1f)]
    public float chaseSpeedFactor = 1f;
    [Range(0f, 1f)]
    public float attackSpeedFactor = 0.8f;
    [Range(0f, 1f)]
    public float fleeSpeedFactor = 0.6f;

    [Header("Range Attributes")]
    public float fleeWalkpointTimer = 2f;
    public float walkPointRange = 20f;
    public float sightRange = 30f;
    public float attackRange = 15f;
    public float fleeRange = 8f;

    [NonSerialized] public GameObject player;
    [NonSerialized] public Vector3 walkPoint;
    [NonSerialized] public bool alreadyAttacked = false, walkPointSet, isDead = false;
    [NonSerialized] public bool playerInSightRange, playerInAttackRange, playerIsInFleeRange;
    [NonSerialized] public int hitIndex;
    [NonSerialized] public float timer;


    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        GetComponent<Rigidbody>().freezeRotation = true;
    }
    public void ResetAttack()
    {
        alreadyAttacked = false;
    }
    public void TakeDamage(int dmg)
    {
        health -= dmg;
        if (health <= 0)
        {
            isDead = true;
            Destroy(gameObject);
        }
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
}
