using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Knockbackable : MonoBehaviour
{
    private Rigidbody rb;

    [Header("Knockback Settings")]
    public float knockbackMultiplier = 10f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void ApplyKnockback(Vector3 direction)
    {
        if (rb == null) return;
        Debug.Log("Applying Knockback");

        Vector3 finalForce = direction.normalized * knockbackMultiplier;
        rb.AddForce(finalForce, ForceMode.Impulse);
    }
}
