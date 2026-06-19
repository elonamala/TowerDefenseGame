using UnityEngine;
using UnityEngine.AI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Enemy Data Pool")]
    [Tooltip("Drop your EnemyData_Cylinder, EnemyData_Capsule, and EnemyData_Square here!")]
    [SerializeField] private EnemyData[] enemyPool;

    [Header("Pacing Settings")]
    public Transform spawnPoint;
    public Transform[] pathPoints;

    [Tooltip("How many seconds between each spawn wave.")]
    public float spawnInterval = 3f; // Reduced from 5s to 3s to make it faster

    [Tooltip("How many enemies spawn at the exact same time per interval.")]
    public int waveSize = 3; 

    public float spawnRadius = 4f; 

    private float timer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            
            for (int i = 0; i < waveSize; i++)
            {
                SpawnRandomEnemy();
            }
            timer = spawnInterval;
        }
    }

    void SpawnRandomEnemy()
    {
        if (enemyPool == null || enemyPool.Length == 0 || spawnPoint == null)
        {
            Debug.LogWarning("GameManager: Missing enemy data configs in the enemy pool array, or SpawnPoint is unassigned!");
            return;
        }

        
        int randomIndex = Random.Range(0, enemyPool.Length);
        EnemyData selectedEnemyData = enemyPool[randomIndex];

        if (selectedEnemyData == null || selectedEnemyData.enemyPrefab == null)
            return;

        Vector3 spawnPos = spawnPoint.position;

        
        Vector2 offset = Random.insideUnitCircle * spawnRadius;
        spawnPos.x += offset.x;
        spawnPos.z += offset.y;

        
        NavMeshHit hit;
        if (NavMesh.SamplePosition(spawnPos, out hit, 100f, NavMesh.AllAreas))
        {
            spawnPos = hit.position;
        }
        else
        {
            return;
        }

        
        GameObject enemyInstance = Instantiate(selectedEnemyData.enemyPrefab, spawnPos, Quaternion.identity);
        enemyInstance.name = selectedEnemyData.enemyID;

        
        NavMeshAgent agent = enemyInstance.GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.speed = selectedEnemyData.movementSpeed;
        }

        
        EnemyManager em = enemyInstance.GetComponent<EnemyManager>();
        if (em != null)
        {
            em.InitializePath(pathPoints);
        }
    }
}