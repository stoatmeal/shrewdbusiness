using UnityEngine;
using UnityEngine.EventSystems;

public class MinigameKey : MonoBehaviour, IPointerDownHandler
{
    public KeyMinigameManager manager;
    public void OnPointerDown(PointerEventData eventData)
    {
        manager.GrabKey();
    }
}