using UnityEngine;

public class ChunkGenerator : MonoBehaviour
{
    public int chunksX = 2;
    public int chunksZ = 2;
    public GameObject chunkPrefab; // assign a prefab with VoxelChunk on it

    void Start()
    {
        // ensure we have a prefab to instantiate
        if (chunkPrefab == null)
        {
            chunkPrefab = new GameObject("VoxelChunk");
            chunkPrefab.AddComponent<MeshFilter>();
            chunkPrefab.AddComponent<MeshRenderer>();
            chunkPrefab.AddComponent<VoxelChunk>();
            chunkPrefab.SetActive(false);
        }

        // create a runtime atlas material if none provided
        Material atlasMat = null;
        atlasMat = VoxelAssets.CreateDefaultAtlasMaterial(16);

        for (int x = 0; x < chunksX; x++)
        for (int z = 0; z < chunksZ; z++)
        {
            var chunkGO = Instantiate(chunkPrefab, new Vector3(x * 16, 0, z * 16), Quaternion.identity, transform);
            chunkGO.name = $"Chunk_{x}_{z}";
            chunkGO.SetActive(true);
            var vc = chunkGO.GetComponent<VoxelChunk>();
            if (vc != null)
            {
                vc.atlasMaterial = atlasMat;
                VoxelWorld.RegisterChunk(vc, new Vector2Int(x, z));
            }
        }
    }
}
