using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [Header("Attack")]
    public int attackDamage = 20;
    public float attackRange = 1.2f;
    public float attackCooldown = 1f;

    private Transform player;
    private float lastAttackTime = -Mathf.Infinity;

    void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    public bool IsPlayerInAttackRange()
    {
        if (player == null)
            return false;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        return distance <= attackRange;
    }

    public bool CanAttack()
    {
        return Time.time >= lastAttackTime + attackCooldown;
    }

    public void DealDamage()
    {
        Debug.Log("===== DEAL DAMAGE CALLED =====");

        if (player == null)
        {
            Debug.Log("NO PLAYER");
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        Debug.Log("Distance to Player: " + distance);

        if (!IsPlayerInAttackRange())
        {
            Debug.Log("PLAYER OUT OF ATTACK RANGE");
            return;
        }

        if (!CanAttack())
        {
            Debug.Log("ATTACK ON COOLDOWN");
            return;
        }

        lastAttackTime = Time.time;

        PlayerHealth health =
            player.GetComponent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage(attackDamage);
            Debug.Log("!!! ATTACK DAMAGE DEALT !!!");
        }
        else
        {
            Debug.LogError("PlayerHealth NOT FOUND!");
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            attackRange
        );
    }
}