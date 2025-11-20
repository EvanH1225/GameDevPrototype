using System.Collections;
using System.Collections.Generic;
using UnityEditor.UI;
using UnityEngine;

public class ItemStack
{
    public ItemData item;
    public int amount;
}

[CreateAssetMenu(fileName = "NewItem", menuName = "Items/ItemData")]
public class ItemData : ScriptableObject
{
        [SerializeField]
    private Sprite sprite;

    [TextArea]
    [SerializeField]
    private string itemDescription;
    [SerializeField]
    private string itemName;
    private int quantity;
    public GameObject worldPrefab;

    public List<ItemStack> craftingInputs;

    public string ItemName => itemName;
    public int Quantity => quantity;
    public Sprite Sprite => sprite;
    public string ItemDescription => itemDescription;
    public GameObject Prefab => worldPrefab;

    public void SetQuantity(int amount)
    {
        quantity = amount;
    }

}
