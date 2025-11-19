using UnityEngine;

public class Hit : MonoBehaviour
{
    [SerializeField] internal int damage = 10;
    [SerializeField] internal Team team;

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleCollision(other.gameObject);
    }

    private void HandleCollision(GameObject other)
    {
        if (other.TryGetComponent<Health>(out Health otherHealth))
        {
            // Ќаносим урон только если команды разные
            if (otherHealth.UnitTeam != this.team)
            {
                otherHealth.TakeDamage(damage);
                SoundManager.Instance.Play("Hit");
            }
        }
    }
}