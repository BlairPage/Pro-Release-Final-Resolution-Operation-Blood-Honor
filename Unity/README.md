# OPERATION BLOOD OATH
## Fusion Command — Unity Edition
**Blair Page • development release candidate 0.9.0**

A native Unity 3D, single-player, top-down space-action campaign. This project is a new Unity adaptation of the recovered *Final Execution Operation Blood Honor.zip* (updated December 24, 2026). It preserves the original arcade mission structure and source-owned generated audio/crest, with an original commercial-fiction setting: the Free Fleets, the Hollow Crown, the Axiom Warden and the Oathbreaker star lance. It is not affiliated with a third-party entertainment franchise.

### Open and play
1. Unzip the complete archive to a normal writable folder. The folder containing `Assets`, `Packages` and `ProjectSettings` is the Unity project.
2. In Unity Hub, install or select **Unity 6.0 (6000.0.23f1)**, the project baseline. A compatible patched 6000.0 editor may also work, but retest after an upgrade. Install the matching Windows/macOS desktop build module you need.
3. Select **Add → Add project from disk**, choose `Operation-Blood-Oath-Unity` and open it. Allow package resolution and script import to finish. If prompted to activate the Input System, enable it and restart the editor.
4. Select **Blood Oath → Prepare Project**, then **Blood Oath → Open Command Scene**; press Play. The command scene uses a runtime bootstrap that creates the arena, original meshes, lighting, canvas and input system. No web runtime or browser is required.
5. Launch the first sortie. Use the campaign screen to cycle your wing and difficulty; unlock missions by clearing the preceding one. If the project does not show the Blood Oath menu, inspect the Console for compile/import errors before attempting to build.

### Controls
| Action | Keyboard / mouse | Xbox | PlayStation |
|---|---|---|---|
| Move | WASD / arrows | Left stick | Left stick |
| Aim | Mouse while held / auto-aim | Right stick | Right stick |
| Fire | Space / left mouse | RT / A | R2 / Cross |
| Boost | Shift | LB | L1 |
| Cloak | Hold C | B | Circle |
| Wing power | Q | X | Square |
| Fusion pulse / final lance | E | Y | Triangle |
| Pause | Esc / P | Menu | Options |
| Menu navigation | Arrows, Enter, mouse | D-pad / left stick, A | D-pad / left stick, Cross |

Controller bindings use Unity Input System's generic Gamepad layout. Physical PlayStation/Xbox controllers and console OS services require verification. Keyboard/mouse is intended for desktop.

### Campaign
| Mission | Objective |
|---|---|
| 01 Assemble & prepare | Collect three supply caches |
| 02 Approach & cloak | Scan four spectral gates while cloaked |
| 03 Colony liberation | Rescue five pods |
| 04 Disrupt & blind | Defeat four guardian nodes |
| 05 Breach the barrier | Collect four resonance keys, cross portal |
| 06 Fusion salvo | Destroy five prism sentinels |
| 07 Resonance cascade | Collect numbered sigils in order; incorrect contact costs energy |
| 08 Chain reaction | Defeat three-form Axiom Warden |
| 09 Blood oath & escape | Rescue four allies; launch star lance; watch station detonation; enter jump gate |

The final sequence is state-gated: standard blasters cannot directly destroy the station; only after four rescues can a player activate the dedicated star lance. A visible flight precedes impact and a 5.25-second collapse. The evacuation window pauses once the launch is committed. The destroyed-state checkpoint is saved before gate entry. There is no replay or automatic wraparound after the final win; use explicit Reset to start over.

### Wings & systems
- Alpha: scout / Ghost field; evasion and temporary protection
- Beta: control / Stasis field; defensive projectile clear and stun
- Gamma: assault / Prism strike; heavy nearby damage and charge recovery
- Delta: endurance / Emergency repair; restored hull, shields and protection
- Three allied support craft fire at hostile patrols, not friendly units or mission targets.
- Recruit, Veteran and Legend profiles affect incoming damage, enemy durability, speed, spawning interval and score.
- Original 3D ship geometry and starfield, directional lighting, energy glyphs, telegraphed shock rings, animated crown segments, pooled bolts, capped effects, score/combo, hull/shield/energy, salvage, wing cooldowns, pause, safe-area-aware controller UI, independent audio channels, master sound and reduced-FX mode.
- Desktop JSON save under Application.persistentDataPath; write-through temporary record and previous good backup. Profile controls, honors, best score, total score, campaign completion and extraction checkpoint persist.

### Build desktop
After opening, preparing and running Play Mode:
- **Blood Oath → Build → Windows x64** (Windows module installed). Output: `Builds/Windows/Operation Blood Oath.exe` plus its required data folder and libraries.
- **Blood Oath → Build → macOS** (macOS module installed). Output: `Builds/macOS/Operation Blood Oath.app`.
- Alternatively, use **File → Build Profiles** and select the Command scene. Do not send only the executable to another player; retain the entire desktop build folder.
- For automated desktop build on a machine with the matching Editor and module:
  ```sh
  Unity -batchmode -quit -projectPath "/absolute/path/Operation-Blood-Oath-Unity" -executeMethod BloodOath.Editor.ReleaseTools.BuildWindows -logFile build-windows.log
  ```
  Use the full Unity Editor executable path on your system.

### Tests and verification
Run **Window → General → Test Runner**, EditMode and PlayMode. Model tests cover mission counts, strict progress, blocked premature portal/launch/impact, checkpoint, terminal records, profile sanitization and disk fallback. The PlayMode smoke test drives the first sortie using synthetic movement/fire input rather than awarding it directly.
The recovered browser game's own tests were run successfully. The Unity runtime and NUnit suites were **not executed** here because this environment does not provide Unity or a C# compiler. See `Documentation/VALIDATION.md` for completed and pending checks.

### Commercial deployment
This is a source project / candidate for platform integration, not an already signed, approved, or certified release. Windows/macOS builds need a real Editor build and executable QA. PlayStation and Xbox require approval, appropriate Unity licensing/closed-platform build support, platform SDKs, approved persistent user/profile services, hardware tests and platform submission/certification. See `Documentation/PUBLISHING.md`. No store distribution, third-party trademarks or proprietary console SDKs are included.

### Project layout
- `Assets/BloodOath/Runtime`: mission model and save store; native flight, AI, VFX, input, audio, HUD and menu.
- `Assets/BloodOath/Scenes/Command.unity`: build entry point.
- `Assets/BloodOath/Resources`: original carried-over music, SFX, command crest.
- `Assets/BloodOath/Editor`: project prep, shader-reference materials and desktop build menu.
- `Assets/BloodOath/Tests`: Unity EditMode and PlayMode tests.
- `ProjectSettings`, `Packages`: Unity project configuration.
- `Documentation`: conversion audit, validation and release gates.
