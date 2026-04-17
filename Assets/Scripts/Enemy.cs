using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform detectionPoint;
    [SerializeField] private Transform attackTriggerPoint;
    [SerializeField] private Transform fallCheck;
    [SerializeField] private Transform hitPoint;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private HealthbarBehaviour healthbar;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private CameraShake shaker;
    [SerializeField] private AudioManager audioManager;
    [Header("=====General Stats=====")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int attackDamage = 40;
    [SerializeField] private float attackCooldown = 2.5f;
    [SerializeField] private float moveSpeed = 2f;
    [Header("=====Punch=====")]
    [SerializeField] private float punchRange = 0.5f;
    [SerializeField] private float offsetX = 0.0f;
    [SerializeField] private float offsetY = 0.0f;
    [Header("=====Player Detection/Movement=====")]
    [SerializeField] private float detectionWidth = 2f;
    [SerializeField] private float detectionHeight = 1f;
    [Header("=====Attack Trigger Range=====")]
    [SerializeField] private float attackWidth = 1f;
    [SerializeField] private float attackHeight = 1f;

    private Transform player;
    private int currentHealth;
    private int knockback = 1;
    private float nextAttackTime = 0f;
    private bool isEnemyOnRight = true;
    private bool isPlayerInRange;
    private int lastDamage = 0;
    // Start is called before the first frame update
    void Start()
    {
        currentHealth = maxHealth;
        healthbar.SetHealth(currentHealth, maxHealth);
        player = GameObject.FindGameObjectWithTag("Player").transform;  // Get player reference
    }

    void Update()
    {
        if (player != null)
        {
            if (Physics2D.OverlapCircle(fallCheck.position, 0.2f, groundLayer) && rb.velocity.y <= 0.0f){
                animator.SetBool("airBorne", false);
            }
            if (animator.GetBool("airBorne")){
                return;
            }
            // Update facing direction based on player position
            isEnemyOnRight = transform.position.x > player.position.x;

            // Check if player is in detection range
            Vector2 detectionPosition = detectionPoint.position;
            Collider2D playerInRange = Physics2D.OverlapBox(detectionPosition, 
                                                          new Vector2(detectionWidth, detectionHeight), 
                                                          0f, 
                                                          playerLayer);
            
            // Check if player is in attack range
            Vector2 attackPosition = attackTriggerPoint.position;
            Collider2D playerInAttackRange = Physics2D.OverlapBox(attackPosition,
                                                               new Vector2(attackWidth, attackHeight),
                                                               0f,
                                                               playerLayer);

            isPlayerInRange = playerInRange != null;


            if (playerInAttackRange != null && Time.time >= nextAttackTime)
            {
                // Player is in attack range and cooldown is ready
                animator.SetTrigger("attack");
                nextAttackTime = Time.time + attackCooldown;
                rb.velocity = Vector2.zero;  // Stop moving while attacking
            }
            else if (isPlayerInRange && Time.time >= nextAttackTime)
            {
                animator.SetBool("walk", true);
                float moveDirection = isEnemyOnRight ? -1f : 1f;
                rb.velocity = new Vector2(moveDirection * moveSpeed, rb.velocity.y);
            }
            else
            {
                animator.SetBool("walk", false);
            }

            if (!animator.GetCurrentAnimatorStateInfo(0).IsName("attack")){
                FlipSprite();
            }

        }
    }



    void hitFrame()
    {
        Vector2 punchPosition = new Vector2(hitPoint.position.x + offsetX, hitPoint.position.y + offsetY);
        Collider2D hitPlayer = Physics2D.OverlapCircle(punchPosition, punchRange, playerLayer);

        if (hitPlayer != null){
            hitPlayer.GetComponent<PlayerCombat>().TakeDamage(attackDamage);
        }
    }

    public void TakeDamage(int damage, bool upWards, bool wallHit)
    {
        lastDamage = damage;
        Debug.Log("Enemy took " + damage + " damage");
        currentHealth -= damage;
        healthbar.SetHealth(currentHealth, maxHealth);

        animator.SetBool("airBorne", true);
        animator.SetTrigger("Dayak");
        nextAttackTime = Time.time + attackCooldown;

        // Apply force in opposite direction of where enemy is facing
        float direction = isEnemyOnRight ? 1f : -1f;  // Reversed direction for knockback

        if (damage > 200)
            knockback = 20;
        else if (damage > 150)
            knockback = 15;
        else if (damage > 100)
            knockback = 10;
        else if (damage > 50)
            knockback = 5;
        else
            knockback = 1;
        if (currentHealth <= 0){
            Die();
        }
        if (upWards)
            rb.AddForce(new Vector2(0.3f * direction * knockback, knockback), ForceMode2D.Impulse);
        else if (wallHit)
            rb.AddForce(new Vector2(-direction * knockback, 0), ForceMode2D.Impulse);
        else
            rb.AddForce(new Vector2(direction * knockback, 0.5f * knockback), ForceMode2D.Impulse);


    }

    void Die(){
        animator.SetBool("Dead", true);
        GetComponent<Collider2D>().enabled = false;
        rb.bodyType = RigidbodyType2D.Static;
        this.enabled = false;
        healthbar.gameObject.SetActive(false);
    }

    // You can use this method to flip the sprite
    private void FlipSprite()
    {
        transform.localScale = new Vector3(isEnemyOnRight ? 1f : -1f, 1f, 1f);
    }

    // Update the OnDrawGizmosSelected to show both detection areas
    void OnDrawGizmosSelected()
    {
        if (detectionPoint != null && attackTriggerPoint != null){
            // Draw movement detection area
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(detectionPoint.position, 
                               new Vector3(detectionWidth, detectionHeight, 0));

            // Draw attack detection area
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(attackTriggerPoint.position, 
                               new Vector3(attackWidth, attackHeight, 0));
        }



        if (hitPoint != null){
            Vector2 punchPosition = new Vector2(hitPoint.position.x + offsetX, hitPoint.position.y + offsetY);
            Gizmos.DrawWireSphere(punchPosition, punchRange);
        }
        

        if (fallCheck != null){
            Gizmos.DrawWireSphere(fallCheck.position, 0.2f);
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & wallLayer) != 0)
        {
            OnWallCollision();
        }
    }

    private void OnWallCollision()
    {
        Debug.Log(rb.velocity.x);
        if (lastDamage > 150)
        {
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
            StartCoroutine(shaker.Shake(0.1f, 0.2f));
            audioManager.PlaySFX(audioManager.hit);
            TakeDamage(150, false, true);
        }
    }

}


