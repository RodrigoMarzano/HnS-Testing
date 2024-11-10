using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimations : AnimatorBrain
{
    public static PlayerAnimations instance;
    [HideInInspector] public bool notAttacking;

    [Header("Attributes")]
    [SerializeField] private float comboResetTime = 2f;
   
    private PlayerMovement playerMovement;
    private int comboStep = 0;
    private bool bufferedInput = false;
    private bool canContinue = true;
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
    private void Awake()
    {
        instance = this;
        playerMovement = GetComponent<PlayerMovement>();
    }
    private void Start()
    {
        Initialize(Animations.IDLE,GetComponent<Animator>(),DefaultAnimation);
    }
    private void Update()
    {
        CheckDeath();
        CheckHurt();
        CheckAttack();
        CheckMovement();
        //DisplayDebug();
    }

    private void CheckDeath()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            int rand = Random.Range(0, 3);
            Play(deathAnimations[rand], true, true);
        } 
    }
    private void CheckHurt()
    {
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            int rand = Random.Range(0, 3);
            Play(hurtAnimations[rand], true, false);
        } 
    }
    private void CheckAttack()
    {
        ComboReset();
        if (ReadyToAttack())
        {
            if (!bufferedInput)
            {
                bufferedInput = true;
            }
            else
            {
                ComboHandler();
            }
        }

        if (bufferedInput)
        {
            bufferedInput = false;
            ComboHandler();
        }
    }
    #region Combos Code
    private bool ReadyToAttack()
    {
        return (Input.GetKeyDown(PlayerAttacks.attackKey) && canContinue);
    }
    private void ComboHandler()
    {
        lastAttackTime = Time.time;
        if (notAttacking)
        {
            comboStep++;
            notAttacking = false;
        }
        comboStep = Mathf.Clamp(comboStep, 1, 6);
        if (comboStep == 1) Play(Animations.LIGHT_ATK_1, true, false);
        else if (comboStep == 2) Play(Animations.LIGHT_ATK_2, true, false);
        else if (comboStep == 3) Play(Animations.LIGHT_ATK_3, true, false);
        else if (comboStep == 4) Play(Animations.LIGHT_ATK_4, true, false);
        else if (comboStep == 5) Play(Animations.LIGHT_ATK_5, true, false);
        else DefaultAnimation(0);
    }
    private void ComboReset()
    {
        if (comboStep == 5)
        {
            StartCoroutine(CanConitnue());
        }
        if (Time.time - lastAttackTime > comboResetTime)
        {
            ResetValues();
        }
    }
    private void ResetValues()
    {
        comboStep = 0;
    }
    private IEnumerator CanConitnue()
    {
        canContinue = false;
        yield return new WaitForSeconds(comboResetTime);
        ResetValues();
        canContinue = true;
    }
    #endregion
    private void CheckMovement()
    {
        if (!playerMovement.grounded && !playerMovement.isDoubleJumping) Play(Animations.JUMP, false, false);
        else if (playerMovement.isDoubleJumping && playerMovement.rb.velocity.y >= 0) Play(Animations.DOUBLE_JUMP, false, false);
        else if (playerMovement.rb.velocity.y < 0) Play(Animations.FALL, false, false);
        else if (playerMovement.movement != Vector2.zero) Play(Animations.RUN, false, false);
        else  Play(Animations.IDLE, false, false);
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
