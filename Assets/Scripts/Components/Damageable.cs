using System;
using UnityEngine;

public class Damageable : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    // public event Action<int> OnDamaged;
    public event Action OnDead;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void Hit(int damage)
    {
        Debug.Log("Took Damage: " + damage);
        currentHealth -= damage;

        // DamageTextManager.Instance.Spawn(damage, transform.position + Vector3.up * 2f);

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        Destroy(gameObject);
        OnDead?.Invoke();
    }
}
