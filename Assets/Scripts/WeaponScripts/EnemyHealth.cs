using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 100f;
    private float _currentHealth;

    [Header("Visual Feedback")]
    public Color hitColor = Color.red;
    private Color _originalColor;
    private Renderer _renderer;

    void Start()
    {
        _currentHealth = maxHealth;
        _renderer = GetComponent<Renderer>();
        if (_renderer != null) _originalColor = _renderer.material.color;
    }

    public void TakeDamage(float amount)
    {
        _currentHealth -= amount;
        Debug.Log($"{gameObject.name} took {amount} damage! HP: {_currentHealth}");

        // Flash Red when hit
        StopAllCoroutines(); // Reset flash if hit rapidly
        StartCoroutine(FlashRed());

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    private System.Collections.IEnumerator FlashRed()
    {
        if (_renderer != null)
        {
            _renderer.material.color = hitColor;
            yield return new WaitForSeconds(0.1f);
            _renderer.material.color = _originalColor;
        }
    }

    void Die()
    {
        // You can add death particles or sounds here
        Debug.Log($"{gameObject.name} DIED!");
        Destroy(gameObject);
    }
}