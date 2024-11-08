using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationMovement : MonoBehaviour
{
    private Animator anim;
    private PlayerAttacks playerAttacks;
    private PlayerMovement playerMovement;

    private void Start()
    {
        anim = GetComponentInChildren<Animator>();
        playerAttacks = GetComponentInChildren<PlayerAttacks>();
        playerMovement = GetComponent<PlayerMovement>();
    }
    private void Update()
    {
        RunAnimations();
    }
    public bool IsMoving()
    {
        if (playerMovement.horizontalInput != 0 || playerMovement.verticalInput != 0)
            return true;
        else return false;
    }
    private void RunAnimations()
    {
        if (IsMoving() && (!playerAttacks.IsAttacking() || playerAttacks.ReadyToAttack()))
        {
            anim.SetBool("IsMoving", true);
            anim.SetFloat("Horizontal", playerMovement.horizontalInput);
            anim.SetFloat("Vertical", playerMovement.verticalInput);
        }
        else
        {
            anim.SetBool("IsMoving", false);
        }
    }
}
