using System.Diagnostics;
using UnityEngine;
using UnityEngine.U2D;

public class PlatformerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float knockbackForce = 10f;
    private float moveDir = 0;

    private Rigidbody2D rb;

    private bool isGrounded = false;
    private bool onPlatform = false;
    private bool gettingKnockback = false;
    private bool hasPirateToken = false;
    private bool hasDoubleJumped = false;
    public Transform groundCheck;
    public float groundCheckRadius = .2f;
    public LayerMask groundLayer;
    public LayerMask platformLayer;
    private Animator animator;
    private SpriteRenderer sprite;
    private Vector3 spawnLocation;

    public GameObject sfxPlayer;
    public GameObject jumpSfxPlayer;
    public GameObject pirateTokenSfxPlayer;
    public GameObject hurtSfxPlayer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        spawnLocation = transform.position;
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.A)) moveDir = -1; //left
        if (Input.GetKey(KeyCode.D)) moveDir = 1; //right

        if(
            (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) || //pressing none
            (Input.GetKey(KeyCode.A)&& Input.GetKey(KeyCode.D)) //pressing both
            ) moveDir = 0;

        if(!gettingKnockback) rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);
        
        if (rb.linearVelocity.x < 0) sprite.flipX = true;
        else if (rb.linearVelocity.x > 0) sprite.flipX = false;

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        if (isGrounded || onPlatform) animator.SetBool("IsJumping", false);
        else animator.SetBool("IsJumping", true);

        if (isGrounded || onPlatform)
        {
            hasDoubleJumped = false;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded || onPlatform)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                GameObject temp = Instantiate(jumpSfxPlayer, transform.position, Quaternion.identity);
                Destroy(temp, 1.0f);
            }
            else if (hasPirateToken == true && hasDoubleJumped == false)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                hasDoubleJumped = true;
                GameObject temp = Instantiate(jumpSfxPlayer, transform.position, Quaternion.identity);
                Destroy(temp, 1.0f);
            }
        }

        if (transform.position.y < -50)
        {
            transform.position = spawnLocation;
        }
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        onPlatform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);
        Collider2D platform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);
        if (onPlatform) transform.SetParent(platform.transform);
        else transform.SetParent(null); 

        if (isGrounded) gettingKnockback = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Coin")) 
        {
            GameObject temp = Instantiate(sfxPlayer, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("PirateToken"))
        {
            hasPirateToken = true;

            GameObject temp = Instantiate(pirateTokenSfxPlayer, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            Destroy(collision.gameObject);
        }
        else if(collision.gameObject.CompareTag("Enemy") && (isGrounded || onPlatform))
        {
            GameObject temp = Instantiate(hurtSfxPlayer, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);

            gettingKnockback = true;
            if(collision.transform.position.x < transform.position.x)
            {
                rb.linearVelocity = new Vector2(knockbackForce, knockbackForce);
            }
            else
            {
                rb.linearVelocity = new Vector2(-knockbackForce, knockbackForce);
            }
        }
    }
}