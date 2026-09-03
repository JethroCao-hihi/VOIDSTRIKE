using UnityEngine;
using UnityEngine.InputSystem;
using Photon.Pun;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private PhotonView pv;
    private Vector2 input;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        pv = GetComponent<PhotonView>();

        if (rb != null)
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void Update()
    {
        if (pv != null && !pv.IsMine) return;
        ReadInput();
        UpdateAnimatorAndFlip();
    }

    private void FixedUpdate()
    {
        if (pv != null && !pv.IsMine) return;
        if (rb == null) return;

        Vector2 targetPos = rb.position + input * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(targetPos);
    }

    private void ReadInput()
    {
        Vector2 move = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) move.x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) move.x += 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) move.y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) move.y -= 1f;
        }

        if (Gamepad.current != null)
        {
            Vector2 stick = Gamepad.current.leftStick.ReadValue();
            if (stick.magnitude > 0.01f) move = stick;
        }

        if (move == Vector2.zero)
        {
            try
            {
                float hx = UnityEngine.Input.GetAxisRaw("Horizontal");
                float hy = UnityEngine.Input.GetAxisRaw("Vertical");
                if (Mathf.Abs(hx) > 0.001f || Mathf.Abs(hy) > 0.001f) move = new Vector2(hx, hy);
            }
            catch { }
        }

        input = move.normalized;
    }

    private void UpdateAnimatorAndFlip()
    {
        if (animator != null)
            animator.SetBool("isRun", input != Vector2.zero);

        if (spriteRenderer != null)
        {
            if (input.x < 0f) spriteRenderer.flipX = true;
            else if (input.x > 0f) spriteRenderer.flipX = false;
        }
    }
}