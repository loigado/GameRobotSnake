using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(AudioSource))]
public class BossEvilWizard : MonoBehaviour
{
    #region Variables
    [Header("Stats")]
    public int maxHealth = 500;
    private int currentHealth;
    public float moveSpeed = 3f;

    public float attackRange = 2.5f;
    public float stopDistance = 1.0f;
    public float spellRange = 8f;

    [Header("Combo Settings")]
    public int attacksPerCombo = 3;
    public float timeBetweenComboHits = 0.8f;
    public float restTimeNormal = 3.5f;
    public float restTimeEnraged = 1.5f;

    private int currentAttackCount = 0;
    private bool isCommittedToCombo = false;

    [Header("Combat Damage")]
    public int meleeDamage = 30;
    public Transform attackPoint;
    public Transform castPoint;
    public string spellPoolTag = "BossSpell";

    private float nextAttackTime = 0f;
    private float lastSpellCastTime = 0f;

    [Header("Summon Skill")]
    public GameObject minionPrefab;
    public GameObject summonEffectPrefab;
    public Transform[] summonPoints;
    public float summonCooldown = 10f;
    public int maxMinions = 3;
    public float summonTriggerRange = 12f;

    private float nextSummonTime = 0f;
    private List<GameObject> activeMinions = new List<GameObject>();
    private bool isSummoning = false;
    private bool hasSummonedOnce = false;

    [Header("Defense & Push")]
    public GameObject barrierObject;
    public GameObject pushEffectPrefab;
    public float pushForce = 30f;

    [Header("Audio SFX")]
    public AudioClip sfxMeleeAttack;
    public AudioClip sfxCastSpell;
    public AudioClip sfxSummon;
    public AudioClip sfxShieldOn;
    public AudioClip sfxExplosionPush;
    public AudioClip sfxRoarEnrage;
    public AudioClip sfxHurt;
    public AudioClip sfxDeath;

    private AudioSource audioSource;

    [Header("References")]
    public Transform player;
    public HealthBar healthBar;
    public bool isFlipped = false;

    private Animator anim;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRen;
    private bool isDead = false;
    private bool isEnraged = false;
    private bool isStunned = false;

    private Vector3 originalScale;
    public VictoryManager victoryManager;
    #endregion

    #region Unity Lifecycle
    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRen = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        originalScale = transform.localScale;

