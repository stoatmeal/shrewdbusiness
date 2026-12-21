using UnityEngine;
using UnityEngine.EventSystems;

public class MinigameKey : MonoBehaviour, IPointerDownHandler
{
    public KeyMinigameManager manager;

    // Fires when the player clicks and holds the key
    public void OnPointerDown(PointerEventData eventData)
    {
        manager.GrabKey();
    }
}