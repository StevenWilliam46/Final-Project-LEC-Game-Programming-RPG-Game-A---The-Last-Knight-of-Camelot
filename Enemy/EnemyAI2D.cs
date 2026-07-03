using UnityEngine;

public class EnemyAI2D : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target;          
    public float lookRadius = 5f;     
    public float attackRadius = 1.5f; // Jarak serang Goblin

    [Header("Movement Settings")]
    public float speed = 3f;          

    private Animator anim;

    void Start()
    {
        // Mengambil komponen Animator yang ada di Goblin
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (target == null) return;

        float distance = Vector2.Distance(target.position, transform.position);

        // 1. KONDISI MENYERANG
        if (distance <= attackRadius)
        {
            // Set animasi menyerang aktif, sisanya mati
            anim.SetBool("IsAttacking", true);
            anim.SetBool("IsChasing", false);
            anim.SetBool("IsIdle", false);
        }
        // 2. KONDISI MENGEJAR
        else if (distance <= lookRadius)
        {
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
            
            // Set animasi ngejar aktif, sisanya mati
            anim.SetBool("IsChasing", true);
            anim.SetBool("IsAttacking", false);
            anim.SetBool("IsIdle", false);

            // Flip Sprite
            if (target.position.x > transform.position.x)
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            else
                transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        // 3. KONDISI DIAM (IDLE)
        else
        {
            // Set animasi diam aktif, sisanya mati
            anim.SetBool("IsIdle", true);
            anim.SetBool("IsChasing", false);
            anim.SetBool("IsAttacking", false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Lingkaran kuning untuk jarak pandang
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, lookRadius);

        // Lingkaran merah untuk jarak serang
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}