        if (healthBar != null) healthBar.SetMaxHealth(maxHealth);
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        nextSummonTime = 0f;
        if (barrierObject != null) barrierObject.SetActive(false);
    }

    void Update()
    {
        if (isDead || player == null || isStunned || isSummoning) return;

        activeMinions.RemoveAll(item => item == null);

        if (activeMinions.Count > 0)
        {
            ActivateShieldMode();
            LookAtPlayer();
            return;
        }
        else
        {
            DeactivateShieldMode();
        }

        float distance = Vector2.Distance(transform.position, player.position);
        LookAtPlayer();

        bool isFirstWave = !hasSummonedOnce;
        bool canSummonNextWave = Time.time >= nextSummonTime && activeMinions.Count < maxMinions;

        if (!isCommittedToCombo && distance <= summonTriggerRange && (isFirstWave || canSummonNextWave))
        {
            StartCoroutine(SummonRoutine());
            return;
        }

        bool canAttack = hasSummonedOnce && activeMinions.Count == 0;

        if (canAttack)
        {
            if (isCommittedToCombo)
            {
                if (Time.time >= nextAttackTime)
                {
                    MeleeAttack();
                    HandleComboLogic();
                }
            }
            else if (Time.time >= nextAttackTime)
            {
                if (distance <= attackRange)
                {
                    isCommittedToCombo = true;
                    MeleeAttack();
                    HandleComboLogic();
                }
                else if (distance <= spellRange)
                {
                    CastSpell();
                    nextAttackTime = Time.time + 2f;
                }
            }
        }

        if (!isCommittedToCombo && distance > stopDistance && distance < 15f)
        {
            Vector2 target = new Vector2(player.position.x, rb.position.y);
            Vector2 newPos = Vector2.MoveTowards(rb.position, target, moveSpeed * Time.deltaTime);
            rb.MovePosition(newPos);
            anim.SetBool("Run", true);
        }
        else
        {
            anim.SetBool("Run", false);
        }
    }
    #endregion

    #region Defense & Utility Logic
    void ActivateShieldMode()
    {
        if (barrierObject != null && !barrierObject.activeSelf)
        {
            barrierObject.SetActive(true);
            PlaySound(sfxShieldOn);
        }

        rb.linearVelocity = Vector2.zero;
        anim.SetBool("Run", false);
    }

    void DeactivateShieldMode()
    {
        if (barrierObject != null && barrierObject.activeSelf)
            barrierObject.SetActive(false);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        if (activeMinions.Count > 0) return;

        currentHealth -= damage;
        if (healthBar != null) healthBar.SetHealth(currentHealth);

        PlaySound(sfxHurt);

        if (currentHealth <= maxHealth / 2 && !isEnraged)
        {
            isEnraged = true;
            moveSpeed *= 1.5f;
            summonCooldown /= 2;
            anim.SetBool("Enrage", true);
            spriteRen.color = Color.red;

            PlaySound(sfxRoarEnrage);
            PushPlayerAway();
        }

        StopCoroutine("StunRoutine");
        StartCoroutine("StunRoutine");
        if (currentHealth <= 0) Die();
    }

    void PushPlayerAway()
    {
        PlaySound(sfxExplosionPush);

        if (pushEffectPrefab != null)
        {
            Instantiate(pushEffectPrefab, transform.position, Quaternion.identity);
        }

        if (player == null) return;
        PlayerMove pMove = player.GetComponent<PlayerMove>();

        if (pMove != null)
        {
            float directionX = (player.position.x > transform.position.x) ? 1f : -1f;
            Vector2 pushDir = new Vector2(directionX, 0.5f).normalized;
            pMove.ApplyKnockback(pushDir, pushForce);
        }
    }
    #endregion

    #region Combat & Summoning Logic
    void HandleComboLogic()
    {
        currentAttackCount++;
        if (currentAttackCount >= attacksPerCombo)
        {
            float restTime = isEnraged ? restTimeEnraged : restTimeNormal;
            nextAttackTime = Time.time + restTime;
            currentAttackCount = 0;
            isCommittedToCombo = false;
        }
        else
        {
            nextAttackTime = Time.time + timeBetweenComboHits;
        }
    }

    IEnumerator SummonRoutine()
    {
        isSummoning = true;
        rb.linearVelocity = Vector2.zero;
        anim.SetBool("Run", false);
        anim.SetTrigger("Attack2");

        PlaySound(sfxSummon);

        Color oldColor = spriteRen.color;
        spriteRen.color = Color.magenta;
        SpawnMinions();
        hasSummonedOnce = true;
        yield return new WaitForSeconds(1f);
        spriteRen.color = oldColor;
        nextSummonTime = Time.time + summonCooldown;
        isSummoning = false;
    }

    void SpawnMinions()
    {
        if (minionPrefab == null) return;

        int currentCount = activeMinions.Count;
        int minionsToSpawn = maxMinions - currentCount;

        if (minionsToSpawn <= 0) return;

        if (summonPoints == null || summonPoints.Length == 0)
        {
            StartCoroutine(SpawnSingleMinionWithPortal(transform.position + Vector3.right));
        }
        else
        {
            List<int> availableIndices = new List<int>();
            for (int i = 0; i < summonPoints.Length; i++) availableIndices.Add(i);

            for (int i = 0; i < minionsToSpawn; i++)
            {
                if (availableIndices.Count == 0) break;

                int randomIndex = Random.Range(0, availableIndices.Count);
                int selectedPointIndex = availableIndices[randomIndex];
                Transform targetPoint = summonPoints[selectedPointIndex];

                if (targetPoint != null)
                {
                    StartCoroutine(SpawnSingleMinionWithPortal(targetPoint.position));
                    availableIndices.RemoveAt(randomIndex);
                }
            }
        }
    }

    IEnumerator SpawnSingleMinionWithPortal(Vector3 position)
    {
        if (summonEffectPrefab != null) Instantiate(summonEffectPrefab, position, Quaternion.identity);
        yield return new WaitForSeconds(0.6f);
        GameObject minion = Instantiate(minionPrefab, position, Quaternion.identity);
        activeMinions.Add(minion);
    }

    void LookAtPlayer()
    {
        if (transform.position.x > player.position.x && !isFlipped)
        {
            transform.Rotate(0f, 180f, 0f);
            isFlipped = true;
        }
        else if (transform.position.x < player.position.x && isFlipped)
        {
            transform.Rotate(0f, 180f, 0f);
            isFlipped = false;
        }
    }

    void MeleeAttack()
    {
        anim.SetTrigger("Attack1");
        PlaySound(sfxMeleeAttack);
    }

    void CastSpell()
    {
        anim.SetTrigger("Attack2");
    }

    IEnumerator StunRoutine()
    {
        isStunned = true;
        if (rb != null) rb.linearVelocity = Vector2.zero;
        anim.Play("Idle", 0, 0f);
        anim.SetBool("Run", false);
        spriteRen.color = new Color(1f, 0.5f, 0.5f, 1f);
        yield return new WaitForSeconds(0.2f);
        isStunned = false;
        if (!isDead) { if (isEnraged) spriteRen.color = Color.red; else spriteRen.color = Color.white; }
    }

    public void TriggerMeleeHit()
    {
        if (isStunned || isDead || isSummoning) return;
        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, LayerMask.GetMask("Player"));
        foreach (Collider2D p in hitPlayers) { p.GetComponent<PlayerHealth>()?.TakeDamage(meleeDamage); }
    }

    public void TriggerSpellCast()
    {
        if (isStunned || isDead || isSummoning) return;

        if (Time.time < lastSpellCastTime + 0.1f) return;
        lastSpellCastTime = Time.time;

        PlaySound(sfxCastSpell);

        if (castPoint != null)
        {
            GameObject spell = PoolManager.Instance.SpawnFromPool(spellPoolTag, castPoint.position, Quaternion.identity);
            
            if (spell != null)
            {
                BossSpell script = spell.GetComponent<BossSpell>();
                if (script != null)
                {
                    script.moveDirection = isFlipped ? -1f : 1f;
                    
                    Vector3 currentScale = spell.transform.localScale;
                    spell.transform.localScale = new Vector3(script.moveDirection * Mathf.Abs(currentScale.x), currentScale.y, currentScale.z);
                }
            }
        }
    }

    void Die()
    {
        isDead = true;
        anim.SetTrigger("Death");

        PlaySound(sfxDeath);

        rb.bodyType = RigidbodyType2D.Static;
        rb.linearVelocity = Vector2.zero;
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;
        spriteRen.color = Color.white;
        foreach (var minion in activeMinions) { if (minion != null) Destroy(minion); }

        if (victoryManager != null)
        {
            victoryManager.StartCoroutine(CallVictoryDelay(1.5f));
        }

        Destroy(gameObject, 1.8f);
    }
    
    IEnumerator CallVictoryDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (victoryManager != null)
            victoryManager.ShowVictoryScreen();
    }
    #endregion

    #region Utilities
    void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint != null) Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, spellRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
        if (summonPoints != null) { Gizmos.color = Color.blue; foreach (Transform t in summonPoints) { if (t != null) Gizmos.DrawWireSphere(t.position, 0.5f); } }
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, summonTriggerRange);
    }
    #endregion
}