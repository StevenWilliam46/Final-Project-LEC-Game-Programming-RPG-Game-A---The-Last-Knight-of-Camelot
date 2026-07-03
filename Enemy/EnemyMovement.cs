using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 3f;
    public float attackRange = 2f;
    public float detectionRange = 5f; // Jarak deteksi player tanpa trigger

    [Header("Attack Settings")]
    public float attackCooldown = 1f;
    private float lastAttackTime = -999f;
    public int damage = 1;

    private EnemyState enemyState;
    private Rigidbody2D rb;
    private Transform player;
    private int facingDirection = 1;
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        ChangeState(EnemyState.Idle);

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        switch (enemyState)
        {
            case EnemyState.Idle:
                // Auto deteksi player dalam range tanpa butuh trigger
                if (distance <= detectionRange)
                    ChangeState(EnemyState.Chasing);
                break;

            case EnemyState.Chasing:
                Chase(distance);
                // Kalau player kabur terlalu jauh
                if (distance > detectionRange)
                {
                    rb.linearVelocity = Vector2.zero;
                    ChangeState(EnemyState.Idle);
                }
                break;

            case EnemyState.Attacking:
                Attack(distance);
                break;
        }
    }

    void Chase(float distance)
    {
        // Masuk attack range → serang
        if (distance <= attackRange)
        {
            rb.linearVelocity = Vector2.zero;
            ChangeState(EnemyState.Attacking);
            return;
        }

        // Flip arah hadap
        if (player.position.x > transform.position.x && facingDirection == -1)
            Flip();
        else if (player.position.x < transform.position.x && facingDirection == 1)
            Flip();

        // Gerak ke player
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;
    }

    void Attack(float distance)
    {
        rb.linearVelocity = Vector2.zero;

        // Player keluar attack range → kejar lagi
        if (distance > attackRange)
        {
            ChangeState(EnemyState.Chasing);
            return;
        }

        // Damage player dengan cooldown
        if (Time.time >= lastAttackTime + attackCooldown)
        {
            lastAttackTime = Time.time;

            PlayerHealth ph = player.GetComponent<PlayerHealth>();
            if (ph != null) ph.changeHealth(-damage);

            // Knockback
            Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
            if (playerRb != null)
            {
                Vector2 knockDir = (player.position - transform.position).normalized;
                playerRb.linearVelocity = Vector2.zero;
                playerRb.AddForce(knockDir * 3f, ForceMode2D.Impulse);
            }
        }
    }

    void Flip()
    {
        facingDirection *= -1;
        transform.localScale = new Vector3(
            transform.localScale.x * -1,
            transform.localScale.y,
            transform.localScale.z);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (player == null) player = collision.transform;
            ChangeState(EnemyState.Chasing);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            rb.linearVelocity = Vector2.zero;
            ChangeState(EnemyState.Idle);
        }
    }

    void ChangeState(EnemyState newState)
    {
        // Matikan state lama
        switch (enemyState)
        {
            case EnemyState.Idle:     animator?.SetBool("IsIdle", false); break;
            case EnemyState.Chasing:  animator?.SetBool("IsChasing", false); break;
            case EnemyState.Attacking:animator?.SetBool("IsAttacking", false); break;
        }

        enemyState = newState;

        // Aktifkan state baru
        switch (enemyState)
        {
            case EnemyState.Idle:     animator?.SetBool("IsIdle", true); break;
            case EnemyState.Chasing:  animator?.SetBool("IsChasing", true); break;
            case EnemyState.Attacking:animator?.SetBool("IsAttacking", true); break;
        }
    }

    public enum EnemyState { Idle, Chasing, Attacking }

#if UNITY_EDITOR
    // Visualisasi range di Scene view
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
#endif
}