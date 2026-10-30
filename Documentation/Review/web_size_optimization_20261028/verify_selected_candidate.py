"""Read-only verification of selected candidate C, including its nine restorations.

The earlier 35-background import report describes historical candidate B. It is
not accepted as evidence that all 35 remain downscaled in the selected build.
No Unity process or project mutation is performed by this script.
"""
from pathlib import Path
import collections
import datetime
import hashlib
import json
import yaml

REVIEW = Path(__file__).resolve().parent
OWNER = Path("D:/unity/project/UDT3/UDT3")
CLONE = Path("D:/CodexData/temp/UDT3-Sites-Web-20261019/Project")
RECEIPT = REVIEW / "selected-c-media-independent-review.json"
PLATFORM_KEYS = {
    "m_Name": "buildTarget",
    "m_Overridden": "overridden",
    "m_IgnorePlatformSupport": "ignorePlatformSupport",
    "m_MaxTextureSize": "maxTextureSize",
    "m_ResizeAlgorithm": "resizeAlgorithm",
    "m_TextureFormat": "textureFormat",
    "m_TextureCompression": "textureCompression",
    "m_CompressionQuality": "compressionQuality",
    "m_ForceMaximumCompressionQuality_BC6H_BC7": "forceMaximumCompressionQuality_BC6H_BC7",
    "m_CrunchedCompression": "crunchedCompression",
    "m_AllowsAlphaSplitting": "allowsAlphaSplitting",
    "m_AndroidETC2FallbackOverride": "androidETC2FallbackOverride",
}


def read(name):
    return json.loads((REVIEW / name).read_text(encoding="utf-8-sig"))


def sha(path):
    with path.open("rb") as source:
        digest = hashlib.sha256()
        for block in iter(lambda: source.read(1024 * 1024), b""):
            digest.update(block)
        return digest.hexdigest()


def require(condition, description):
    if not condition:
        raise AssertionError(description)


def metadata(root, relative):
    return yaml.safe_load((root / (relative + ".meta")).read_text(encoding="utf-8-sig"))


def web_settings(meta):
    return next(x for x in meta["TextureImporter"]["platformSettings"] if x["buildTarget"] == "WebGL")


def without_web(meta):
    meta = json.loads(json.dumps(meta))
    if "platformSettings" in meta["TextureImporter"]:
        meta["TextureImporter"]["platformSettings"] = [
            x for x in meta["TextureImporter"]["platformSettings"] if x["buildTarget"] != "WebGL"
        ]
    return meta


def preserved_source_fields(owner, clone, description):
    """Unity fills absent defaults when reserializing sparse legacy .meta files.

    Every field actually recorded by the owner must retain its value. Newly
    serialized fields are recorded separately; canonical default-platform state
    is also covered by the Unity before/after import report assertions.
    """
    owner = without_web(owner)
    clone = without_web(clone)
    source_platforms = {x["buildTarget"]: x for x in owner["TextureImporter"].get("platformSettings", [])}
    clone_platforms = {x["buildTarget"]: x for x in clone["TextureImporter"]["platformSettings"]}
    for name, platform in clone_platforms.items():
        if name not in source_platforms:
            require(platform.get("overridden") == 0, "New non-WebGL platform override: " + description)
            for key, value in source_platforms.get("DefaultTexturePlatform", {}).items():
                if key not in ("buildTarget", "serializedVersion", "overridden"):
                    require(platform.get(key) == value, "New platform differs from default: " + description + "/" + name + "/" + key)
    if source_platforms:
        owner["TextureImporter"]["platformSettings"] = source_platforms
        clone["TextureImporter"]["platformSettings"] = {k: clone_platforms[k] for k in source_platforms}
    additions = []

    def compare(left, right, at):
        if isinstance(left, dict):
            require(isinstance(right, dict), "Metadata type: " + description + at)
            require(set(left).issubset(right), "Missing metadata field: " + description + at)
            for key, value in left.items():
                compare(value, right[key], at + "/" + str(key))
            additions.extend(at + "/" + str(key) for key in right if key not in left)
        elif isinstance(left, list):
            require(isinstance(right, list) and len(left) == len(right), "Metadata list: " + description + at)
            for index, value in enumerate(left):
                compare(value, right[index], at + "/" + str(index))
        else:
            require(left == right, "Changed source metadata field: " + description + at)

    compare(owner, clone, "")
    return additions


