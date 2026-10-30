"""Read-only audit of the two Unity import reports. Does not run or edit Unity."""
from pathlib import Path
import collections
import hashlib
import json

REVIEW = Path(__file__).resolve().parent
OWNER = Path("D:/unity/project/UDT3/UDT3")
CLONE = Path("D:/CodexData/temp/UDT3-Sites-Web-20261019/Project")


def read(name):
    return json.loads((REVIEW / name).read_text(encoding="utf-8-sig"))


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def check(condition, label):
    if not condition:
        raise AssertionError(label)


def main():
    first = read("import-optimization-report.json")
    check(first["status"] == "PASS_IMPORTS_NOT_BUILD_SIZE_OR_VISUAL_QA", "First import status")
    check(first["changedTextureCount"] == len(first["textures"]) == 64, "First import count")
    check(not first["mapsOptedIn"], "Maps remain protected")
    for row in first["textures"]:
        check(all(row[k] for k in ("sourceUnchanged", "guidUnchanged", "dimensionsUnchanged", "defaultSettingsUnchanged", "compressedAfter")), row["path"])
        check(row["effectiveMaxSizeBefore"] == row["maxSizeAfter"], "Effective maximum: " + row["path"])
        check(sha(OWNER / row["path"]) == sha(CLONE / row["path"]) == row["sourceSha256After"], "Source bytes: " + row["path"])
    protected = [x for x in first["skipped"] if any(s in x["reason"] for s in ("logo", "map labels", "sliced"))]
    for row in protected:
        for suffix in ("", ".meta"):
            relative = row["path"] + suffix
            check(sha(OWNER / relative) == sha(CLONE / relative), "Protected source/import metadata: " + relative)

    summary = {
        "status": "PASS_IMPORT_REPORT_AND_SOURCE_CHECKS_NOT_VISUAL_OR_GAMEPLAY_QA",
        "firstImportedCount": 64,
        "firstFormats": dict(collections.Counter(x["importedFormatAfter"] for x in first["textures"])),
        "protectedSourceAndMetadataCount": len(protected),
        "secondCandidateAvailable": (REVIEW / "background-import-report.json").exists(),
    }
    if summary["secondCandidateAvailable"]:
        manifest = read("background-import-manifest.json")
        second = read("background-import-report.json")
        check(second["status"] == "PASS_SECOND_IMPORTS_NOT_BUILD_SIZE_OR_VISUAL_QA", "Second import status")
        check(second["eligibleTextureCount"] == second["changedTextureCount"] == 35, "Second import count")
        specs = {x["path"]: x for x in manifest["assets"]}
        check(set(specs) == {x["path"] for x in second["textures"]}, "Exact manifest path set")
        check(second["manifestSha256"] == sha(REVIEW / "background-import-manifest.json"), "Manifest hash")
        for row in second["textures"]:
            spec = specs[row["path"]]
            check(row["path"].startswith("Assets/_UDT3/Art/BG/"), "Background root")
            check((row["widthBefore"], row["heightBefore"], row["widthAfter"], row["heightAfter"]) == (1672, 941, 1024, 576), "Exact dimensions")
            check(all(row[k] for k in ("sourceUnchanged", "guidUnchanged", "defaultSettingsUnchanged", "expectedDimensions", "compressedAfter")), row["path"])
            check(row["sourceSha256Before"] == row["sourceSha256After"] == sha(OWNER / row["path"]) == sha(CLONE / row["path"]) == spec["sourceSha256"], "Second source bytes")
            check(row["guidBefore"] == row["guidAfter"] == spec["guid"], "Second GUID")
            check(row["defaultSettingsBefore"] == row["defaultSettingsAfter"], "Default settings")
            actual = json.loads(row["platformSettingsAfter"])
            check(actual["m_MaxTextureSize"] == 1024 and actual["m_CompressionQuality"] == 100 and actual["m_CrunchedCompression"], "Second WebGL settings")
        summary["secondImportedCount"] = 35
        summary["secondFormats"] = dict(collections.Counter(x["importedFormatAfter"] for x in second["textures"]))
        summary["secondAspectRatioChangePercent"] = ((1024 / 576) / (1672 / 941) - 1) * 100
    (REVIEW / "independent-media-import-review.json").write_text(json.dumps(summary, ensure_ascii=False, indent=2), encoding="utf-8")
    print(json.dumps(summary, ensure_ascii=True))


if __name__ == "__main__":
    if (REVIEW / "WebSizeBuildThird.cs").exists():
        # Candidate B's import report is historical after nine C restorations.
        # Verify current metadata and the selected build instead of replaying it.
        import runpy
        runpy.run_path(str(REVIEW / "verify_selected_candidate.py"), run_name="__main__")
    else:
        main()
