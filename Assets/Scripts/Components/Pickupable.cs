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
        int leftOverItems = inventory.AddItem(item);
        if (leftOverItems <= 0)
        {
            Destroy(gameObject);
        }
        else
        {
            quantity = leftOverItems;
        }
    }
}
