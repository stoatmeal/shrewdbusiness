using UnityEngine;
using UnityEngine.EventSystems;

public class MinigameWall : MonoBehaviour, IPointerEnterHandler
{
    public KeyMinigameManager manager;

    // Fires if the mouse leaves the safe L-path and touches the background wall
    public void OnPointerEnter(PointerEventData eventData)
    {
        manager.FailMinigame();
    }
}