# Conversion provenance

## Recovered source
Archive: Final Execution Operation Blood Honor.zip
Library modification: 2026-12-24 20:54 UTC; 4,753,163 bytes as listed.
Previous edition: Klingon-Birthright-Operation-Blood-Honor-Richard-Herd.zip, 2026-12-23.
The recovered latest archive contains a self-contained JavaScript game, original local audio, campaign data and engine tests. It is preserved as a separate saved file, not overwritten.

## Adaptation decisions
The title uses Operation Blood Oath as requested. Existing mechanics transfer to original commercial-fiction vocabulary, distinct original 3D models and art, with an original ring station rather than a franchised spherical station. The original briefing image and the actor photographs in the older archive are not in this Unity project. They are retained only in the unmodified separate legacy files. The original source README identifies its battle and underscore tracks as generated original music and the SFX as generated/edited samples. These and the original command crest are carried over unchanged. Confirm all needed publication rights, including title/trademark clearance. No soundtrack is newly synthesized or reconstructed.

| Legacy | Unity adaptation |
|---|---|
| Canvas 2D procedural visual engine | Built-in render pipeline, 3D mesh-based squadron/hostiles, orthographic arena |
| HTML UI and Gamepad API | Native Unity Canvas, Input System and explicit gamepad focus |
| JavaScript campaign data | C# Campaign and MissionRules |
| localStorage | IProgressStore + desktop JSON backup adapter (no automatic browser save migration) |
| Mission plan briefing | Original lore and campaign list, no third-party franchise artwork |
| Legacy final weapon | Fictional Oathbreaker star lance, dedicated visible flight and five-second station collapse |
| Final boss | Three-form Axiom Warden plus telegraphed hazards |
| Browser installation | Native Unity project and desktop build tools |
| Old badges | Six campaign honors; profile record |
| Touch/mobile menu | Desktop/controller first; mobile touch not ported |
| Browser radar/mission log | Live tactical HUD, sector radar and hostile count; not a full chronological log port |
| Audio toggle/channel mixer | Master toggle, music/effect toggles/volume, test cue; exact original media |

New content is generated procedural art and C# implementation; no existing commercial game code or proprietary assets are cloned. The original archives were not modified.

Recovered ZIP SHA-256: `729f9132b6d7acec7bbe05dbf8fbf6f626b529f788399f2b13eb79e4053e3673`
