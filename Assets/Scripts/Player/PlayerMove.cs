using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(AudioSource))]
public class PlayerMove : MonoBehaviour
{
    private enum PlayerAnimState { Idle = 0, Run = 1, JumpUp = 2, Dash = 3, Fall = 4 }

    #region Variables
    [Header("Movement Settings")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private int maxJumps = 2;

    [Header("Dash & Ghost Settings")]
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashTime = 0.2f;
    [SerializeField] private float dashCooldown = 1f;
    [Tooltip("Khoảng thời gian sinh ra 1 bóng mờ")]
    [SerializeField] private float ghostSpawnRate = 0.05f; 

    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckRadius = 0.2f;

    [Header("Audio SFX")]
    [SerializeField] private AudioClip sfxJump;
    [SerializeField] private AudioClip sfxDash;
    [SerializeField] private AudioClip sfxFootstep;
    [SerializeField] private AudioClip sfxHurt;
    [Range(0.1f, 1f)] [SerializeField] private float footstepRate = 0.3f;

    private Rigidbody2D rb;
    private Animator anim;
    private PlayerHealth playerHealth;
    private AudioSource audioSource;
    private SpriteRenderer spriteRen;

    private float _horizontalInput;
    private bool _isGrounded;
    private int _jumpsRemaining;
    private float _defaultGravity;
    private float nextFootstepTime = 0f;

    private bool _isDashing;
    private bool _canDash = true;
    private bool _isHurting;
    private bool isKnockedBack = false;

    public bool CanMove { get; set; } = true;
    private const string STATE_PARAM = "state";
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        playerHealth = GetComponent<PlayerHealth>();
        audioSource = GetComponent<AudioSource>();
        spriteRen = GetComponent<SpriteRenderer>();
        
        _defaultGravity = rb.gravityScale;
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnPlayerDamaged += HandleHurt;
            playerHealth.OnPlayerDeath += DisableMovement;
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnPlayerDamaged -= HandleHurt;
            playerHealth.OnPlayerDeath -= DisableMovement;
        }
    }

    private void Update()
    {
        if (isKnockedBack || playerHealth.IsDead || _isDashing || _isHurting) return;

        CheckGround();

        if (CanMove)
        {
            ProcessInput();
            HandleJump();
            HandleDash();
            HandleFootsteps();
        }
        else if (_isGrounded)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }

        UpdateAnimations();
    }

    private void FixedUpdate()
    {
        if (isKnockedBack || playerHealth.IsDead || _isDashing || _isHurting || !CanMove) return;
        rb.linearVelocity = new Vector2(_horizontalInput * speed, rb.linearVelocity.y);
    }
    #endregion

    #region Core Movement Logic
    private void ProcessInput()
    {
        _horizontalInput = Input.GetAxisRaw("Horizontal");

        if (_horizontalInput != 0)
        {
            float direction = Mathf.Sign(_horizontalInput);
            transform.localScale = new Vector3(direction * Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
        }
    }

    private void CheckGround()
    {
        bool wasGrounded = _isGrounded;
        _isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (_isGrounded && !wasGrounded)
        {
            _jumpsRemaining = maxJumps;
        }
    }

    private void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && _jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            _jumpsRemaining--;
            PlaySound(sfxJump);
        }
    }

    private void HandleDash()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) && _canDash)
        {
            StartCoroutine(DashRoutine());
        }
    }

    private IEnumerator DashRoutine()
    {
        _canDash = false;
        _isDashing = true;
        
        if (playerHealth != null) playerHealth.isInvincible = true;
        
        PlaySound(sfxDash);

        float dashDir = _horizontalInput != 0 ? Mathf.Sign(_horizontalInput) : Mathf.Sign(transform.localScale.x);

        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(dashDir * dashSpeed, 0f);

        StartCoroutine(GhostTrailRoutine());

        yield return new WaitForSeconds(dashTime);

        rb.gravityScale = _defaultGravity;
        rb.linearVelocity = Vector2.zero;
        _isDashing = false;
        
        if (playerHealth != null) playerHealth.isInvincible = false;

        yield return new WaitForSeconds(dashCooldown);
        _canDash = true;
    }

    private IEnumerator GhostTrailRoutine()
    {
        while (_isDashing)
        {
            GameObject ghost = new GameObject("GhostTrail");
            ghost.transform.position = transform.position;
            ghost.transform.localScale = transform.localScale;

            SpriteRenderer sr = ghost.AddComponent<SpriteRenderer>();
            sr.sprite = spriteRen.sprite;
            
            sr.color = new Color(0.5f, 0.8f, 1f, 0.5f); 
            
            sr.sortingLayerName = spriteRen.sortingLayerName;
            sr.sortingOrder = spriteRen.sortingOrder - 1;

            Destroy(ghost, 0.25f);

            yield return new WaitForSeconds(ghostSpawnRate);
        }
    }
    #endregion

    #region Combat Effects & Animations
    public void ApplyKnockback(Vector2 direction, float force)
    {
        isKnockedBack = true;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direction * force, ForceMode2D.Impulse);
        StartCoroutine(StopKnockbackRoutine());
    }

    private IEnumerator StopKnockbackRoutine()
    {
        yield return new WaitForSeconds(0.2f);
        isKnockedBack = false;
        rb.linearVelocity = Vector2.zero;
    }

    private void HandleHurt()
    {
        PlaySound(sfxHurt);
        StartCoroutine(StunRoutine());
    }

    private IEnumerator StunRoutine()
    {
        _isHurting = true;
        rb.linearVelocity = Vector2.zero;
        anim.SetInteger(STATE_PARAM, (int)PlayerAnimState.Idle);
        yield return new WaitForSeconds(0.3f);
        _isHurting = false;
    }

    private void DisableMovement()
    {
        this.enabled = false;
        rb.linearVelocity = Vector2.zero;
    }

    private void UpdateAnimations()
    {
        PlayerAnimState state = PlayerAnimState.Idle;

        if (_isDashing)
        {
            state = PlayerAnimState.Dash;
        }
        else if (!_isGrounded)
        {
            state = (rb.linearVelocity.y > 0.1f) ? PlayerAnimState.JumpUp : PlayerAnimState.Fall;
        }
        else if (Mathf.Abs(_horizontalInput) > 0.01f && CanMove)
        {
            state = PlayerAnimState.Run;
        }

        anim.SetInteger(STATE_PARAM, (int)state);
    }
    #endregion

    #region Audio & Gizmos
    private void HandleFootsteps()
    {
        if (_isGrounded && Mathf.Abs(_horizontalInput) > 0.1f && Time.time >= nextFootstepTime)
        {
            PlaySound(sfxFootstep, 0.8f, 1.2f);
            nextFootstepTime = Time.time + footstepRate;
        }
    }

    private void PlaySound(AudioClip clip, float minPitch = 1f, float maxPitch = 1f)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.pitch = Random.Range(minPitch, maxPitch);
            audioSource.PlayOneShot(clip);
        }
    }

    private void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
    #endregion
}