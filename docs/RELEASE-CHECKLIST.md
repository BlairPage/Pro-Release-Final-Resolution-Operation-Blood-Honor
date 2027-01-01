# Release gates

## Website
- [x] Root HTML, relative asset paths, .nojekyll, no backend required.
- [x] Nine mission selectors, four wing definitions, three difficulties, keyboard controls and canvas renderer.
- [x] Actual showcase canvas engine exercised in offline Node adapter; twelve gameplay frames rendered, including lance launch, complete collapse and extraction.
- [ ] Execute complete smoke tests in real Chromium, Safari and Firefox on Windows/macOS. The browser executable was not installed in the build environment.
- [ ] Test physical gamepads and touch input on actual devices, reduced motion and audio behavior with assistive technology.
- [ ] Verify all Pages URLs via deployed public website; Pages has not been enabled on GitHub.
- [ ] Verify responsive appearance, actual media playback, accessibility, performance and metadata after deployment.
- [ ] Ensure video/voice captions, rights confirmation, and final store style approval as applicable.

## Native Unity
- [x] Preserve every original file from source archive byte-for-byte.
- [x] Add independent stage-aware soundtrack presentation layer and remastered scores.
- [x] Keep Windows and macOS editor build entry points, scene, progress system and existing tests.
- [ ] Import into Unity 6.0 editor, compile, run original EditMode and PlayMode tests, verify the new layer.
- [ ] Test every mission, difficulty and wing; all saves, sound settings, pause/resume, controller reconnection, final evacuation and reset.
- [ ] Build Windows x64 and macOS application; test on actual supported hardware.
- [ ] Capture native gameplay screenshots and record actual native trailer for the final product listing.
- [ ] Produce signed distribution where required, rating, Store metadata, crash reporting and privacy disclosures as appropriate.

## Console / distribution
- [ ] Obtain PlayStation and Xbox developer approval; official closed platform support / eligible Unity licensing.
- [ ] Integrate approved profile, user storage and lifecycle functions and test platform controller conventions.
- [ ] Run authorized development kit QA, platform compliance, age rating and certification.
- [ ] Confirm commercial rights to all generated and retained assets. Record licenses and plan terms.
- [ ] Publish only after platform/store-specific review. This package is not a certified release or an already compiled native binary.

See Unity/Documentation/PUBLISHING.md for detailed guidance.
