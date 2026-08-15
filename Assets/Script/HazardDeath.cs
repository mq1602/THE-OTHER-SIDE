using UnityEngine;

public class HazardDeath : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (DeathManager.Instance == null)
        {
            Debug.LogError("KHONG TIM THAY DEATH MANAGER!");
            return;
        }

        DeathManager.Instance.Die(DeathCause.Obstacles);
    }
}