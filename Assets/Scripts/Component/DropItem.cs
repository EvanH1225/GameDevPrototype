using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class DropItem : MonoBehaviour
{
    public GameObject itemPrefab;

    Damageable damageable;

    private void Awake()
    {
        damageable = GetComponent<Damageable>();

        // subscribe to the death event
        if (damageable != null)
            damageable.OnDead += Drop;
    }

    private void Drop()
    {
        Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y + 5, transform.position.z);
        Instantiate(itemPrefab, spawnPosition, Quaternion.identity);
    }
}
