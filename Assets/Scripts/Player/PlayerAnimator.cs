using UnityEngine;

public class PlayerAnimator : BaseAnimator
{
    [Header("Player Specific References")]
    public HeroMove playerMovement;

    private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");

    protected override void Start()
    {
        base.Start();
        if (playerMovement == null) playerMovement = GetComponent<HeroMove>();
    }

    protected override void Update()
    {
        base.Update();
    }

    protected override void UpdateBaseAnimations()
    {
        if (animator == null) return;

        base.UpdateBaseAnimations();

        bool grounded = playerMovement != null ? playerMovement.IsGrounded : false;
        animator.SetBool(IsGrounded, grounded);
    }
}