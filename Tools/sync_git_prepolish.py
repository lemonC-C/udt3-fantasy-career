#!/usr/bin/env python3
"""Prepare/copy the verified prepolish sources into the existing private Git worktree.

Default: plan only. --apply copies bytes; never stages, commits, pushes, checks out,
deletes files, changes Git config, or accesses a player/browser save. Run only after
root's actual tests/builds are green. This file has not been executed by its author.
"""
from __future__ import annotations
import argparse
import hashlib
import json
import os
from pathlib import Path
import shutil
import statistics
import subprocess
import sys
from datetime import datetime, timezone

BASELINE = "9309f829a456883b19ad6450a3282e733ab501d2"
BRANCH = "feature/prepolish-completion-20261101"
PRODUCTION = Path("D:/unity/project/UDT3/UDT3")
PRIVATE_REPO = Path("D:/GitHub/udt3-fantasy-career")
REVIEW_NAME = "prepolish_completion_20261101"
TOOLS_NAME = "PrepolishCompletion_20261101"
DOC_PREFIX = "Documentation/Review/" + REVIEW_NAME
SOURCE_EXTS = {".py", ".cs", ".txt", ".json", ".meta"}
MAX_SOURCE_BYTES = 10 * 1024 * 1024
RAW_MARKER = "# BEGIN UDT3 PREPOLISH RAW JSON BYTES"
RAW_BLOCK = "\n".join([
    RAW_MARKER,
    "# Version-pinned Resources and evidence JSON must retain their literal bytes.",
    "/Assets/_UDT3/Resources/**/*.json -text",
    "/Tools/PrepolishCompletion_20261101/**/*.json -text",
    "/Documentation/Review/prepolish_completion_20261101/**/*.json -text",
    "# END UDT3 PREPOLISH RAW JSON BYTES",
])
TOP_REVIEW = {
    "audit-executions.json", "callback-domain-audit.json", "callback-source-summary.json",
    "callback-source-verification.json", "compile-legacy-audit.json", "ending-domain-audit.json",
    "ending-schema-probe.json", "ending-source-verification.json", "exploration-policy-api-audit.json",
    "inventory-agent.json", "legacy25-export-proof.json", "memory-supply-api-audit.json",
    "presentation-cross-review.json", "windows-smoke-audit.json", "windows-build-audit.json",
    "completion-report.json", "five-year-independent-verification.json",
    "onboarding-prepolish-play-audit.json", "notion-new-manuscript-verification.json",
    "notion-completion-verification.json", "joint-catalog-promotion.json",
    "source-package-verification.json",
    "build-input-source-fingerprints.json", "title-menus-ui-audit.json",
    "ending-evidence-text-source-review.json", "title-menus-visual-review.json",
    "font-source-preservation.json", "font-serialization-semantics.json", "post-build-source-differences.json",
}
SENSITIVE_NAMES = {
    "owner.json", "owner-input.json", "credentials.json", "token.json", "cookies.json",
    "game_flow_prototype_slot0.json", "full_alpha_slot0.json", "life_slot0.json",
}

def fail(message: str):
    raise RuntimeError(message)

