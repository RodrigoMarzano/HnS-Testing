using UnityEngine;
using System;

public abstract class AnimatorBrain : MonoBehaviour
{
    private readonly static int[] animations =
    {
        Animator.StringToHash("IDLE"),
        Animator.StringToHash("RUN"),
        Animator.StringToHash("JUMP"),
        Animator.StringToHash("FALL"),
        Animator.StringToHash("DOUBLE_JUMP"),
        Animator.StringToHash("LIGHT_ATK_1"),
        Animator.StringToHash("LIGHT_ATK_2"),
        Animator.StringToHash("LIGHT_ATK_3"),
        Animator.StringToHash("LIGHT_ATK_4"),
        Animator.StringToHash("LIGHT_ATK_5"),
        Animator.StringToHash("HURT_1"),
        Animator.StringToHash("HURT_2"),
        Animator.StringToHash("HURT_3"),
        Animator.StringToHash("DEATH_1"),
        Animator.StringToHash("DEATH_2"),
        Animator.StringToHash("DEATH_3"),
    };

    [HideInInspector]public Animator anim;
    private Animations currentAnimation;
    private bool layerLocked;
    private Action<int> DefaultAnimation;

    protected void Initialize(Animations startingAnimation, Animator animator, Action<int> DefaultAnimation)
    {
        layerLocked = false;
        currentAnimation = startingAnimation;
        this.anim = animator;
        this.DefaultAnimation = DefaultAnimation;   
    }

    public Animations GetCurrentAnimation()
    {
        return currentAnimation;
    }

    public void SetLocked(bool lockLayer)
    {
        layerLocked = lockLayer;
    }

    public void Play(Animations animation, bool lockLayer, bool bypassLock, float crossfade = 0.2f)
    {
        if (animation == Animations.NONE)
        {
            DefaultAnimation(0);
            return;
        }

        if (layerLocked && !bypassLock) return;
        layerLocked = lockLayer;

        if (bypassLock)
            foreach (var item in anim.GetBehaviours<OnExit>())
                    item.cancel = true;

        if (currentAnimation == animation) return;

        currentAnimation = animation;
        anim.CrossFade(animations[(int)currentAnimation], crossfade);
    }
}

public enum Animations
{
    IDLE,
    RUN,
    JUMP,
    FALL,
    DOUBLE_JUMP,
    LIGHT_ATK_1,
    LIGHT_ATK_2,
    LIGHT_ATK_3,
    LIGHT_ATK_4,
    LIGHT_ATK_5,
    HURT_1,
    HURT_2,
    HURT_3,
    DEATH_1,
    DEATH_2,
    DEATH_3,
    NONE
}
