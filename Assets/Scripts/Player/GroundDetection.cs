using UnityEngine;

public class GroundDetection : MonoBehaviour
{
    [Header("Detection Settings")]
    public Transform detectionPoint;
    public float detectionDistance = 0.1f;
    public LayerMask enemyLayer;

    private HeroMove playerMovement;

    void Start()
    {
        playerMovement = GetComponent<HeroMove>();
    }

    void Update()
    {
        DetectEnemiesUnderneath();
    }

    void DetectEnemiesUnderneath()
    {
        RaycastHit2D hit = Physics2D.Raycast(detectionPoint.position, Vector2.down, detectionDistance, enemyLayer);

        if (hit.collider != null)
        {
            DestroyEnemy(hit.collider.gameObject);

            if (playerMovement != null)
            {
                Rigidbody2D rb = GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.velocity = new Vector2(rb.velocity.x, 5f);
                }
            }
        }
    }

    void DestroyEnemy(GameObject enemy)
    {
        Destroy(enemy);
    }

    void OnDrawGizmosSelected()
    {
        if (detectionPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(detectionPoint.position, detectionPoint.position + Vector3.down * detectionDistance);
        }
    }
}