def sha(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()

def blob_sha(data: bytes) -> str:
    return hashlib.sha1(b"blob " + str(len(data)).encode("ascii") + b"\0" + data).hexdigest()

def inside(path: Path, root: Path) -> Path:
    resolved = path.resolve()
    try:
        resolved.relative_to(root.resolve())
    except ValueError:
        fail("Resolved path escaped its explicit root: " + str(path))
    return resolved

def git(repo: Path, *args: str, data: bytes | None = None, check=True) -> subprocess.CompletedProcess:
    # No shell and no write flags; every Git command used here is read-only.
    return subprocess.run(["git", "-C", str(repo), *args], input=data, stdout=subprocess.PIPE,
                          stderr=subprocess.PIPE, check=check)

def git_text(repo: Path, *args: str) -> str:
    return git(repo, *args).stdout.decode("utf-8", "replace").strip()

def check_repo(repo: Path):
    if not (repo / ".git").exists():
        fail("Expected an existing private Git worktree.")
    head = git_text(repo, "rev-parse", "HEAD")
    branch = git_text(repo, "branch", "--show-current")
    if head != BASELINE or branch != BRANCH:
        fail("Refusing unexpected HEAD/branch: " + head + " / " + branch)
    status = git(repo, "status", "--porcelain=v1", "-z", "--untracked-files=all").stdout
    if status:
        names = [x.decode("utf-8", "replace") for x in status.split(b"\0") if x]
        fail("Worktree has other/unreviewed changes; nothing copied. " + repr(names[:12]))

def allowed_name(path: Path) -> bool:
    return path.name.lower() not in SENSITIVE_NAMES and not path.name.lower().startswith((".env", "genuine-save"))

def tool_source(path: Path, relative: Path) -> bool:
    if path.suffix.lower() not in SOURCE_EXTS or not allowed_name(path):
        return False
    for part in relative.parts:
        low = part.lower()
        if low.startswith(("before", "backup")) or low in {"__pycache__", "executed", "gitsyncplan", "gitsyncplans", "ui-fixtures", "selectedsavesnapshots", "selected_save"}:
            return False
    # Stored whole RunState fixtures are regenerable test inputs, not source/evidence summaries.
    name = path.name.lower()
    if path.suffix.lower() == ".json" and ("fixture" in name or name.startswith(("five-year-final", "legacy25-active", "legacy25-completed", "policy1-positive", "policy1-two-outing"))):
        return False
    return True

def scan_production(source: Path):
    selected: dict[str, Path] = {}
    def add(path: Path):
        path = inside(path, source)
        if not path.is_file() or not allowed_name(path):
            return
        if path.stat().st_size > MAX_SOURCE_BYTES:
            fail("Unexpected oversized source; review explicitly: " + str(path))
        selected[path.relative_to(source).as_posix()] = path
    scripts = source / "Assets/_UDT3/Scripts"
    for p in scripts.rglob("*"):
        if p.is_file() and p.suffix.lower() in {".cs", ".meta"}:
            add(p)
    resources = source / "Assets/_UDT3/Resources"
    for p in resources.rglob("*"):
        if not p.is_file():
            continue
        if p.suffix.lower() == ".json" or p.name.lower().endswith(".json.meta"):
            add(p)
        elif p.suffix.lower() == ".meta" and p.with_suffix("").is_dir():
            add(p)  # folder GUIDs, not orphan raster/audio import metadata
    for prefix in ("Assets/_UDT3/Data/System", "Assets/_UDT3/Data/CoreEvents", "Assets/_UDT3/Resources/CoreEvents"):
        base = source / prefix
        if not base.exists():
            continue
        for p in base.rglob("*"):
            if p.is_file() and (p.suffix.lower() == ".asset" or p.name.lower().endswith(".asset.meta") or
                                p.suffix.lower() == ".meta" and p.with_suffix("").is_dir()):
                add(p)
    tools = source / "Tools" / TOOLS_NAME
    for p in tools.rglob("*"):
        if p.is_file() and tool_source(p, p.relative_to(tools)):
            add(p)
    own = source / "Tools/sync_git_prepolish.py"
    if own.exists():
        add(own)
    # A newly introduced Unity folder also needs the source's own GUID, unchanged.
    for relative in list(selected):
        p = source / relative
        for parent in p.parents:
            if parent == source or not parent.is_relative_to(source / "Assets"):
                break
            meta = Path(str(parent) + ".meta")
            if meta.exists():
                add(meta)
    return selected

def unsafe_owner_report(value) -> bool:
    if isinstance(value, dict):
        if {"saveVersion", "playerState", "runId"}.issubset(value):
            return True
        for k, v in value.items():
            if k.lower() in {"ownersaveaccess", "readownersave", "ownersaveread", "browserprofileaccess"} and v is True:
                return True
            if unsafe_owner_report(v):
                return True
    elif isinstance(value, list):
        return any(unsafe_owner_report(v) for v in value)
    return False

def scan_review(review: Path):
    selected: dict[str, Path] = {}
    def add(path: Path):
        path = inside(path, review)
        if path.stat().st_size > MAX_SOURCE_BYTES:
            fail("Curated evidence unexpectedly large: " + str(path))
        value = json.loads(path.read_bytes())
        if unsafe_owner_report(value):
            fail("Whole saved state / Owner-access evidence is excluded: " + path.name)
        selected[DOC_PREFIX + "/" + path.relative_to(review).as_posix()] = path
    for name in sorted(TOP_REVIEW):
        p = review / name
        if p.is_file():
            add(p)
    growth = review / "core-growth"
    if growth.exists():
        for p in sorted(growth.glob("*.json")):
            if "fixture" not in p.name.lower() and not p.name.lower().startswith(("legacy25", "policy1")):
                add(p)
    for name in ("domain-audit.json", "independent-arithmetic.json"):
        p = review / "world-events" / name
        if p.is_file():
            add(p)
    # Capture the latest native UI result, not the PNGs or every failed intermediate run.
    ui = sorted(review.glob("native-ui-*/ui-audit.json"))
    if ui:
        add(ui[-1])
        ending_texts = ui[-1].parent / "ending-evidence-texts.json"
        if ending_texts.is_file():
            add(ending_texts)
        visual = ui[-1].parent / "visual-review.json"
        if visual.is_file():
            add(visual)
    memory_ui = sorted(review.glob("memory-native-ui-*/memory-ui-audit.json"))
    if memory_ui:
        add(memory_ui[-1])
        visual = memory_ui[-1].parent / "visual-review.json"
        if visual.is_file():
            add(visual)
    return selected

def condensed_models(review: Path) -> tuple[str, bytes] | None:
    p = review / "five-year-models.json"
    if not p.exists():
        return None
    raw = p.read_bytes()
    report = json.loads(raw)
    if report.get("status") != "PASS":
        fail("The five-year report is not final PASS; wait for root's green audit.")
    if unsafe_owner_report(report):
        fail("Five-year report unexpectedly includes an Owner save.")
    summary = {k: v for k, v in report.items() if k not in {"scenarios"}}
    summary["source_sha256"] = sha(raw)
    summary["source_bytes"] = len(raw)
    summary["source_relative"] = "Review/" + REVIEW_NAME + "/five-year-models.json"
    summary["derivation_policy"] = "Source report is not rewritten. Per-activity traces/full saves/logs omitted; summary retains totals, terminal stats, Core choices/rewards and annual energy distributions."
    summary["scenarios"] = []
    for scenario in report.get("scenarios", []):
        s = {k: v for k, v in scenario.items() if k not in {"rows", "plans", "cores"}}
        s["activityRowCount"] = len(scenario.get("rows", []))
        s["planCount"] = len(scenario.get("plans", []))
        s["coreChoices"] = [{k: v for k, v in c.items() if k not in {"before", "after"}} for c in scenario.get("cores", [])]
        s["annualEnergy"] = []
        for year in range(1, 6):
            plans = [x for x in scenario.get("plans", []) if x.get("half", -1) // 24 + 1 == year]
            unused = [x["unusedEnergy"] for x in plans if "unusedEnergy" in x]
            s["annualEnergy"].append({"year": year, "plans": len(plans), "unusedMin": min(unused) if unused else None,
                                      "unusedMax": max(unused) if unused else None, "unusedMedian": statistics.median(unused) if unused else None,
                                      "unusedMean": round(statistics.mean(unused), 4) if unused else None})
        summary["scenarios"].append(s)
    return DOC_PREFIX + "/five-year-summary.json", (json.dumps(summary, ensure_ascii=False, indent=2) + "\n").encode("utf-8")

def attributes_bytes(repo: Path) -> tuple[bytes, bytes]:
    current = (repo / ".gitattributes").read_bytes()
    text = current.decode("utf-8-sig")
    if RAW_MARKER in text:
        if RAW_BLOCK.replace("\n", "") not in text.replace("\r", "").replace("\n", ""):
            fail("Existing raw-byte policy block differs; do not overwrite it automatically.")
        return current, current
    ending = b"\r\n" if b"\r\n" in current else b"\n"
    extra = RAW_BLOCK.replace("\n", ending.decode("ascii")).encode("utf-8") + ending
    return current, current + (b"" if current.endswith((b"\n", b"\r")) else ending) + ending + extra

def attr_map(repo: Path, paths: list[str]):
    if not paths:
        return {}
    raw = git(repo, "check-attr", "-z", "--stdin", "text", "eol", "filter",
              data=b"\0".join(p.encode("utf-8") for p in paths) + b"\0").stdout.split(b"\0")
    result = {}
    for i in range(0, len(raw) - 2, 3):
        p, key, value = [v.decode("utf-8", "replace") for v in raw[i:i + 3]]
        result.setdefault(p, {})[key] = value
    return result

def selected_asset_scope(relative: str) -> bool:
    p = Path(relative)
    if relative.startswith("Assets/_UDT3/Scripts/"):
        return p.suffix.lower() in {".cs", ".meta"}
    if relative.startswith("Assets/_UDT3/Resources/") and (p.suffix.lower() == ".json" or relative.lower().endswith(".json.meta")):
        return True
    return relative.startswith(("Assets/_UDT3/Data/System/", "Assets/_UDT3/Data/CoreEvents/", "Assets/_UDT3/Resources/CoreEvents/")) and (p.suffix.lower() == ".asset" or relative.lower().endswith(".asset.meta"))

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--source", type=Path, default=PRODUCTION)
    parser.add_argument("--repo", type=Path, default=PRIVATE_REPO)
    parser.add_argument("--review", type=Path)
    parser.add_argument("--out", type=Path)
    parser.add_argument("--apply", action="store_true", help="Copy reviewed files only; no add/commit/push/delete")
    args = parser.parse_args()
    source, repo = args.source.resolve(), args.repo.resolve()
    review = (args.review or source.parent / "Review" / REVIEW_NAME).resolve()
    out = (args.out or source / "Tools" / TOOLS_NAME / "GitSyncPlan").resolve()
    if repo == source or out.is_relative_to(repo) or source.is_relative_to(repo) or repo.is_relative_to(source):
        fail("Source/repo/report roots must be separate; no report is written inside Git.")
    if not (source / "Assets/_UDT3/Scripts/State/RunState.cs").is_file() or not (source / "Tools" / TOOLS_NAME).is_dir() or not review.is_dir():
        fail("The explicit production/review roots do not contain the expected project.")
    check_repo(repo)
    selected = scan_production(source)
    selected.update(scan_review(review))
    blobs = {relative: path.read_bytes() for relative, path in selected.items()}
    origins = {relative: str(path) for relative, path in selected.items()}
    model = condensed_models(review)
    if model:
        blobs[model[0]] = model[1]
        origins[model[0]] = "derived:five-year-models.json (literal source hash recorded inside)"
    before_attrs, after_attrs = attributes_bytes(repo)
    if after_attrs != before_attrs:
        blobs[".gitattributes"] = after_attrs
        origins[".gitattributes"] = "generated:append-only narrow raw JSON byte policy"
    attrs = attr_map(repo, list(blobs))
    autocrlf_result = git(repo, "config", "--get", "core.autocrlf", check=False)
    autocrlf = autocrlf_result.stdout.decode("ascii", "replace").strip().lower()
    tracked = set(git(repo, "ls-tree", "-r", "--name-only", "HEAD").stdout.decode("utf-8", "replace").splitlines())
    missing = sorted(p for p in tracked if selected_asset_scope(p) and not (source / p).is_file())
    rows = []
    for relative in sorted(blobs):
        dest = inside(repo / relative, repo)
        data = blobs[relative]
        previous = dest.read_bytes() if dest.is_file() else None
        if previous == data:
            continue
        rule = attrs.get(relative, {})
        raw_json = relative.endswith(".json") and relative.startswith(("Assets/_UDT3/Resources/", "Tools/" + TOOLS_NAME + "/", DOC_PREFIX + "/"))
        normalize = not raw_json and (rule.get("text") in {"set", "auto"} or rule.get("eol") in {"lf", "crlf"} or
                    rule.get("text") != "unset" and autocrlf in {"true", "input"}) and b"\0" not in data
        cleaned = data.replace(b"\r\n", b"\n") if normalize else data
        rows.append({"path": relative, "operation": "M" if relative in tracked else "A", "source": origins[relative],
                     "bytes": len(data), "source_sha256": sha(data), "previous_worktree_sha256": sha(previous) if previous is not None else None,
                     "raw_json_bytes_pinned": raw_json, "git_text_normalization_changes_bytes": cleaned != data,
                     "estimated_git_blob_sha1": blob_sha(cleaned), "existing_attributes": rule})
    out.mkdir(parents=True, exist_ok=True)
    manifest = {"schemaVersion": 1, "createdUtc": datetime.now(timezone.utc).isoformat(), "mode": "apply" if args.apply else "plan-only",
                "baselineHead": BASELINE, "branch": BRANCH, "repo": str(repo), "source": str(source), "review": str(review),
                "gitCoreAutocrlf": autocrlf or "unset", "literalCopyPolicy": "Exact bytes and SHA256; no JSON reformat or newline conversion.",
                "gitLineEndingPolicy": "Pinned Resources/evidence JSON -text. Existing C#/Unity-meta text policy retained; worktree byte SHA and Git-normalized blob are distinguished.",
                "gitattributesPreviousSha256": sha(before_attrs), "gitattributesProposedSha256": sha(after_attrs),
                "missingTrackedSourcesNoDeletion": missing, "copyCount": len(rows), "copyBytes": sum(r["bytes"] for r in rows),
                "excluded": ["Owner/default/player saved states", "whole synthetic RunState fixtures", "browser/profile/credentials", "Unity logs/binaries/DLL/rsp", "raster/audio/build outputs", "backup/before/Executed duplicates", "per-activity huge model traces"],
                "copied": rows, "repoWritten": False, "indexChanged": False, "committed": False, "pushed": False}
    manifest_path = out / "sync-manifest.json"
    (out / "copy-list.txt").write_text("\n".join(r["operation"] + " " + r["path"] + " | " + str(r["bytes"]) + " bytes | " + r["source_sha256"] for r in rows) + "\n", encoding="utf-8")
    (out / "gitattributes.proposed.txt").write_bytes(after_attrs)
    manifest_path.write_text(json.dumps(manifest, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    if not args.apply:
        print(json.dumps({"mode": "PLAN_ONLY", "copies": len(rows), "bytes": manifest["copyBytes"], "missing_sources": len(missing), "manifest": str(manifest_path)}, ensure_ascii=False))
        return 0
    if missing:
        fail("Tracked source removals require separate root review; this script never deletes files: " + repr(missing[:12]))
    # Recheck immediately before the first write. No other repo changes may be overwritten.
    check_repo(repo)
    if model:
        expected_model_hash = json.loads(model[1])["source_sha256"]
        if sha((review / "five-year-models.json").read_bytes()) != expected_model_hash:
            fail("The five-year source report changed after summary derivation.")
    for row in rows:
        relative = row["path"]
        if relative in selected and sha(selected[relative].read_bytes()) != row["source_sha256"]:
            fail("Production source changed since the plan was assembled: " + relative)
        target = inside(repo / relative, repo)
        if target.exists() and not target.is_file():
            fail("Destination is not an ordinary file: " + relative)
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_bytes(blobs[relative])
        if sha(target.read_bytes()) != row["source_sha256"]:
            fail("Literal byte copy verification failed: " + relative)
    manifest["repoWritten"] = True
    status = git(repo, "status", "--short").stdout.decode("utf-8", "replace")
    checked = git(repo, "-c", "core.whitespace=blank-at-eol,blank-at-eof,space-before-tab,cr-at-eol", "diff", "--check", check=False)
    manifest["diffCheckExit"] = checked.returncode
    manifest["diffCheck"] = checked.stdout.decode("utf-8", "replace") + checked.stderr.decode("utf-8", "replace")
    manifest_path.write_text(json.dumps(manifest, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    (out / "git-status-after.txt").write_text(status, encoding="utf-8")
    (out / "diff-check.txt").write_text(manifest["diffCheck"] or "PASS\n", encoding="utf-8")
    print(json.dumps({"mode": "COPIED_NO_COMMIT", "copies": len(rows), "bytes": manifest["copyBytes"],
                      "diff_check": checked.returncode, "manifest": str(manifest_path)}, ensure_ascii=False))
    return 0 if checked.returncode == 0 else 2

if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except (RuntimeError, OSError, ValueError, subprocess.CalledProcessError) as error:
        print("PREPOLISH_SYNC_REFUSED: " + str(error), file=sys.stderr)
        raise SystemExit(1)
