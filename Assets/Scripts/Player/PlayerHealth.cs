using UnityEngine;

public class PlayerHealth : Health
{
    [SerializeField] internal UIManager uiManager;

    protected override void Die()
    {
        LoadManager.Instance.Restartlevel();
        base.Die();
    }

    public void SetUIManager(UIManager manager)
    {
        uiManager = manager;
        TakeDamage(0);
    }

    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);

        if (uiManager != null)
        {
            uiManager.UpdateHPBar(currentHealth, maxHealth);
        }
    }
}