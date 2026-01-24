using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct InventorySlot { public Item item; public int count; }

public class Inventory : MonoBehaviour
{
    public int capacity = 36;
    public List<InventorySlot> slots = new List<InventorySlot>();

    void Awake() {
        for (int i = 0; i < capacity; i++) slots.Add(new InventorySlot{ item = Item.None, count = 0 });
    }

    public bool AddItem(Item item, int count = 1)
    {
        var def = ItemDatabase.Get(item);
        if (def.maxStack <= 0) return false;

        // try stack
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].item == item && slots[i].count < def.maxStack)
            {
                int space = def.maxStack - slots[i].count;
                int toAdd = Mathf.Min(space, count);
                var s = slots[i]; s.count += toAdd; slots[i] = s;
                count -= toAdd;
                if (count <= 0) return true;
            }
        }

        // try empty slots
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].item == Item.None)
            {
                int toAdd = Mathf.Min(def.maxStack, count);
                slots[i] = new InventorySlot{ item = item, count = toAdd };
                count -= toAdd;
                if (count <= 0) return true;
            }
        }

        return false; // not enough space for all
    }
}
