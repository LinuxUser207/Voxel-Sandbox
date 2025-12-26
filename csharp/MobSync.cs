using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;

public class MobSync : MonoBehaviour
{
    public GameObject hostilePrefab;
    public GameObject passivePrefab;
    private Dictionary<int, GameObject> localMobs = new Dictionary<int, GameObject>();

    async void Start()
    {
        while (true)
        {
            await Task.Delay(1000); // poll every second
            if (!GameClient.IsConnected) continue;
            string resp = await GameClient.SendCommandAsync("GET_MOBS");
            if (resp.StartsWith("ERR")) continue;
            // parse: id x y z type;id x y z type;...
            string[] mobStrs = resp.Split(';');
            HashSet<int> serverIds = new HashSet<int>();
            foreach (string ms in mobStrs)
            {
                if (string.IsNullOrEmpty(ms)) continue;
                string[] parts = ms.Split(' ');
                if (parts.Length >= 5)
                {
                    int id = int.Parse(parts[0]);
                    int x = int.Parse(parts[1]);
                    int y = int.Parse(parts[2]);
                    int z = int.Parse(parts[3]);
                    int type = int.Parse(parts[4]);
                    serverIds.Add(id);
                    if (!localMobs.ContainsKey(id))
                    {
                        // spawn
                        GameObject prefab = type == 0 ? hostilePrefab : passivePrefab;
                        if (prefab != null)
                        {
                            var go = Instantiate(prefab, new Vector3(x, y, z), Quaternion.identity);
                            go.name = "Mob_" + id;
                            var mob = go.GetComponent<MobBase>();
                            if (mob != null) mob.Init(GameObject.FindWithTag("Player")?.transform);
                            localMobs[id] = go;
                        }
                    }
                    else
                    {
                        // update position
                        localMobs[id].transform.position = new Vector3(x, y, z);
                    }
                }
            }
            // remove mobs not on server
            List<int> toRemove = new List<int>();
            foreach (var kv in localMobs)
            {
                if (!serverIds.Contains(kv.Key)) toRemove.Add(kv.Key);
            }
            foreach (int id in toRemove)
            {
                Destroy(localMobs[id]);
                localMobs.Remove(id);
            }
        }
    }
}