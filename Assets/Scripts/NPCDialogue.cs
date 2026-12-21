using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public struct DialogueLine
{
    public string speakerName;
    public Sprite portrait;
    public bool isRightSide;
    [TextArea(2, 5)] public string sentence;
}

public class NPCDialogue : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TextMeshProUGUI nameText;
    public Image leftPortraitImage;
    public Image rightPortraitImage;
    public TextMeshProUGUI dialogueText;
    public bool flipSpriteOnRight = false;

    public RectTransform leftPortraitPos;
    public RectTransform rightPortraitPos;

    public GameObject speechBubble;
    public TextMeshPro bubbleText;
    public string[] bubblePhrases;
    public float phraseSwitchInterval;
    public float detectionRadius;
    public float bobSpeed;
    public float bobHeight;

    public DialogueLine[] dialogueLines;
    public DialogueLine[] repeatDialogueLines;

    public DialogueLine[] keyDialogueLines;
    public DialogueLine[] keyRepeatDialogueLines;
    public DialogueLine[] potionDialogueLines;

    public TitleScreenManager titleScreenManager;

    public float typingSpeed = 0.04f;

    private int currentLineIndex = 0;
    private int currentBubbleIndex = 0;
    private float bubbleTimer = 0f;
    private bool isPlayerNear = false;
    private bool isTyping = false;
    private bool hasTalked = false;
    private bool hasTalkedWithKey = false;
    private Coroutine typingCoroutine;

    private DialogueLine[] currentConversation;

    private Vector3 bubbleStartLocalPos;
    private Transform playerTransform;
    private PlayerController playerMovement;
    private Rigidbody2D playerRb;
    private PlayerInventory playerInventory;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerInventory = playerObj.GetComponent<PlayerInventory>();
        }

        if (speechBubble != null)
        {
            bubbleStartLocalPos = speechBubble.transform.localPosition;
            speechBubble.SetActive(false);
        }

        if (bubbleText != null && bubblePhrases != null && bubblePhrases.Length > 0)
        {
            bubbleText.text = bubblePhrases[0];
        }
    }

    void Update()
    {
        if (speechBubble != null && playerTransform != null)
        {
            float distance = Vector2.Distance(transform.position, playerTransform.position);
            bool shouldShowBubble = !hasTalked && (distance <= detectionRadius) && !dialoguePanel.activeSelf;

            if (speechBubble.activeSelf != shouldShowBubble)
            {
                speechBubble.SetActive(shouldShowBubble);

                if (shouldShowBubble && bubbleText != null && bubblePhrases.Length > 0)
                {
                    currentBubbleIndex = 0;
                    bubbleTimer = 0f;
                    bubbleText.text = bubblePhrases[0];
                }
            }

            if (speechBubble.activeSelf)
            {
                float newY = bubbleStartLocalPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
                speechBubble.transform.localPosition = new Vector3(
                    bubbleStartLocalPos.x,
                    newY,
                    bubbleStartLocalPos.z
                );

                if (bubbleText != null && bubblePhrases != null && bubblePhrases.Length > 1)
                {
                    bubbleTimer += Time.deltaTime;
                    if (bubbleTimer >= phraseSwitchInterval)
                    {
                        bubbleTimer = 0f;
                        currentBubbleIndex = (currentBubbleIndex + 1) % bubblePhrases.Length;
                        bubbleText.text = bubblePhrases[currentBubbleIndex];
                    }
                }
            }
        }

        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            if (!dialoguePanel.activeSelf)
            {
                StartDialogue();
            }
            else if (isTyping)
            {
                StopCoroutine(typingCoroutine);
                dialogueText.text = currentConversation[currentLineIndex].sentence;
                isTyping = false;
            }
            else
            {
                NextLine();
            }
        }
    }

    DialogueLine[] SelectDialogueBranch()
    {
        if (playerInventory != null)
        {
            if (playerInventory.HasItem("key"))
            {
                if (hasTalkedWithKey && keyRepeatDialogueLines != null && keyRepeatDialogueLines.Length > 0)
                {
                    return keyRepeatDialogueLines;
                }
                if (keyDialogueLines != null && keyDialogueLines.Length > 0)
                {
                    return keyDialogueLines;
                }
            }

            if (playerInventory.HasItem("potion"))
            {
                if (potionDialogueLines != null && potionDialogueLines.Length > 0)
                {
                    return potionDialogueLines;
                }
            }
        }

        if (hasTalked && repeatDialogueLines != null && repeatDialogueLines.Length > 0)
        {
            return repeatDialogueLines;
        }

        return dialogueLines;
    }

    void StartDialogue()
    {
        currentConversation = SelectDialogueBranch();
        if (currentConversation == null || currentConversation.Length == 0) return;

        currentLineIndex = 0;
        dialoguePanel.SetActive(true);

        if (speechBubble != null)
        {
            speechBubble.SetActive(false);
        }

        FreezePlayer(true);
        DisplayCurrentLine();
    }

    void NextLine()
    {
        currentLineIndex++;

        if (currentLineIndex < currentConversation.Length)
        {
            DisplayCurrentLine();
        }
        else
        {
            hasTalked = true;

            if (playerInventory != null && playerInventory.HasItem("key"))
            {
                hasTalkedWithKey = true;
            }

            bool finishedPotionQuest = (playerInventory != null && playerInventory.HasItem("potion"));

            if (finishedPotionQuest)
            {
                playerInventory.RemoveItem("potion");
            }

            EndDialogue();

            if (finishedPotionQuest && titleScreenManager != null)
            {
                titleScreenManager.ShowEndScreen();
            }
        }
    }

    void DisplayCurrentLine()
    {
        DialogueLine currentLine = currentConversation[currentLineIndex];
        nameText.text = currentLine.speakerName;

        if (leftPortraitImage != null) leftPortraitImage.gameObject.SetActive(false);
        if (rightPortraitImage != null) rightPortraitImage.gameObject.SetActive(false);

        if (currentLine.portrait != null)
        {
            if (currentLine.isRightSide && rightPortraitImage != null)
            {
                rightPortraitImage.sprite = currentLine.portrait;
                rightPortraitImage.gameObject.SetActive(true);

                Vector3 scale = rightPortraitImage.rectTransform.localScale;
                scale.x = flipSpriteOnRight ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x);
                rightPortraitImage.rectTransform.localScale = scale;
            }
            else if (!currentLine.isRightSide && leftPortraitImage != null)
            {
                leftPortraitImage.sprite = currentLine.portrait;
                leftPortraitImage.gameObject.SetActive(true);
            }
        }

        typingCoroutine = StartCoroutine(TypeLine(currentLine.sentence));
    }


    IEnumerator TypeLine(string line)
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

    void EndDialogue()
    {
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);

        isTyping = false;
        dialoguePanel.SetActive(false);
        currentLineIndex = 0;
        FreezePlayer(false);
    }

    void FreezePlayer(bool freeze)
    {
        if (playerMovement != null) playerMovement.enabled = !freeze;
        if (freeze && playerRb != null) playerRb.linearVelocity = Vector2.zero;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNear = true;
            playerMovement = collision.GetComponent<PlayerController>();
            playerRb = collision.GetComponent<Rigidbody2D>();
            if (playerInventory == null) playerInventory = collision.GetComponent<PlayerInventory>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNear = false;
            EndDialogue();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}