using UnityEngine;

public class TowerProjectile : MonoBehaviour
{
    [SerializeField] private float lifeTime = 5f;

    private Transform targetTransform;
    private Vector3 staticFallbackPoint;
    private float damage;
    private float speed;
    private bool hasActiveTarget;

    public void LaunchHoming(Transform enemyTarget, Vector3 fallbackPoint, float shootDamage, float shootSpeed)
    {
        damage = shootDamage;
        speed = shootSpeed;

        if (enemyTarget != null)
        {
            targetTransform = enemyTarget;
            hasActiveTarget = true;
        }
        else
        {
            staticFallbackPoint = fallbackPoint;
            hasActiveTarget = false;
        }
    }

    private void Update()
    {
        Vector3 moveDirection;

        if (hasActiveTarget && targetTransform != null)
        {
            moveDirection = (targetTransform.position - transform.position).normalized;
        }
        else
        {
            if (hasActiveTarget)
            {
                hasActiveTarget = false;
                staticFallbackPoint = transform.position + transform.forward * 5f;
            }
            moveDirection = (staticFallbackPoint - transform.position).normalized;
        }

        transform.position += moveDirection * speed * Time.deltaTime;

        if (moveDirection != Vector3.zero)
        {
            transform.forward = moveDirection;
        }

        lifeTime -= Time.deltaTime;
        if (lifeTime <= 0f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        bool isEnemy = other.CompareTag("Enemy") || other.gameObject.layer == LayerMask.NameToLayer("Enemy");

        if (isEnemy)
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
            if (enemyHealth == null)
            {
                enemyHealth = other.GetComponentInParent<EnemyHealth>();
            }

            if (enemyHealth != null)
            {
                Debug.Log($"Homing projectile cleanly struck target. Delivering structural hit.");
                enemyHealth.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }
}