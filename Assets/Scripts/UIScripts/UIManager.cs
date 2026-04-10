using UnityEngine;
using TMPro; 
using UnityEngine.UI; // NEW: Required to use UI Images like health bars!

public class UIManager : MonoBehaviour
{
    public static UIManager Instance; 

    [Header("UI Elements")]
    public TextMeshProUGUI ammoText;
    public Image healthBarFill; // NEW: Slot for your vertical health bar

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void UpdateAmmoDisplay(int currentClip, int reserveAmmo)
    {
        if(ammoText != null)
        {
            ammoText.text = currentClip.ToString() + " / " + reserveAmmo.ToString();
        }
    }

    // NEW: Updates the visual fill of the health bar
    public void UpdateHealthDisplay(float currentHealth, float maxHealth)
    {
        if (healthBarFill != null)
        {
            // fillAmount expects a decimal between 0 and 1 (e.g., 75 / 100 = 0.75)
            healthBarFill.fillAmount = currentHealth / maxHealth;
        }
    }
}