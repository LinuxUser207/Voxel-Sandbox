#pragma once

#ifdef _WIN32
#define MN_EXPORT __declspec(dllexport)
#else
#define MN_EXPORT
#endif

#include <stdint.h>

// A very small C API for generating a mesh from a block array.
// This is intended as a native plugin for Unity or other hosts.
// The caller provides a pointer to a contiguous block array (x fast, then y, then z),
// and preallocated output buffers for vertices and indices.

extern "C" {

// blocks: pointer to bytes (0 = air, >0 = block id)
// w,h,d: dimensions
// outVerts: float array, 3 floats per vertex
// outVertCount: pointer to int, will be set to number of vertices written
// outTris: int array, 3 ints per triangle
// outTriCount: pointer to int, will be set to number of triangles written
// maxVerts/maxTris: capacities of the outgoing buffers
MN_EXPORT int greedy_mesher(const uint8_t* blocks, int w, int h, int d,
    float* outVerts, int* outVertCount, int* outTris, int* outTriCount,
    int maxVerts, int maxTris);

}
