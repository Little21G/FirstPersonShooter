using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float health = 100f;
    public Color hitColor = Color.red;
    
    private Color _originalColor;
    private Renderer _renderer;

    void Awake()
    {
        _renderer = GetComponent<Renderer>();
        if (_renderer != null) _originalColor = _renderer.material.color;
    }

    public void TakeDamage(float amount)
    {
        health -= amount;
        
        if (_renderer != null)
        {
            _renderer.material.color = hitColor;
            CancelInvoke(nameof(ResetColor));
            Invoke(nameof(ResetColor), 0.1f);
        }

        if (health <= 0) Die();
    }

    void ResetColor() => _renderer.material.color = _originalColor;

    void Die() => Destroy(gameObject);
}