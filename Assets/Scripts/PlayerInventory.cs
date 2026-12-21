using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; 

public class PlayerInventory : MonoBehaviour
{
    public Image itemHUDIcon;
    public Sprite keySprite;
    public Sprite potionSprite;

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