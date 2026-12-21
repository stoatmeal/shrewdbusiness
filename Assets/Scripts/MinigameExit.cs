using UnityEngine;
using UnityEngine.EventSystems;

public class MinigameExit : MonoBehaviour, IPointerEnterHandler
{
    public KeyMinigameManager manager;

    // Fires when the player reaches the entrance while holding the key
    public void OnPointerEnter(PointerEventData eventData)
    {
        manager.TryCompleteMinigame();
    }
}