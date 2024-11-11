using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerAttacks : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LayerMask Enemies;
    [SerializeField] private Transform player;

    [Header("Attributes")]
    public KeyCode attackKey = KeyCode.Mouse0;
    [SerializeField] int attackDamage = 10;

    //targeting vars
    private Transform closestColider;
    private PlayerMovement playerMovement;
    private Collider[] colliders;

    private PlayerAnimations playerAnimations;
    private void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        playerAnimations = GetComponent<PlayerAnimations>();
    }
    private void Update()
    {
        Inputs();
    }

    private void Inputs()
    {
        if (Input.GetKeyDown(attackKey))
        {
           
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            if (other.gameObject.GetComponent<EnemyParent>().HasBeenHitten(playerAnimations.hitIndex))
            other.gameObject.GetComponent<EnemyParent>().TakeDamage(attackDamage);
        }
    }
    //public void Targeting()
    //{
    //    colliders = Physics.OverlapSphere((player.position + new Vector3(0, .5f, 0)), 2f, Enemies);
    //    if (colliders != null)
    //    {
    //        foreach (Collider collider in colliders)
    //        {
    //            if ((collider.transform.position - player.position).magnitude < (closestColider.position - player.position).magnitude)
    //            {
    //                closestColider.position = collider.transform.position;
    //            }
    //        }
    //        transform.LookAt(closestColider);
    //        transform.Translate(playerMovement.moveSpeed / 2 * Time.deltaTime * Vector3.forward);
    //    }
    //    else
    //        colliders = null;
    //}
}
