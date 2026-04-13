using UnityEngine;
using TMPro; 
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance; 

    [Header("UI Elements")]
    public TextMeshProUGUI ammoText;
    public Image healthBarFill;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // --- ADDED THIS METHOD ---
    public void UpdateAmmoDisplay(int currentClip, int reserveAmmo)
    {
        if(ammoText != null)
        {
            ammoText.text = currentClip.ToString() + " / " + reserveAmmo.ToString();
        }
    }

    public void UpdateHealthDisplay(float currentHealth, float maxHealth)
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = currentHealth / maxHealth;
        }
    }
}