def matches_serialized_platform(current, serialized):
    expected = json.loads(serialized)
    return all(current.get(yaml_key) == expected[json_key] for json_key, yaml_key in PLATFORM_KEYS.items())


def restored_path(path):
    return any(x in path for x in ("/Prologue/", "/CoreEvent/", "/Battle/")) or path.endswith("/입구 봄.png")


def main():
    result = {
        "status": "CHECKING",
        "selectedCandidate": "C",
        "startedUtc": datetime.datetime.now(datetime.timezone.utc).isoformat(),
        "visualOrGameplayQaIncluded": False,
        "dimensionsEvidence": {
            "initial64": "First runtime import report plus current settings unchanged",
            "downscaled26": "Historical B runtime import dimensions plus exact current WebGL settings unchanged",
            "restored9": "Selected C build runtime restoration assertions plus exact current WebGL before-settings",
        },
    }
    try:
        first = read("import-optimization-report.json")
        second = read("background-import-report.json")
        manifest = read("background-import-manifest.json")
        require(first["status"] == "PASS_IMPORTS_NOT_BUILD_SIZE_OR_VISUAL_QA", "First import status")
        require(first["changedTextureCount"] == len(first["textures"]) == 64, "First compressed count")
        require(second["status"] == "PASS_SECOND_IMPORTS_NOT_BUILD_SIZE_OR_VISUAL_QA", "Historical B import status")
        require(second["changedTextureCount"] == len(second["textures"]) == 35, "Historical B import count")
        specs = {x["path"]: x for x in manifest["assets"]}
        require(set(specs) == {x["path"] for x in second["textures"]}, "Historical B exact manifest")
        require(second["manifestSha256"] == sha(REVIEW / "background-import-manifest.json"), "Manifest hash")
        expected_restored = {x["path"] for x in second["textures"] if restored_path(x["path"])}
        require(len(expected_restored) == 9, "Exactly nine restored paths")
        require(len(specs) - len(expected_restored) == 26, "Exactly 26 retained downscaled backgrounds")

        rows = []
        serialization_additions = []
        for row in first["textures"]:
            path = row["path"]
            require(all(row[k] for k in ("sourceUnchanged", "guidUnchanged", "dimensionsUnchanged", "defaultSettingsUnchanged", "compressedAfter")), path)
            source_meta, clone_meta = metadata(OWNER, path), metadata(CLONE, path)
            added = preserved_source_fields(source_meta, clone_meta, path)
            if added:
                serialization_additions.append({"path": path, "newlySerializedDefaultFields": added})
            require(source_meta["guid"] == clone_meta["guid"] == row["guidAfter"], "GUID: " + path)
            require(sha(OWNER / path) == sha(CLONE / path) == row["sourceSha256After"], "Source: " + path)
            web = web_settings(clone_meta)
            require(web["overridden"] == 1 and web["maxTextureSize"] == row["effectiveMaxSizeBefore"] == row["maxSizeAfter"] and
                    web["textureFormat"] == (29 if row["requiresAlpha"] else 28) and web["textureCompression"] == 2 and
                    web["compressionQuality"] == 100 and web["crunchedCompression"] == 1, "Initial compression still applied: " + path)
            rows.append({"path": path, "selectedImport": "initial-compression-preserved", "widthEvidence": row["widthAfter"], "heightEvidence": row["heightAfter"]})

        for row in second["textures"]:
            path = row["path"]
            spec = specs[path]
            require(all(row[k] for k in ("sourceUnchanged", "guidUnchanged", "defaultSettingsUnchanged", "expectedDimensions", "compressedAfter")), path)
            require((row["widthBefore"], row["heightBefore"], row["widthAfter"], row["heightAfter"]) == (1672, 941, 1024, 576), "Historical B dimensions: " + path)
            source_meta, clone_meta = metadata(OWNER, path), metadata(CLONE, path)
            added = preserved_source_fields(source_meta, clone_meta, path)
            if added:
                serialization_additions.append({"path": path, "newlySerializedDefaultFields": added})
            require(source_meta["guid"] == clone_meta["guid"] == row["guidBefore"] == row["guidAfter"] == spec["guid"], "GUID: " + path)
            require(sha(OWNER / path) == sha(CLONE / path) == row["sourceSha256Before"] == row["sourceSha256After"] == spec["sourceSha256"], "Source: " + path)
            is_restored = path in expected_restored
            selected_settings = row["platformSettingsBefore"] if is_restored else row["platformSettingsAfter"]
            require(matches_serialized_platform(web_settings(clone_meta), selected_settings), "Selected C WebGL settings: " + path)
            rows.append({"path": path, "selectedImport": "restored-original" if is_restored else "retained-background-downscale",
                         "widthEvidence": 1672 if is_restored else 1024, "heightEvidence": 941 if is_restored else 576})

        untouched = [x for x in first["skipped"] if x["path"] not in specs]
        protected = [x for x in untouched if any(s in x["reason"] for s in ("logo", "map labels", "sliced"))]
        require(len(protected) == 74, "Protected logo/map/UI count")
        for row in untouched:
            for suffix in ("", ".meta"):
                relative = row["path"] + suffix
                require(sha(OWNER / relative) == sha(CLONE / relative), "Untouched source/import metadata: " + relative)

        main_source_manifest = read("source-manifest.json")
        for item in main_source_manifest:
            path = OWNER / item["path"]
            require(path.exists() and path.stat().st_size == item["bytes"] and sha(path) == item["sha256"], "Main project changed: " + item["path"])
        result.update({"initialCompressedCount": 64, "historicalBDownscaledCount": 35, "selectedCDownscaledCount": 26,
                       "selectedCRestoredCount": 9, "protectedSourceAndMetadataCount": len(protected),
                       "allUntouchedSourceAndMetadataCount": len(untouched), "mainSourceManifestFilesUnchanged": len(main_source_manifest),
                       "currentCloneMetadataChecked": True,
                       "existingOwnerNonWebFieldsPreserved": True,
                       "sparseLegacyMetadataReserializedCount": len(serialization_additions),
                       "sparseLegacyMetadataSerializationAdditions": serialization_additions,
                       "rows": rows})
        third_path = REVIEW / "build-third-report.json"
        if not third_path.exists():
            result["status"] = "PENDING_C_BUILD_RECEIPT_SOURCE_AND_METADATA_CHECKS_PASSED"
        else:
            third = read("build-third-report.json")
            require(third["status"] == "CANDIDATE_BUILT_BROWSER_QA_PENDING" and third["built"] and third["errors"] == 0, "Selected C build status")
            require(third["warnings"] == 0, "Review selected C build warnings")
            require(set(third["restoredBackgrounds"]) == expected_restored, "Selected C runtime restore path set")
            require(third["sceneCount"] == 14 and third["saveIdentityPreserved"] and not third["sourceImagesChanged"] and not third["gameplayChanged"], "Selected C scene/save/source contract")
            build_files = [x for x in (Path(third["output"]) / "Build").iterdir() if x.is_file()]
            require(sum(x.stat().st_size for x in build_files) == third["compressedOutputBytes"], "Selected C output byte count")
            result.update({"status": "PASS_SELECTED_C_SOURCE_METADATA_AND_BUILD_NOT_VISUAL_OR_GAMEPLAY_QA",
                           "selectedBuildReceiptSha256": sha(third_path), "selectedBuildOutput": third["output"],
                           "compressedOutputBytes": third["compressedOutputBytes"], "buildErrors": third["errors"], "buildWarnings": third["warnings"],
                           "runtimeRestorationAssertionsConfirmed": True})
        return result
    except Exception as error:
        result["status"] = "FAILED"
        result["error"] = str(error)
        raise
    finally:
        result["finishedUtc"] = datetime.datetime.now(datetime.timezone.utc).isoformat()
        RECEIPT.write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding="utf-8")
        short = {k: v for k, v in result.items() if k not in ("rows", "dimensionsEvidence", "sparseLegacyMetadataSerializationAdditions")}
        print(json.dumps(short, ensure_ascii=True))


if __name__ == "__main__":
    main()
