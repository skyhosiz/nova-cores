# NOVA CORE

A physics-based space obstacle-avoidance game by **Wasan Chaichumporn / FlukeWorks**, built with Unity 6 and C#. This portfolio showcases two menu scripts and documents how the released game works.

## Play Online

**[Play NOVA CORE on itch.io](https://flukeworks.itch.io/nova-core)**

## Gameplay

Pilot a spacecraft through three levels. Use short bursts of thrust, steer around obstacles, and land on the finish pad. A crash restarts the current level.

## Controls

| Action | Keyboard | Gamepad binding |
| --- | --- | --- |
| Thrust | Space | Right trigger |
| Steer | Left / Right arrow keys | Left stick, horizontal |

Gamepad bindings come from the player prefab. Browser gamepad behavior is unverified.

## Technology Stack

The original project uses Unity 6, C#, 3D Rigidbody physics, Input System 1.8.2, Unity UI 2.0.0, and Universal Render Pipeline 17.0.3.

## Physics and Movement System

The movement component reads input in `FixedUpdate` and applies thrust along the ship's local up axis with `Rigidbody.AddRelativeForce`. Steering rotates the ship around Z with `Transform.Rotate` while temporarily freezing Rigidbody rotation. Thrust stops when the input is released, and the Rigidbody continues to respond to momentum and gravity.

## Collision Handling

| Contact tag | Behavior |
| --- | --- |
| `Friendly` | Leaves the flight state unchanged, as on the launch pad. |
| `Finish` | Disables flight controls, triggers success effects, and advances after a delay. |
| Other tags | Disable flight controls, trigger crash effects, and reload the current scene after a delay. |

## Game Architecture

The original build order is `MainMenu`, `Level1`, `Level2`, and `Level3`. The Start button loads `Level1`, and finishing the last level returns to the menu. The player prefab has separate movement and collision components. Moving obstacles use `Mathf.PingPong` and `Vector3.Lerp` to travel between two positions.

## Audio and Visual Effects

Thrust and steering drive the main and side thruster particles, and main thrust plays an engine clip. Success and crash sequences play separate audio and particle effects. The included UI audio component handles hover and click events, but its instance in the original menu scene is disabled and has no clips assigned.

## Source Code Structure

| File | Responsibility |
| --- | --- |
| [MainMenu.cs](Assets/Scripts/MainMenu.cs) | Starts Level 1 and defines menu callbacks. The settings callback logs a message. |
| [UIButtonSFX.cs](Assets/Scripts/UIButtonSFX.cs) | Plays assigned hover and click clips through an AudioSource. |

The scripts retain their Unity `.meta` files and folder metadata.

## Unity and WebGL Build Information

The original project records Unity **6000.0.10f1**. Its local WebGL settings use the default template with data caching enabled and threads disabled. The released browser build is hosted on itch.io.

## Setup Instructions

1. Clone the repository to inspect the two C# scripts.
2. To inspect them in Unity, create a separate Unity 6 project with Unity UI (UGUI) and copy `Assets/Scripts/` and `Assets/Scripts.meta` into it.
3. To rebuild the original game, you need the original scenes, prefab references, project settings, and assets obtained under their respective terms. A browser rebuild also needs Unity Web Build Support.

## Third-party Asset Credits

The original project contains material from these sources. Their files and course-derived scripts are excluded from this portfolio.

- [Rocket Boost by GameDev.tv](https://gitlab.com/GameDevTV/CompleteUnity3D/v4/course/rocket-boost) — gameplay code and sample effects.
- [Starfield Skybox by Pulsar Bytes](https://marketplace.unity.com/packages/2d/textures-materials/sky/starfield-skybox-92717).
- [FREE Casual Game SFX Pack by Dustyroom](https://assetstore.unity.com/packages/audio/sound-fx/free-casual-game-sfx-pack-54116).
- [Terrain Sample Asset Pack by Unity Technologies](https://assetstore.unity.com/packages/3d/environments/landscapes/terrain-asset-pack-terrain-sample-145808).
- [Futuristic Inspect Sound by LilMati](https://freesound.org/people/LilMati/sounds/702805/).

The original project also includes Unity TextMesh Pro resources and the bundled Liberation Sans font.

## Known Limitations

This source-only snapshot supports code review. The scenes, gameplay scripts derived from course material, binary assets, and build outputs are excluded, so a fresh clone cannot run or rebuild the game.

## Developer Information

**Wasan Chaichumporn / FlukeWorks** · [itch.io profile](https://flukeworks.itch.io/)
