using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class VoxelChunk : MonoBehaviour
{
    public int width = 16;
    public int height = 16;
    public int depth = 16;

    public Block[,,] blocks;

    private MeshFilter mf;

    [Header("Texture Atlas")]
    public Material atlasMaterial; // assign a material using an atlas texture
    public int atlasTileSize = 16; // pixels per tile
    public bool useNativeMesher = true;

    void Start()
    {
        mf = GetComponent<MeshFilter>();
        InitBlocks();
        RebuildMesh();
    }

    void InitBlocks()
    {
        blocks = new Block[width, height, depth];
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < depth; z++)
            {
                int surface = height / 2 + (int)(Mathf.PerlinNoise((transform.position.x + x) * 0.05f, (transform.position.z + z) * 0.05f) * 4f);
                for (int y = 0; y < height; y++)
                {
                    if (y > surface) blocks[x, y, z] = Block.Air;
                    else if (y == surface) blocks[x, y, z] = Block.Grass;
                    else blocks[x, y, z] = Block.Dirt;
                }
            }
        }
    }

    public void RebuildMesh()
    {
        if (mf == null) mf = GetComponent<MeshFilter>();
        if (useNativeMesher)
        {
            try
            {
                NativeMesher.BuildMesh(this, mf);
            }
            catch (Exception e)
            {
                Debug.LogWarning("Native mesher failed, falling back to managed mesher: " + e.Message);
                GreedyMesh();
            }
        }
        else
        {
            GreedyMesh();
        }

        var mr = GetComponent<MeshRenderer>();
        if (atlasMaterial != null) mr.sharedMaterial = atlasMaterial;
        else if (mr.sharedMaterial == null) mr.sharedMaterial = new Material(Shader.Find("Standard"));
    }

    void TryAddFace(List<Vector3> verts, List<int> tris, List<Vector2> uvs, Vector3 pos, int x, int y, int z, Vector3 dir)
    {
        int nx = x + (int)dir.x;
        int ny = y + (int)dir.y;
        int nz = z + (int)dir.z;
        bool neighborSolid = false;
        if (nx >= 0 && nx < width && ny >= 0 && ny < height && nz >= 0 && nz < depth)
            neighborSolid = blocks[nx, ny, nz] != Block.Air;

        if (neighborSolid) return; // face hidden

        int vStart = verts.Count;
        // build a quad depending on dir
        if (dir == Vector3.forward)
        {
            verts.Add(pos + new Vector3(0, 0, 1));
            verts.Add(pos + new Vector3(1, 0, 1));
            verts.Add(pos + new Vector3(0, 1, 1));
            verts.Add(pos + new Vector3(1, 1, 1));
        }
        else if (dir == Vector3.back)
        {
            verts.Add(pos + new Vector3(1, 0, 0));
            verts.Add(pos + new Vector3(0, 0, 0));
            verts.Add(pos + new Vector3(1, 1, 0));
            verts.Add(pos + new Vector3(0, 1, 0));
        }
        else if (dir == Vector3.up)
        {
            verts.Add(pos + new Vector3(0, 1, 0));
            verts.Add(pos + new Vector3(1, 1, 0));
            verts.Add(pos + new Vector3(0, 1, 1));
            verts.Add(pos + new Vector3(1, 1, 1));
        }
        else if (dir == Vector3.down)
        {
            verts.Add(pos + new Vector3(0, 0, 1));
            verts.Add(pos + new Vector3(1, 0, 1));
            verts.Add(pos + new Vector3(0, 0, 0));
            verts.Add(pos + new Vector3(1, 0, 0));
        }
        else if (dir == Vector3.right)
        {
            verts.Add(pos + new Vector3(1, 0, 1));
            verts.Add(pos + new Vector3(1, 0, 0));
            verts.Add(pos + new Vector3(1, 1, 1));
            verts.Add(pos + new Vector3(1, 1, 0));
        }
        else if (dir == Vector3.left)
        {
            verts.Add(pos + new Vector3(0, 0, 0));
            verts.Add(pos + new Vector3(0, 0, 1));
            verts.Add(pos + new Vector3(0, 1, 0));
            verts.Add(pos + new Vector3(0, 1, 1));
        }

        tris.Add(vStart + 0);
        tris.Add(vStart + 2);
        tris.Add(vStart + 1);
        tris.Add(vStart + 2);
        tris.Add(vStart + 3);
        tris.Add(vStart + 1);

        // placeholder UVs (will be replaced by atlas UVs when using GreedyMesh)
        uvs.Add(new Vector2(0, 0));
        uvs.Add(new Vector2(1, 0));
        uvs.Add(new Vector2(0, 1));
        uvs.Add(new Vector2(1, 1));
    }

    // Map block + face to tile index in atlas (simple mapping)
    int GetTileIndex(Block b, Vector3 normal)
    {
        switch (b)
        {
            case Block.Dirt: return 1;
            case Block.Grass:
                if (normal == Vector3.up) return 2; // grass top
                return 4; // grass side
            case Block.Stone: return 3;
            default: return 0; // air
        }
    }

    void GreedyMesh()
    {
        var verts = new List<Vector3>();
        var tris = new List<int>();
        var uvs = new List<Vector2>();

        int[] dims = new int[] { width, height, depth };

        // run greedy mesher over 3 axes
        for (int d = 0; d < 3; d++)
        {
            int u = (d + 1) % 3;
            int v = (d + 2) % 3;

            int[] x = new int[3];
            int[] q = new int[3];
            q[d] = 1;

            int nu = dims[u];
            int nv = dims[v];
            int nd = dims[d];

            var mask = new int[nu * nv];

            for (int i = 0; i < nd; i++)
            {
                // build mask
                for (int j = 0; j < nv; j++)
                for (int k = 0; k < nu; k++)
                {
                    // coords depending on axis
                    int a = 0, b = 0;
                    // sample block at (k, j, i) and (k, j, i-1)
                    int[] c1 = new int[3];
                    int[] c2 = new int[3];
                    c1[d] = i;
                    c2[d] = i - 1;
                    c1[u] = k;
                    c2[u] = k;
                    c1[v] = j;
                    c2[v] = j;

                    Block b1 = SampleBlock(c1[0], c1[1], c1[2]);
                    Block b2 = SampleBlock(c2[0], c2[1], c2[2]);

                    if ((b1 != Block.Air) == (b2 != Block.Air)) mask[j * nu + k] = 0;
                    else if (b1 != Block.Air) mask[j * nu + k] = (int)b1;
                    else mask[j * nu + k] = -((int)b2);
                }

                // greedy merge rectangles in mask
                for (int j = 0; j < nv; j++)
                {
                    for (int k = 0; k < nu; )
                    {
                        int m = mask[j * nu + k];
                        if (m == 0) { k++; continue; }
                        int w;
                        for (w = 1; k + w < nu && mask[j * nu + (k + w)] == m; w++) { }

                        int h;
                        for (h = 1; j + h < nv; h++)
                        {
                            bool ok = true;
                            for (int kk = 0; kk < w; kk++) if (mask[(j + h) * nu + (k + kk)] != m) { ok = false; break; }
                            if (!ok) break;
                        }

                        // create quad
                        x[d] = i;
                        x[u] = k;
                        x[v] = j;

                        int[] du = new int[3];
                        int[] dv = new int[3];
                        du[u] = w;
                        dv[v] = h;

                        Vector3 pos = new Vector3(x[0], x[1], x[2]);

                        Vector3 v0 = new Vector3(pos.x, pos.y, pos.z);
                        Vector3 v1 = new Vector3(pos.x + du[0], pos.y + du[1], pos.z + du[2]);
                        Vector3 v2 = new Vector3(pos.x + dv[0], pos.y + dv[1], pos.z + dv[2]);
                        Vector3 v3 = new Vector3(pos.x + du[0] + dv[0], pos.y + du[1] + dv[1], pos.z + du[2] + dv[2]);

                        int vid = verts.Count;
                        // determine normal direction based on sign of mask
                        bool backFace = mask[j * nu + k] < 0;
                        int tileIndex = Mathf.Abs(mask[j * nu + k]);

                        if (!backFace)
                        {
                            verts.Add(v0);
                            verts.Add(v1);
                            verts.Add(v2);
                            verts.Add(v3);
                            tris.Add(vid + 0); tris.Add(vid + 2); tris.Add(vid + 1);
                            tris.Add(vid + 2); tris.Add(vid + 3); tris.Add(vid + 1);
                        }
                        else
                        {
                            verts.Add(v0);
                            verts.Add(v2);
                            verts.Add(v1);
                            verts.Add(v3);
                            tris.Add(vid + 0); tris.Add(vid + 2); tris.Add(vid + 1);
                            tris.Add(vid + 2); tris.Add(vid + 3); tris.Add(vid + 1);
                        }

                        // basic UVs from atlas tile index
                        Vector2[] quadUV = GetUVForTile(tileIndex);
                        uvs.Add(quadUV[0]); uvs.Add(quadUV[1]); uvs.Add(quadUV[2]); uvs.Add(quadUV[3]);

                        // zero-out mask
                        for (int yy = 0; yy < h; yy++) for (int xx = 0; xx < w; xx++) mask[(j + yy) * nu + (k + xx)] = 0;

                        k += w;
                    }
                }
            }
        }

        var mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.SetUVs(0, uvs);
        mesh.RecalculateNormals();
        mf.mesh = mesh;
    }

    Block SampleBlock(int x, int y, int z)
    {
        if (x < 0 || x >= width || y < 0 || y >= height || z < 0 || z >= depth) return Block.Air;
        return blocks[x, y, z];
    }

    Vector2[] GetUVForTile(int tileIndex)
    {
        // tileIndex 0..n corresponds to atlas tiles left-to-right top-to-bottom
        if (atlasMaterial == null || atlasMaterial.mainTexture == null) return new Vector2[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one };
        Texture2D tex = atlasMaterial.mainTexture as Texture2D;
        if (tex == null) return new Vector2[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one };

        int tilesPerRow = tex.width / atlasTileSize;
        int tx = tileIndex % tilesPerRow;
        int ty = tileIndex / tilesPerRow;

        float inv = 1f / tilesPerRow;
        Vector2 uv0 = new Vector2(tx * inv, ty * inv);
        Vector2 uv1 = new Vector2((tx + 1) * inv, ty * inv);
        Vector2 uv2 = new Vector2(tx * inv, (ty + 1) * inv);
        Vector2 uv3 = new Vector2((tx + 1) * inv, (ty + 1) * inv);
        // return bottom-left, bottom-right, top-left, top-right
        return new Vector2[] { uv0, uv1, uv2, uv3 };
    }
}
