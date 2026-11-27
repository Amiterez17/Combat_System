using UnityEngine;

// Shared health script for both the player and the enemies
public class Health : MonoBehaviour
{
    public int maxHealth = 100;

    private int currentHealth;

    private void Awake()
    {
        if (maxHealth <= 0)
        {
            Debug.LogWarning($"{gameObject.name}: maxHealth must be greater than 0. Resetting to 100.");
            maxHealth = 100;
        }
        currentHealth = maxHealth;
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public bool IsDead()
    {
        return currentHealth <= 0;
    }

    public void TakeDamage(int damage)
    {
        if (IsDead() || damage <= 0) return;

        currentHealth -= damage;

        // Health never drops below 0
        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        Debug.Log($"{gameObject.name} Health: {currentHealth}");
    }
}
