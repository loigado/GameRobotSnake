using UnityEngine;
using System.Collections;

public class WaterDeadZone : MonoBehaviour
{
    [Header("Settings")]
    public float drownDelay = 1.5f;
    public float waterDrag = 3f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StartCoroutine(DrownRoutine(collision.gameObject));
        }
        else if (collision.CompareTag("Enemy"))
        {
            // Sửa lại để tương thích với script EnemyHealth mới của bạn
            var eHealth = collision.GetComponent<EnemyHealth>();
            if (eHealth != null) eHealth.TakeDamage(9999);
            else Destroy(collision.gameObject);
        }
    }

    private IEnumerator DrownRoutine(GameObject player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearDamping = waterDrag;
            rb.linearVelocity *= 0.5f;
        }

        yield return new WaitForSeconds(drownDelay);

        PlayerHealth pHealth = player.GetComponent<PlayerHealth>();
        if (pHealth != null) pHealth.TakeDamage(9999);
    }
}