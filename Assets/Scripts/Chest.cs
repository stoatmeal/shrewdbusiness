using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Chest : MonoBehaviour
{
    public GameObject dialoguePanel;
    public Image portraitImage;
    public TextMeshProUGUI dialogueText;
    public float typingSpeed = 0.04f;

    public string lockedMessage;
    public string unlockedMessage;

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

        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }

    void Interact()
    {
        if (playerInventory != null && playerInventory.HasItem("key"))
        {
            playerInventory.RemoveItem("key");
            playerInventory.AddItem("potion");
            hasBeenOpened = true;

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