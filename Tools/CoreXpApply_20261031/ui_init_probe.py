"""Clone-only temporary lifecycle probe. Never edits production or starts Unity."""
from pathlib import Path
import argparse
import hashlib

CLONE = Path("D:/Temp/UDT3TrustQuestAudit_20261020")
TARGET = CLONE / "Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs"
BACKUP = Path(__file__).with_name("ui_init_probe.clone-original.bin")
MARKER = "[CORE_XP_UI_INIT_PROBE]"


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("action", choices=["apply", "restore"])
    args = parser.parse_args()
    if TARGET.resolve().parent != (CLONE / "Assets/_UDT3/Scripts/Debug").resolve():
        raise SystemExit("Clone target guard failed")
    if args.action == "restore":
        if not BACKUP.exists():
            raise SystemExit("Probe backup is missing")
        TARGET.write_bytes(BACKUP.read_bytes())
        print("RESTORED", TARGET, hashlib.sha256(TARGET.read_bytes()).hexdigest())
        return
    raw = TARGET.read_bytes()
    text = raw.decode("utf-8-sig")
    if MARKER in text:
        raise SystemExit("Probe already present; restore before applying again")
    BACKUP.write_bytes(raw)
    points = {
        "private void Awake() => InitializeSafely();":
            "private void Awake() { CoreXpUiInitProbe(\"Awake\"); InitializeSafely(); }",
        "private void OnEnable()\n        {":
            "private void OnEnable()\n        {\n            CoreXpUiInitProbe(\"OnEnable\");",
        "private void InitializeSafely()\n        {":
            "private void InitializeSafely()\n        {\n            CoreXpUiInitProbe(\"InitializeSafely\");",
    }
    text = text.replace("\r\n", "\n")
    for old, new in points.items():
        if text.count(old) != 1:
            raise SystemExit("Unique lifecycle insertion point missing: " + old)
        text = text.replace(old, new, 1)
    anchor = "        private void Awake() { CoreXpUiInitProbe"
    helper = '''        private void CoreXpUiInitProbe(string boundary)
        {
            if (gameObject.name != "InactiveLifeUiFixture") return;
            UnityEngine.Debug.LogWarning("[CORE_XP_UI_INIT_PROBE] " + boundary +
                " frame=" + UnityEngine.Time.frameCount + " instance=" + GetEntityId() +
                " active=" + gameObject.activeInHierarchy + " enabled=" + enabled +
                " run=" + (lifeRunState == null ? "NULL" : lifeRunState.RunId) +
                "\\n" + new System.Diagnostics.StackTrace(true));
        }

'''
    if text.count(anchor) != 1:
        raise SystemExit("Probe helper insertion point missing")
    text = text.replace(anchor, helper + anchor, 1)
    TARGET.write_text(text, encoding="utf-8", newline="\n")
    print("APPLIED CLONE ONLY", TARGET, hashlib.sha256(TARGET.read_bytes()).hexdigest())


if __name__ == "__main__":
    main()
