using UnityEngine;

public class EnemyPatrol : BaseAnimator
{
    [Header("Patrol Settings")]
    public Transform pointA;
    public Transform pointB;
    public float moveSpeed = 2f;
    public float waitTime = 2f;

    [Header("Obstacle Detection")]
    public LayerMask groundLayer;
    public LayerMask obstacleLayer;
    public float detectionDistance = 1f;

    private Transform currentTarget;
    private bool isWaiting = false;
    private float waitTimer = 0f;

    protected override void Start()
    {
        base.Start();
        currentTarget = pointA;
    }

    protected override void Update()
    {
        base.Update();

        if (!isWaiting)
        {
            Patrol();
        }
        else
        {
            WaitAtPoint();
        }
    }

    private void Patrol()
    {
        Vector2 direction = (currentTarget.position - transform.position).normalized;
        if (rb != null)
        {
            rb.velocity = new Vector2(direction.x * moveSpeed, rb.velocity.y);
        }

        UpdateFacingDirection(direction.x);

        if (Vector2.Distance(transform.position, currentTarget.position) < 0.1f)
        {
            StartWaiting();
        }

        CheckForObstacles();
    }

    private void CheckForObstacles()
    {
        Vector2 rayDirection = isFacingRight ? Vector2.right : Vector2.left;

        RaycastHit2D wallHit = Physics2D.Raycast(transform.position, rayDirection, detectionDistance, obstacleLayer);

        Vector2 groundCheckPos = (Vector2)transform.position + rayDirection * 0.5f;
        RaycastHit2D groundHit = Physics2D.Raycast(groundCheckPos, Vector2.down, detectionDistance, groundLayer);

        if (wallHit.collider != null || groundHit.collider == null)
        {
            SwitchTarget();
        }
    }

    private void StartWaiting()
    {
        isWaiting = true;
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }
    }

    private void WaitAtPoint()
    {
        waitTimer += Time.deltaTime;
        if (waitTimer >= waitTime)
        {
            isWaiting = false;
            waitTimer = 0f;
            SwitchTarget();
        }
    }

    private void SwitchTarget()
    {
        currentTarget = currentTarget == pointA ? pointB : pointA;
    }

    void OnDrawGizmosSelected()
    {
        if (pointA != null && pointB != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(pointA.position, pointB.position);
            Gizmos.DrawWireSphere(pointA.position, 0.3f);
            Gizmos.DrawWireSphere(pointB.position, 0.3f);
        }

        Vector2 rayDirection = isFacingRight ? Vector2.right : Vector2.left;
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, rayDirection * detectionDistance);

        Vector2 groundCheckPos = (Vector2)transform.position + rayDirection * 0.5f;
        Gizmos.DrawRay(groundCheckPos, Vector2.down * detectionDistance);
    }
}