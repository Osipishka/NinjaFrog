using UnityEngine;

public class BaseAnimator : MonoBehaviour
{
    [Header("Base Animation References")]
    public Animator animator;
    public Rigidbody2D rb;

    [Header("Movement Settings")]
    public float movementThreshold = 0.1f;

    protected bool isFacingRight = true;

    protected static readonly int IsMoving = Animator.StringToHash("IsMoving");

    protected virtual void Start()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();
    }

    protected virtual void Update()
    {
        UpdateBaseAnimations();
    }

    protected virtual void UpdateBaseAnimations()
    {
        if (animator == null) return;

        bool isMoving = Mathf.Abs(GetHorizontalVelocity()) > movementThreshold;
        animator.SetBool(IsMoving, isMoving);
    }

    protected virtual float GetHorizontalVelocity()
    {
        return rb != null ? rb.velocity.x : 0f;
    }

    protected void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    protected void UpdateFacingDirection(float horizontalInput)
    {
        if (horizontalInput > 0 && !isFacingRight)
        {
            Flip();
        }
        else if (horizontalInput < 0 && isFacingRight)
        {
            Flip();
        }
    }
}