using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public Camera cam;
    public float range = 6f;
    public Block placeBlock = Block.Dirt;

    void Update()
    {
        if (cam == null) cam = Camera.main;
        if (Input.GetMouseButtonDown(0)) // left click - destroy
        {
            if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, range))
            {
                Vector3 worldPos = hit.point - hit.normal * 0.5f;
                Vector3Int blockPos = new Vector3Int(Mathf.FloorToInt(worldPos.x), Mathf.FloorToInt(worldPos.y), Mathf.FloorToInt(worldPos.z));
                // send to authoritative server
                _ = SendSetCommand(blockPos.x, blockPos.y, blockPos.z, 0);
                ParticleHelper.SpawnBlockBreak(blockPos);
                AudioManager.Instance?.PlayOneShot(null);
            }
        }
        else if (Input.GetMouseButtonDown(1)) // right click - place
        {
            if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, range))
            {
                Vector3 placePos = hit.point + hit.normal * 0.5f;
                Vector3Int blockPos = new Vector3Int(Mathf.FloorToInt(placePos.x), Mathf.FloorToInt(placePos.y), Mathf.FloorToInt(placePos.z));
                _ = SendSetCommand(blockPos.x, blockPos.y, blockPos.z, (int)placeBlock);
                ParticleHelper.SpawnBlockBreak(blockPos);
                AudioManager.Instance?.PlayOneShot(null);
            }
        }
    }

    async void SendSetCommand(int x, int y, int z, int id)
    {
        string cmd = $"SET {x} {y} {z} {id}";
        string resp = await GameClient.SendCommandAsync(cmd);
        if (resp == "OK")
        {
            VoxelWorld.SetBlockAtWorld(new UnityEngine.Vector3(x, y, z), (Block)id);
        }
        else
        {
            UnityEngine.Debug.LogWarning("Server rejected command: " + resp);
        }
    }
}
