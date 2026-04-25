using UnityEngine;

public class BossSpell : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 10f;
    public int damage = 20;     
    public GameObject impactEffect; 

    [HideInInspector] public float moveDirection = 1f;

    void OnEnable()
    {
        Invoke(nameof(DeactivateSpell), 5f);
    }

    void Update()
    {
        transform.position += new Vector3(moveDirection * speed * Time.deltaTime, 0, 0);
    }

    private void OnDisable()
    {
        CancelInvoke();
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        if (hitInfo.CompareTag("Player"))
        {
            PlayerHealth player = hitInfo.GetComponent<PlayerHealth>();
            
            if (player != null) 
            {
                if (player.isInvincible) return; 

                player.TakeDamage(damage);
            }
            
            DeactivateSpell();
        }
        else if (hitInfo.CompareTag("Ground") || hitInfo.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            DeactivateSpell();
        }
    }

    void DeactivateSpell()
    {
        if (impactEffect != null)
        {
            Instantiate(impactEffect, transform.position, transform.rotation);
        }
        gameObject.SetActive(false);
    }
}