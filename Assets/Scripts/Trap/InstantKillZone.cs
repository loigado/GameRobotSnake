using UnityEngine;

public class InstantKillZone : MonoBehaviour
{
    [SerializeField] private int damage = 9999;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (collision.TryGetComponent<PlayerHealth>(out var playerHealth))
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }
}