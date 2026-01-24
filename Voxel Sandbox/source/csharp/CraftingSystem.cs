using System.Collections.Generic;
using UnityEngine;

public static class CraftingSystem
{
    // recipe: map of input item -> count, produces output item
    public class Recipe { public Dictionary<Item,int> inputs; public Item output; public int outputCount; }

    private static List<Recipe> recipes = new List<Recipe>();

    static CraftingSystem()
    {
        // example: 4 Dirt -> 1 Stone
        recipes.Add(new Recipe{ inputs = new Dictionary<Item,int>{{ Item.DirtBlock, 4 }}, output = Item.StoneBlock, outputCount = 1 });
    }

    public static bool TryCraft(Inventory inv, Recipe recipe)
    {
        // check availability
        foreach (var kv in recipe.inputs)
        {
            int need = kv.Value;
            int have = 0;
            foreach (var s in inv.slots) if (s.item == kv.Key) have += s.count;
            if (have < need) return false;
        }

        // consume
        foreach (var kv in recipe.inputs)
        {
            int need = kv.Value;
            for (int i = 0; i < inv.slots.Count && need > 0; i++)
            {
                if (inv.slots[i].item == kv.Key)
                {
                    int take = Mathf.Min(inv.slots[i].count, need);
                    var s = inv.slots[i]; s.count -= take;
                    if (s.count == 0) s.item = Item.None;
                    inv.slots[i] = s;
                    need -= take;
                }
            }
        }

        // add output(s)
        for (int i = 0; i < recipe.outputCount; i++) inv.AddItem(recipe.output, 1);
        return true;
    }

    public static IEnumerable<Recipe> Recipes => recipes;
}
