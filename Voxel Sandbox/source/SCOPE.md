# Voxel Sandbox - Project Scope and Constraints

## Overview
Voxel Sandbox is an open-source voxel game engine inspired by Minecraft, built with Unity (C# client), Java (authoritative server), and C++ (native meshing for performance). It aims to provide a complete foundation for voxel-based games with modern features.

## Core Features (Completed)
- **Player Controller**: WASD movement, jumping, camera control
- **Voxel System**: 16x16x16 chunks, block placement/destruction, greedy meshing
- **Mobs**: Hostile (walkers) and passive (grazers) AI with FSM
- **Inventory & Crafting**: Stacking, recipes, UI
- **Audio & Particles**: Sound effects, visual effects
- **Networking**: Client-server architecture with TCP
- **Multi-Language**: C# (Unity), Java (server), C++ (native plugin)
- **Open-Source**: Multi-licensed (BSD 3-Clause, MIT, Apache 2.0, ISC)

## Platforms Supported
- macOS (Silicon M1+, Intel)
- Linux (Debian, Fedora, FreeBSD, Solaris 8+)
- Windows (X86, Arm64)

## Constraints
- **Performance**: Target 60 FPS on modern hardware, optimized meshing
- **Compatibility**: Unity 2020.3+, Java 8+, C++11+
- **Open-Source**: Permissive licenses, no proprietary dependencies
- **Scope Limit**: Focus on core voxel mechanics, not full game (e.g., no story, levels)
- **File Size**: Keep builds under 100MB

## Future Plans
- Add unit tests (started with InventoryTests.cs)
- Optimize rendering and networking
- Add more block types and recipes
- Implement save/load system
- Expand mob behaviors

## Development Guidelines
- Use Git for version control
- Follow C# naming conventions
- Document code with comments
- Test changes in Unity editor before commit