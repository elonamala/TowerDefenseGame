using UnityEngine;

[CreateAssetMenu(fileName = "Tower1Data", menuName = "Tower Defense/Tower Data")]
public class TowerData : ScriptableObject
{
    public string towerName = "Tower 1";

    public float damage = 10f;
    public float range = 5f;
    public float fireRate = 1f;

    public GameObject projectilePrefab;
    public float projectileSpeed = 10f;
}