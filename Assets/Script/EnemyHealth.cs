using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("Escape Gate")]
    public EscapeGate escapeGate;

    [Header("Health")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Boss Settings")]
    public bool isBoss = false;

    [Header("Death Animation")]
    public float deathAnimationTime = 0.5f;

    private Animator animator;
    private Rigidbody2D rb;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;

        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        Debug.Log(gameObject.name + " HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log(gameObject.name + " DIED!");

        // Dừng Rigidbody
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        // Dừng Enemy Chase
        EnemyChase chase = GetComponent<EnemyChase>();

        if (chase != null)
        {
            chase.enabled = false;
        }

        // Dừng Enemy Attack
        EnemyDamage damage = GetComponent<EnemyDamage>();

        if (damage != null)
        {
            damage.enabled = false;
        }

        // Nếu là Dark Self
        if (isBoss)
        {
            DarkSelfDefeated();
        }
        else
        {
            // Enemy bình thường
            Debug.Log("Enemy chết!");

            PlayDeathAnimation();
        }
    }

    void DarkSelfDefeated()
    {
        Debug.Log("DARK SELF DEFEATED!");

        // Bắt đầu Bat Wave
        if (escapeGate != null)
        {
            escapeGate.UnlockGate();

            Debug.Log("BAT CHASE STARTED!");
        }
        else
        {
            Debug.LogError("ESCAPE GATE CHUA DUOC GAN!");
        }

        // Chạy animation chết của Dark Self
        PlayDeathAnimation();
    }

    void PlayDeathAnimation()
    {
        if (animator != null)
        {
            // Dừng animation di chuyển
            animator.SetFloat("Speed", 0f);

            // Chạy animation Death
            animator.SetTrigger("Death");

            // Chờ animation rồi xóa enemy
            StartCoroutine(WaitForDeathAnimation());
        }
        else
        {
            // Không có Animator thì xóa ngay
            Destroy(gameObject);
        }
    }

    IEnumerator WaitForDeathAnimation()
    {
        yield return new WaitForSeconds(deathAnimationTime);

        Destroy(gameObject);
    }
}