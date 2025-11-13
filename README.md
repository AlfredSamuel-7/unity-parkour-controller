# Unity Parkour Player + Telemetry & Replay (C#)

An advanced Unity mini-project demonstrating a parkour-style player controller with vault/step logic, smooth camera, a recording & replay system, and telemetry exporter (CSV). Ideal to showcase both gameplay mechanics and software engineering skills in C#.

## Files
- `Assets/Scripts/ParkourPlayerController.cs`
- `Assets/Scripts/AdvancedCameraController.cs`
- `Assets/Scripts/ReplayRecorder.cs`
- `Assets/Scripts/TelemetryExporter.cs`

## Unity version
Recommended: Unity 2020.3 LTS or newer.

## Quick setup
1. Create a new 3D Unity project.
2. Add a `Capsule` named `Player`. Remove its `Capsule Collider` and **add** a `CharacterController`.
3. Add a `Main Camera` as a child of Player at local position `(0,1.6,0)`.
4. Create `Assets/Scripts` and paste the 4 script files there.
5. Attach `ParkourPlayerController` to `Player`.
6. Attach `AdvancedCameraController` to the `Main Camera` and assign `playerBody` to Player.
7. Add `ReplayRecorder` and `TelemetryExporter` to Player.
8. Create a `Plane` as ground (Default layer) and include that layer in the `groundMask` on the controller.
9. Press Play:
   - Controls: `WASD` to move, `Space` to jump, `Left Shift` to sprint.
   - `F9` toggles recording, `F10` plays back, `F11` exports telemetry CSV to `Assets/telemetry.csv`.

## What this demonstrates
- Advanced movement: small vault/step, smooth accelerations.
- Event-driven telemetry (action events).
- Recording & playback of sessions.
- Telemetry export to CSV for analytics pipelines.
- Modular, testable C# scripts ready for extension.

## Packaging
- Exclude `Library` when zipping for upload.
- Add a demo GIF or short video to the repo for best impact.

## Short description (for recruiters)
Parkour-style Unity C# project featuring vault/step mechanics, telemetry recording & replay, and CSV export for analytics. Demonstrates gameplay programming, event architecture, and data-driven workflows.
