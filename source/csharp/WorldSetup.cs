using UnityEngine;

public class WorldSetup : MonoBehaviour
{
    public int chunksX = 2;
    public int chunksZ = 2;

    void Start()
    {
        // create light
        var lightGO = new GameObject("Directional Light");
        var light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1f;
        lightGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // create world root with ChunkGenerator
        var world = new GameObject("World");
        var gen = world.AddComponent<ChunkGenerator>();
        gen.chunksX = chunksX;
        gen.chunksZ = chunksZ;

        // attempt to connect to local Java gameplay server
        _ = GameClient.ConnectAsync("127.0.0.1", 5555);

        // create player capsule
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(8, 20, 8);
        var cc = player.AddComponent<CharacterController>();
        var pc = player.AddComponent<PlayerController>();

        // create camera as child of player
        var camGO = new GameObject("Main Camera");
        var cam = camGO.AddComponent<Camera>();
        camGO.tag = "MainCamera";
        camGO.transform.SetParent(player.transform);
        camGO.transform.localPosition = new Vector3(0, 1.2f, 0);
        camGO.transform.localRotation = Quaternion.identity;

        // add interaction
        var pi = player.AddComponent<PlayerInteraction>();
        pi.cam = cam;
        
        // add a mob spawner
        var spawnerGO = new GameObject("MobSpawner");
        spawnerGO.transform.position = new Vector3(8, 0, 8);
        var spawner = spawnerGO.AddComponent<MobSpawner>();
        // create a simple hostile prefab
        var hostilePrefab = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        hostilePrefab.AddComponent<HostileWalker>();
        hostilePrefab.AddComponent<CharacterController>();
        hostilePrefab.SetActive(false);
        spawner.hostilePrefab = hostilePrefab;

        // add mob sync
        var syncGO = new GameObject("MobSync");
        var sync = syncGO.AddComponent<MobSync>();
        sync.hostilePrefab = hostilePrefab;
        var passivePrefab = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        passivePrefab.AddComponent<PassiveGrazer>();
        passivePrefab.AddComponent<CharacterController>();
        passivePrefab.SetActive(false);
        sync.passivePrefab = passivePrefab;
    }
}
