#!/usr/bin/env python3
"""Offline packaging checks. This is NOT a C# compiler or Unity Test Runner."""
import json
import re
from pathlib import Path

project=Path(__file__).resolve().parents[1]
assets=project/"Assets/BloodOath"
def assert_path(path):
    assert path.is_file(), f"Missing {path.relative_to(project)}"
for name in ("Packages/manifest.json","ProjectSettings/ProjectVersion.txt","ProjectSettings/ProjectSettings.asset","ProjectSettings/EditorBuildSettings.asset"):
    assert_path(project/name)
json.loads((project/"Packages/manifest.json").read_text())
for asm in assets.rglob("*.asmdef"):
    json.loads(asm.read_text())
    assert_path(asm)

scene=assets/"Scenes/Command.unity"
assert_path(scene)
guid=re.search(r"guid:\s*(\w+)",scene.with_suffix(".unity.meta").read_text()).group(1)
assert guid in (project/"ProjectSettings/EditorBuildSettings.asset").read_text()
assert "activeInputHandler: 2" in (project/"ProjectSettings/ProjectSettings.asset").read_text()

# Remove C# strings and comments for a conservative delimiter-balance check.
def delimiters(path):
    token=re.compile(r'//[^\n]*|/\*.*?\*/|@"(?:""|[^"])*"|"(?:\\.|[^"\\])*"|\'(?:\\.|[^\'\\])*\'|[{}()\[\]]',re.S)
    stack=[]
    pairs={"}":"{",")":"(","]":"["}
    for match in token.finditer(path.read_text()):
        t=match.group()
        if t in "{([": stack.append(t)
        elif t in "})]":
            assert stack and stack.pop()==pairs[t],f"Unbalanced delimiter at {path}:{match.start()}"
    assert not stack,f"Unbalanced opening delimiter in {path}"
scripts=list(assets.rglob("*.cs"))
for script in scripts: delimiters(script)
music=["fusion-underscore","battle-score"]
sfx=["alert","blaster","boost","boss","click","cloak","detonation","explosion","gate","hostile","impact","missile","pickup","pulse","victory"]
for name in music: assert_path(assets/f"Resources/Audio/{name}.mp3")
for name in sfx: assert_path(assets/f"Resources/Audio/Sfx/{name}.mp3")
for name in ("command-crest","icon-512"): assert_path(assets/f"Resources/Brand/{name}.png")
campaign=(assets/"Runtime/Campaign.cs").read_text()
assert len(re.findall(r"new Mission\(",campaign))==9
assert "RuntimeInitializeOnLoadMethod" in (assets/"Runtime/OathGame.cs").read_text()
assert not any(p.name in ("mission-plan.png","Richard_Herd.png","Richard_Herd_2.png") for p in assets.rglob("*"))
assert "BuildWindows" in (assets/"Editor/ReleaseTools.cs").read_text()
print(f"Packaging checks passed: {len(scripts)} C# sources, 4 asmdefs, 9 missions, 17 audio assets, two crest images, scene GUID and desktop build entry.")
print("This does not compile or execute Unity.")
