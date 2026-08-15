using UnityEngine;

public class BlackPaperProjectile : MonoBehaviour
{
    public float speed = 12f;
    public int damage = 20;

    private EnemyHealth target;

    public void SetTarget(EnemyHealth enemy)
    {
        target = enemy;
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 direction = target.transform.position - transform.position;

        transform.position +=
            (Vector3)direction.normalized * speed * Time.deltaTime;

        if (direction.magnitude < 0.2f)
        {
            target.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}