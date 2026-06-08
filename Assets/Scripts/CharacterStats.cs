using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    [Header("Health System")]
    public float maxHealth;
    public float currentHealth;
    public float healthRegenPerSecond;

    [Header("Mana System")]
    public float maxMana;
    public float currentMana;
    public float manaRegenPerSecond;

    [Header("Utility System")]
    public Team team;
    public float movementSpeed;

    private void Start()
    {
        currentHealth = maxHealth;
        currentMana = maxMana;
    }

    private void Update()
    {
        if (currentMana < maxMana)
        {
            currentMana += manaRegenPerSecond * Time.deltaTime;
            currentMana = Mathf.Min(currentMana, maxMana);
        }

        if (currentHealth < maxHealth)
        {
            currentHealth += healthRegenPerSecond * Time.deltaTime;
            currentHealth = Mathf.Min(currentHealth, maxHealth);
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    public void TakeDamage(float dmg)
    {
        currentHealth -= dmg;

        if (currentHealth <= 0)
            Die();
    }
}

public enum Team
{ 
    Blue,
    Red
}
