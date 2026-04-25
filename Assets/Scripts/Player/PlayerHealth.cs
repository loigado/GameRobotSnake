using UnityEngine;
using UnityEngine.SceneManagement;
using System;

[RequireComponent(typeof(AudioSource))]
public class PlayerHealth : MonoBehaviour
{
    #region Variables
    [Header("Settings")]
    public int maxHealth = 100;
    private int currentHealth;

    public bool IsDead { get; private set; }
    public bool isInvincible = false;

    [Header("UI Reference")]
    public HealthBar healthBar;

    [Header("Audio SFX")]
    [SerializeField] private AudioClip sfxHeal; 
    
    [Header("Components")]
    [SerializeField] private Animator anim;
    private AudioSource audioSource;

    public event Action OnPlayerDamaged;
    public event Action OnPlayerDeath;
    #endregion

    #region Unity Lifecycle
    private void Start()
    {
        currentHealth = maxHealth;
        IsDead = false;

        if (anim == null) anim = GetComponent<Animator>();
        if (healthBar != null) healthBar.SetMaxHealth(maxHealth);
        audioSource = GetComponent<AudioSource>();
    }
    #endregion

    #region Health Logic
    public void TakeDamage(int damage)
    {
        if (IsDead || isInvincible) return;

        currentHealth -= damage;
        if (healthBar != null) healthBar.SetHealth(currentHealth);

        if (currentHealth > 0)
        {
            anim.SetTrigger("TakeHit");
            OnPlayerDamaged?.Invoke();
        }
        else
        {
            Die();
        }

        // Đã sửa lại chuẩn Cinemachine và bọc Null Check an toàn
        if (GameFeelManager.Instance != null)
        {
            GameFeelManager.Instance.HitStop(0.1f);
            GameFeelManager.Instance.CameraShake(1f); // Rung MẠNH (Boss đánh)
        }
    }

    public void Heal(int amount)
    {
        if (IsDead) return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        
        if (healthBar != null) healthBar.SetHealth(currentHealth);

        if (sfxHeal != null && audioSource != null)
        {
            audioSource.PlayOneShot(sfxHeal);
        }

        Debug.Log($"Đã hồi {amount} máu. Máu hiện tại: {currentHealth}");
    }

    private void Die()
    {
        if (IsDead) return;

        IsDead = true;
        OnPlayerDeath?.Invoke();

        if (anim != null)
        {
            anim.ResetTrigger("TakeHit");
            anim.SetTrigger("Death");
        }

        if (TryGetComponent(out Rigidbody2D rb))
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        Invoke(nameof(ShowGameOverUI), 1.5f);
    }

    private void ShowGameOverUI()
    {
        if (UIManager.Instance != null) 
        {
            UIManager.Instance.ShowGameOver();
        }
    }
    #endregion
}