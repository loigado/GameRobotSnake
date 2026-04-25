using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class PlayerCombat : MonoBehaviour
{
    #region Variables
    [Header("Combat Stats")]
    [SerializeField] private int attackDamage = 20;
    [Tooltip("Số lần đánh trong 1 giây.")]
    [SerializeField] private float attackRate = 2f;
    [SerializeField] private float attackRootDuration = 0.4f;

    [Header("Attack Range")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private LayerMask enemyLayers;

    [Header("Audio SFX")]
    [SerializeField] private AudioClip sfxAttackSwing; 
    [SerializeField] private AudioClip sfxAttackHit;   

    private AudioSource audioSource;
    private Animator anim;
    private PlayerMove playerMove;

    private float nextAttackTime = 0f;
    private bool isAttacking = false;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        anim = GetComponent<Animator>();
        playerMove = GetComponent<PlayerMove>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (Time.time >= nextAttackTime && !isAttacking)
        {
            if (Input.GetKeyDown(KeyCode.J))
            {
                Attack();
                nextAttackTime = Time.time + 1f / attackRate;
            }
        }
    }
    #endregion

    #region Combat Logic
    private void Attack()
    {
        isAttacking = true;

        if (sfxAttackSwing != null && audioSource != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(sfxAttackSwing);
        }
        
        anim.SetTrigger("AttackTrigger");
        if (playerMove != null) playerMove.CanMove = false;

        StartCoroutine(ResetAttackState());
    }

    private IEnumerator ResetAttackState()
    {
        float rootTime = Mathf.Max(0.1f, attackRootDuration / attackRate);
        yield return new WaitForSeconds(rootTime);

        if (playerMove != null) playerMove.CanMove = true;
        isAttacking = false;
    }

    public void TriggerAttack()
    {
        if (attackPoint == null) return;

        Collider2D[] hitObjects = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);
        bool hasPlayedHitSound = false;

        foreach (Collider2D obj in hitObjects)
        {
            bool hitSuccessfully = false;

            BossEvilWizard boss = obj.GetComponent<BossEvilWizard>();
            if (boss != null)
            {
                boss.TakeDamage(attackDamage);
                hitSuccessfully = true;
            }

            EnemyHealth enemy = obj.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(attackDamage);
                hitSuccessfully = true;
            }

            if (hitSuccessfully && !hasPlayedHitSound && sfxAttackHit != null && audioSource != null)
            {
                audioSource.pitch = Random.Range(0.9f, 1.1f);
                audioSource.PlayOneShot(sfxAttackHit);
                hasPlayedHitSound = true;
            }
        }
    }

    public void BuffAttackSpeed(float multiplier)
    {
        attackRate *= multiplier;
    }
    #endregion

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}