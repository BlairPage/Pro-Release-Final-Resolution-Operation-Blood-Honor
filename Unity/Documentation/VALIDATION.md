# Validation status — 2026-12-27

## Completed in the available workspace
- Identified and extracted the December 24, 2026 archive as the most recent saved matching game archive.
- Ran the **original browser project's npm test suite**. All included syntax, audio mixer, campaign persistence, full nine-stage deterministic engine/finale, faction, cue routing and app-shell checks passed. These results apply to the source browser project only.
- Executed `python3 Tools/verify_project.py` against the Unity directory. Packaging checks passed: required settings, assembly definition JSON, build scene GUID, nine scene-independent mission definitions, expected media, C# delimiter balance, runtime bootstrap and editor desktop build entry.
- Verified the 17 audio files and both crest images against the latest archive byte for byte.
- Decoded all 17 MP3 files using FFmpeg; all decoded successfully and FFprobe reported positive durations.
- Inspected the port source for sequential mission gating, finale checkpoint, user input, renderer references, resource paths, profile backup, media handling and safe-area menu behavior.

## Included but not executed
- Unity EditMode tests: 10 test cases for strict progression, mission ordering, cloak gate, sigils, boss, final state gating, checkpoint, settings sanitization and backup recovery.
- Unity PlayMode test: actual movement through the three supply cache positions on Recruit difficulty, with simulated input and fire.
- An offline verification script is included for integrity/package checks. It does not parse full C# semantics or establish that Unity import or compilation succeeds.

## Not verified / release blockers
The available environment has no installed Unity editor or C# compiler. Consequently:
- Unity package resolution, asset import, C# compilation, rendering, sound playback, NUnit test results and Windows/macOS build execution are unverified.
- No Windows/macOS executable, signed console package, screenshots from actual Unity, device captures, profiling results, or certification report is included.
- Physical controllers, operating-system interruption handling, console approved save/user integration, platform SDKs, required service integration and device performance need testing and implementation where required.
- No platform account registration, publishing, commercial rights clearance or rating submission was performed.

## Required QA sequence on the target machine
1. Open via Unity Hub, allow packages to resolve, prepare project and open Command scene. Resolve any import/compiler issue.
2. Run all EditMode and PlayMode tests. Preserve Test Runner results.
3. Manually launch missions 1–9 over all four wings and difficulty choices; test controller-only navigation, firing, cloak gates, puzzle order, boss phases and final cinematic/extraction.
4. Pause during ordinary combat and cinematic; test controller disconnect, alt-tab/focus, audio toggle, settings and saved extraction recovery.
5. Test UI safe area, 16:9, 16:10, 21:9 and 4:3; reduced FX, aim assist, text readability and sound levels.
6. Build desktop release, run on clean hardware, profile/identify issues and resolve before any store submission.
7. Obtain partner approval, SDK materials, platform-specific integration and hardware testing before console submission.

The version label 0.9.0 indicates a development release candidate pending these gates, not a certified or finished retail release.
