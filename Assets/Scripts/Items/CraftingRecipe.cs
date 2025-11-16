using UnityEngine;

[CreateAssetMenu(fileName = "NewCraftingRecipe", menuName = "Crafting/Recipe")]
public class CraftingRecipe : ScriptableObject
{
    public Ingredient[] inputs;
    public ItemData output;
    public int outputAmount = 1;
}