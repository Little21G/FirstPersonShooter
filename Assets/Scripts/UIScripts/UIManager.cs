using UnityEngine;
using TMPro; 

public class UIManager : MonoBehaviour
{
    public static UIManager Instance; 

    [Header("UI Elements")]
    public TextMeshProUGUI ammoText;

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
}