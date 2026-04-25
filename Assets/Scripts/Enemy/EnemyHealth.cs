using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class EnemyHealth : MonoBehaviour
{
    #region Variables
    [Header("Stats")]
    public int maxHealth = 100;
    private int currentHealth;
    public bool isDead { get; private set; } = false; 

    [Header("UI & Visuals")]
    public HealthBar healthBar;
    public Animator anim;
    public SpriteRenderer spriteRend;
    public GameObject floatingTextPrefab;

    [Header("Drop Item")]
    public GameObject itemPrefab;
    [Range(0, 100)] public int dropChance = 50;

    [Header("Audio SFX")]
    public AudioClip sfxHurt;
    public AudioClip sfxDeath;
    private AudioSource audioSource;

    [Header("AI Dependencies")]
    public MonoBehaviour[] aiScripts; 

    private Coroutine currentHurtRoutine;
    #endregion

    #region Unity Lifecycle
    void Start()
    {
        currentHealth = maxHealth;
        if (anim == null) anim = GetComponent<Animator>();
        if (spriteRend == null) spriteRend = GetComponent<SpriteRenderer>();
        if (healthBar != null) healthBar.SetMaxHealth(maxHealth);
        audioSource = GetComponent<AudioSource>();
    }
    #endregion

    #region Health & Damage Logic
    public void TakeDamage(int damage)
    {
        if (isDead || currentHealth <= 0) return; 

        currentHealth -= damage;
        if (healthBar != null) healthBar.SetHealth(currentHealth);
        if (floatingTextPrefab != null)
        {
            GameObject textObj = Instantiate(floatingTextPrefab, transform.position + Vector3.up, Quaternion.identity);
            textObj.GetComponent<TMPro.TextMeshPro>().text = damage.ToString();
        }
        if (GameFeelManager.Instance != null)
        {
            GameFeelManager.Instance.HitStop(0.05f);
            GameFeelManager.Instance.CameraShake(0.2f); // Rung NHẸ (Bị Player chém)
        }

        PlaySound(sfxHurt);

        if (spriteRend != null)
        {
            StopCoroutine(nameof(FlashRed));
            StartCoroutine(nameof(FlashRed));
        }

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (currentHurtRoutine != null) StopCoroutine(currentHurtRoutine);
            currentHurtRoutine = StartCoroutine(HurtRoutine());
        }
    }

    private IEnumerator HurtRoutine()
    {
        ToggleAIScripts(false);
        
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        if (anim != null) 
        {
            anim.SetFloat("speed", 0f);
            anim.SetTrigger("Hurt");
        }

        yield return new WaitForSeconds(0.5f); 
        
        if (!isDead) ToggleAIScripts(true);
        currentHurtRoutine = null;
    }

    private IEnumerator FlashRed()
    {
        spriteRend.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRend.color = Color.white;
    }

    private void Die()
    {
        isDead = true; 
        StopAllCoroutines();
        ToggleAIScripts(false);

        PlaySound(sfxDeath);

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Static;
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        if (itemPrefab != null && Random.Range(0, 100) <= dropChance)
        {
            Instantiate(itemPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
        }

        float deathAnimLength = 0f;

        if (anim != null) 
        {
            anim.SetFloat("speed", 0f);
            anim.ResetTrigger("Attack"); 
            anim.SetTrigger("Death");

            AnimationClip[] clips = anim.runtimeAnimatorController.animationClips;
            foreach (AnimationClip clip in clips)
            {
                if (clip.name.ToLower().Contains("death") || clip.name.ToLower().Contains("die"))
                {
                    deathAnimLength = clip.length;
                    break;
                }
            }
        }

        this.enabled = false;
        if (spriteRend != null) spriteRend.color = Color.gray;
        
        Destroy(gameObject, deathAnimLength); 
    }
    #endregion

    #region Utilities
    private void ToggleAIScripts(bool state)
    {
        foreach (var script in aiScripts)
        {
            if (script != null) script.enabled = state;
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(clip);
        }
    }
    #endregion
}