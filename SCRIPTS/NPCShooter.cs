using UnityEngine;

public class NPCShooter : MonoBehaviour
{
    [Header("Shooting Settings")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireRate = 1f;

    private Transform currentTarget;
    private float timer;

    void Update()
    {
        FindClosestTower();

        if (currentTarget == null)
            return;

        timer += Time.deltaTime;

        if (timer >= fireRate)
        {
            timer = 0f;
            Shoot();
        }
    }

    void FindClosestTower()
    {
        TowerHealth[] towers = Object.FindObjectsByType<TowerHealth>(
            FindObjectsSortMode.None
        );

        if (towers.Length == 0)
        {
            currentTarget = null;
            return;
        }

        float closestDistance = Mathf.Infinity;
        Transform closest = null;

        foreach (TowerHealth t in towers)
        {
            if (t == null) continue;

            float distance = Vector3.Distance(transform.position, t.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = t.transform;
            }
        }

        currentTarget = closest;
    }

    void Shoot()
    {
        if (projectilePrefab == null || firePoint == null || currentTarget == null)
            return;

        Debug.Log("SHOOTING → " + currentTarget.name);

        GameObject proj = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );

        EnemyProjectile ep = proj.GetComponent<EnemyProjectile>();

        if (ep != null)
        {
            ep.SetTarget(currentTarget);
        }
    }
}