using UnityEngine;
using UnityEngine.EventSystems;

public class MinigameExit : MonoBehaviour, IPointerEnterHandler
{
    public KeyMinigameManager manager;
    public void OnPointerEnter(PointerEventData eventData)
    {
        manager.TryCompleteMinigame();
    }
}