using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Script Enemy fleksibel: mendukung enemy melayang (bobHeight > 0) maupun enemy darat
/// beranimasi seperti Light/Heavy Bandit (CombatIdle, Attack saat player mendekat, Death saat ditebas).
/// </summary>
public class Enemy : MonoBehaviour
{
    private static readonly List<Enemy> AllEnemies = new List<Enemy>();

    [Header("Animasi Mengambang (0 untuk enemy darat)")]
    [Tooltip("Seberapa tinggi enemy naik-turun dari posisi awal (0 = diam di tanah).")]
    [SerializeField] private float bobHeight = 0.3f;

    [Tooltip("Kecepatan naik-turun (semakin besar = semakin cepat).")]
    [SerializeField] private float bobSpeed = 2f;

    [Header("Animasi Bandit (Opsional)")]
    [Tooltip("Jarak horizontal player untuk memicu animasi ayunan Attack bandit.")]
    [SerializeField] private float attackTriggerDistance = 4.5f;

    [Header("VFX Partikel Saat Mati")]
    [Tooltip("Prefab ParticleSystem percikan darah saat enemy terkena slash.")]
    [SerializeField] private GameObject bloodVfxPrefab;
    [Tooltip("Offset titik munculnya percikan darah (bagian dada enemy).")]
    [SerializeField] private Vector3 bloodSpawnOffset = new Vector3(0f, 0.95f, 0f);

    private Vector3 startPos;
    private bool hasInitialized;
    private bool isDead;
    private bool hasTriggeredAttack;
    private Animator anim;
    private Collider2D enemyCollider;
    private Transform playerTransform;

    public bool IsDead => isDead;

    void Awake()
    {
        startPos = transform.position;
        hasInitialized = true;
        anim = GetComponent<Animator>();
        enemyCollider = GetComponent<Collider2D>();

        if (!AllEnemies.Contains(this))
        {
            AllEnemies.Add(this);
        }
    }

    void OnDestroy()
    {
        AllEnemies.Remove(this);
    }

    void Start()
    {
        if (!hasInitialized)
        {
            startPos = transform.position;
            hasInitialized = true;
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }

        PlayCombatIdle();
    }

    void Update()
    {
        if (isDead) return;

        if (bobHeight > 0.001f)
        {
            float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = new Vector3(startPos.x, newY, startPos.z);
        }

        // Picu animasi ayunan Attack saat player mendekat dari kiri
        if (anim != null && !hasTriggeredAttack && playerTransform != null && attackTriggerDistance > 0f)
        {
            float dx = transform.position.x - playerTransform.position.x;
            float dy = Mathf.Abs(transform.position.y - playerTransform.position.y);
            if (dx > 0.4f && dx <= attackTriggerDistance && dy <= 2.2f)
            {
                if (HasAnimState("Attack"))
                {
                    anim.Play("Attack", 0, 0f);
                }
                hasTriggeredAttack = true;
            }
        }
    }

    /// <summary>
    /// Kalahkan enemy saat ditebas player. Jika punya animasi Death, mainkan lalu matikan collider;
    /// jika tidak, sembunyikan GameObject agar bisa di-respawn lagi.
    /// </summary>
    public void Die()
    {
        if (isDead) return;
        isDead = true;

        if (bloodVfxPrefab != null)
        {
            Instantiate(bloodVfxPrefab, transform.position + bloodSpawnOffset, Quaternion.identity);
        }

        if (anim != null && HasAnimState("Death"))
        {
            if (enemyCollider != null) enemyCollider.enabled = false;
            anim.Play("Death", 0, 0f);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Hidupkan kembali semua enemy di level saat player respawn.
    /// </summary>
    public static void RespawnAll()
    {
        for (int i = AllEnemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = AllEnemies[i];
            if (enemy == null)
            {
                AllEnemies.RemoveAt(i);
                continue;
            }

            enemy.isDead = false;
            enemy.hasTriggeredAttack = false;
            enemy.transform.position = enemy.startPos;
            enemy.gameObject.SetActive(true);
            if (enemy.enemyCollider != null) enemy.enemyCollider.enabled = true;
            enemy.PlayCombatIdle();
        }
    }

    private void PlayCombatIdle()
    {
        if (anim != null && HasAnimState("CombatIdle"))
        {
            anim.Play("CombatIdle", 0, Random.value);
        }
    }

    private bool HasAnimState(string stateName)
    {
        return anim != null && anim.HasState(0, Animator.StringToHash(stateName));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;

        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null)
            {
                player.Die();
            }
        }
    }
}
