using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Transform punchPoint;
    [SerializeField] private LayerMask enemyLayers;
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private CameraShake shaker;
    [SerializeField] private TimeManager timeManager;
    [Header("=====General Stats=====")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float punchRange = 0.5f;
    [SerializeField] private float offsetX = 0.0f;
    [SerializeField] private float offsetY = 0.0f;
    [SerializeField] private int attackDamage = 40;
    [SerializeField] private float attackRate = 2f;
    [SerializeField] private bool tigerMode = false;
    public float smashCooldown = 2.5f;
    public float bigChargeCooldown = 2.5f;
    public float upperCutCooldown = 2.5f;

    public float smashTime = 0f;
    public float bigChargeTime = 0f;
    public float upperCutTime = 0f;

    private int currentHealth = 100;
    private float nextAttackTime = 0f;
    private float nextBigAttackTime = 0f;
    private float tripleAttackTime = 0f;

    private bool isCharging = false;
    private float chargeStartTime;
    private float maxChargeTime = 2.5f;
    private int baseChargeDamage = 0;
    private int maxChargeDamage = 250;
    private bool upWards = false;

    // Update is called once per frame
    void Update()
    {
        // Handle tiger mode toggle
        if (Input.GetKey(KeyCode.Tab))  // Changed from GetKeyDown to GetKey
        {
            tigerMode = true;
            animator.SetBool("tigerMode", true);
            PlayerStats.ToggleMovement(false);

            // Only play sound when entering tiger mode
            if (Input.GetKeyDown(KeyCode.Tab)) {
                audioManager.PlayStoppableSFX(audioManager.tigerMode);
            }
            
            // Check for uppercut while in tiger mode
            if (Time.time >= upperCutTime && Input.GetKeyDown(KeyCode.E)) {
                Debug.Log("Uppercut");
                audioManager.StopSFX(audioManager.tigerMode);
                audioManager.PlaySFX(audioManager.upperCut);
                animator.SetTrigger("upperCut");
                upperCutTime = Time.time + upperCutCooldown;
                upWards = true;
            }
        }
        else
        {
            if (tigerMode) {  // Only stop sound if we were in tiger mode
                audioManager.StopSFX(audioManager.tigerMode);
            }
            tigerMode = false;
            animator.SetBool("tigerMode", false);
            PlayerStats.ToggleMovement(true);
        }

        if (Input.GetKeyUp(KeyCode.R) && isCharging)                    // big charge attack logic
        {
            punchRange = 1.2f;
            isCharging = false;
            audioManager.StopSFX(audioManager.charge);
            
            float chargeTime = Mathf.Min(Time.time - chargeStartTime, maxChargeTime);
            float chargePercent = chargeTime / maxChargeTime;

            // Calculate damage based on charge time
            int chargeDamage = Mathf.RoundToInt(Mathf.Lerp(baseChargeDamage, maxChargeDamage, chargePercent));
            attackDamage = chargeDamage;
            animator.SetBool("bigCharging", false);
            audioManager.PlaySFX(audioManager.bigChargeSwing);
        }




        if (Time.time >= nextBigAttackTime && !animator.GetBool("isJumping") && !tigerMode){
            if (Input.GetMouseButtonDown(1)){
                audioManager.PlaySFX(audioManager.bigSwing);            // big attack logic
                attackDamage = 100;
                animator.SetTrigger("bigPunch");
                nextBigAttackTime = Time.time + 1f / attackRate;
                PlayerStats.ToggleMovement(true);
            }
        }



        if (!PlayerStats.canMove || PlayerMovement.isDashing || animator.GetCurrentAnimatorStateInfo(0).IsName("bigPunch")) return;
        upWards = false;
        if (Time.time >= smashTime){
            if (animator.GetBool("isJumping") && Input.GetKeyDown(KeyCode.R)){
                timeManager.SlowTime(0.1f, 1.0f);
                audioManager.PlaySFX(audioManager.slowMo);
                animator.SetTrigger("smashFall");
                smashTime = Time.time + smashCooldown;
                rb.velocity = new Vector2(rb.velocity.x, -30f);
                PlayerStats.ToggleMovement(false);
            }
        }

        if (animator.GetBool("isJumping")) return; // jumping prevents the events below
        if (Time.time >= nextAttackTime){
            if (Input.GetMouseButtonDown(0) && PlayerStats.canMove){    // light attack logic
                audioManager.PlaySFX(audioManager.swing);
                animator.SetTrigger("lightPunch");
                nextAttackTime = Time.time + 1f / attackRate;
                PlayerStats.ToggleMovement(false);
            }
        }



        if (Time.time >= tripleAttackTime){                             // triple attack logic
            if (Input.GetKeyDown(KeyCode.E) && !tigerMode){             // Only trigger triple attack when not in tiger mode
                audioManager.PlaySFX(audioManager.swing);
                animator.SetTrigger("triPunch");
                tripleAttackTime = Time.time + 1f / attackRate;
                PlayerStats.ToggleMovement(false);
            }
        }

        if (Time.time >= bigChargeTime){                                // big charge start logic
            if (Input.GetKeyDown(KeyCode.R) && !isCharging)
            {
                isCharging = true;
                chargeStartTime = Time.time;
                bigChargeTime = Time.time + bigChargeCooldown;  // Start cooldown when charging begins
                animator.SetBool("bigCharging", true);
                audioManager.PlayStoppableSFX(audioManager.charge);
                PlayerStats.ToggleMovement(false);
            }
        }




        

    }

    void swingFrame(){          // frame event function       
        audioManager.PlaySFX(audioManager.swing);               
    }


    void hitFrame()          // check collision with enemies
    {
        Vector2 punchPosition = new Vector2(punchPoint.position.x + offsetX, punchPoint.position.y + offsetY);
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(punchPosition, punchRange, enemyLayers);

        if (hitEnemies.Length > 0){
            StartCoroutine(shaker.Shake(0.05f, 0.2f));

            foreach (Collider2D enemy in hitEnemies){
                if (attackDamage > 150)
                    audioManager.PlaySFX(audioManager.bigChargeHit);
                else if (attackDamage > 70)
                    audioManager.PlaySFX(audioManager.bigHit);
                else
                    audioManager.PlaySFX(audioManager.hit);
                enemy.GetComponent<Enemy>().TakeDamage(this.attackDamage, upWards, false);
            }
        }
        attackDamage = 40;
        punchRange = 0.5f;
        offsetY = 0f;
        offsetX = 0f;
    }

    void tigetHit(){
        punchRange = 1.5f;
        attackDamage = 100;
        offsetY += 1.5f;
        offsetX = 1.5f * (PlayerMovement.directionRight ? 1 : -1);
        hitFrame();
    }

    void smash(){
        StartCoroutine(shaker.Shake(0.25f, 0.5f));
        audioManager.PlaySFX(audioManager.smash);

        // Find all enemies in the scene
        Enemy[] allEnemies = FindObjectsOfType<Enemy>();
        
        foreach (Enemy enemy in allEnemies)
        {
            // Only damage enemies that are not airborne
            if (!enemy.GetComponent<Animator>().GetBool("airBorne"))
            {
                // Calculate horizontal distance between player and enemy
                float xDistance = Mathf.Abs(transform.position.x - enemy.transform.position.x);
                
                // Calculate damage multiplier based on x distance (closer = more damage)
                // Increased range from 3 to 8, and adjusted the curve to be more gradual
                float damageMultiplier = Mathf.Clamp(1.2f - (xDistance / 8f), 0.3f, 1f);
                int scaledDamage = Mathf.RoundToInt(this.attackDamage * 3 * damageMultiplier);
                
                audioManager.PlaySFX(audioManager.bigHit);
                enemy.TakeDamage(scaledDamage, true, false);
            }
        }
    }

    public void TakeDamage(int damage)     // damage recieve logic
    {   
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("smashFallen") || tigerMode){
            return;
        }
        if (isCharging){
            audioManager.StopSFX(audioManager.charge);
        }
        audioManager.PlaySFX(audioManager.hit);
        PlayerStats.ToggleMovement(false);
        rb.velocity = new Vector2(0, rb.velocity.y);
        Debug.Log("Player took " + damage + " damage");
        currentHealth -= damage;
        animator.SetTrigger("dayak");
        isCharging = false;
        chargeStartTime = Time.time;
        animator.SetBool("bigCharging", false);


    }


    void OnDrawGizmosSelected(){
        if (punchPoint == null)
            return;
        Vector2 punchPosition = new Vector2(punchPoint.position.x + offsetX, punchPoint.position.y + offsetY);
        Gizmos.DrawWireSphere(punchPosition, punchRange);
    }

    // Add this function to be called from animation events
    void ResumeMovement()
    {
        if (!isCharging)
            PlayerStats.ToggleMovement(true);
    }
}
