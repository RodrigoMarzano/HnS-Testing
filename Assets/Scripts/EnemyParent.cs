using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyParent : MonoBehaviour
{
    [Header("References")]
    public LayerMask playerLayer;
    public float playerDistance;

    [Header("Attributes")]
    public float timeBetweenAttacks;
    public float health;

    [NonSerialized] public GameObject player;
    [NonSerialized] public Transform target;
    [NonSerialized] public bool alreadyAttacked = false;
    [NonSerialized] public bool playerInRange;
    [NonSerialized] public int hitIndex;

    public void CheckPlayerDistance()
    {
        playerInRange = Physics.CheckSphere(transform.position, playerDistance, playerLayer);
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
    public bool HasBeenHitten(int _hitIndex)
    {
        if(_hitIndex > hitIndex)
        {
            hitIndex = _hitIndex;
            return true;
        }
        else return false;
    }
}
