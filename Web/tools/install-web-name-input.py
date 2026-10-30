"""Install the native browser name-input adapter into the owned WebGL clone only."""
from pathlib import Path
import hashlib
import json
import shutil
import uuid
import os

SITE = Path(__file__).resolve().parents[1]
CLONE = Path("D:/CodexData/temp/UDT3-Sites-Web-20261019/Project")
EXPECTED = "d:/codexdata/temp/udt3-sites-web-20261019/project"
assert CLONE.resolve().as_posix().lower() == EXPECTED, "Only the owned WebGL clone is supported."
assert (CLONE / "Assets/_UDT3/Scripts/UI/CharacterCreationView.cs").is_file()
assert (CLONE / "ProjectSettings/ProjectVersion.txt").is_file()

FILES = {
    "Scripts/Runtime/WebNameInputBridge.cs": "Assets/_UDT3/Scripts/Runtime/WebNameInputBridge.cs",
    "Plugins/WebGL/UDT3NameInput.jslib": "Assets/_UDT3/Plugins/WebGL/UDT3NameInput.jslib",
}
rows = []
for relative, destination in FILES.items():
    source = SITE / "tools/unity-adapters" / relative
    target = CLONE / destination
    target.parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(source, target)
    meta = Path(str(target) + ".meta")
    if not meta.exists():
        guid = uuid.uuid5(uuid.NAMESPACE_URL, "udt3-sites-name-input/" + destination).hex
        meta.write_text("fileFormatVersion: 2\nguid: " + guid + "\n", encoding="utf-8")
    rows.append({
        "source": str(source), "target": str(target),
        "sha256": hashlib.sha256(target.read_bytes()).hexdigest(),
    })

out = Path(os.environ.get("UDT3_SITES_EVIDENCE_DIR", "D:/unity/project/UDT3/Review/sites_korean_input_20261027"))
out.mkdir(parents=True, exist_ok=True)
report = {
    "scope": "Owned WebGL clone only; original CharacterCreationView and desktop source unchanged",
    "files": rows,
    "receiver": "UDT3WebNameInput",
    "transport": "Transient DOM input to existing legacy InputField; no analytics or storage changes",
}
(out / "web_name_input_install.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
print(json.dumps({"installed": len(rows), "clone": str(CLONE), "report": str(out / "web_name_input_install.json")}))
