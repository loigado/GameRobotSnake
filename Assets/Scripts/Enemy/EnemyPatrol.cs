using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(AudioSource))]
public class EnemyPatrol : MonoBehaviour
{
    #region Variables
    [Header("1. Settings Di Chuyển")]
    public float moveSpeed = 2f;
    public float flipCooldown = 0.5f;
    [Tooltip("Đánh dấu tích nếu model của quái này quay mặt sang trái mặc định")]
    public bool flipReverse = false;

    [Header("2. Settings Kích Hoạt")]
    public float activationDistance = 8f;

    [Header("3. Settings Địa Hình")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckDistance = 0.5f;

    [Header("4. Audio SFX")]
    public AudioClip sfxFootstep;
    [SerializeField] private float footstepRate = 0.5f;

    [Header("References")]
    [SerializeField] private Transform model;
    [SerializeField] private Animator anim;

    private Rigidbody2D rb;
    private AudioSource audioSource;
    private Transform player;
    private EnemyHealth myHealth;

    private bool movingRight = true;
    private float lastFlipTime = 0f;
    private float nextFootstepTime;
    private Vector3 _baseScale;
    private bool hasStartedPatrol = false;
    
    private float lastXPos; 
    private float realSpeed;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        myHealth = GetComponent<EnemyHealth>();
        _baseScale = model != null ? model.localScale : transform.localScale;
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        
        lastXPos = rb.position.x;
    }

    void FixedUpdate()
    {
        if (myHealth != null && myHealth.isDead) return;
        realSpeed = Mathf.Abs(rb.position.x - lastXPos) / Time.fixedDeltaTime;
        lastXPos = rb.position.x;
    }

    void Update()
    {
        if (myHealth != null && myHealth.isDead) return;

        if (realSpeed < 0.1f) realSpeed = 0f;
        if (anim != null) anim.SetFloat("speed", realSpeed);

        if (!hasStartedPatrol)
        {
            CheckForPlayer();
            return;
        }

        CheckTurnAround();
        Move();
    }
    #endregion

    #region Patrol Logic
    private void Move()
    {
        float currentSpeed = movingRight ? moveSpeed : -moveSpeed;
        rb.linearVelocity = new Vector2(currentSpeed, rb.linearVelocity.y);

        if (realSpeed > 0f && Time.time >= nextFootstepTime)
        {
            PlaySound(sfxFootstep);
            nextFootstepTime = Time.time + footstepRate;
        }

        UpdateFacing();
    }

    private void CheckForPlayer()
    {
        if (player == null) return;
        if (Vector2.Distance(transform.position, player.position) <= activationDistance)
        {
            hasStartedPatrol = true;
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    private void CheckTurnAround()
    {
        if (Time.time < lastFlipTime + flipCooldown) return;
        
        bool isGrounded = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, groundLayer);
        if (!isGrounded)
        {
            movingRight = !movingRight;
            lastFlipTime = Time.time;
        }
    }

    private void UpdateFacing()
    {
        float flipDirection = movingRight ? 1 : -1;
        if (flipReverse) flipDirection *= -1; 
        
        Transform targetTransform = model != null ? model : transform;
        targetTransform.localScale = new Vector3(flipDirection * Mathf.Abs(_baseScale.x), _baseScale.y, _baseScale.z);
    }

    public void SyncDirection(bool isFacingRight)
    {
        movingRight = isFacingRight;
        UpdateFacing();
    }
    #endregion

    #region Utilities
    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(clip);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, activationDistance);
        Gizmos.color = Color.red;
        if (groundCheck != null) Gizmos.DrawLine(groundCheck.position, groundCheck.position + Vector3.down * groundCheckDistance);
    }
    #endregion
}