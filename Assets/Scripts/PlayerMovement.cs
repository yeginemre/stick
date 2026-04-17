using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    private float horizontalInput;
    private float speed = 10.0f;
    private float jumpForce = 20.0f;
    private float dashForce = 20.0f;
    public static bool isDashing = false;
    public static bool directionRight = true;
    private bool isGrounded = true;
    private float dashDuration = 0.2f;  // Add this to control dash duration

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Animator animator;
    [SerializeField] private AudioManager audioManager;


    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("dayagiYedik") || isDashing) return;

        if (Input.GetKeyDown(KeyCode.LeftShift) && !isDashing && !animator.GetBool("bigCharging")){
            PlayerStats.ToggleMovement(true);
            StartCoroutine(Dash());
        }
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
        animator.SetBool("isJumping", !isGrounded);

        if (!PlayerStats.canMove) return;  // Skip movement if canMove is false

        horizontalInput = Input.GetAxis("Horizontal");
        Flip();

        if (isGrounded && Input.GetButtonDown("Jump")){
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            audioManager.PlaySFX(audioManager.jump);
        }

        if (Input.GetButtonUp("Jump") && rb.velocity.y > 0f){
            rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.5f);
        }


    }

    IEnumerator Dash()
    {
        isDashing = true;
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("bigPunch")){ // these animations won't cancel with dash
            animator.SetTrigger("dash");

        }
        audioManager.PlaySFX(audioManager.dash);
        rb.velocity = new Vector2(dashForce * (directionRight? 1 : -1), 0f);   
        yield return new WaitForSeconds(dashDuration);
        
        isDashing = false;
    }



    private void FixedUpdate()
    {
        if (!isDashing && PlayerStats.canMove) {  // Only move if not dashing and movement is allowed
            rb.velocity = new Vector2(horizontalInput * speed, rb.velocity.y);
        }
        else if (!PlayerStats.canMove)
        {
            rb.velocity = new Vector2(0, rb.velocity.y);  // Stop horizontal movement but keep vertical
        }
        animator.SetFloat("xVelocity", Mathf.Abs(rb.velocity.x));
        animator.SetFloat("yVelocity", rb.velocity.y);
    }


    private void Flip(){
        if (directionRight && horizontalInput < 0f || !directionRight && horizontalInput > 0f){
            directionRight = !directionRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }

    // frame event function
    void RunStep()
    {
        if (isGrounded)
        {
            audioManager.PlaySFX(audioManager.runStep);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, 0.2f);
    }

}
