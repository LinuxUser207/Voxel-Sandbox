using UnityEngine;

public class MobSpawner : MonoBehaviour
{
    public GameObject hostilePrefab;
    public int maxMobs = 10;
    public float spawnRadius = 20f;
    public float spawnInterval = 5f;

    private float timer = 0f;

    async void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = spawnInterval;
            int current = transform.childCount;
            if (current < maxMobs && hostilePrefab != null)
            {
                Vector2 r = Random.insideUnitCircle * spawnRadius;
                Vector3 pos = transform.position + new Vector3(r.x, 0, r.y);
                // spawn via server
                string cmd = $"SPAWN_MOB {Mathf.FloorToInt(pos.x)} {Mathf.FloorToInt(pos.y)} {Mathf.FloorToInt(pos.z)} 0"; // 0=hostile
                string resp = await GameClient.SendCommandAsync(cmd);
                if (resp.StartsWith("MOB "))
                {
                    // server will sync it via MobSync
                }
            }
        }
    }
}
