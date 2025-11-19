using UnityEngine;
using TMPro;

public class DamageTextManager : MonoBehaviour
{
    public static DamageTextManager Instance;

    public GameObject damageTextPrefab;

    private void Awake()
    {
        Instance = this;
    }

    public void Spawn(int amount, Vector3 position)
    {
        if (!damageTextPrefab) return;

        GameObject instance = Instantiate(damageTextPrefab, position, Quaternion.identity);
        Debug.Log("Instantiated");

        var text = instance.GetComponentInChildren<TMP_Text>();
        if (text != null)
            Debug.Log("Adding amount");
            text.text = amount.ToString();

        Debug.Log("Spawned");
        Destroy(instance, 1f);
    }
}
