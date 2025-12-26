using UnityEngine;

public static class VoxelAssets
{
    // Create a simple runtime atlas material with colored tiles
    public static Material CreateDefaultAtlasMaterial(int tileSize = 16)
    {
        int tiles = 5;
        int width = tileSize * tiles;
        int height = tileSize;
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        Color clear = new Color(0, 0, 0, 0);
        Color dirt = new Color(0.45f, 0.30f, 0.18f);
        Color grassTop = new Color(0.38f, 0.65f, 0.22f);
        Color stone = new Color(0.5f, 0.5f, 0.5f);
        Color grassSide = new Color(0.30f, 0.45f, 0.18f);

        for (int t = 0; t < tiles; t++)
        {
            Color col = clear;
            switch (t)
            {
                case 0: col = clear; break; // air placeholder
                case 1: col = dirt; break;
                case 2: col = grassTop; break;
                case 3: col = stone; break;
                case 4: col = grassSide; break;
            }
            for (int x = t * tileSize; x < (t + 1) * tileSize; x++)
                for (int y = 0; y < tileSize; y++)
                    tex.SetPixel(x, y, col);
        }

        tex.Apply();

        Shader s = Shader.Find("Unlit/Texture");
        Material mat = null;
        if (s != null) mat = new Material(s);
        else mat = new Material(Shader.Find("Standard"));
        mat.mainTexture = tex;
        return mat;
    }
}
