"""Prepare a latest-C01 memory-load packet; never writes Unity assets or saves.

The payload is CoreEventDefinition's serialized-field object, with no wrapper or
Unity m_* identity. Narrative is deliberately pending until the root's reviewed
dialogue packet is supplied. Content revision 2 is a technical candidate, not a
new Owner-approved save migration or an assertion of live-import acceptance.
"""

from __future__ import annotations

import argparse
from collections import Counter
from copy import deepcopy
import hashlib
import json
from pathlib import Path
from typing import Any

import yaml


PROJECT_ROOT = Path(__file__).resolve().parents[2]
TASK_ROOT = Path(__file__).resolve().parent
BASE_REL = "Assets/_UDT3/Data/CoreEvents/C01_Test.asset"
WIRING_REL = "Tools/CoreCanonStaging_20261006/exact-wiring-review.json"
ADOPTION_REL = "Tools/CoreC01Phase7_20261006/adoption29.json"
LEDGER_REL = "Tools/CoreC01Phase7_20261006/canon-source-ledger.json"
OWNER_REL = "Tools/CoreC01Phase7_20261006/OWNER-ID-ADOPTION.md"
CANDIDATE_REL = "Tools/CoreC01Phase7_20261006/c01-phase7-candidate.json"
MANIFEST_REL = "Tools/CoreC01Phase7_20261006/candidate-manifest.json"

FIELDS = (
    "eventId", "coreOrder", "displayName", "contentSchemaVersion",
    "contentVersion", "locationId", "openingNodeId", "nodes",
    "responsibilityChoiceSets", "styleChoiceSets", "statGates",
    "resultOperations", "dialoguePresentationBlocks", "presentationTexts",
    "completionPayloads",
)
LEGACY_STYLE_IDS = {
    "SET_C01_A_STYLE_JP", "CHO_C01_A_STYLE_J", "CHO_C01_A_STYLE_P",
    "OP_C01_A_STYLE_J", "OP_C01_A_STYLE_P", "SET_C01_B_STYLE_SN",
    "CHO_C01_B_STYLE_S", "CHO_C01_B_STYLE_N", "OP_C01_B_STYLE_S",
    "OP_C01_B_STYLE_N",
}
BRANCH_JOBS = {
    "A": "JOB_ARTISAN", "B": "JOB_GUARDIAN",
    "C": "JOB_TRADER", "D": "JOB_MESSENGER",
}
BRANCH_AXES = {"A": "AXIS_SN", "B": "AXIS_JP", "C": "AXIS_JP", "D": "AXIS_TF"}
BRANCH_SIDES = {"A": ("STYLE_S", "STYLE_N"), "B": ("STYLE_J", "STYLE_P"),
                "C": ("STYLE_J", "STYLE_P"), "D": ("STYLE_T", "STYLE_F")}
BRANCH_NAMES = {"A": "장인", "B": "수호자", "C": "상인", "D": "전령"}


