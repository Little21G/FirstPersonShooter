using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    private float _currentHealth;

    void Start()
    {
        _currentHealth = maxHealth;
        UpdateHealthUI();
    }

    public void TakeDamage(float damageAmount)
    {
        _currentHealth -= damageAmount;
        
        // Prevent health from going below zero
        _currentHealth = Mathf.Max(_currentHealth, 0); 
        
        UpdateHealthUI();

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    private void UpdateHealthUI()
    {
        if (UIManager.Instance != null)
        {
            // This sends BOTH numbers to the UI so it can calculate the percentage!
            UIManager.Instance.UpdateHealthDisplay(_currentHealth, maxHealth);
        }
    }

    private void Die()
    {
        Debug.Log("Player blew themselves up!");
        // Add your game over or respawn logic here later
    }
}