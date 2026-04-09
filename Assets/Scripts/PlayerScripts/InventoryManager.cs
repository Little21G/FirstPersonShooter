using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    [Header("Weapon Setup")]
    [Tooltip("Drag your 3 weapon GameObjects here")]
    public GameObject[] weapons = new GameObject[3]; 

    [Header("UI Setup")]
    [Tooltip("Drag your 3 Hotbar Slot Images here")]
    public Image[] slotBackgrounds = new Image[3];
    
    public Color activeColor = new Color(1f, 1f, 1f, 1f); // Solid White
    public Color inactiveColor = new Color(1f, 1f, 1f, 0.3f); // Transparent White

    private int _currentWeaponIndex = 0;

    void Start()
    {
        // Equip the first weapon as soon as the game starts
        EquipWeapon(0); 
    }

    void Update()
    {
        // Read the New Input System keyboard directly for the number row
        if (Keyboard.current.digit1Key.wasPressedThisFrame) EquipWeapon(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) EquipWeapon(1);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) EquipWeapon(2);
    }

private void EquipWeapon(int index)
    {
        Debug.Log("Player pressed button for slot: " + index);

        // Safety check 1: Is the index out of bounds?
        if (index < 0 || index >= weapons.Length) 
        {
            Debug.LogError("Slot " + index + " doesn't exist!");
            return;
        }

        // Safety check 2: Is the slot empty in the Inspector?
        if (weapons[index] == null) 
        {
            Debug.LogWarning("Hold up! Slot " + index + " has no GameObject assigned in the Inspector!");
            return;
        }

        _currentWeaponIndex = index;

        // 1. Toggle the physical weapon models
        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] != null)
            {
                weapons[i].SetActive(i == _currentWeaponIndex); 
            }
        }

        // 2. Update the UI visuals
        UpdateUI();
        
        Debug.Log("Successfully equipped weapon in slot " + index);
    }

    private void UpdateUI()
    {
        for (int i = 0; i < slotBackgrounds.Length; i++)
        {
            if (slotBackgrounds[i] != null)
            {
                // Make the active slot bright and the inactive slots transparent
                slotBackgrounds[i].color = (i == _currentWeaponIndex) ? activeColor : inactiveColor;
            }
        }
    }
}