using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Required for UI Image

public class PlayerInventory : MonoBehaviour
{
    [Header("HUD Icon Settings")]
    public Image itemHUDIcon;      // Drag your top-right KeyHUDIcon UI object here
    public Sprite keySprite;       // Drag your Key sprite asset here
    public Sprite potionSprite;    // Drag your Potion sprite asset here

    // List of item names the player currently holds (e.g., "key", "potion")
    public List<string> items = new List<string>();

    void Start()
    {
        UpdateHUD();
    }

    public void AddItem(string itemName)
    {
        string formattedName = itemName.ToLower();
        if (!items.Contains(formattedName))
        {
            items.Add(formattedName);
            UpdateHUD();
        }
    }

    public void RemoveItem(string itemName)
    {
        string formattedName = itemName.ToLower();
        if (items.Contains(formattedName))
        {
            items.Remove(formattedName);
            UpdateHUD();
        }
    }

    public bool HasItem(string itemName)
    {
        return items.Contains(itemName.ToLower());
    }

    // Automatically swaps the top-right icon based on what item you hold
    public void UpdateHUD()
    {
        if (itemHUDIcon == null) return;

        if (HasItem("key"))
        {
            itemHUDIcon.sprite = keySprite;
            itemHUDIcon.gameObject.SetActive(true);
        }
        else if (HasItem("potion"))
        {
            itemHUDIcon.sprite = potionSprite;
            itemHUDIcon.gameObject.SetActive(true);
        }
        else
        {
            itemHUDIcon.gameObject.SetActive(false);
        }
    }
}