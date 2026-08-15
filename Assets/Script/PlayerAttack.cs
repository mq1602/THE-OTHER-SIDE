using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public GameObject blackPaperPrefab;
    public Transform shoulderPoint;

    [Header("Attack")]
    public float attackCooldown = 0.8f;

    private PlayerSkills skills;
    private float nextAttackTime = 0f;

    void Start()
    {
        skills = GetComponent<PlayerSkills>();
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (!skills.canAttack)
            {
                Debug.Log("Attack is locked!");
                return;
            }

            if (Time.time < nextAttackTime)
            {
                return;
            }

            Attack();

            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void Attack()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(
            Mouse.current.position.ReadValue()
        );

        RaycastHit2D hit = Physics2D.Raycast(
            mousePosition,
            Vector2.zero
        );

        if (hit.collider == null)
            return;

        EnemyHealth enemy = hit.collider.GetComponent<EnemyHealth>();

        if (enemy == null)
            return;

        GameObject paper = Instantiate(
            blackPaperPrefab,
            shoulderPoint.position,
            Quaternion.identity
        );

        BlackPaperProjectile projectile =
            paper.GetComponent<BlackPaperProjectile>();

        projectile.SetTarget(enemy);
    }
}