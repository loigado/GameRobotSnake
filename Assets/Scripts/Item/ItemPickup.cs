using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class ItemPickup : MonoBehaviour
{
    public ItemData data;
    public GameObject pickupEffect;
    
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool hasLanded = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        if (data != null && data.itemIcon != null)
        {
            sr.sprite = data.itemIcon;
        }

        if (rb != null)
        {
            float randomX = Random.Range(-2f, 2f);
            rb.linearVelocity = new Vector2(randomX, 5f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && data != null)
        {
            ApplyEffect(collision.gameObject);
            
            if (pickupEffect != null)
            {
                Instantiate(pickupEffect, transform.position, Quaternion.identity);
            }
            
            Destroy(gameObject);
        }

        if (!hasLanded && (collision.CompareTag("Ground") || collision.gameObject.layer == LayerMask.NameToLayer("Ground")))
        {
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.bodyType = RigidbodyType2D.Kinematic;
                hasLanded = true;
            }
        }
    }

    private void ApplyEffect(GameObject player)
    {
        switch (data.itemType)
        {
            case ItemData.ItemType.Health:
                player.GetComponent<PlayerHealth>()?.Heal(data.value);
                break;
            case ItemData.ItemType.AttackBuff:
                break;
        }
    }
}