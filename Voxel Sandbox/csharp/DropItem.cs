using UnityEngine;

public class DropItem : MonoBehaviour
{
    public Item itemType;
    public float pickupRange = 2f;
    public float lifetime = 60f; // despawn after 1 min

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= lifetime) Destroy(gameObject);

        // simple pickup: if player is close, collect
        var player = GameObject.FindWithTag("Player");
        if (player != null && Vector3.Distance(transform.position, player.transform.position) <= pickupRange)
        {
            var inv = player.GetComponent<Inventory>();
            if (inv != null)
            {
                bool ok = inv.AddItem(itemType, 1);
                if (ok) { Debug.Log("Picked up " + itemType); Destroy(gameObject); }
            }
            else
            {
                Debug.Log("Picked up " + itemType + " (no inventory)");
                Destroy(gameObject);
            }
        }
    }
}