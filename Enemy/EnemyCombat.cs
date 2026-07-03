using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [Header("Combat Settings")]
    public int damage = 1;
    public float damageCooldown = 1f; // Jeda antar damage (detik)
    public float knockbackForce = 3f; // Kekuatan dorong player saat kena

    private float lastDamageTime = -999f;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Dipanggil saat goblin masuk area player (Is Trigger = true)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            HitPlayer(collision);
        }
    }

    // Dipanggil tiap frame selama goblin masih overlap dengan player
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Damage dengan cooldown agar tidak langsung habis
            if (Time.time >= lastDamageTime + damageCooldown)
            {
                HitPlayer(collision);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Reset animasi attack saat player keluar
            animator?.SetBool("IsAttacking", false);
        }
    }

    private void HitPlayer(Collider2D collision)
    {
        lastDamageTime = Time.time;

        // Set animasi attack
        animator?.SetBool("IsAttacking", true);
        animator?.SetBool("IsChasing", false);

        // Kurangi darah player
        PlayerHealth ph = collision.GetComponent<PlayerHealth>();
        if (ph != null)
        {
            ph.changeHealth(-damage);
        }

        // Knockback — dorong player menjauh dari goblin
        Rigidbody2D playerRb = collision.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            Vector2 knockbackDir = (collision.transform.position - transform.position).normalized;
            playerRb.linearVelocity = Vector2.zero;
            playerRb.AddForce(knockbackDir * knockbackForce, ForceMode2D.Impulse);
        }
    }
}