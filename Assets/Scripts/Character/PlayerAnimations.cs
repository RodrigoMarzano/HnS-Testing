using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static Cinemachine.CinemachineFreeLook;

public class PlayerAnimations : AnimatorBrain
{
    [Header("Attributes")]
    [SerializeField] private float comboResetTime = 2f;
    [SerializeField] private float postComboCooldown = 1f;
    [Range(0f,1f)]
    [SerializeField] private float attackAnimationCancelTime = 0.75f;
    [Range(0f, 5f)]
    [SerializeField] private float camDampingDuringAttack = 1f;

    public static PlayerAnimations instance;
    [HideInInspector] public bool notAttacking, dontMove = false;
    [HideInInspector] public int hitIndex = 0;
    [HideInInspector] public BoxCollider swordHitBox;
    [HideInInspector] public bool bufferedInput = false, comboOnCooldown = false;
    [HideInInspector] public int comboStep = 0;

    private PlayerMovement playerMovement;
    private CinemachineFreeLook cam;
    private bool canUnDamp = false, isOnCombo = false;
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
        cam = GameObject.Find("Third Person Camera").GetComponent<CinemachineFreeLook>();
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
        MovementHandler();
        if (IsAttacking())
            swordHitBox.enabled = true;
        else 
            swordHitBox.enabled = false;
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

        if (Input.GetKeyDown(KeyCode.Mouse0) && !comboOnCooldown && !GameManager.instance.paused)
        {
            bufferedInput = true;
        }

        if (bufferedInput && CanAdvanceCombo())
        {
            DampCam();
            bufferedInput = false;
            ComboHandler();
        }
    }
    #region Movement And Camera
    private bool IsAttacking()
    {
        foreach (var attackAnimation in attackAnimations)
        {
            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.shortNameHash == animations[(int)attackAnimation] && stateInfo.normalizedTime <= 1f)
            {
                DampCam();
                canUnDamp = true;
                return true; 
            }
        }
        UnDampCam(ref canUnDamp);
        return false;
    }
    private void MovementHandler()
    {
        foreach (var attackAnimation in attackAnimations)
        {
            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.shortNameHash == animations[(int)attackAnimation] && stateInfo.normalizedTime <= attackAnimationCancelTime)
            {
                dontMove = true;
                return;
            }
            else
            {
                dontMove = false;
            }
        }
    }
    private void DampCam()
    {
        for (int i = 0; i < 3; i++)
        {
            CinemachineComposer composer = cam.GetRig(i).GetCinemachineComponent<CinemachineComposer>();
            composer.m_HorizontalDamping = camDampingDuringAttack;
            composer.m_VerticalDamping = camDampingDuringAttack;
            CinemachineOrbitalTransposer orbital = cam.GetRig(i).GetCinemachineComponent<CinemachineOrbitalTransposer>();
            orbital.m_XDamping = camDampingDuringAttack;
            orbital.m_YDamping = camDampingDuringAttack;
            orbital.m_ZDamping = camDampingDuringAttack;
        }
    }
    private void UnDampCam(ref bool proceed)
    {
        if (!proceed) return;
        proceed = false;
        StartCoroutine(TransitionCameraDamping(.5f));
    }
    private IEnumerator TransitionCameraDamping(float duration)
    {
        float elapsedTime = 0f;
        CinemachineComposer composer;
        CinemachineOrbitalTransposer orbital;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;
            float currentDamping = Mathf.Lerp(camDampingDuringAttack, 0f, t);

            for (int i = 0; i < 3; i++)
            {
                composer = cam.GetRig(i).GetCinemachineComponent<CinemachineComposer>();
                composer.m_HorizontalDamping = currentDamping;
                composer.m_VerticalDamping = currentDamping;
                orbital = cam.GetRig(i).GetCinemachineComponent<CinemachineOrbitalTransposer>();
                orbital.m_XDamping = currentDamping;
                orbital.m_YDamping = currentDamping;
                orbital.m_ZDamping = currentDamping;
            }
            yield return null;
        }

        for (int i = 0; i < 3; i++)
        {
            composer = cam.GetRig(i).GetCinemachineComponent<CinemachineComposer>();
            composer.m_HorizontalDamping = 0;
            composer.m_VerticalDamping = 0;
            orbital = cam.GetRig(i).GetCinemachineComponent<CinemachineOrbitalTransposer>();
            orbital.m_XDamping = 0;
            orbital.m_YDamping = 0;
            orbital.m_ZDamping = 0;
        }
    }
    #endregion
    #region Combos Code
    public bool CanAdvanceCombo()
    {
        var stateInfo = anim.GetCurrentAnimatorStateInfo(0);
        return notAttacking || (stateInfo.normalizedTime >= attackAnimationCancelTime && stateInfo.IsName(attackAnimations[comboStep - 1].ToString()));
    }
    private void ComboHandler()
    {
        lastAttackTime = Time.time;
        comboStep = Mathf.Clamp(comboStep + 1, 1, attackAnimations.Length);
        GetComponent<PlayerAttacks>().hasToMove = true;
        Play(attackAnimations[comboStep - 1], true, false);
        hitIndex++;
        notAttacking = false;
        isOnCombo = true;
        GetComponent<PlayerAttacks>().isMoving = false;
    }
    private void ComboReset()
    {
        if(isOnCombo){
            if (comboStep >= attackAnimations.Length)
            {
                StartCoroutine(ResetComboAfterLastAttack());
                isOnCombo = false;
            } 
            else if (Time.time - lastAttackTime > comboResetTime)
            {
                ResetComboAfterDelay();
                isOnCombo = false;
            } 
        }
    }
    private void ResetComboAfterDelay()
    {
        comboStep = 0;
        notAttacking = true;
    }
    private IEnumerator ResetComboAfterLastAttack()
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
