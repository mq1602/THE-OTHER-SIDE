using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public Image healthBar;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    public void TakeDamage(int damage)
{
    currentHealth -= damage;

    if (currentHealth < 0)
        currentHealth = 0;

    Debug.Log("PLAYER HP NOW: " + currentHealth);

    UpdateHealthBar();

    if (currentHealth <= 0)
    {
        Die();
    }
}

    public void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.fillAmount =
                (float)currentHealth / maxHealth;
        }
    }

    public void Die()
    {
        DeathManager.Instance.Die(DeathCause.Enemy);
    }
}