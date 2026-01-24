using NUnit.Framework;
using UnityEngine;

public class InventoryTests
{
    [Test]
    public void AddItem_SingleItem()
    {
        var go = new GameObject();
        var inv = go.AddComponent<Inventory>();
        bool result = inv.AddItem(Item.DirtBlock, 1);
        Assert.IsTrue(result);
        Assert.AreEqual(Item.DirtBlock, inv.slots[0].item);
        Assert.AreEqual(1, inv.slots[0].count);
        Object.DestroyImmediate(go);
    }

    [Test]
    public void AddItem_Stacking()
    {
        var go = new GameObject();
        var inv = go.AddComponent<Inventory>();
        inv.AddItem(Item.DirtBlock, 32);
        inv.AddItem(Item.DirtBlock, 32);
        Assert.AreEqual(64, inv.slots[0].count); // max stack 64
        Object.DestroyImmediate(go);
    }

    [Test]
    public void AddItem_Overflow()
    {
        var go = new GameObject();
        var inv = go.AddComponent<Inventory>();
        bool result = inv.AddItem(Item.DirtBlock, 70); // more than 64
        Assert.IsFalse(result); // should fail to add all
        Assert.AreEqual(64, inv.slots[0].count);
        Object.DestroyImmediate(go);
    }

    [Test]
    public void AddItem_NewSlot()
    {
        var go = new GameObject();
        var inv = go.AddComponent<Inventory>();
        inv.AddItem(Item.DirtBlock, 64);
        inv.AddItem(Item.StoneBlock, 1);
        Assert.AreEqual(Item.StoneBlock, inv.slots[1].item);
        Assert.AreEqual(1, inv.slots[1].count);
        Object.DestroyImmediate(go);
    }
}