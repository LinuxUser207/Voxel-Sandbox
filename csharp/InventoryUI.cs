using UnityEngine;

// Minimal immediate-mode UI to inspect and interact with the player's inventory.
public class InventoryUI : MonoBehaviour
{
    public Inventory playerInventory;
    public bool show = true;

    void Start()
    {
        if (playerInventory == null)
            playerInventory = GameObject.FindWithTag("Player")?.GetComponent<Inventory>();
    }

    void OnGUI()
    {
        if (!show || playerInventory == null) return;
        int cols = 9;
        int rows = Mathf.CeilToInt(playerInventory.capacity / (float)cols);
        int size = 48;
        for (int i = 0; i < playerInventory.slots.Count; i++)
        {
            int x = i % cols;
            int y = i / cols;
            Rect r = new Rect(10 + x * (size + 4), 10 + y * (size + 4), size, size);
            GUI.Box(r, "");
            var s = playerInventory.slots[i];
            if (s.item != Item.None)
            {
                GUI.Label(new Rect(r.x+4, r.y+4, r.width-8, 20), ItemDatabase.Get(s.item).name);
                GUI.Label(new Rect(r.x+4, r.y+24, r.width-8, 16), s.count.ToString());
            }
        }
    }
}
