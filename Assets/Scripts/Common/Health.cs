using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private Team team;
    [SerializeField] protected float maxHealth = 100;
    [SerializeField] protected float currentHealth;

    public Team UnitTeam => team;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    protected virtual void Awake()
    {
        currentHealth = maxHealth;
    }

    public virtual void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }
}

public enum Team
{
    Player,
    Enemy
}