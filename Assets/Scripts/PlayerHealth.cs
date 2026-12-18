using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public int currentHealth;

    public float invincibilityTime = 2f;
    public bool isInvincible = false;

    private SpriteRenderer playerSprite;

    void Start()
    {
        currentHealth = maxHealth;
        playerSprite = GetComponent<SpriteRenderer>();
    }

    public bool TakeDamage()
    {
        if (isInvincible || currentHealth <= 0)
            return false;

        currentHealth--;

        InventoryToggle inventory =
            FindAnyObjectByType<InventoryToggle>();

        if (inventory != null)
            inventory.CloseInventory();

        Debug.Log("Player Health: " + currentHealth);

        if (currentHealth <= 0)
            return true;

        StartCoroutine(Invincibility());

        return false;
    }

    public void Heal()
    {
        if (currentHealth > 0 && currentHealth < maxHealth)
        {
            currentHealth++;

            HealFlash healFlash = FindFirstObjectByType<HealFlash>();

            if (healFlash != null)
                healFlash.Flash();
        }
    }

    IEnumerator Invincibility()
    {
        isInvincible = true;

        if (playerSprite != null)
            playerSprite.color = Color.red;

        yield return new WaitForSeconds(0.2f);

        if (playerSprite != null)
            playerSprite.color = Color.white;

        yield return new WaitForSeconds(
            Mathf.Max(0f, invincibilityTime - 0.2f));

        isInvincible = false;
    }
}