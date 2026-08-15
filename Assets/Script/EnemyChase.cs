using UnityEngine;
using System.Collections;

public class EnemyChase : MonoBehaviour
{
    [Header("Chase")]
    public float moveSpeed = 2f;
    public float detectionRange = 5f;

    [Header("Obstacle Detection")]
    public float obstacleCheckDistance = 0.1f;
    public LayerMask obstacleLayer;

    [Header("Attack")]
    public float attackDuration = 0.65f;

    private Transform player;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Collider2D enemyCollider;
    private Animator animator;
    private EnemyDamage enemyDamage;

    private float facingDirection = 1f;
    private bool isAttacking = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        enemyCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        enemyDamage = GetComponent<EnemyDamage>();

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        // Hướng ban đầu
        if (spriteRenderer.flipX)
            facingDirection = -1f;
        else
            facingDirection = 1f;
    }

    void FixedUpdate()
    {
        if (player == null)
        {
            StopChasing();
            return;
        }

        // Đang attack → không chase, không flip
        if (isAttacking)
        {
            StopChasing();
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance > detectionRange)
        {
            StopChasing();
            SetSpeedAnimation(0f);
            return;
        }

        // Player ở trong Attack Range
        if (enemyDamage != null &&
            enemyDamage.IsPlayerInAttackRange())
        {
            TryAttack();
            return;
        }

        // Chưa đủ gần → Chase
        ChasePlayer();
    }

    void ChasePlayer()
    {
        float difference =
            player.position.x - transform.position.x;

        if (Mathf.Abs(difference) > 0.05f)
        {
            facingDirection = Mathf.Sign(difference);
        }

        Vector2 castDirection =
            new Vector2(facingDirection, 0f);

        RaycastHit2D hit = Physics2D.BoxCast(
            enemyCollider.bounds.center,
            enemyCollider.bounds.size,
            0f,
            castDirection,
            obstacleCheckDistance,
            obstacleLayer
        );

        if (hit.collider != null)
        {
            StopChasing();
            SetSpeedAnimation(0f);
            return;
        }

        rb.linearVelocity = new Vector2(
            facingDirection * moveSpeed,
            rb.linearVelocity.y
        );

        // Flip CHỈ khi Chase
        if (facingDirection > 0)
            spriteRenderer.flipX = true;
        else
            spriteRenderer.flipX = false;

        SetSpeedAnimation(
            Mathf.Abs(rb.linearVelocity.x)
        );
    }

    void TryAttack()
    {
        if (enemyDamage == null)
            return;

        if (!enemyDamage.CanAttack())
        {
            StopChasing();
            SetSpeedAnimation(0f);
            return;
        }

        StartCoroutine(AttackSequence());
    }

    IEnumerator AttackSequence()
    {
        isAttacking = true;

        // Dừng hoàn toàn
        StopChasing();

        // Không cho animation Walk/Idle điều khiển nữa
        SetSpeedAnimation(0f);

        Debug.Log("===== ATTACK START =====");

        // ÉP Animator chạy Attack NGAY LẬP TỨC
        if (animator != null)
        {
            animator.Play("Attack", 0, 0f);
        }

        // DAMAGE NGAY KHI ATTACK BẮT ĐẦU
        if (enemyDamage != null)
        {
            enemyDamage.DealDamage();
        }

        Debug.Log("===== ATTACK DAMAGE DONE =====");

        // Chờ animation Attack chạy hết
        yield return new WaitForSeconds(attackDuration);

        isAttacking = false;

        Debug.Log("===== ATTACK END =====");
    }

    void StopChasing()
    {
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );
        }
    }

    void SetSpeedAnimation(float speed)
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", speed);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );
    }
}