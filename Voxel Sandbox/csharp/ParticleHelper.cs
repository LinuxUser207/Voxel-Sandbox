using UnityEngine;

public static class ParticleHelper
{
    public static void SpawnBlockBreak(Vector3 pos)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.transform.position = pos + Vector3.up * 0.5f;
        go.transform.localScale = Vector3.one * 0.2f;
        GameObject.Destroy(go, 0.6f);
    }
}