def sha256(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()


def load_json(path: Path) -> Any:
    return json.loads(path.read_text(encoding="utf-8"))


def stable_id(value: str) -> dict[str, str]:
    return {"value": value}


def get_id(obj: dict[str, Any], field: str) -> str:
    return (obj.get(field) or {}).get("value") or ""


def normalize_values(obj: Any) -> Any:
    if isinstance(obj, list):
        return [normalize_values(x) for x in obj]
    if isinstance(obj, dict):
        return {k: "" if k == "value" and v is None else normalize_values(v)
                for k, v in obj.items()}
    return obj


def normalize_unity_bool(value: Any, field: str) -> bool:
    # Unity YAML stores serialized bools as 0/1. JsonUtility receives actual
    # JSON booleans; numeric acceptance must not be assumed.
    if isinstance(value, bool):
        return value
    if type(value) is int and value in (0, 1):
        return bool(value)
    raise ValueError("Unexpected serialized bool value for " + field)


def collect_strings(obj: Any) -> set[str]:
    if isinstance(obj, str):
        return {obj}
    if isinstance(obj, list):
        return set().union(*(collect_strings(x) for x in obj)) if obj else set()
    if isinstance(obj, dict):
        return set().union(*(collect_strings(x) for x in obj.values())) if obj else set()
    return set()


def rel_or_absolute(path: Path) -> str:
    try:
        return path.resolve().relative_to(PROJECT_ROOT).as_posix()
    except ValueError:
        return path.resolve().as_posix()


def load_base() -> tuple[dict[str, Any], bytes]:
    raw = (PROJECT_ROOT / BASE_REL).read_bytes()
    # Unity's header/tag names are not part of CoreEventDefinition data.
    text = "\n".join(line for line in raw.decode("utf-8").splitlines()
                     if not line.startswith("%") and not line.startswith("--- !u!"))
    obj = yaml.safe_load(text)["MonoBehaviour"]
    unexpected = set(obj) - set(FIELDS) - {k for k in obj if k.startswith("m_")}
    if unexpected:
        raise ValueError("Unreviewed base fields: " + ", ".join(sorted(unexpected)))
    packet = {k: deepcopy(obj[k]) for k in FIELDS if k in obj}
    packet = normalize_values(packet)
    for index, gate in enumerate(packet.get("statGates", [])):
        gate["displayWhenLocked"] = normalize_unity_bool(
            gate["displayWhenLocked"], f"statGates[{index}].displayWhenLocked")
    return packet, raw


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--dialogue-packet", type=Path,
                        help="Root-reviewed JSON list or object.dialoguePresentationBlocks.")
    args = parser.parse_args()
    candidate, base_raw = load_base()
    original = deepcopy(candidate)
    wiring = load_json(PROJECT_ROOT / WIRING_REL)
    adoption = load_json(PROJECT_ROOT / ADOPTION_REL)
    ledger = load_json(PROJECT_ROOT / LEDGER_REL)
    adopted = {r["id"]: r for r in adoption["entries"]}
    registered = {e["id"]: e for e in ledger["entries"]}
    if len(adopted) != 29 or adoption["status"] != "OwnerApprovedCurrent":
        raise ValueError("Expected the exact Owner-adopted 29-ID addendum.")
    rows = {r["jobDisplay"]: r for r in wiring["rows"] if r["eventId"] == "EV_CORE_C01"}
    base_source = next(a for a in wiring["localAssets"] if a["path"] == BASE_REL)
    if sha256(base_raw) != base_source["sha256"]:
        raise ValueError("Legacy production asset differs from the reviewed base SHA.")
    candidate["contentSchemaVersion"] = 2
    candidate["contentVersion"] = 2
    c01_source = next(s for s in wiring["sources"]
                      if s.get("id") == "3da5072731a781d6ad5aef8e67adba5b")
    location = "LOC_OUTER_WATERWAY_CROSSING"
    if "- locationId: " + location not in c01_source["content"]:
        raise ValueError("C01's already-LOCKED event Location source is missing.")
    if registered.get(location, {}).get("status") != "ApprovedExisting":
        raise ValueError("C01 Location has no registered approval.")
    candidate["locationId"] = stable_id(location)

    responsibility = candidate["responsibilityChoiceSets"]
    if len(responsibility) != 1 or len(responsibility[0]["options"]) != 4:
        raise ValueError("Expected the existing four-slot C01 responsibility set.")
    options = {o["branchId"]: o for o in responsibility[0]["options"]}
    for branch, job in BRANCH_JOBS.items():
        if get_id(options[branch], "jobId") != job:
            raise ValueError("Branch Job identity changed: " + branch)
    responsibility[0]["options"] = [options[x] for x in ("B", "A", "C", "D")]

    nodes = {get_id(n, "nodeId"): n for n in candidate["nodes"]}
    sets = {s["branchId"]: s for s in candidate["styleChoiceSets"]}
    if len(nodes) != 31 or len(sets) != 4:
        raise ValueError("Expected unchanged 31-node/four-Style-set C01 topology.")

    def approved_choice(branch: str, side: str) -> dict[str, Any]:
        matches = [r for r in adopted.values() if r["kind"] == "Choice"
                   and r["payload"].get("eventId") == "EV_CORE_C01"
                   and r["payload"].get("branchId") == branch
                   and r["payload"].get("sideId") == side]
        if len(matches) != 1:
            raise ValueError("No unique approved exact Choice: " + branch + "/" + side)
        return matches[0]

    def approved_operation(choice_id: str) -> dict[str, Any]:
        matches = [r for r in adopted.values() if r["kind"] == "ResultOperation"
                   and r["payload"].get("sourceEventId") == "EV_CORE_C01"
                   and r["payload"].get("sourceChoiceId") == choice_id]
        if len(matches) != 1:
            raise ValueError("No unique approved exact Operation: " + choice_id)
        return matches[0]

    text_map = {get_id(t, "sourceId"): t["text"] for t in candidate["presentationTexts"]
                if get_id(t, "sourceId") not in LEGACY_STYLE_IDS}
    text_provenance = []
    operation_replacements = {}
    for branch, side_pair in BRANCH_SIDES.items():
        row = rows[BRANCH_NAMES[branch]]
        target = row["target"]
        choice = options[branch]
        resp_id = get_id(choice, "choiceId")
        if target["responsibilityChoiceId"]["value"] != resp_id:
            raise ValueError("Responsibility exact source mismatch: " + branch)
        text_map[resp_id] = target["responsibilityText"]["value"]
        text_provenance.append({"sourceId": resp_id, "wiringLocator":
                                f"C01 {BRANCH_NAMES[branch]}.target.responsibilityText.value"})
        style_set = sets[branch]
        new_set_records = [r for r in adopted.values() if r["kind"] == "ChoiceSet"
                           and r["payload"].get("eventId") == "EV_CORE_C01"
                           and r["payload"].get("branchId") == branch]
        if branch in ("A", "B"):
            if len(new_set_records) != 1:
                raise ValueError("Missing newly adopted latest exact Set: " + branch)
            set_id = new_set_records[0]["id"]
        else:
            set_id = get_id(style_set, "choiceSetId")
            if set_id != target["styleChoiceSetId"]["value"]:
                raise ValueError("Retained C/D Set disagrees with approved source.")
        style_set["choiceSetId"] = stable_id(set_id)
        style_set["axis"] = stable_id(BRANCH_AXES[branch])
        # Already-LOCKED C01 reference fitness; not a new guessed tuning value.
        if style_set["fitness"] != 3 or "- fitness: 3" not in c01_source["content"]:
            raise ValueError("Missing original LOCKED fitness=3 source.")
        nodes["N_C01_" + branch + "_STYLE"]["choiceSetId"] = stable_id(set_id)
        for i, (field, side) in enumerate(zip(("optionLeft", "optionRight"), side_pair)):
            option = style_set[field]
            old_choice = get_id(option, "choiceId")
            new_choice = approved_choice(branch, side)
            if new_choice["payload"]["displayText"] != target["methods"][i]["text"]["value"]:
                raise ValueError("Method wording differs between Owner adoption and wiring.")
            option["choiceId"] = stable_id(new_choice["id"])
            option["styleSide"] = stable_id(side)
            # NextNodeId, description-key policy, and Branch identity remain unchanged.
            text_map[new_choice["id"]] = target["methods"][i]["text"]["value"]
            text_provenance.append({"sourceId": new_choice["id"], "wiringLocator":
                                    f"C01 {BRANCH_NAMES[branch]}.target.methods[{i}].text.value"})
            operation_replacements[old_choice] = approved_operation(new_choice["id"])

    for operation in candidate["resultOperations"]:
        if get_id(operation, "type") != "ADD_STYLE_OBSERVATION":
            continue
        old_choice = get_id(operation, "sourceChoiceId")
        if old_choice not in operation_replacements:
            raise ValueError("Unmapped Style consumer: " + old_choice)
        adopted_op = operation_replacements[old_choice]
        payload = adopted_op["payload"]
        operation["operationId"] = stable_id(adopted_op["id"])
        operation["type"] = stable_id(payload["type"])
        operation["key"] = stable_id(payload["key"])
        operation["value"] = payload["value"]
        operation["sourceEventId"] = stable_id(payload["sourceEventId"])
        operation["sourceChoiceId"] = stable_id(payload["sourceChoiceId"])

    gate_by_id = {get_id(g, "gateId"): g for g in candidate["statGates"]}
    alternative_bindings = []
    for branch, row in ((b, rows[n]) for b, n in BRANCH_NAMES.items()):
        for field in ("basicStat", "deepStat"):
            depth = row["target"][field]["value"]
            if depth is None:
                continue
            gate = gate_by_id[depth["gateId"]]
            if get_id(gate, "statId") != depth["statId"] or gate["requiredValue"] != depth["requiredValue"]:
                raise ValueError("Approved Stat threshold changed: " + depth["gateId"])
            text_map[depth["gateId"]] = depth["actionText"]
            alt_source_id = get_id(gate, "lockedNextNodeId")
            if not alt_source_id or alt_source_id not in nodes:
                raise ValueError("Alternative has no existing exact destination Node.")
            text_map[alt_source_id] = depth["alternativeText"]
            text_provenance.extend([
                {"sourceId": depth["gateId"], "wiringLocator": f"C01 {row['jobDisplay']}.target.{field}.value.actionText"},
                {"sourceId": alt_source_id, "wiringLocator": f"C01 {row['jobDisplay']}.target.{field}.value.alternativeText"},
            ])
            alternative_bindings.append({"gateId": depth["gateId"], "existingTextSourceNodeId": alt_source_id,
                                         "text": depth["alternativeText"],
                                         "consumptionPolicy": "Candidate UI can resolve the alternative through gate.lockedNextNodeId; no new permanent Text/Choice ID is generated.",
                                         "bindingStatus": "TECHNICAL_CANDIDATE_NOT_EXTRA_ID_APPROVAL"})
    candidate["presentationTexts"] = [{"sourceId": stable_id(id_), "text": text}
                                      for id_, text in text_map.items()]

    legacy_dialogue_count = len(candidate["dialoguePresentationBlocks"])
    candidate["dialoguePresentationBlocks"] = []
    blockers = ["LEGACY_PRESENTATION_PENDING_ROOT_APPROVED_MANUSCRIPT_MERGE",
                "C01_METHOD_BASIC_DEEP_RESULT_SEMANTIC_AND_RENDER_REVIEW_REQUIRED",
                "C01_14_PATHS_7_RESULTS_RESUME_EXACTLY_ONCE_ACCEPTANCE_PENDING",
                "LIVE_CATALOG_AND_SAVE_MEANING_MIGRATION_NOT_ACCEPTED"]
    source_paths = [PROJECT_ROOT / WIRING_REL, PROJECT_ROOT / ADOPTION_REL,
                    PROJECT_ROOT / LEDGER_REL, PROJECT_ROOT / OWNER_REL,
                    Path(__file__).resolve()]
    phase7_source = next(s for s in wiring["sources"] if s.get("path") and "Phase7" in s.get("title", ""))
    full_choice_path = Path(phase7_source["path"])
    if sha256(full_choice_path.read_bytes()) != phase7_source["sha256"]:
        raise ValueError("Phase7 final-choice original differs from the reviewed SHA.")
    source_paths.append(full_choice_path)
    if args.dialogue_packet:
        packet_path = args.dialogue_packet
        if not packet_path.is_absolute():
            packet_path = PROJECT_ROOT / packet_path
        narrative = load_json(packet_path)
        blocks = narrative if isinstance(narrative, list) else narrative.get("dialoguePresentationBlocks")
        if not isinstance(blocks, list) or not blocks:
            raise ValueError("Root dialogue packet must provide a nonempty exact block list.")
        candidate["dialoguePresentationBlocks"] = normalize_values(deepcopy(blocks))
        source_paths.append(packet_path)
        blockers[0] = "ROOT_NARRATIVE_PACKET_SUPPLIED_SOURCE_RENDER_AND_SEMANTIC_ACCEPTANCE_PENDING"
    candidate = normalize_values(candidate)

    if set(candidate) != set(FIELDS):
        raise ValueError("Candidate top-level serialized-field whitelist is incomplete.")
    remaining = collect_strings(candidate) & LEGACY_STYLE_IDS
    if remaining:
        raise ValueError("Legacy AJP/BSN strings remain in active candidate: " + ", ".join(sorted(remaining)))
    # The topology/depth/completion contract must not change while mapping styles.
    for field in ("statGates", "completionPayloads"):
        if candidate[field] != original[field]:
            raise ValueError("Unreviewed graph/depth/completion mutation: " + field)
    if [get_id(n, "nodeId") for n in candidate["nodes"]] != [get_id(n, "nodeId") for n in original["nodes"]]:
        raise ValueError("C01 node identity/order changed.")
    for before, after in zip(original["nodes"], candidate["nodes"]):
        delta = {k for k in before if before[k] != after[k]}
        if delta and (get_id(before, "nodeId") not in ("N_C01_A_STYLE", "N_C01_B_STYLE") or delta != {"choiceSetId"}):
            raise ValueError("Unexpected node graph mutation: " + get_id(before, "nodeId"))
    counts = {field: len(candidate[field]) for field in FIELDS if isinstance(candidate[field], list)}
    if counts["nodes"] != 31 or counts["statGates"] != 3 or counts["resultOperations"] != 14 or counts["completionPayloads"] != 7:
        raise ValueError("Expected existing C01 31/3/14/7 structure.")
    raw = (json.dumps(candidate, ensure_ascii=False, indent=2) + "\n").encode("utf-8")
    (PROJECT_ROOT / CANDIDATE_REL).write_bytes(raw)
    sources = [{"path": rel_or_absolute(p), "sha256": sha256(p.read_bytes())} for p in source_paths]
    manifest = {
        "scope": "LATEST_C01_CANDIDATE",
        "candidatePath": CANDIDATE_REL,
        "candidateSha256": sha256(raw),
        "baseAssetPath": BASE_REL,
        "baseAssetSha256": sha256(base_raw),
        "sources": sources,
        "liveImportAccepted": False,
        "blockingGaps": blockers,
        "payloadSha256": sha256(raw),
        "legacyBaseSha256": sha256(base_raw),
        "approval29Sha256": sha256((PROJECT_ROOT / ADOPTION_REL).read_bytes()),
        "preparationStatus": "OWNER_EXACT_IDS_ADOPTED_NARRATIVE_AND_RUNTIME_ACCEPTANCE_PENDING",
        "contentRevisionPolicy": "contentSchemaVersion2/contentVersion2 are technical candidate metadata; no latest-content version LOCK or Save migration is asserted.",
        "candidateCounts": counts,
        "responsibilityDisplayOrder": ["B", "A", "C", "D"],
        "stableBranchJobs": BRANCH_JOBS,
        "branchAxes": BRANCH_AXES,
        "textProvenance": text_provenance,
        "alternativeTextBindings": alternative_bindings,
        "legacyPresentation": {"status": "PRESERVED_IN_ORIGINAL_BASE_NOT_COPIED_AS_LATEST",
                               "baseAssetPath": BASE_REL, "baseAssetSha256": sha256(base_raw),
                               "originalBlockCount": legacy_dialogue_count},
        "policy": {"mFieldsExcluded": True, "nullStableValuesNormalized": True,
                   "originalAssetModified": False, "ownerSaveReadOrWrite": False,
                   "runtimeRegistryChanged": False, "unityRunByThisTool": False,
                   "dialoguePacketApplied": bool(args.dialogue_packet)},
    }
    (PROJECT_ROOT / MANIFEST_REL).write_text(json.dumps(manifest, ensure_ascii=False, indent=2) + "\n",
                                            encoding="utf-8", newline="\n")
    if (PROJECT_ROOT / BASE_REL).read_bytes() != base_raw:
        raise ValueError("Production base changed during packet generation.")
    print(json.dumps({"candidatePath": CANDIDATE_REL, "candidateSha256": sha256(raw),
                      "manifestPath": MANIFEST_REL, "counts": counts,
                      "displayOrder": ["B", "A", "C", "D"],
                      "legacyStyleOccurrences": 0, "liveImportAccepted": False,
                      "blockingGaps": blockers}, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
