using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] Transform target;

    [Header("Stats")]
    [SerializeField] int health = 20;
    [SerializeField] int maxHealth = 20;

    [Header("Settings")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float knockbackDecay = 20f;

    Rigidbody2D rb;
    Vector3 knockbackVelocity;
    Vector3 dir;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        health = maxHealth;
        target = PlayerController2D.instance.transform;
    }

    void FixedUpdate()
    {
        HandleMovement();   
    }

    void HandleMovement()
    {
        dir = (target.position - transform.position).normalized;
        Vector3 moveVelocity = dir * moveSpeed;

        // Combine movement and knockback
        rb.linearVelocity = moveVelocity + knockbackVelocity;

        // Decay knockback over time
        knockbackVelocity = Vector3.MoveTowards(knockbackVelocity, Vector3.zero, knockbackDecay * Time.deltaTime);

        float facingRight = target.position.x > transform.position.x ? 1f : -1f;
        transform.localScale = new Vector3(facingRight, 1f, 1f);
    }

    public void TakeDamage(int damage, float knockBackPower = 0f)
    {
        health -= damage;

        Vector3 knockDir = -dir;
        knockbackVelocity += knockDir * knockBackPower; // strength

        Debug.Log(gameObject.name + " took " + damage + " damage.");

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
