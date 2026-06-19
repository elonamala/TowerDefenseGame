using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Tower Defense/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyID; 
    public GameObject enemyPrefab; 
    public int maxHitsAllowed;
    public float movementSpeed;
}