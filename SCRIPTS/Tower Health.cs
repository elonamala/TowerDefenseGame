using UnityEngine;

public class TowerHealth : MonoBehaviour
{
    [Header("Health Configuration")]
    [SerializeField] private float maxHealth = 100f;

    private float currentHealth;
    private bool isDead = false;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;

        Debug.Log(gameObject.name + " took " + amount +
                  " damage. Health: " + currentHealth + "/" + maxHealth);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;

        Debug.LogWarning("TOWER DESTROYED: " + gameObject.name +
                         " structural health depleted!");

        Destroy(gameObject);
    }
}