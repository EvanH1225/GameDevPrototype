using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pickupable : MonoBehaviour
{
    [SerializeField]
    private ItemData item;

    [SerializeField]
    private int quantity;

    public void OnPickup(InventoryManager inventory)
    {
        item.SetQuantity(inventory.AddItem(item));
        if (item.Quantity <= 0)
        {
            Destroy(gameObject);
        }
    }
}
