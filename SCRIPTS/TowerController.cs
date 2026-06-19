using UnityEngine;

public class TowerController : MonoBehaviour
{
    [SerializeField] private TowerData towerData;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Damage Overrides")]
    [SerializeField] private bool useManualDamageBoost = false;
    [SerializeField] private float damageMultiplier = 1f;

    private bool isPlaced;
    private float fireCooldown;

    private void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    private void Update()
    {
        if (!isPlaced)
            return;

        RotateToMouse();

        fireCooldown -= Time.deltaTime;

        if (Input.GetMouseButtonDown(0) && fireCooldown <= 0f)
        {
            FireHomingProjectileToTarget();
            if (towerData != null && towerData.fireRate > 0f)
            {
                fireCooldown = 1f / towerData.fireRate;
            }
            else
            {
                fireCooldown = 1f;
            }
        }
    }

    public void PlaceTower()
    {
        isPlaced = true;
    }

    private void RotateToMouse()
    {
        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, transform.position);

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 mousePoint = ray.GetPoint(distance);
            Vector3 direction = mousePoint - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void FireHomingProjectileToTarget()
    {
        if (towerData == null || towerData.projectilePrefab == null || firePoint == null)
            return;

        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
        Transform trackedTarget = null;
        Vector3 fallbackTargetPoint = Vector3.zero;

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
            bool isEnemy = hit.collider.CompareTag("Enemy") || hit.collider.gameObject.layer == LayerMask.NameToLayer("Enemy");

            if (isEnemy)
            {
                trackedTarget = hit.collider.transform;
            }
            else
            {
                fallbackTargetPoint = hit.point;
            }
        }
        else
        {
            Plane groundPlane = new Plane(Vector3.up, transform.position);
            groundPlane.Raycast(ray, out float distance);
            fallbackTargetPoint = ray.GetPoint(distance);
        }

        GameObject projectileObject = Instantiate(
            towerData.projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );

        TowerProjectile projectile = projectileObject.GetComponent<TowerProjectile>();

        if (projectile != null)
        {
            float finalDamage = towerData.damage;
            if (useManualDamageBoost)
            {
                finalDamage *= damageMultiplier;
            }

            projectile.LaunchHoming(
                trackedTarget,
                fallbackTargetPoint,
                finalDamage,
                towerData.projectileSpeed
            );
        }
    }
}