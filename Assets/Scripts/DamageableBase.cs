using UnityEngine;

public class DamageableBase : MonoBehaviour
{
    public int health;
    public GameObject damageTextPrefab;

    public virtual void TakeDamage(int amount, Vector3 sourceDirection)
    {
        health -= amount;
        // ShowDamage(amount);

        if (health <= 0)
            Die();
    }

    // protected virtual void ShowDamage(int amount)
    // {
    //     if (!damageTextPrefab) return;

    //     Vector3 spawnPos = transform.position + Vector3.up * 2f;
    //     GameObject dmg = Instantiate(damageTextPrefab, spawnPos, Quaternion.identity);

    //     // Set the text
    //     var text = dmg.GetComponentInChildren<TextMeshProUGUI>();
    //     if (text != null) text.text = amount.ToString();

    //     // Destroy after a short time
    //     Destroy(dmg, 1f);
    // }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }
}
