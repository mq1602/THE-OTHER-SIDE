using UnityEngine;

public class BatChase : MonoBehaviour
{
    [Header("Attack Dive")]
    public float diveSpeed = 8f;

    [Header("Chase")]
    public float chaseSpeed = 5f;

    private Transform player;
    private bool diving = true;

    void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    void Update()
    {
        if (player == null)
            return;

        if (diving)
        {
            DiveAtPlayer();
        }
        else
        {
            ChasePlayer();
        }

        FlipBat();
    }

    void DiveAtPlayer()
    {
        Vector3 targetPosition = new Vector3(
            player.position.x,
            player.position.y + 0.5f,
            transform.position.z
        );

        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPosition,
            diveSpeed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, targetPosition) < 0.2f)
        {
            diving = false;
        }
    }

    void ChasePlayer()
    {
        Vector3 targetPosition = new Vector3(
            player.position.x,
            player.position.y,
            transform.position.z
        );

        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPosition,
            chaseSpeed * Time.deltaTime
        );
    }

    void FlipBat()
    {
        if (player.position.x > transform.position.x)
        {
            // Player ở bên phải
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (player.position.x < transform.position.x)
        {
            // Player ở bên trái
            transform.localScale = new Vector3(1, 1, 1);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("BAT CAUGHT PLAYER!");

            DeathManager.Instance.ResetGame();
        }
    }
}