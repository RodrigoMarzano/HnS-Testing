using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerAnimations : AnimatorBrain
{
    [Header("Attributes")]
    [SerializeField] private float comboResetTime = 2f;
    [SerializeField] private float postComboCooldown = 1f;

    public static PlayerAnimations instance;
    [HideInInspector] public bool notAttacking;
    [HideInInspector] public int hitIndex = 0;
    [HideInInspector] public BoxCollider swordHitBox;

    private PlayerMovement playerMovement;
    private int comboStep = 0;
    private bool bufferedInput = false;
    private bool comboOnCooldown = false;
    private float lastAttackTime;
    private readonly Animations[] deathAnimations = {
        Animations.DEATH_1,
        Animations.DEATH_2,
        Animations.DEATH_3,
    }; 
    private readonly Animations[] hurtAnimations = {
        Animations.HURT_1,
        Animations.HURT_2,
        Animations.HURT_3,
    };
    private readonly Animations[] attackAnimations = {
        Animations.ATK_LIGHT_1,
        Animations.ATK_LIGHT_2,
        Animations.ATK_LIGHT_3,
        Animations.ATK_LIGHT_4,
        Animations.ATK_LIGHT_5
    };
    private void Awake()
    {
        instance = this;
        playerMovement = GetComponent<PlayerMovement>();
        swordHitBox = GameObject.FindGameObjectWithTag("Blade").GetComponent<BoxCollider>();
        swordHitBox.enabled = false;
    }
    private void Start()
    {
        Initialize(Animations.IDLE,GetComponent<Animator>(),DefaultAnimation);
    }
    private void Update()
    {
        CheckAttack();
        CheckMovement();
        if (!IsAttacking())
            swordHitBox.enabled = false;
        else 
            swordHitBox.enabled = true;
        //DisplayDebug();
    }

    public void PlayDeathAnimation()
    {
        int rand = Random.Range(0, 3);
        Play(deathAnimations[rand], true, true);
    }
    public void PlayHurtAnimation()
    {
        int rand = Random.Range(0, 3);
        Play(hurtAnimations[rand], false, false);
    }
    private void CheckAttack()
    {
        ComboReset();

        if (Input.GetKeyDown(KeyCode.Mouse0) && !comboOnCooldown)
        {
            bufferedInput = true;
        }

        if (bufferedInput && CanAdvanceCombo())
        {
            bufferedInput = false;
            ComboHandler();
        }
    }
    private bool IsAttacking()
    {
        foreach (var attackAnimation in attackAnimations)
        {
            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.shortNameHash == animations[(int)attackAnimation] && stateInfo.normalizedTime <= 0.75f)
            {
                return true; 
            }
        }
        return false;
    }
    #region Combos Code
    public bool CanAdvanceCombo()
    {
        var stateInfo = anim.GetCurrentAnimatorStateInfo(0);
        return notAttacking || (stateInfo.normalizedTime >= 0.75f && stateInfo.IsName(attackAnimations[comboStep - 1].ToString()));
    }
    private void ComboHandler()
    {
        lastAttackTime = Time.time;
        comboStep = Mathf.Clamp(comboStep + 1, 1, attackAnimations.Length);
        GetComponent<PlayerAttacks>().hasToMove = true;
        Play(attackAnimations[comboStep - 1], true, false);
        hitIndex++;
        notAttacking = false;
        GetComponent<PlayerAttacks>().isMoving = false;
    }
    private void ComboReset()
    {
        if (Time.time - lastAttackTime > comboResetTime || comboStep >= attackAnimations.Length)
        {
            StartCoroutine(ResetComboAfterDelay());
        }
    }
    private IEnumerator ResetComboAfterDelay()
    {
        yield return new WaitForSeconds(0.1f);
        comboStep = 0;
        notAttacking = true;
        comboOnCooldown = true;
        yield return new WaitForSeconds(postComboCooldown);
        comboOnCooldown = false;
    }
    #endregion
    private void CheckMovement()
    {
        if (!playerMovement.grounded && !playerMovement.isDoubleJumping) 
            Play(Animations.JUMP, false, false);
        else if (playerMovement.isDoubleJumping && playerMovement.rb.velocity.y >= 0) 
            Play(Animations.DOUBLE_JUMP, false, false);
        else if (playerMovement.rb.velocity.y < -0.2f) 
            Play(Animations.FALL, false, false);
        else if (playerMovement.movement != Vector2.zero) 
            Play(Animations.RUN, false, false);
        else  
            Play(Animations.IDLE, false, false);
    }
    private void DefaultAnimation(int layer)
    {
        CheckMovement();
    }
    private void DisplayDebug()
    {
        Debug.Log("combo Step " + comboStep);
        Debug.Log("not Attacking " + notAttacking);
        Debug.Log("buffered Input " + bufferedInput);
        Debug.Log("last Attack Time " + lastAttackTime);
    }
}
