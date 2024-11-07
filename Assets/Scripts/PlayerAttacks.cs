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
}
