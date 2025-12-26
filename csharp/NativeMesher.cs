using System;
using System.Runtime.InteropServices;
using UnityEngine;

public static class NativeMesher
{
    [DllImport("mesh_native")]
    private static extern int greedy_mesher([In] byte[] blocks, int w, int h, int d,
        [Out] float[] outVerts, ref int outVertCount, [Out] int[] outTris, ref int outTriCount,
        int maxVerts, int maxTris);

    public static void BuildMesh(VoxelChunk chunk, MeshFilter mf)
    {
        int w = chunk.width;
        int h = chunk.height;
        int d = chunk.depth;

        int total = w * h * d;
        byte[] blocks = new byte[total];
        // fill in same ordering as native: idx = (z * h + y) * w + x
        int ptr = 0;
        for (int z = 0; z < d; z++)
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    blocks[ptr++] = (byte)chunk.blocks[x, y, z];
                }

        int maxVerts = total * 4; // 4 verts per block worst-case
        int maxTris = total * 6;  // 6 indices per block worst-case
        float[] outVerts = new float[maxVerts * 3];
        int[] outTris = new int[maxTris];
        int outVertCount = 0;
        int outTriCount = 0;

        int res = greedy_mesher(blocks, w, h, d, outVerts, ref outVertCount, outTris, ref outTriCount, maxVerts, maxTris);
        if (res != 0)
        {
            Debug.LogWarning($"Native mesher returned {res}");
        }

        Vector3[] verts = new Vector3[outVertCount];
        for (int i = 0; i < outVertCount; i++)
        {
            verts[i] = new Vector3(outVerts[i * 3 + 0], outVerts[i * 3 + 1], outVerts[i * 3 + 2]);
        }

        int[] tris = new int[outTriCount];
        Array.Copy(outTris, tris, outTriCount);

        Vector2[] uvs = new Vector2[verts.Length];
        for (int i = 0; i < uvs.Length; i++) uvs[i] = Vector2.zero;

        var mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.vertices = verts;
        mesh.triangles = tris;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        mf.mesh = mesh;
    }
}
