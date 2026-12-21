using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Chest : MonoBehaviour
{
    [Header("Sprite Swap (Optional)")]
    public SpriteRenderer spotSpriteRenderer; // Drag this object's SpriteRenderer here (optional)
    public Sprite openedSprite;               // Drag an "opened chest/door" sprite here (optional)

    [Header("Textbox UI")]
    public GameObject dialoguePanel;          // Drag your existing TextBox here
    public Image portraitImage;               // Drag your existing PortraitImage here
    public TextMeshProUGUI dialogueText;      // Drag your existing DialogueText here
    public float typingSpeed = 0.04f;

    [Header("Messages")]
    public string lockedMessage = "(It's locked tightly. You need a key.)";
    public string unlockedMessage = "(You used the key and found a potion!)";

    private bool isPlayerNear = false;
    private bool hasBeenOpened = false;
    private bool isShowingMessage = false;
    private bool isTyping = false;
    private string currentMessage = "";
    private Coroutine typingCoroutine;

    private PlayerController playerMovement;
    private Rigidbody2D playerRb;
    private PlayerInventory playerInventory;

    void Update()
    {
        // 1. Handle advancing or closing the textbox
        if (isShowingMessage)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (isTyping)
                {
                    StopCoroutine(typingCoroutine);
                    dialogueText.text = currentMessage;
                    isTyping = false;
                }
                else
                {
                    CloseMessageBox();
                }
            }
            return;
        }

        // 2. Interact when pressing E near the spot
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }

    void Interact()
    {
        if (playerInventory != null && playerInventory.HasItem("key"))
        {
            // Swap "key" for "potion" (automatically hides the top-right key HUD icon)
            playerInventory.RemoveItem("key");
            playerInventory.AddItem("potion");
            hasBeenOpened = true;

            // Change sprite to opened version if assigned
            if (spotSpriteRenderer != null && openedSprite != null)
            {
                spotSpriteRenderer.sprite = openedSprite;
            }

            ShowMessageBox(unlockedMessage);
        }
        else
        {
            ShowMessageBox(lockedMessage);
        }
    }

    void ShowMessageBox(string message)
    {
        if (dialoguePanel == null || dialogueText == null) return;

        currentMessage = message;
        isShowingMessage = true;
        dialoguePanel.SetActive(true);
        FreezePlayer(true);

        if (portraitImage != null) portraitImage.gameObject.SetActive(false);

        typingCoroutine = StartCoroutine(TypeText(message));
    }

    IEnumerator TypeText(string line)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in line.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    void CloseMessageBox()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        isTyping = false;
        isShowingMessage = false;
        dialoguePanel.SetActive(false);
        FreezePlayer(false);
    }

    void FreezePlayer(bool freeze)
    {
        if (playerMovement != null)
        {
            playerMovement.enabled = !freeze;
        }
        if (freeze && playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNear = true;
            playerMovement = collision.GetComponent<PlayerController>();
            playerRb = collision.GetComponent<Rigidbody2D>();
            playerInventory = collision.GetComponent<PlayerInventory>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNear = false;
            if (isShowingMessage)
            {
                CloseMessageBox();
            }
        }
    }
}