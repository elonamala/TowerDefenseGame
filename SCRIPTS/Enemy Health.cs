using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Data Setup")]
    [SerializeField] private EnemyData enemyData;

    private int maxHitsAllowed = 2;
    private int currentHitsTaken;

    private void Awake()
    {
        currentHitsTaken = 0;

        if (enemyData != null)
        {
            maxHitsAllowed = enemyData.maxHitsAllowed;
            Debug.Log($"{gameObject.name} spawned using {enemyData.enemyID} data. This specific shape needs EXACTLY {maxHitsAllowed} hits to die.");
        }
        else
        {
            
            Debug.LogWarning($"{gameObject.name} is missing its EnemyData asset! Defaulting to 2 hits.");
        }
    }

   
    public void TakeDamage(float damageAmount)
    {
        currentHitsTaken++;

        int hitsRemaining = maxHitsAllowed - currentHitsTaken;
        Debug.Log($"{gameObject.name} took a hit! Current hits taken: {currentHitsTaken}/{maxHitsAllowed}. Hits remaining: {hitsRemaining}");

        if (currentHitsTaken >= maxHitsAllowed)
        {
            Debug.Log($"🎯 {gameObject.name} reached maximum allowed hits ({maxHitsAllowed}). DESTROYING OBJECT.");
            Destroy(this.gameObject);
        }
    }
}