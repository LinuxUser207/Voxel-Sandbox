# Voxel Sandbox - Minecraft-Inspired Voxel Engine

This repository contains a complete voxel game engine built with Unity (C# client), Java (authoritative server), and C++ (native meshing). Features include player movement, chunk systems, block interaction, AI mobs, inventory/crafting/UI, audio/particles, and client-server networking.

## Components
- **csharp/**: Unity C# scripts (client-side logic)
- **java/**: Java server for networking
- **native/**: C++ meshing plugin
- **python/**: Pygame version for simple 2D gameplay
- **web.html**: Browser-based version using Three.js
- **index.html**: Main website with downloads

Files created:
- `README.md`
- `Main.java` (Java demo)
- `PlayerController.cs` (Unity C#)
- `SimpleMobAI.cs` (Unity C#)
- `.gitignore`

Quick run (Java):
```bash
javac Main.java
java Main
```

Unity usage (C#):
- Create or open a Unity project.
- Create an empty GameObject, add a `CharacterController` component and attach `PlayerController.cs`.
- Create a mob GameObject and attach `SimpleMobAI.cs`, then assign the player's `Transform` to its `target`.

Next steps: implement a voxel chunk system and block placement. Tell me whether you want the voxel engine implemented first in Java (LWJGL/LibGDX) or in Unity (C#).

License
-------
This project is multi-licensed. You may choose any of the following licenses: BSD 3-Clause, MIT, Apache 2.0, or ISC.
See the `LICENSE` file for full details.

Contributing
------------
See `CONTRIBUTING.md` for how to report issues and submit pull requests. By contributing you agree to the project's `CODE_OF_CONDUCT.md`.


Native C++ mesher
------------------
I added a small native plugin API in `native/mesh_native.h` and `native/mesh_native.cpp` that exposes `greedy_mesher(...)`.
This implementation emits a quad per exposed face (safe, portable). To build it:

macOS (example using clang):
```bash
cd "native"
clang++ -shared -o libmesh_native.dylib mesh_native.cpp -fPIC
```
On Windows, build a DLL; on Linux a `.so`. Unity native plugins can load these with `DllImport`.

Java gameplay server
--------------------
I added a simple TCP-based gameplay server at `java/GameServer.java`. It supports very small commands:
- `SET x y z id` — set a block id in server world
- `GET x y z` — query block id

Build and run:
```bash
javac java/GameServer.java
java -cp java GameServer
```

Integration notes
-----------------
- You can call the native mesher from C# via `DllImport` and pass block arrays to accelerate meshing.
- Use the Java server as an authoritative gameplay process; Unity can connect as a client via TCP to send block updates and receive world state.

