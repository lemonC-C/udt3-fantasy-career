import hashlib
import json
from pathlib import Path
import re


def main():
    workspace = Path(__file__).resolve().parents[3]
    basis = workspace / "Tools/RelationshipNotionAudit_20261010"
    output = Path(__file__).resolve().parent
    data = json.loads((basis / "NpcSources/npc-relationship-findings.json").read_text(encoding="utf-8-sig"))
    events = json.loads((basis / "NpcSources/trust-events.json").read_text(encoding="utf-8-sig"))
    checks = []
    for event in events:
        lines = event["fullText"].splitlines()
        stage = re.search(r"Stage\s*(2|3)", "\n".join(lines[:10]))
        expected = "2" if event["eventId"].endswith("EV1") else "3"
        checks.append({
            "eventId": event["eventId"], "title": event["title"],
            "stage": stage.group(1) if stage else None,
            "expectedStage": expected, "matches": bool(stage and stage.group(1) == expected),
            "sourceParts": event["sourceParts"], "introAndConditions": lines[:16],
            "completionAndGuards": lines[-22:],
            "fullCachedSource": str(basis / "NpcSources/trust-events.json"),
            "fullTextSha256": hashlib.sha256(event["fullText"].encode("utf-8")).hexdigest(),
        })
    assert len(checks) == 26 and all(item["matches"] for item in checks)
    assert len(data["npcs"]) == 13
    source_files = [basis / "SystemSources" / name for name in [
        "relation_locked.md", "activity_modes.md", "mode_mapping.md",
        "first_trust_review.md", "integrated_13_4.md",
    ]]
    source_files.append(basis / "NpcSources/source-14-full-text.txt")
    patterns = [
        r"Stage 1\s*→\s*2", r"Stage 2\s*→\s*3", r"플레이어가 관리하는 관계 축",
        r"별도 세 번째", r"교관.*처음부터", r"일하기.*상시 대상", r"서기관.*Stage 1",
        r"첫 촌장.*Familiarity", r"최초 신뢰.*미정", r"새로운 최초 신뢰",
        r"첫 Trust.*Stage 2", r"Narrative Load Budget", r"반달 최대 1개", r"No Event",
        r"C01.*C02.*완료", r"Eligible ≠ Triggered",
    ]
    manifest, excerpts = [], []
    for file in source_files:
        text = file.read_text(encoding="utf-8-sig")
        lines = text.splitlines()
        indexes = [i for i, line in enumerate(lines) if any(re.search(p, line) for p in patterns)]
        contexts = [{
            "matchedLine": i + 1,
            "context": [{"line": j + 1, "text": lines[j]} for j in range(max(0, i-2), min(len(lines), i+4))],
        } for i in indexes]
        link = re.search(r"https://app\.notion\.com/p/[a-z0-9]+", text)
        source_url = link.group(0) if link else data["commonPatchUrl"]
        manifest.append({
            "cachedSource": str(file), "sha256": hashlib.sha256(file.read_bytes()).hexdigest(),
            "characters": len(text), "sourceUrl": source_url, "matchedContexts": len(contexts),
        })
        excerpts.append({"file": str(file), "sourceUrl": source_url, "contexts": contexts})
    for file in sorted((basis / "NpcSources").glob("source-??-full-text.txt")):
        manifest.append({
            "cachedSource": str(file), "sha256": hashlib.sha256(file.read_bytes()).hexdigest(),
            "characters": len(file.read_text(encoding="utf-8-sig")),
        })
    code_files = [workspace / relative for relative in [
        "Assets/_UDT3/Scripts/State/NPCRelationState.cs",
        "Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.Home.cs",
        "Assets/_UDT3/Scripts/Runtime/ActivityAccessEvaluator.cs",
    ]]
    code_contexts = []
    code_patterns = [r"trustEvidenceIds", r"private int stage", r"Familiarity alone never",
                     r"TrustEvidenceIds.*Count", r"Presentation only", r"star<5", r"trust>5",
                     r"Stage >= card.RequiredRelationStage", r"HasValidTrustEvidence", r"SetStageForDebug"]
    for file in code_files:
        code = file.read_text(encoding="utf-8-sig")
        lines = code.splitlines()
        matching = [i for i, line in enumerate(lines) if any(re.search(pattern, line) for pattern in code_patterns)]
        code_contexts.append({
            "file": str(file), "sha256": hashlib.sha256(file.read_bytes()).hexdigest(),
            "contexts": [{"matchedLine": i+1, "context": [
                {"line": j+1, "text": lines[j]} for j in range(max(0,i-2), min(len(lines),i+4))
            ]} for i in matching],
        })
    report = {
        "reviewDate": "2026-10-11", "status": "READ_ONLY_DESIGN_REVIEW_NO_CANON_CHANGE",
        "freshFetchToday": False, "originalAuditDate": "2026-10-10", "scopeCounts": data["counts"],
        "personalCaveat": "78 is Cameo count; Personal/Routine/Micro/Callback are separate.",
        "currentScenarioFirstTrustExceptionCount": 0,
        "eventStageChecks": checks, "sourceManifest": manifest, "sourceContextExcerpts": excerpts,
        "readOnlyCodeComparison": code_contexts,
        "codeObservation": "Stage and Evidence are stored separately. Current five-star plus overflow display does not compute Stage or cap Trust. Stage2+ learning checks existing Stage and valid Evidence. No natural growth Unity execution was performed for this review.",
        "lockedPrinciples": [
            "Familiarity and Trust are two player-facing axes; Stage/Evidence/Memory are internal.",
            "Stage1->2 needs enough Familiarity and at least one accepted TrustEvidence.",
            "Stage2->3 needs enough Familiarity and multiple evidence or personal/important promise fulfillment.",
            "All 26 known TrustEvent scripts are post-trust: EV1 Stage2; EV2 Stage3.",
            "C01/C02 completion is not sufficient for first Trust or Stage2.",
            "Normal Work gives Gold/XP/Familiarity; repetition is not automatic Trust.",
            "Instructor basic learning is available from start without Stage2.",
            "Baruch books Stage1 18G; Lydia books no relationship gate 32G.",
            "Chief onboarding has no relationship or normal visit completion settlement.",
            "Expanded budget is maximum one triggered event per halfmonth; NoEvent is possible.",
        ],
        "newDesignSuggestionsAreUnapproved": True,
        "strictPreservationLimit": "A mandatory new full-gauge threshold for each existing EV changes locked conditions. A derived display can preserve them, but exact equal-length zero resets are not guaranteed.",
        "minimumUniversalFirstTrustContracts": 13, "existingEventsToWire": 26,
        "totalDistinctRecognitionAnchorsIfStrictOneStarPerAnchor": 39,
        "newLongQuestsRequiredByEvidence": "Not proven. First contracts can reuse lower-stage activities and NPC-aware completion. Zero new dialogue for all13 is not guaranteed.",
        "preferredPreservationDesign": "B continuous Familiarity with independent trust milestones",
        "closestProposalDisplay": "A cumulative Familiarity with derived segment display, no new mandatory gate without partial reapproval",
        "recommendedPilot": "C one NPC first-link plus existing EV1/EV2 before all13 expansion",
        "conditionalExpandedBacklog": "If all13 first paths use the same one-per-halfmonth Expanded queue and are simultaneously eligible, they need13 halfmonth event slots even without competing events or NoEvent. Short explicit responsibilities within ordinary activities are a proposed alternative, not an existing guarantee.",
    }
    (output / "npc-design-evidence.json").write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    copied = {
        "reviewDate": "2026-10-11",
        "note": "Read-only copy of established source summaries. New first-trust suggestions in npc-maturity-review.md are unapproved.",
        "npcs": data["npcs"],
    }
    (output / "approved-npc-basis.json").write_text(json.dumps(copied, ensure_ascii=False, indent=2), encoding="utf-8")
    print(json.dumps({
        "verifiedEventStages": len(checks), "npcRows": len(data["npcs"]),
        "manifestFiles": len(manifest), "contextMatches": sum(len(item["contexts"]) for item in excerpts),
        "outputDirectory": str(output),
    }, ensure_ascii=False))


if __name__ == "__main__":
    main()
