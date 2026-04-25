using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class RangedEnemyCombat : MonoBehaviour
{
    #region Variables
    [Header("1. Cài đặt Hình Ảnh")]
    public bool spriteFaceRight = true;

    [Header("2. Cài đặt Khoảng Cách")]
    public float detectionRange = 10f;
    public float attackRange = 6f;
    public float retreatDistance = 3f;

    [Header("3. Cài đặt Di Chuyển")]
    public float moveSpeed = 4f;

    [Header("4. Cài đặt Tấn Công")]
    public string bulletPoolTag = "EnemyBullet";
    public Transform firePoint;
    public float fireRate = 1.5f;

    [Header("5. Cài đặt Môi Trường")]
    public Transform groundCheck;
    public LayerMask groundLayer;

    [Header("Audio SFX")]
    public AudioClip sfxShoot;    
    public AudioClip sfxFootstep; 
    [SerializeField] private float footstepRate = 0.3f; 

    [Header("References")]
    public Animator anim;
    public EnemyPatrol patrolScript;
    public Rigidbody2D rb;
    public Transform player;

    private AudioSource audioSource;
    private EnemyHealth myHealth;
    private float nextFireTime = 0f;
    private float nextFootstepTime;
    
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

        if (distance < retreatDistance)
        {
            float runDirection = (player.position.x < transform.position.x) ? 1 : -1;
            FaceDirection(runDirection);

            if (CheckCliff()) StopAndShoot();
            else Run(runDirection);
        }
        else if (distance <= attackRange)
        {
            StopAndShoot();
        }
        else if (distance <= detectionRange)
        {
            float chaseDirection = (player.position.x > transform.position.x) ? 1 : -1;
            FaceDirection(chaseDirection);

            if (CheckCliff()) StopAndShoot();
            else Run(chaseDirection);
        }
        else
        {
            ReturnToPatrol();
        }
    }
    #endregion

    #region AI & Combat Logic
    private bool CheckCliff()
    {
        if (groundCheck == null) return false;
        RaycastHit2D hit = Physics2D.Raycast(groundCheck.position, Vector2.down, 1f, groundLayer);
        return (hit.collider == null);
    }

    private void Run(float direction)
    {
        DisablePatrol();
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);

        if (Time.time >= nextFootstepTime && realSpeed > 0f)
        {
            PlaySound(sfxFootstep);
            nextFootstepTime = Time.time + footstepRate;
        }
    }

    private void StopAndShoot()
    {
        DisablePatrol();
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

        float directionToPlayer = (player.position.x > transform.position.x) ? 1 : -1;
        FaceDirection(directionToPlayer);

        if (Time.time >= nextFireTime)
        {
            if (anim != null) anim.SetTrigger("Attack");
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    private void Shoot()
    {
        PlaySound(sfxShoot);

        if (firePoint != null)
        {
            float direction = (player.position.x > transform.position.x) ? 1f : -1f;
            
            GameObject bullet = PoolManager.Instance.SpawnFromPool(bulletPoolTag, firePoint.position, Quaternion.identity);
            
            if (bullet != null)
            {
                BossSpell script = bullet.GetComponent<BossSpell>();
                if (script != null)
                {
                    script.moveDirection = direction;

                    Vector3 currentScale = bullet.transform.localScale;
                    bullet.transform.localScale = new Vector3(direction * Mathf.Abs(currentScale.x), currentScale.y, currentScale.z);
                }
            }
        }
    }

    private void ReturnToPatrol()
    {
        if (patrolScript != null && !patrolScript.enabled)
            patrolScript.enabled = true;
    }

    private void DisablePatrol()
    {
        if (patrolScript != null && patrolScript.enabled)
            patrolScript.enabled = false;
    }

    private void FaceDirection(float direction)
    {
        Vector3 scale = transform.localScale;
        scale.x = direction > 0 
            ? (spriteFaceRight ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x)) 
            : (spriteFaceRight ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x));
        transform.localScale = scale;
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green; Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.red; Gizmos.DrawWireSphere(transform.position, retreatDistance);
    }
    #endregion
}