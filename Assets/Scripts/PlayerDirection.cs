using UnityEngine;

public class PlayerDirectionSprite : MonoBehaviour
{
    public Sprite upSprite;
    public Sprite downSprite;
    public Sprite leftSprite;
    public Sprite rightSprite;

    private SpriteRenderer spriteRenderer;
    private Vector2 moveInput;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        UpdateSpriteDirection();
    }

    void UpdateSpriteDirection()
    {
        if (moveInput == Vector2.zero) return;

        if (Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
        {
            spriteRenderer.sprite = (moveInput.x > 0) ? rightSprite : leftSprite;
        }
        else
        {
            spriteRenderer.sprite = (moveInput.y > 0) ? upSprite : downSprite;
        }
    }
}