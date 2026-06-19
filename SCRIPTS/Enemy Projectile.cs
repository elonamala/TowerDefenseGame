using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    public float speed = 30f;
    public float damage = 10f;

    private Transform target;

    public void SetTarget(Transform t)
    {
        target = t;

        
        transform.localScale = Vector3.one * 0.5f;
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        Debug.DrawLine(transform.position, target.position, Color.red);

        if (Vector3.Distance(transform.position, target.position) < 0.2f)
        {
            Hit();
        }
    }

    void Hit()
    {
     
        GameObject flash = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        flash.transform.position = transform.position;
        flash.transform.localScale = Vector3.one * 0.5f;
        Destroy(flash, 0.2f);

        if (target != null)
        {
            TowerHealth th = target.GetComponent<TowerHealth>();

            if (th != null)
            {
                th.TakeDamage(damage);
            }
        }

        Destroy(gameObject);
    }
}