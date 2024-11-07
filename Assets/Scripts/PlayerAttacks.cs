using System.Collections;
using UnityEngine;

public class PlayerAttacks : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private float comboResetTime = 2f;

    private Animator anim;
    private int comboStep = 0;
    private bool bufferedInput;
    private bool canContinue = true;
    private float lastAttackTime;

    private void Start()
    {
        anim = GetComponentInChildren<Animator>();
        //anim.stabilizeFeet = true;
        
    }

    private void Update()
    {
        ComboReset();
        AttackHandler();
    }

    private void AttackHandler()
    {

        if (Input.GetMouseButtonDown(0) && canContinue)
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
    private void ComboHandler()
    {
        lastAttackTime = Time.time;
        comboStep++;
        comboStep = Mathf.Clamp(comboStep, 1, 4);
        anim.SetTrigger("Attack");
        anim.SetInteger("ComboStep", comboStep);
    }
    private void ComboReset()
    {
        if (comboStep == 4)
        {
            ResetValues();
            StartCoroutine(CanConitnue());
        }
        if (Time.time - lastAttackTime > comboResetTime)
        {
            ResetValues();
        }
    }
    private IEnumerator CanConitnue()
    {
        canContinue = false;
        yield return new WaitForSeconds(1.5f);
        canContinue = true;
    }
    private void ResetValues()
    {
        comboStep = 0;
        anim.ResetTrigger("Attack");
        anim.SetInteger("ComboStep", comboStep);
    }
}
