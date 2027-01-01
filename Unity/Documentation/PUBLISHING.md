# Platform publication handoff

This guide is a release-gate checklist, not a claim that this candidate has passed platform certification. The current delivered ZIP is Unity source code. Do not submit it as a console executable.

## Steam / PC
- Install Unity and desktop build support; use the Windows x64 build menu, then launch and test the resulting entire build directory on clean Windows 10/11 hardware.
- Check hardware targets, controller navigation, fullscreen/window size, pause on disconnect and focus loss, save failure/recovery, keyboard layout, display aspect ratios (16:9, 16:10, 21:9, 4:3), frame-time/GC performance and accessibility.
- Play all nine missions in each difficulty, with each wing, and verify progression survives reboot; include checkpoint reload and explicit campaign reset.
- Run Unity Test Runner and inspect player logs for exceptions; record release build hashes and reproducible project/engine versions.
- Create original store capsule art, screenshots captured in the real player, trailer, icon, descriptions, age/content rating, accessibility information and rights records. Review trademark availability for the commercial title.
- If distributing on a storefront, create/verify the publisher account and complete the current onboarding, tax, payment, content review and build upload steps. No storefront account or purchase was made.

## PlayStation
1. Register with [PlayStation Partners](https://partners.playstation.net/), submit the original game concept, and obtain developer approval.
2. Obtain the appropriate permitted Unity license and closed-platform Unity build modules/PlayStation SDK from authorized developer channels. Select a compatible engine version approved by the platform.
3. Integrate the permitted persistence and user-profile service, suspend/resume, controller disconnection/reconnection behavior, required system overlay handling, title metadata, platform conventions, trophy service if used, and any required error handling.
4. Test on authorized development hardware, profile load/frame time, and complete current platform-specific technical requirements, submission and certification. Do not infer confidential or current checklist requirements from this public document.
5. Create the listing, rating, regional metadata, store imagery, publisher disclosures and commercial release candidate.

## Xbox
1. Apply through [ID@Xbox](https://learn.microsoft.com/en-gb/gaming/game-publishing/onboarding/onboarding-join-id-at-xbox) and complete the publisher/developer onboarding and game submission.
2. After approval, obtain the SDK/GDK, Xbox platform add-on and corresponding Unity/GDK packages from the permitted channels, using the supported Unity version.
3. Implement approved user sign-in/identity and save service, suspend/resume and disconnect/reconnect flows, native services (achievements if offered), title configuration, system overlays, and required Xbox conventions.
4. Build with the approved platform tools, test on Xbox development hardware, complete current technical requirements and submit through the platform's review/certification.
5. Complete store copy, ratings and release logistics.

## Engineering release gates
| Area | Candidate implementation | Before public submission |
|---|---|---|
| Input | Generic keyboard/mouse and Gamepad mappings | Physical controllers, glyphs, platform-specific input compliance |
| Save | Desktop JSON store with backup and extraction checkpoint, injectable IProgressStore boundary | Integrate appropriate approved console storage, profiles, quotas and error recovery |
| Lifecycle | Pause on focus loss and gamepad disconnect | Real suspend/resume, user switching, OS overlays and safe exit tests |
| Build | Desktop editor build script, native Unity scene | Run actual builds; platform modules and signed console packages |
| Performance | Bounded projectile count, pooled shots, capped effects, batched starfield | On-device profiling and optimization, memory and load-time budgets |
| Visual/accessibility | Scalable canvas, safe area anchors, aim assist, reduced effects settings | Readability and accessibility QA; full photosensitivity review and sign-off |
| Audio | Original carried-over files, independent audio channels and master sound | Listening tests, clipping/loudness and rights confirmation |
| Branding | Original in-game names and meshes; original user-source crest/audio preserved | Check title and artwork/audio ownership and trademark clearance |
| Content | Nine fantasy arcade encounters, original factions and station | Ratings, store copy, screenshots/trailer, platform content review |
| QA | Source regression tests passed; Unity tests included | Execute all Unity tests on selected engine and hardware, resolve defects |

## Public starting references
- Unity console development: https://unity.com/solutions/console
- Unity PlayStation: https://unity.com/solutions/playstation
- Unity Xbox: https://unity.com/solutions/xbox
- PlayStation Partners: https://partners.playstation.net/
- Microsoft ID@Xbox onboarding: https://learn.microsoft.com/en-gb/gaming/game-publishing/onboarding/onboarding-join-id-at-xbox

Public Unity guidance confirms that closed-platform build support requires approval from each platform holder and eligible licensing (Unity Pro or a Preferred Platform license where applicable). Consult current partner guidance before paying for or selecting a specific license, SDK or platform version.
