using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    public static PlayerController2D instance;

    [Header("VFX")]
    [SerializeField] Transform playerObject;
    [SerializeField] Animator anim;

    [Header("Movement")]
    [SerializeField] float moveSpeed = 6f;

    [Header("Dash")]
    [SerializeField] float dashSpeed = 20f;
    [SerializeField] float dashDuration = 0.15f;
    [SerializeField] float dashCooldown = 0.5f;

    Rigidbody2D rb;
    Vector2 moveInput;
    Vector2 dashDirection = Vector2.right;

    bool isDashing;
    bool canDash = true;
    Camera mainCam;
    [HideInInspector] public bool facingRight = true;

    void Awake()
    {
        instance = this;
        rb = GetComponent<Rigidbody2D>();
        mainCam = Camera.main;
    }

    void OnEnable()
    {
        InputManager.Inputs.Player.Move.performed += OnMove;
        InputManager.Inputs.Player.Move.canceled += OnMove;
        InputManager.Inputs.Player.Dash.performed += OnDash;
    }

    void OnDisable()
    {
        InputManager.Inputs.Player.Move.performed -= OnMove;
        InputManager.Inputs.Player.Move.canceled -= OnMove;
        InputManager.Inputs.Player.Dash.performed -= OnDash;
    }

    void Update()
    {
        FaceMouse();
        AnimationHandler();
    }

    void FixedUpdate()
    {
        if (!isDashing)
        {
            rb.linearVelocity = moveInput * moveSpeed;
        }
    }

    void FaceMouse()
    {
        Vector3 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = mainCam.ScreenToWorldPoint(mouseScreenPos);

        if (mouseWorldPos.x > transform.position.x)
        {
            playerObject.localScale = Vector3.one; // facing right
            facingRight = true;
        }

        else
        {
            playerObject.localScale = new Vector3(-1f, 1f, 1f); // facing left
            facingRight = false;
        }
    }

    void AnimationHandler()
    {
        anim.SetFloat("MoveSpeed", Mathf.Abs(rb.linearVelocity.magnitude));
        anim.SetFloat("Backwards", facingRight ? -moveInput.x : moveInput.x);
    }

    void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>().normalized;
        if (moveInput != Vector2.zero)
        {
            dashDirection = moveInput;
        }
    }

    void OnDash(InputAction.CallbackContext context)
    {
        if (canDash)
        {
            StartCoroutine(Dash());
        }
    }

    IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;

        rb.linearVelocity = dashDirection * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
}
