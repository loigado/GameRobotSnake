using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class EnemyCombat : MonoBehaviour
{
    #region Variables
    [Header("1. Settings Hình Ảnh")]
    public bool spriteFaceRight = true;

    [Header("2. Settings AI")]
    public float chaseDistance = 5f;
    public float chaseSpeed = 4f;
    public float attackDistance = 1.2f;
    public float attackCooldown = 2f;
    public int damage = 10;

    [Header("3. Attack Hitbox")]
    public Transform attackPoint;
    public float attackRange = 0.5f;
    public LayerMask playerLayer;

    [Header("4. Audio SFX")]
    public AudioClip sfxAttackSwing; 
    public AudioClip sfxAttackHit;   
    public AudioClip sfxFootstep;    
    [SerializeField] private float footstepRate = 0.3f;

    [Header("References")]
    public Animator anim;
    public EnemyPatrol patrolScript; 
    public Rigidbody2D rb;
    public Transform player;

    private AudioSource audioSource;
    private EnemyHealth myHealth;
    private float nextAttackTime = 0;
    private float nextFootstepTime;
    private bool isAttacking = false;
    private bool isFacingRight = true;
    
    private float lastXPos; 
    private float realSpeed;
    #endregion

    #region Unity Lifecycle
    void Start()
    {
        if (anim == null) anim = GetComponent<Animator>();
        if (patrolScript == null) patrolScript = GetComponent<EnemyPatrol>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        
        audioSource = GetComponent<AudioSource>();
        myHealth = GetComponent<EnemyHealth>();

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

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
        if (player == null || (myHealth != null && myHealth.isDead)) return;

        if (realSpeed < 0.1f) realSpeed = 0f;
        if (anim != null) anim.SetFloat("speed", realSpeed);

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= attackDistance)
        {
            StopMovement();
            if (Time.time >= nextAttackTime && !isAttacking)
            {
                StartCoroutine(AttackRoutine());
                nextAttackTime = Time.time + attackCooldown;
            }
            else if (!isAttacking)
            {
                LookAtPlayer();
            }
        }
        else if (distance <= chaseDistance && !isAttacking)
        {
            ChasePlayer();
        }
        else if (!isAttacking)
        {
            ReturnToPatrol();
        }
    }
    #endregion

    #region Movement & Combat Logic
    private void ChasePlayer()
    {
        if (patrolScript != null) patrolScript.enabled = false;

        float direction = (player.position.x > transform.position.x) ? 1 : -1;
        rb.linearVelocity = new Vector2(direction * chaseSpeed, rb.linearVelocity.y);

        FaceDirection(direction > 0);

        if (Time.time >= nextFootstepTime && realSpeed > 0f)
        {
            PlaySound(sfxFootstep, 0.9f, 1.1f);
            nextFootstepTime = Time.time + footstepRate;
        }
    }

    private void StopMovement()
    {
        if (patrolScript != null) patrolScript.enabled = false;
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        StopMovement();
        LookAtPlayer();

        PlaySound(sfxAttackSwing);
        if (anim != null) anim.SetTrigger("Attack");
        
        yield return new WaitForSeconds(0.8f);
        isAttacking = false;
    }

    public void DealDamage()
    {
        if (!this.enabled || (myHealth != null && myHealth.isDead)) return;

        Collider2D hitPlayer = Physics2D.OverlapCircle(attackPoint.position, attackRange, playerLayer);
        if (hitPlayer != null)
        {
            PlayerHealth health = hitPlayer.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(damage);
                PlaySound(sfxAttackHit);
            }
        }
    }

    private void LookAtPlayer()
    {
        FaceDirection(player.position.x > transform.position.x);
    }

    private void FaceDirection(bool faceRight)
    {
        isFacingRight = faceRight;
        Vector3 scale = transform.localScale;
        
        scale.x = faceRight 
            ? (spriteFaceRight ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x)) 
            : (spriteFaceRight ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x));
            
        transform.localScale = scale;
    }

    private void ReturnToPatrol()
    {
        if (patrolScript != null && !patrolScript.enabled)
        {
            patrolScript.SyncDirection(isFacingRight);
            patrolScript.enabled = true;
        }
    }
    #endregion

    #region Utilities
    private void PlaySound(AudioClip clip, float minPitch = 1f, float maxPitch = 1f)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.pitch = Random.Range(minPitch, maxPitch);
            audioSource.PlayOneShot(clip);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        if (attackPoint != null) Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseDistance);
    }
    #endregion
}