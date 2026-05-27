using UnityEngine;

/// <summary>
/// Felülnézetes (Top-Down) karakter mozgás Rigidbody2D segítségével.
/// "Player" GameObject-re kell rakni, amelyen Rigidbody2D is van.
/// Rigidbody2D beállítások: Gravity Scale = 0, Freeze Rotation Z = true
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Mozgás sebesség")]
    public float moveSpeed = 5f;

    [Header("Animátor (opcionális)")]
    public Animator animator;      // Ha van animátor, az irány alapján animálunk

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    void Update()
    {
        // Billentyûzet/gamepad bemenet olvasása
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        moveInput = new Vector2(horizontal, vertical).normalized;

        // Sprite tükrözése mozgás irány alapján
        if (spriteRenderer != null)
        {
            if (horizontal < 0f)
                spriteRenderer.flipX = true;
            else if (horizontal > 0f)
                spriteRenderer.flipX = false;
        }

        // Animátor paraméterek (ha van)
        if (animator != null)
        {
            animator.SetFloat("Speed", moveInput.magnitude);
            animator.SetFloat("Horizontal", horizontal);
            animator.SetFloat("Vertical", vertical);
        }
    }

    void FixedUpdate()
    {
        // A mozgást FixedUpdate-ben végezzük a fizikai pontosságért
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    // ============================================================
    //  Sebesség lekérdezése (más scriptek számára)
    // ============================================================

    public Vector2 GetMoveInput()
    {
        return moveInput;
    }

    public void SetMoveSpeed(float speed)
    {
        moveSpeed = speed;
    }
}