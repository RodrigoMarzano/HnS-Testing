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

    #region StateChecks
        private bool AnimatorState()
        {
            return (anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= .45f || comboStep == 0) ;
        }
        public bool IsIdle()
        {
            return (anim.GetCurrentAnimatorStateInfo(0).IsName("Idle") && AnimationInProgress());
        }
        public bool IsAttacking()
        {
            return comboStep > 0 && anim.GetCurrentAnimatorStateInfo(0).IsName("Attack" + comboStep);
        }
        public bool AnimationInProgress()
        {
            return (anim.GetCurrentAnimatorStateInfo(0).normalizedTime < anim.GetCurrentAnimatorStateInfo(0).length - .2f) ;
        }
    #endregion
    #region Handlers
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
            anim.ResetTrigger("Attack");
            anim.SetInteger("ComboStep", comboStep);
        }
        private IEnumerator CanConitnue()
        {
            canContinue = false;
            yield return new WaitForSeconds(1.5f);
            ResetValues();
            canContinue = true;
        }
    #endregion
}
