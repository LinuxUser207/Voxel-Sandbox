#include "mesh_native.h"
#include <vector>
#include <cstring>

static inline int idx(int x, int y, int z, int w, int h, int d)
{
    return (z * h + y) * w + x;
}

// Emit a quad to the output buffers. Returns 0 on success, -2 if out of space.
static int emit_quad(float* outVerts, int& vcount, int maxVerts, int* outTris, int& tcount, int maxTris,
    float v0x, float v0y, float v0z,
    float v1x, float v1y, float v1z,
    float v2x, float v2y, float v2z,
    float v3x, float v3y, float v3z)
{
    if (vcount + 4 > maxVerts) return -2;
    if (tcount + 6 > maxTris) return -2;

    outVerts[(vcount + 0) * 3 + 0] = v0x; outVerts[(vcount + 0) * 3 + 1] = v0y; outVerts[(vcount + 0) * 3 + 2] = v0z;
    outVerts[(vcount + 1) * 3 + 0] = v1x; outVerts[(vcount + 1) * 3 + 1] = v1y; outVerts[(vcount + 1) * 3 + 2] = v1z;
    outVerts[(vcount + 2) * 3 + 0] = v2x; outVerts[(vcount + 2) * 3 + 1] = v2y; outVerts[(vcount + 2) * 3 + 2] = v2z;
    outVerts[(vcount + 3) * 3 + 0] = v3x; outVerts[(vcount + 3) * 3 + 1] = v3y; outVerts[(vcount + 3) * 3 + 2] = v3z;

    outTris[tcount + 0] = vcount + 0;
    outTris[tcount + 1] = vcount + 2;
    outTris[tcount + 2] = vcount + 1;
    outTris[tcount + 3] = vcount + 2;
    outTris[tcount + 4] = vcount + 3;
    outTris[tcount + 5] = vcount + 1;

    vcount += 4;
    tcount += 6;
    return 0;
}

extern "C" {

MN_EXPORT int greedy_mesher(const uint8_t* blocks, int w, int h, int d,
    float* outVerts, int* outVertCount, int* outTris, int* outTriCount,
    int maxVerts, int maxTris)
{
    if (!blocks || !outVerts || !outVertCount || !outTris || !outTriCount) return -1;

    int vcount = 0;
    int tcount = 0;

    int dims[3] = { w, h, d };

    // For each axis
    for (int daxis = 0; daxis < 3; daxis++)
    {
        int u = (daxis + 1) % 3;
        int v = (daxis + 2) % 3;

        int du_dims = dims[u];
        int dv_dims = dims[v];
        int dd = dims[daxis];

        std::vector<int> mask(du_dims * dv_dims);

        int x[3];
        int q[3] = {0,0,0}; q[daxis] = 1;

        for (int slice = 0; slice <= dd; slice++)
        {
            // build mask
            for (int j = 0; j < dv_dims; j++)
            {
                for (int i = 0; i < du_dims; i++)
                {
                    int a[3] = {0,0,0};
                    int b[3] = {0,0,0};
                    a[daxis] = slice;
                    b[daxis] = slice - 1;
                    a[u] = i; b[u] = i;
                    a[v] = j; b[v] = j;

                    uint8_t ba = 0;
                    uint8_t bb = 0;
                    // sample a
                    if (a[0] >= 0 && a[0] < w && a[1] >= 0 && a[1] < h && a[2] >= 0 && a[2] < d)
                        ba = blocks[idx(a[0], a[1], a[2], w, h, d)];
                    // sample b
                    if (b[0] >= 0 && b[0] < w && b[1] >= 0 && b[1] < h && b[2] >= 0 && b[2] < d)
                        bb = blocks[idx(b[0], b[1], b[2], w, h, d)];

                    if ((ba != 0) == (bb != 0)) mask[j * du_dims + i] = 0;
                    else if (ba != 0) mask[j * du_dims + i] = (int)ba; // positive => face toward -daxis
                    else mask[j * du_dims + i] = -((int)bb); // negative => face toward +daxis
                }
            }

            // greedy merge
            for (int j = 0; j < dv_dims; j++)
            {
                for (int i = 0; i < du_dims; )
                {
                    int m = mask[j * du_dims + i];
                    if (m == 0) { i++; continue; }
                    int wlen = 1;
                    while (i + wlen < du_dims && mask[j * du_dims + (i + wlen)] == m) wlen++;

                    int hlen = 1;
                    bool done = false;
                    while (j + hlen < dv_dims && !done)
                    {
                        for (int k = 0; k < wlen; k++)
                        {
                            if (mask[(j + hlen) * du_dims + (i + k)] != m) { done = true; break; }
                        }
                        if (!done) hlen++; else break;
                    }

                    // compute quad corners in 3D
                    int a0[3] = {0,0,0};
                    int a1[3] = {0,0,0};
                    int a2[3] = {0,0,0};
                    int a3[3] = {0,0,0};

                    a0[daxis] = slice;
                    a1[daxis] = slice;
                    a2[daxis] = slice;
                    a3[daxis] = slice;

                    a0[u] = i;
                    a0[v] = j;

                    a1[u] = i + wlen;
                    a1[v] = j;

                    a2[u] = i;
                    a2[v] = j + hlen;

                    a3[u] = i + wlen;
                    a3[v] = j + hlen;

                    // convert to floats
                    float v0x = (float)a0[0], v0y = (float)a0[1], v0z = (float)a0[2];
                    float v1x = (float)a1[0], v1y = (float)a1[1], v1z = (float)a1[2];
                    float v2x = (float)a2[0], v2y = (float)a2[1], v2z = (float)a2[2];
                    float v3x = (float)a3[0], v3y = (float)a3[1], v3z = (float)a3[2];

                    // The mask sign indicates which side the normal faces; flip winding accordingly
                    bool backFace = m < 0;

                    int emitRes;
                    if (!backFace)
                    {
                        emitRes = emit_quad(outVerts, vcount, maxVerts, outTris, tcount, maxTris,
                            v0x, v0y, v0z,
                            v1x, v1y, v1z,
                            v2x, v2y, v2z,
                            v3x, v3y, v3z);
                    }
                    else
                    {
                        // swap some corners for opposite winding
                        emitRes = emit_quad(outVerts, vcount, maxVerts, outTris, tcount, maxTris,
                            v0x, v0y, v0z,
                            v2x, v2y, v2z,
                            v1x, v1y, v1z,
                            v3x, v3y, v3z);
                    }

                    if (emitRes != 0) return -2;

                    // zero out mask
                    for (int jj = 0; jj < hlen; jj++)
                        for (int ii = 0; ii < wlen; ii++)
                            mask[(j + jj) * du_dims + (i + ii)] = 0;

                    i += wlen;
                }
            }
        }
    }

    *outVertCount = vcount;
    *outTriCount = tcount;
    return 0;
}

}
