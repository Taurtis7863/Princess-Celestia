using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.U2D;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    private float moveDir = 0;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sprite;
    private bool isGrounded = false;
    public Transform groundCheck;
    public float groundCheckRadius = .2f;
    public LayerMask groundLayer;

    private void Start()
    {
       rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        
    }
void Update()
    {
        if (Input.GetKey(KeyCode.A)) moveDir = -1; //left
        if (Input.GetKey(KeyCode.D)) moveDir = 1; //Right

        if (
            (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) || //Pressing None
            (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D)) //Pressing Both
            ) moveDir = 0;
        rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);
        if (rb.linearVelocity.x < 0) sprite.flipX = false;
        else if (rb.linearVelocity.x > 0) sprite.flipX = true;
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
       animator.SetFloat("Speed",Mathf.Abs(rb.linearVelocity.x));
        {
            if (rb.linearVelocity.x < 0) sprite.flipX = false;
            else if (rb.linearVelocity.x > 0) sprite.flipX = true;
        }
    }
    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }


}
