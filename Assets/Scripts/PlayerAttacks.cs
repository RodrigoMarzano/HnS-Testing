<<<<<<< Updated upstream
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;

public class PlayerAttacks : MonoBehaviour
{
    [Header("References")]

    [Header("Attributes")]
    [SerializeField] private float cooldownTime = 0.4f;
    [SerializeField] private float nextAttackTime = 0f;
    [SerializeField] private float maxComboDelay = 1f;
    public static int numOfInputs = 0;

    private float lastInputTime = 0f;
    private Animator anim;
    
    private void Start()
    {
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        AttackHandler();
    }

    private void AttackHandler()
    {
        AttackReset();
        if (Time.time - lastInputTime > maxComboDelay)
        {
            numOfInputs = 0;
        }
        if (Time.time > nextAttackTime)
        {
            if (Input.GetMouseButtonDown(0))
            {
                OnClick();
            }
        }
    }
    private void AttackReset()
    {
        if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime > cooldownTime &&
            anim.GetCurrentAnimatorStateInfo(0).IsName("Attack01"))
        {
            Debug.Log("1");
            anim.SetBool("Attack01", false);
        }  
        if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime > cooldownTime &&
            anim.GetCurrentAnimatorStateInfo(0).IsName("Attack02"))
        {
            Debug.Log("2");
            anim.SetBool("Attack02", false);
        }  
        if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime > cooldownTime &&
            anim.GetCurrentAnimatorStateInfo(0).IsName("Attack03"))
        {
            Debug.Log("3");
            anim.SetBool("Attack03", false);
        } 
        if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime > cooldownTime &&
            anim.GetCurrentAnimatorStateInfo(0).IsName("Attack04"))
        {
            Debug.Log("4");
            anim.SetBool("Attack04", false);
            numOfInputs = 0;
        }
    }
    private void OnClick()
    {
        lastInputTime = Time.time;
        numOfInputs++;
        if (numOfInputs == 1)
        {
            anim.SetBool("Attack01", true);
        }
        numOfInputs = Mathf.Clamp(numOfInputs, 0, 4);

        if (numOfInputs >= 2 && anim.GetCurrentAnimatorStateInfo(0).normalizedTime > cooldownTime &&
            anim.GetCurrentAnimatorStateInfo(0).IsName("Attack01"))
        {
            anim.SetBool("Attack01", false);
            anim.SetBool("Attack02", true);
        } 
        if (numOfInputs >= 3 && anim.GetCurrentAnimatorStateInfo(0).normalizedTime > cooldownTime &&
            anim.GetCurrentAnimatorStateInfo(0).IsName("Attack02"))
        {
            anim.SetBool("Attack02", false);
            anim.SetBool("Attack03", true);
        }
        if (numOfInputs >= 4 && anim.GetCurrentAnimatorStateInfo(0).normalizedTime > cooldownTime &&
            anim.GetCurrentAnimatorStateInfo(0).IsName("Attack03"))
        {
            anim.SetBool("Attack03", false);
            anim.SetBool("Attack04", true);
        }
    }
=======
using UnityEngine;

public class PlayerAttacks : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private float comboResetTime = .5f;

    private Animator anim;
    private int comboStep = 0;
    private bool bufferedInput;
    private float lastAttackTime;

    private void Start()
    {
        anim = GetComponent<Animator>();
        anim.stabilizeFeet = true;
    }

    private void Update()
    {
        ComboReset();
        AttackHandler();
    }
    
    private void AttackHandler()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (!AnimatorState())
            {
                bufferedInput = true;
            }
            else
            {
                AnimationHandler();
            }
        }

        if (bufferedInput && AnimatorState())
        {
            bufferedInput = false;
            AnimationHandler();
        }
    }
    private bool AnimatorState()
    {
        if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= .45f || comboStep == 0)
            return true;
        else return false;
    }
    private void AnimationHandler()
    {
        if (AnimatorState())
        {
            ComboHandler();
        }
    }
    private void ComboReset()
    {
        if (comboStep == 4) ResetValues();
        if (Time.time - lastAttackTime > comboResetTime)
        {
            ResetValues();
        }
    }
    private void ResetValues()
    {
        comboStep = 0;
        anim.ResetTrigger("Attack");
        anim.SetInteger("ComboStep", comboStep);
    }
    private void ComboHandler()
    {
        lastAttackTime = Time.time;
        comboStep++;
        comboStep = Mathf.Clamp(comboStep, 1, 4);
        anim.SetTrigger("Attack");
        anim.SetInteger("ComboStep", comboStep);
    }
>>>>>>> Stashed changes
}
