using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro; // Required for TextMeshPro

public class KeyMinigameManager : MonoBehaviour
{
    [Header("Minigame UI")]
    public GameObject minigamePanel;
    public RectTransform handCursor;
    public RectTransform keyIcon;
    public RectTransform entranceSpawnPoint;

    [Header("Aesthetic Arm")]
    public RectTransform armImage;
    public RectTransform armAnchorPoint;
    public float armRotationOffset = -90f;

    [Header("Reward Textbox UI")]
    public GameObject dialoguePanel;        // Drag your existing TextBox here
    public TextMeshProUGUI nameText;        // Drag your existing NameText here
    public Image portraitImage;             // Drag your existing PortraitImage here
    public TextMeshProUGUI dialogueText;    // Drag your existing DialogueText here
    public string rewardMessage = "(You got the key!)";
    public float typingSpeed = 0.04f;

    private Image keyImage;
    private Vector2 keyStartAnchoredPos;
    private bool isPlayerNear = false;
    private bool isPlaying = false;
    private bool isHoldingKey = false;
    private bool keyCollected = false;

    // Tracks the post-win reward message state
    private bool isShowingReward = false;
    private bool isTyping = false;
    private Coroutine typingCoroutine;

    private PlayerController playerMovement;
    private Rigidbody2D playerRb;
    private PlayerInventory playerInventory;

    void Start()
    {
        if (keyIcon != null)
        {
            keyStartAnchoredPos = keyIcon.anchoredPosition;
            keyImage = keyIcon.GetComponent<Image>();
        }
        if (minigamePanel != null)
        {
            minigamePanel.SetActive(false);
        }
    }

    void Update()
    {
        // 1. Handle dismissing the "(You got the key!)" textbox when pressing E
        if (isShowingReward)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (isTyping)
                {
                    StopCoroutine(typingCoroutine);
                    dialogueText.text = rewardMessage;
                    isTyping = false;
                }
                else
                {
                    CloseRewardBox();
                }
            }
            return;
        }

        // 2. Press E near the spot to start the minigame
        if (isPlayerNear && !isPlaying && !keyCollected && Input.GetKeyDown(KeyCode.E))
        {
            StartMinigame();
        }

        if (!isPlaying) return;

        // 3. Move the Hand UI and Arm to follow the mouse cursor
        handCursor.position = Input.mousePosition;
        UpdateArmPosition();

        // 4. Drag the key while holding left-click
        if (isHoldingKey)
        {
            if (Input.GetMouseButton(0))
            {
                keyIcon.position = Input.mousePosition;
            }
            else
            {
                isHoldingKey = false;
                if (keyImage != null) keyImage.raycastTarget = true;
            }
        }
    }

    void UpdateArmPosition()
    {
        if (armImage == null || armAnchorPoint == null || handCursor == null) return;

        armImage.position = armAnchorPoint.position;

        Vector2 startLocal = armAnchorPoint.anchoredPosition;
        Vector2 endLocal = handCursor.anchoredPosition;
        Vector2 direction = endLocal - startLocal;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + armRotationOffset;
        armImage.localRotation = Quaternion.Euler(0f, 0f, angle);

        armImage.sizeDelta = new Vector2(armImage.sizeDelta.x, direction.magnitude);
    }

    public void StartMinigame()
    {
        isPlaying = true;
        isHoldingKey = false;
        keyIcon.anchoredPosition = keyStartAnchoredPos;

        if (keyImage != null) keyImage.raycastTarget = true;

        Cursor.visible = false;
        minigamePanel.SetActive(true);

        if (entranceSpawnPoint != null)
        {
            Canvas parentCanvas = minigamePanel.GetComponentInParent<Canvas>();
            Camera uiCamera = (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
                ? parentCanvas.worldCamera
                : null;

            Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(uiCamera, entranceSpawnPoint.position);

            if (Mouse.current != null)
            {
                Mouse.current.WarpCursorPosition(screenPos);
            }

            handCursor.position = entranceSpawnPoint.position;
        }

        UpdateArmPosition();
        FreezePlayer(true);
    }

    public void GrabKey()
    {
        if (isPlaying)
        {
            isHoldingKey = true;
            if (keyImage != null) keyImage.raycastTarget = false;
        }
    }

    public void FailMinigame()
    {
        if (!isPlaying) return;
        CloseMinigame(true);
    }

    public void TryCompleteMinigame()
    {
        if (isPlaying && isHoldingKey)
        {
            keyCollected = true;
            if (playerInventory != null)
            {
                playerInventory.AddItem("key");
            }

            // Close minigame but keep player frozen while the reward textbox is open
            CloseMinigame(false);
            ShowRewardBox();
        }
    }

    void CloseMinigame(bool unfreezePlayer)
    {
        isPlaying = false;
        isHoldingKey = false;
        if (keyImage != null) keyImage.raycastTarget = true;
        minigamePanel.SetActive(false);
        Cursor.visible = true;

        if (unfreezePlayer)
        {
            FreezePlayer(false);
        }
    }

    void ShowRewardBox()
    {
        if (dialoguePanel == null || dialogueText == null)
        {
            FreezePlayer(false);
            return;
        }

        isShowingReward = true;
        dialoguePanel.SetActive(true);

        // Clear the speaker name and hide the portrait for narrator/system messages
        if (nameText != null) nameText.text = "";
        if (portraitImage != null) portraitImage.gameObject.SetActive(false);

        typingCoroutine = StartCoroutine(TypeRewardText(rewardMessage));
    }

    IEnumerator TypeRewardText(string line)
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

    void CloseRewardBox()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        isTyping = false;
        isShowingReward = false;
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
            if (isPlaying)
            {
                CloseMinigame(true);
            }
        }
    }

    private void OnDisable()
    {
        Cursor.visible = true;
    }
}