using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryManager : MonoBehaviour
{
    public InputAction inventoryAction;
    public GameObject inventoryMenu;
    private bool menuActivated;

    private void Awake()
    {
        inventoryAction = new InputAction("Inventory", binding: "<Keyboard>/I");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnEnable()
    {
        inventoryAction.Enable();
        inventoryAction.performed += ToggleInventory;
    }
    private void OnDisable()
    {
        inventoryAction.Disable();
        inventoryAction.performed -= ToggleInventory;
    }

    private void ToggleInventory(InputAction.CallbackContext context)
    {
        menuActivated = !menuActivated;
        inventoryMenu.SetActive(menuActivated);
        Time.timeScale = menuActivated ? 0f : 1f;
    }

    public static void AddItem(string itemName, Sprite icon, int quantity)
    {
        // Log pickup for debugging
        Debug.Log($"Collected: {itemName} x{quantity}");
    }
}
