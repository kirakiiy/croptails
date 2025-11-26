using System;
using UnityEngine;

public class Player : MonoBehaviour
{

    public float xInput;
    public float yInput;
    public Rigidbody2D rb;
    public Animator anim;
    [SerializeField] private bool facingRight = true;
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float jumpForce = 8;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim =GetComponentInChildren<Animator>();
    }
    private void Update()
    {
        HandleInput();
        HandleMovement();
        HandleAnimations();
        HandleFilp();
    }

    private void HandleAnimations()
    {
        bool isMoving = rb.linearVelocity.x != 0;
        anim.SetBool("isMoving", isMoving);
    }

    private void HandleInput()
    {
        xInput = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
    }
    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private void HandleMovement()
    {
        rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocity.y);
    }

    private void HandleFilp()
    {
        if (rb.linearVelocity.x>0&&facingRight ==false)
            Filp();
        else if (rb.linearVelocity.x<0&&facingRight==true)
            Filp();
    }
    private void Filp()
    {
        transform.Rotate(0, 180, 0);
        facingRight = !facingRight;
    }
}
