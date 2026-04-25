using UnityEngine;
using System.Collections;

public class FallingPlatform : MonoBehaviour
{
    #region Variables & Settings
    [Header("Settings")]
    public float fallDelay = 0.5f;
    public float destroyDelay = 2f;
    public float respawnDelay = 3f;

    private Rigidbody2D rb;
    private Collider2D col;
    private SpriteRenderer spriteRen;
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private bool isFalling = false;
    #endregion

    #region Unity Lifecycle
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        spriteRen = GetComponent<SpriteRenderer>();
        initialPosition = transform.position;
        initialRotation = transform.rotation;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isFalling)
        {
            StartCoroutine(FallRoutine());
        }
    }
    #endregion

    #region Platform Logic
    private IEnumerator FallRoutine()
    {
        isFalling = true;

        float timer = 0;
        while (timer < fallDelay)
        {
            timer += Time.deltaTime;
            float xShake = initialPosition.x + Random.Range(-0.05f, 0.05f);
            transform.position = new Vector3(xShake, initialPosition.y, initialPosition.z);
            yield return null;
        }

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 3f;

        yield return new WaitForSeconds(destroyDelay);

        TogglePlatform(false);

        yield return new WaitForSeconds(respawnDelay);
        
        ResetPlatform();
    }

    private void ResetPlatform()
    {
        transform.position = initialPosition;
        transform.rotation = initialRotation;
        TogglePlatform(true);
        isFalling = false;
    }

    private void TogglePlatform(bool state)
    {
        if (col != null) col.enabled = state;
        if (spriteRen != null) spriteRen.enabled = state;
        
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }
    #endregion
}