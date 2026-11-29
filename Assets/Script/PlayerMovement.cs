using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 10f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 15f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Slash Attack")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRadius = 0.8f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float attackCooldown = 0.3f;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip slashSfx;
    [Range(0f, 1f)]
    [SerializeField] private float slashSfxVolume = 1f;
    [SerializeField] private AudioClip hitEnemySfx;
    [Range(0f, 1f)]
    [SerializeField] private float hitEnemySfxVolume = 1f;
    [SerializeField] private AudioSource sfxSource;

    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;
    private bool isDead = false;
    private Vector3 spawnPos;
    private float attackTimer = 0f;
    private bool isSlashing = false;
    private float slashTimer = 0f;
    private int slashComboIndex = 0;
    private string currentAnimState = "";

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spawnPos = transform.position;

        if (sfxSource == null)
        {
            sfxSource = GetComponent<AudioSource>();
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
            }
        }
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;

        // Default animasi: Run
        PlayAnimState("Run", true);
    }

    void Update()
    {
        if (isDead) return;

        // Cek apakah player menyentuh tanah
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        bool pointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        // Input: Space atau klik mouse kiri (abaikan klik pada tombol UI)
        bool jumpPressed = Input.GetKeyDown(KeyCode.Space)
                        || (!pointerOverUI && Input.GetMouseButtonDown(0));

        if (jumpPressed && isGrounded)
        {
            Jump();
        }

        // Cooldown timer slash
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
        }

        // Input slash: tombol K atau klik kanan mouse
        bool slashPressed = Input.GetKeyDown(KeyCode.K)
                         || (!pointerOverUI && Input.GetMouseButtonDown(1));

        if (slashPressed && attackTimer <= 0f)
        {
            SlashAttack();
            attackTimer = attackCooldown;

            // Mulai animasi slash (support 3-hit combo Hero Knight, fallback ke "Slash")
            isSlashing = true;
            slashTimer = attackCooldown;
            PlayNextSlashAnim();
        }

        // Timer durasi animasi slash
        if (isSlashing)
        {
            slashTimer -= Time.deltaTime;
            if (slashTimer <= 0f)
            {
                isSlashing = false;
            }
        }

        // Update animasi berdasarkan state
        UpdateAnimation();
    }

    void FixedUpdate()
    {
        if (isDead) return;

        // Player selalu bergerak ke kanan (Unity 2022 gunakan rb.velocity)
        rb.velocity = new Vector2(moveSpeed, rb.velocity.y);
    }

    private void Jump()
    {
        // Reset velocity Y sebelum lompat agar konsisten
        rb.velocity = new Vector2(rb.velocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    /// <summary>
    /// Slash attack: deteksi semua enemy dalam radius attack point dan bunuh mereka.
    /// </summary>
    private void SlashAttack()
    {
        if (slashSfx != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(slashSfx, slashSfxVolume);
        }

        if (attackPoint == null) return;

        // Deteksi semua collider enemy dalam radius
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(
            attackPoint.position, attackRadius, enemyLayer
        );

        bool hitAnyEnemy = false;
        foreach (Collider2D enemyCollider in hitEnemies)
        {
            Enemy enemy = enemyCollider.GetComponent<Enemy>();
            if (enemy != null && !enemy.IsDead)
            {
                enemy.Die();
                hitAnyEnemy = true;

                // Tambah skor via GameManager
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddScore(100);
                }
            }
        }

        if (hitAnyEnemy && hitEnemySfx != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(hitEnemySfx, hitEnemySfxVolume);
        }
    }

    /// <summary>
    /// Deteksi trigger collision — untuk Finish line.
    /// </summary>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Finish"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameWin();
            }
        }
    }

    /// <summary>
    /// Panggil method ini saat player menabrak obstacle.
    /// Player langsung respawn di awal level (seperti Geometry Dash).
    /// </summary>
    public void Die()
    {
        // Reset velocity
        rb.velocity = Vector2.zero;

        // Reset skor & hidupkan kembali semua enemy
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPlayerDie();
        }
        Enemy.RespawnAll();

        // Teleport kembali ke posisi awal level
        transform.position = spawnPos;

        // Reset animasi ke Run
        isSlashing = false;
        slashComboIndex = 0;
        PlayAnimState("Run", true);
    }

    private void PlayNextSlashAnim()
    {
        string[] comboStates = { "Slash", "Slash2", "Slash3" };
        string target = comboStates[slashComboIndex % comboStates.Length];
        slashComboIndex = (slashComboIndex + 1) % comboStates.Length;

        if (!HasAnimState(target))
        {
            target = "Slash";
        }
        PlayAnimState(target, true);
    }

    private bool HasAnimState(string stateName)
    {
        return anim != null && anim.HasState(0, Animator.StringToHash(stateName));
    }

    private void PlayAnimState(string stateName, bool forceRestart = false)
    {
        if (anim == null || !HasAnimState(stateName)) return;

        if (forceRestart)
        {
            anim.Play(stateName, 0, 0f);
            currentAnimState = stateName;
        }
        else if (currentAnimState != stateName)
        {
            anim.Play(stateName);
            currentAnimState = stateName;
        }
    }

    /// <summary>
    /// Update animasi berdasarkan state player.
    /// Prioritas: Slash > Jump/Fall > Run
    /// </summary>
    private void UpdateAnimation()
    {
        if (anim == null || isSlashing) return;

        if (!isGrounded)
        {
            if (rb != null && rb.velocity.y < -0.5f && HasAnimState("Fall"))
            {
                PlayAnimState("Fall");
            }
            else
            {
                PlayAnimState("Jump");
            }
        }
        else
        {
            PlayAnimState("Run");
        }
    }

    // Visualisasi ground check dan attack range di editor
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        if (attackPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
    }
}
