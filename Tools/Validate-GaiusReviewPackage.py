"""Check the pending ID proposal and source index without importing game content."""
from pathlib import Path
from collections import Counter
import hashlib
import json
import re
import sys

sys.stdout.reconfigure(encoding="utf-8")

ROOT = Path(__file__).resolve().parent.parent
TOOLS = ROOT / "Tools"


def read_json(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def check():
    proposal_path = TOOLS / "GAIUS-ALL-ID-CANDIDATE.json"
    proposal = read_json(proposal_path)
    assert proposal["status"] == "CANDIDATE_OWNER_APPROVAL_REQUIRED"
    entries = proposal["entries"]
    ids = [entry["id"] for entry in entries]
    assert len(ids) == len(set(ids)), "Duplicate proposed IDs"
    kinds = Counter(entry["kind"] for entry in entries)
    assert kinds == {"DialogueScene": 42, "DialogueNode": 198, "DialogueChoice": 72}, kinds
    assert proposal["counts"] == {"newScenes": 42, "newNodes": 198, "newChoices": 72, "total": 312}
    for entry in entries:
        prefix = {"DialogueScene": "DLG_", "DialogueNode": "N_", "DialogueChoice": "CH_"}[entry["kind"]]
        assert entry["id"].startswith(prefix + "COACHMAN_")
        assert re.fullmatch(r"[A-Z][A-Z0-9_]+", entry["id"])
        source = ROOT / entry["sourceFile"]
        assert source.is_relative_to(TOOLS / "GaiusApprovedSources") and source.is_file()
        assert entry["sourceSection"].strip() and entry["purpose"].strip()

    # Exact token matching: an existing shorter ID is not a collision with an
    # extension of its name, and all Unity content stays outside this proposal.
    existing = set()
    for path in (ROOT / "Assets" / "_UDT3").rglob("*"):
        if path.suffix.lower() in {".cs", ".json", ".asset", ".unity"}:
            existing.update(re.findall(r"\b(?:DLG|N|CH)_COACHMAN_[A-Z0-9_]+\b", path.read_text(encoding="utf-8-sig")))
    assert not set(ids) & existing, sorted(set(ids) & existing)

    index = read_json(TOOLS / "GAIUS-ALL-SOURCE-INDEX.json")
    row_count = 0
    for document in index["documents"]:
        path = TOOLS / document["sourceFile"]
        assert digest(path) == document["sha256"]
        lines = path.read_text(encoding="utf-8-sig").splitlines()
        assert len(lines) == document["lineCount"]
        for section in document["sections"]:
            assert lines[section["sourceLine"] - 1] == section["heading"]
            assert "\n".join(lines[section["sourceLine"] - 1:section["sourceEndLine"]]) == section["sourceText"]
            for row in section["tableRows"]:
                assert lines[row["sourceLine"] - 1] == row["sourceText"]
                row_count += 1
    assert len(index["documents"]) == 8

    baseline_path = Path("D:/CodexData/temp/UDT3-GAIUS-ALL-REVIEW-20261002/production-before.json")
    baseline = read_json(baseline_path)
    for entry in baseline:
        assert digest(Path(entry["path"])) == entry["sha256"].lower(), entry["path"]
    result = {
        "status": "PASS_REVIEW_ARTIFACTS_ONLY",
        "proposalStatus": proposal["status"],
        "proposalSha256": digest(proposal_path),
        "sourceFilesVerified": 8,
        "sourceTableRowsVerifiedIncludingHeadersAndNotes": row_count,
        "proposedIds": len(ids),
        "proposedIdsByKind": dict(kinds),
        "duplicateIds": 0,
        "existingUnityIdCollisions": 0,
        "unchangedProductionFiles": len(baseline),
        "unityRuntimeTestRun": False,
        "notice": "ID・원문 검토 자료의 정적 검사이며 대사 그래프 실행, 저장 이관, Unity Play 또는 출시 검증을 대신하지 않습니다.",
    }
    (TOOLS / "GAIUS-ALL-REVIEW-VALIDATION.json").write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(result, ensure_ascii=False))


if __name__ == "__main__":
    check()
