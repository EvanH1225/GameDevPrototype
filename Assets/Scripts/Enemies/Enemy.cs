// using System.Numerics;
using UnityEngine;

public class Enemy : DamageableBase
{
    public float speed = 3f;
    private Transform player;
    private Rigidbody rb;

    public float knockbackForce = 5f;

    void Start()
    {
        health = 4;
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (player == null) return;

        if (health <= 0)
        {
            Destroy(gameObject);
        }

        // Move towards the player
        Vector3 direction = (player.position - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;

        // Face the player
        transform.LookAt(player);

    }
    public override void TakeDamage(int amount, Vector3 sourcePosition)
    {
        base.TakeDamage(amount, sourcePosition);
        ApplyKnockback(sourcePosition);
    }
    
    public void ApplyKnockback(Vector3 sourcePosition)
    {
        if (rb == null) return;

        Vector3 direction = (transform.position - sourcePosition).normalized;
        direction.y += 0.2f;

        rb.AddForce(direction * knockbackForce, ForceMode.Impulse);
    }
}
