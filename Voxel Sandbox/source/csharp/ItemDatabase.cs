using System.Collections.Generic;
using UnityEngine;

public static class ItemDatabase
{
    public class ItemDef { public Item id; public string name; public int maxStack; }

    private static Dictionary<Item, ItemDef> defs = new Dictionary<Item, ItemDef>() {
        { Item.None, new ItemDef{ id=Item.None, name="None", maxStack=0 } },
        { Item.DirtBlock, new ItemDef{ id=Item.DirtBlock, name="Dirt", maxStack=64 } },
        { Item.GrassBlock, new ItemDef{ id=Item.GrassBlock, name="Grass", maxStack=64 } },
        { Item.StoneBlock, new ItemDef{ id=Item.StoneBlock, name="Stone", maxStack=64 } },
        { Item.Meat, new ItemDef{ id=Item.Meat, name="Raw Meat", maxStack=16 } },
        { Item.Leather, new ItemDef{ id=Item.Leather, name="Leather", maxStack=16 } }
    };

    public static ItemDef Get(Item id) {
        if (defs.TryGetValue(id, out var d)) return d;
        return defs[Item.None];
    }
}
