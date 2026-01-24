using System.Collections.Generic;
using UnityEngine;

public static class VoxelWorld
{
    // maps chunk coords (x,z) to chunk instance
    private static Dictionary<Vector2Int, VoxelChunk> chunks = new Dictionary<Vector2Int, VoxelChunk>();

    public static void RegisterChunk(VoxelChunk chunk, Vector2Int chunkCoords)
    {
        if (!chunks.ContainsKey(chunkCoords))
            chunks.Add(chunkCoords, chunk);
    }

    public static VoxelChunk GetChunkAt(Vector2Int chunkCoords)
    {
        chunks.TryGetValue(chunkCoords, out var c);
        return c;
    }

    public static bool SetBlockAtWorld(Vector3 worldPos, Block block)
    {
        int bx = Mathf.FloorToInt(worldPos.x);
        int by = Mathf.FloorToInt(worldPos.y);
        int bz = Mathf.FloorToInt(worldPos.z);

        int chunkX = Mathf.FloorToInt((float)bx / 16f);
        int chunkZ = Mathf.FloorToInt((float)bz / 16f);
        int lx = bx - chunkX * 16;
        int lz = bz - chunkZ * 16;
        int ly = by; // assume chunks aligned to y=0

        var chunk = GetChunkAt(new Vector2Int(chunkX, chunkZ));
        if (chunk == null) return false;
        if (lx < 0 || lx >= chunk.width || ly < 0 || ly >= chunk.height || lz < 0 || lz >= chunk.depth) return false;
        chunk.blocks[lx, ly, lz] = block;
        chunk.RebuildMesh();
        return true;
    }

    public static Block GetBlockAtWorld(Vector3 worldPos)
    {
        int bx = Mathf.FloorToInt(worldPos.x);
        int by = Mathf.FloorToInt(worldPos.y);
        int bz = Mathf.FloorToInt(worldPos.z);

        int chunkX = Mathf.FloorToInt((float)bx / 16f);
        int chunkZ = Mathf.FloorToInt((float)bz / 16f);
        int lx = bx - chunkX * 16;
        int lz = bz - chunkZ * 16;
        int ly = by;

        var chunk = GetChunkAt(new Vector2Int(chunkX, chunkZ));
        if (chunk == null) return Block.Air;
        if (lx < 0 || lx >= chunk.width || ly < 0 || ly >= chunk.height || lz < 0 || lz >= chunk.depth) return Block.Air;
        return chunk.blocks[lx, ly, lz];
    }
}
