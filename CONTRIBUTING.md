# Contributing

Thank you for your interest in contributing! Please follow these steps to help us keep the project high-quality and welcoming.

1. Report bugs
   - Search existing issues before opening a new one.
   - Use the `ISSUE_TEMPLATE.md` when reporting bugs.

2. Propose changes
   - Fork the repository and create a branch for your work.
   - Keep changes small and focused; write tests where appropriate.
   - Submit a pull request with a clear description and reference to any related issue.

3. Coding style
   - C# files: follow common Unity/C# conventions. Keep methods small and names descriptive.
   - Java/C++: follow idiomatic style for the language.

Local build & test
------------------

Working with this repository locally:

- Unity (C# client):
   1. Copy the `csharp` folder into your Unity project's `Assets/` directory.
   2. Open Unity (tested with 2020.3+). Allow scripts to compile.
   3. Create an empty GameObject and attach `WorldSetup` to quickly bootstrap a runtime demo scene.
   4. To use native plugins on macOS, place `libmesh_native.dylib` into `Assets/Plugins/` and on Windows put the `.dll` there.

- Java server:
   1. Install JDK 11+.
   2. From the repo root run:
       ```bash
       javac java/GameServer.java
       java -cp java GameServer
       ```
   3. The server listens on port `5555` by default.

- Native mesher (C++):
   1. Build the native library for your platform in `/native`.
       Example (macOS):
       ```bash
       cd native
       clang++ -shared -o libmesh_native.dylib mesh_native.cpp -fPIC
       ```
   2. Copy the built shared library into `Assets/Plugins/` for Unity.

Running tests / quick checks:
- There are no automated tests included yet. For quick verification:
   - Run the Java server and then run the Unity demo scene to ensure the client connects (WorldSetup attempts connection at start).
   - Interact with the world: place/destroy blocks and observe server responses in the console.

Submitting PRs
--------------
- Keep PRs small and focused. Describe how to reproduce and verify the change.
- Include screenshots or short videos for visual changes.

Developer environment & tests
-----------------------------

This section helps contributors set up a local development environment and run quick tests.

1) Unity client (C#)
   - Copy the `csharp` folder into `Assets/` of a Unity project.
   - Open Unity (recommended 2020.3 LTS or newer). Wait for the editor to compile scripts.
   - Add `AudioManager` to a persistent GameObject and attach audio clips if available.
   - Attach `Inventory` to the Player GameObject and tag it `Player`.
   - To quickly run a demo scene, create an empty GameObject and attach the `WorldSetup` script; Play the scene.

2) Java server
   - Install a JDK (11+).
   - From the repository root:
      ```bash
      javac java/GameServer.java
      java -cp java GameServer
      ```
   - The server listens on `localhost:5555`. You can test with `telnet` or `nc` and send `PING` to check connectivity.

3) Native mesher (C++)
   - Build instructions vary by platform. Example macOS build:
      ```bash
      cd native
      clang++ -shared -o libmesh_native.dylib mesh_native.cpp -fPIC
      ```
   - Place the produced shared library into `Assets/Plugins/` in the Unity project so `NativeMesher` can P/Invoke it.

4) Quick smoke tests
   - Start the Java server, then start Unity and press Play. `WorldSetup` will attempt to connect; check the Unity Console for messages.
   - Place and break blocks with right/left click; items should be spawned and pickup added to inventory.

5) CI and automated checks (suggestion)
   - Add a GitHub Actions workflow to run Java compilation, C++ build (if supported), and basic linting. Example job steps:
      - Setup JDK and run `javac` on `java/`.
      - Run a C++ build matrix for supported platforms.
      - Optionally run static analysis (clang-tidy, SpotBugs) on the code.

If you have a preferred local setup (Unity version, editor settings), include it in a PR to help other contributors.


4. Tests and manual validation
   - If you add features, include a short description of how to test them in the PR.

5. License and CLA
   - All contributions are accepted under the project's GPL-3 license (see `LICENSE`).

Questions? Open an issue or discussion and we'll respond.
