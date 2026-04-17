using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Cooldowns : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerCombat playerCombat;
    
    [Header("Smash Cooldown")]
    [SerializeField] private Image smashCooldownImage;
    [SerializeField] private TextMeshProUGUI smashCooldownText;

    [Header("Charge Attack Cooldown")]
    [SerializeField] private Image chargeAttackCooldownImage;
    [SerializeField] private TextMeshProUGUI chargeAttackCooldownText;

    void Start()
    {
        // Verify references
        if (playerCombat == null)
        {
            Debug.LogError("PlayerCombat reference missing in Cooldowns!");
        }
    }

    void Update()
    {
        UpdateSmashCooldown();
        UpdateChargeAttackCooldown();
    }

    void UpdateSmashCooldown()
    {
        float remainingCooldown = Mathf.Max(0, playerCombat.smashTime - Time.time);
        
        if (remainingCooldown > 0)
        {
            // Update fill amount (1 = full, 0 = empty)
            smashCooldownImage.fillAmount = remainingCooldown / playerCombat.smashCooldown;
            
            // Update text
            smashCooldownText.text = remainingCooldown.ToString("0.0");
            smashCooldownText.gameObject.SetActive(true);
        }
        else
        {
            // Ability ready
            smashCooldownImage.fillAmount = 1;
            smashCooldownText.gameObject.SetActive(false);
        }
    }

    void UpdateChargeAttackCooldown()
    {
        float remainingCooldown = Mathf.Max(0, playerCombat.bigChargeTime - Time.time);
        
        if (remainingCooldown > 0)
        {
            chargeAttackCooldownImage.fillAmount = remainingCooldown / playerCombat.bigChargeCooldown;
            chargeAttackCooldownText.text = remainingCooldown.ToString("0.0");
            chargeAttackCooldownText.gameObject.SetActive(true);
        }
        else
        {
            chargeAttackCooldownImage.fillAmount = 1;
            chargeAttackCooldownText.gameObject.SetActive(false);
        }
    }
} 