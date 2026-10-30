#!/usr/bin/env python3
"""Compare already-produced v20 QA evidence with routes_expected.json.

This is an offline reader. It never contacts Unity, sends UI commands, opens the
original persistentDataPath, or writes a save. Inputs and an optional report must
resolve beneath this v20 directory. A *.save.json copy is read only when its paired
status has the exact owned project/company/product and disk SHA256 provenance.

Example (PowerShell):
  python verify_route_snapshots.py --route A_people_balanced \
    --product DemoRouteV20_visit_normal --input validation/native_ui/visit \
    --output validation/route_comparison_visit.json

Run again as more evidence arrives. UNOBSERVED and INCOMPLETE are never PASS.
MATCH means the recorded arithmetic boundary matches, not that this script proved
UI input, natural origin, rendering, full save validation, or the demo ending.
No expected values are inserted into evidence. Existing status copies are immutable.
"""
from __future__ import annotations

import argparse
from collections import Counter, defaultdict
from datetime import datetime, timezone
import hashlib
import json
from pathlib import Path
import re
import sys


ROOT = Path(__file__).resolve().parent
PROJECT = "d:/temp/udt3trustquestaudit_20261020"
COMPANY = "UDT3_AutomatedAudit"
CARD = "CARD_PROLOGUE_RETURN_DAY"
MISSING = object()


def normpath(value):
    return str(value).replace("\\", "/").rstrip("/").casefold()


def inside(value):
    p = Path(value)
    p = (ROOT / p).resolve() if not p.is_absolute() else p.resolve()
    try:
        p.relative_to(ROOT)
    except ValueError as exc:
        raise ValueError(f"Input/output must stay within {ROOT}: {p}") from exc
    return p


def sha(data):
    return hashlib.sha256(data).hexdigest()


def stable(value):
    return value.get("value") if isinstance(value, dict) else value


def check(expected, observed=MISSING):
    if observed is MISSING:
        return {"state": "UNOBSERVED", "expected": expected}
    # Python's True == 1 must not turn a malformed observed integer into a match.
    equal = type(expected) is type(observed) and expected == observed
    return {"state": "MATCH" if equal else "MISMATCH",
            "expected": expected, "observed": observed}


def mapping_check(expected, observed):
    if observed is MISSING:
        return check(expected)
    if not isinstance(observed, dict):
        return check(expected, observed)
    fields = {k: (mapping_check(v, observed.get(k, MISSING)) if isinstance(v, dict)
                  else check(v, observed.get(k, MISSING))) for k, v in expected.items()}
    return {"state": result_state(fields.values()), "fields": fields}


def result_state(checks):
    states = [x["state"] for x in checks]
    if "MISMATCH" in states:
        return "MISMATCH"
    if not states or "UNOBSERVED" in states or "INCOMPLETE" in states:
        return "INCOMPLETE"
    return "MATCH"


def decode(data):
    return json.loads(data.decode("utf-8-sig"))


def qa_status(status, product):
    problems = []
    if not isinstance(status, dict):
        return ["not a status object"]
    for key, expected in [("company", COMPANY), ("product", product)]:
        if status.get(key) != expected:
            problems.append(f"{key} does not match selected QA namespace")
    if normpath(status.get("project", "")) != PROJECT:
        problems.append("project is not the exact owned clone")
    if not re.fullmatch(r"DemoRouteV20_[A-Za-z0-9_]+", product):
        problems.append("product is outside the v20 QA prefix")
    # Validate the string only. NEVER resolve or open this original save directory.
    expected_suffix = "/" + COMPANY.casefold() + "/" + product.casefold()
    if not normpath(status.get("persistentDataPath", "")).endswith(expected_suffix):
        problems.append("persistentDataPath metadata is outside the selected namespace")
    return problems


def state_from_copy(raw):
    """Normalize observed Save23 fields, with no invented stat/affinity values."""
    player = raw.get("playerState") or {}
    life = raw.get("lifeProgress") or {}
    settlement = life.get("settlement") or {}
    has_settlement = life.get("hasSettlement") is True
    stats = {}
    duplicates = []
    if isinstance(player.get("stats"), list):
        for s in player["stats"]:
            sid = stable(s.get("statId"))
            if sid in stats:
                duplicates.append(sid)
            stats[sid] = {k: s[k] for k in ("value", "xp") if k in s}
    else:
        stats = MISSING
    relations = raw.get("relationStates") or {}
    relation_list = relations.get("npcRelations", MISSING)
    aff = MISSING
    if isinstance(relation_list, list):
        aff = {}
        for n in relation_list:
            npc = stable(n.get("npcId"))
            if npc in aff:
                duplicates.append("relation:" + str(npc))
            if "familiarity" in n:
                aff[npc] = n["familiarity"]
    memories = raw.get("memoryCards") or {}
    entries = memories.get("entries", MISSING)
    owned = [x.get("cardId") for x in entries] if isinstance(entries, list) else MISSING
    deck = memories.get("equippedCardIds", MISSING)
    deck = [x for x in deck if x] if isinstance(deck, list) else MISSING
    return {"source": "paired QA Save23 copy", "raw": raw,
            "runId": raw.get("runId", MISSING),
            "halfMonth": raw.get("halfMonthIndex", MISSING),
            "nextSlot": settlement.get("nextSlotIndex", MISSING) if has_settlement else 0,
            "hasSettlement": has_settlement, "confirmed": life.get("confirmed"),
            "activityIds": life.get("activityIds", MISSING),
            "profileId": raw.get("progressionProfileId", MISSING),
            "profileHash": raw.get("progressionDefinitionHash", MISSING),
            "stats": stats, "gold": player.get("gold", MISSING),
            "fatigue": player.get("fatigue", MISSING),
            "energyBudgetCurrent": player.get("energyBudgetCurrent", MISSING),
            "affinity": aff, "affinityCollectionComplete": isinstance(relation_list, list),
            "ownedCardIds": owned, "equippedCardIds": deck,
            "cardEntries": entries, "duplicates": duplicates,
            "settlement": settlement}


def state_from_status(status):
    # Current v20 status does not expose all of these fields. Missing stays missing.
    observed = dict(status.get("memory") or {})
    direct = status.get("routeState")
    if isinstance(direct, dict):
        observed.update(direct)
    return {"source": "recorded status only", "raw": None,
            "runId": observed.get("runId", MISSING),
            "halfMonth": observed.get("halfMonth", observed.get("halfMonthOffset", MISSING)),
            "nextSlot": observed.get("nextSlot", MISSING),
            "hasSettlement": observed.get("hasSettlement", MISSING),
            "confirmed": observed.get("confirmed", MISSING),
            "activityIds": observed.get("activityIds", MISSING),
            "profileId": observed.get("profileId", MISSING),
            "profileHash": observed.get("profileHash", MISSING),
            "stats": observed.get("stats", MISSING), "gold": observed.get("gold", MISSING),
            "fatigue": observed.get("fatigue", MISSING),
            "energyBudgetCurrent": observed.get("energyBudgetCurrent", MISSING),
            # The old scalar familiarity is Gaius-specific; NEVER map it to all NPCs.
            "affinity": observed.get("affinityByNpc", MISSING),
            "affinityCollectionComplete": observed.get("affinityCollectionComplete") is True,
            "ownedCardIds": observed.get("ownedCardIds", MISSING),
            "equippedCardIds": observed.get("equippedCardIds", MISSING),
            "cardEntries": MISSING, "duplicates": [], "settlement": None}


def copied_observation(path, status, status_digest, profile):
    copy_path = inside(path.with_name(path.stem + ".save.json"))
    detail = {"statusSha256": status_digest, "copy": None,
              "copyState": "UNOBSERVED", "copyReason": "no paired QA copy"}
    if not copy_path.exists():
        return state_from_status(status), detail
    data = copy_path.read_bytes()
    digest = sha(data)
    disk = status.get("disk") or {}
    detail.update(copy=str(copy_path), copySha256=digest)
    if disk.get("available") is not True or disk.get("valid") is not True:
        raise ValueError("paired status did not validate its owned QA disk state")
    if disk.get("source") != "owned QA disk":
        raise ValueError("paired status disk is not labelled owned QA disk")
    if not re.fullmatch(r"[0-9a-fA-F]{64}", str(disk.get("sha256", ""))):
        raise ValueError("paired status has no valid original disk SHA256")
    if digest.casefold() != disk["sha256"].casefold():
        raise ValueError("QA copy SHA256 differs from paired status original disk SHA256")
    # Check original path as metadata. Never follow it.
    original_path = normpath(disk.get("path", ""))
    namespace = normpath(status["persistentDataPath"]) + "/"
    if not original_path.startswith(namespace) or "/../" in original_path:
        raise ValueError("original disk metadata is outside the selected QA namespace")
    raw = decode(data)
    if raw.get("saveVersion") != 23:
        raise ValueError("paired raw copy is not Save23")
    if raw.get("runId") != disk.get("runId"):
        raise ValueError("paired raw runId differs from original disk status")
    for rk, sk in [("progressionProfileId", "profileId"),
                   ("progressionDefinitionHash", "profileHash")]:
        if raw.get(rk) != disk.get(sk):
            raise ValueError("paired profile metadata differs from original disk status")
    if (raw.get("progressionProfileId") != profile["id"]
            or raw.get("progressionDefinitionHash") != profile["definitionHash"]):
        raise ValueError("paired copy is not the selected Current profile contract")
    detail.update(copyState="VERIFIED_COPY", copyReason="exact SHA256 and QA metadata match")
    return state_from_copy(raw), detail


def visit_boundary(observed, status, half, slot, activity_id):
    raw = observed.get("raw")
    if raw is not None:
        routine = raw.get("routineDialogue") or {}
        active = routine.get("active") or {}
        if (routine.get("hasActive") is True and active.get("halfMonthOffset") == half
                and active.get("slotIndex") == slot and active.get("activityId") == activity_id):
            if active.get("completionCommitted") is True:
                return "COMPLETE"
            return "RECEIPT_ONLY"
        for occurrence in routine.get("completed") or []:
            if (occurrence.get("halfMonthOffset") == half and occurrence.get("slotIndex") == slot
                    and occurrence.get("activityId") == activity_id):
                return "COMPLETE"
    direct = status.get("routeState") or {}
    if direct.get("visitDialoguePending") is True:
        return "RECEIPT_ONLY"
    if direct.get("visitDialogueCompleted") is True:
        return "COMPLETE"
    # Status visibility alone is insufficient proof of dialogue completion.
    return "BOUNDARY_UNOBSERVED"


def compare(expected, observed, profile, ids, deck_count):
    aff = observed["affinity"]
    if isinstance(aff, dict) and observed["affinityCollectionComplete"]:
        # This is the actual full relation collection: absence means default0.
        aff = {k: aff.get(k, 0) for k in expected["affinity"]} | {
            k: v for k, v in aff.items() if k not in expected["affinity"] and v != 0}
    groups = {
        "profile": mapping_check({"id": profile["id"], "definitionHash": profile["definitionHash"]},
                                 {"id": observed["profileId"], "definitionHash": observed["profileHash"]}),
        "statsAndResidualXp": mapping_check(expected["stats"], observed["stats"]),
        "energy": check(expected["energyBudgetCurrent"], observed["energyBudgetCurrent"]),
        "fatigue": check(expected["fatigue"], observed["fatigue"]),
        "gold": check(expected["gold"], observed["gold"]),
        "affinityByNpc": mapping_check(expected["affinity"], aff),
        "activityIds": check(ids, observed["activityIds"]),
        "ownedCards": check(expected["ownedCardIds"], observed["ownedCardIds"]),
    }
    if isinstance(aff, dict):
        extra = {k: v for k, v in aff.items() if k not in expected["affinity"] and v != 0}
        if extra:
            groups["unexpectedNpcAffinity"] = check({}, extra)
    deck = observed["equippedCardIds"]
    if deck is MISSING:
        groups["equippedCards"] = check("0 or1 ReturnDay" if deck_count == "any" else int(deck_count))
    else:
        count_ok = len(deck) in (0, 1) if deck_count == "any" else len(deck) == int(deck_count)
        groups["equippedCards"] = {"state": "MATCH" if count_ok and all(x == CARD for x in deck) else "MISMATCH",
                                   "expectedCount": "0 or1" if deck_count == "any" else int(deck_count),
                                   "observedCount": len(deck), "observed": deck,
                                   "branchMeaning": "owned1/equipped0" if not deck else "owned1/equipped1"}
    entries = observed["cardEntries"]
    if isinstance(entries, list):
        imprint = {x.get("cardId"): x.get("imprint") for x in entries}
        groups["returnDayImprint"] = check({CARD: {"execution": 2, "insight": 2, "connection": 2}}, imprint)
    if observed["duplicates"]:
        groups["duplicateIdentities"] = check([], observed["duplicates"])
    if isinstance(observed["stats"], dict):
        extra_stats = sorted(str(s) for s in observed["stats"] if s not in expected["stats"])
        if extra_stats:
            groups["unexpectedStatIdentities"] = check([], extra_stats)
    return groups


def public(value):
    """Make accidental missing markers explicit, never numeric0."""
    if value is MISSING:
        return {"observation": "UNOBSERVED"}
    if isinstance(value, dict):
        return {str(k): public(v) for k, v in value.items()}
    if isinstance(value, list):
        return [public(v) for v in value]
    return value


def run(args):
    expected_path = inside("routes_expected.json")
    expected_bytes = expected_path.read_bytes()
    contract = decode(expected_bytes)
    route = next(r for r in contract["routes"] if r["routeId"] == args.route)
    files = set()
    for value in args.input:
        p = inside(value)
        files.update(p.rglob("*.json") if p.is_dir() else [p])
    files = sorted(inside(p) for p in files if not p.name.endswith(".save.json"))
    observations, rejected, ignored = [], [], []
    streams = defaultdict(lambda: {"points": defaultdict(list), "snapshots": []})
    for p in files:
        if p == expected_path:
            continue
        try:
            data = p.read_bytes()
            doc = decode(data)
            status = doc.get("status", doc) if isinstance(doc, dict) else None
            if not isinstance(status, dict) or not {"project", "company", "product"} <= status.keys():
                ignored.append({"file": str(p), "reason": "not a status snapshot"})
                continue
            if status.get("product") != args.product:
                ignored.append({"file": str(p), "reason": "different QA product"})
                continue
            errors = qa_status(status, args.product)
            if errors:
                raise ValueError("; ".join(errors))
            observed, provenance = copied_observation(p, status, sha(data), route["profile"])
            rid = observed["runId"]
            if rid is MISSING or not rid:
                ignored.append({"file": str(p), "reason": "no recorded run yet"})
                continue
            if args.run_id and rid != args.run_id:
                continue
            row = {"file": str(p), "utc": status.get("utc"), "frame": status.get("frame"),
                   "runId": rid, "halfMonth": observed["halfMonth"], "nextSlot": observed["nextSlot"],
                   "observationSource": observed["source"], "provenance": provenance}
            h, n = observed["halfMonth"], observed["nextSlot"]
            if not isinstance(h, int) or not isinstance(n, int) or not 0 <= h < 6 or not 1 <= n <= 4:
                row.update(state="NO_COMPLETED_ACTIVITY_POINT", reason="no settled activity cursor0..5/1..4")
                observations.append(row)
                streams[rid]["snapshots"].append(row)
                continue
            act = route["halves"][h]["activities"][n - 1]
            boundary = visit_boundary(observed, status, h, n - 1, act["activityId"]) if act["modeId"] == "VISIT" else "COMPLETE"
            expected = act["afterActivityAndRequiredDialogueComplete"]
            if boundary == "RECEIPT_ONLY":
                expected = act["afterXpAndResourceReceiptBeforeDialogueAffinity"]
            groups = compare(expected, observed, route["profile"], route["halves"][h]["activityIds"], args.deck_count)
            if boundary == "BOUNDARY_UNOBSERVED":
                groups["affinityByNpc"] = {"state": "UNOBSERVED",
                    "reason": "visit receipt exists, but actual dialogue completion was not recorded",
                    "expectedAfterCompletion": act["afterActivityAndRequiredDialogueComplete"]["affinity"],
                    "observed": observed["affinity"]}
            state = result_state(groups.values())
            if boundary != "COMPLETE" and state != "MISMATCH":
                state = "INTERMEDIATE" if boundary == "RECEIPT_ONLY" else "INCOMPLETE"
            # A receipt-only visit can match committed costs/XP without being a completed visit.
            row.update(point=f"h{h}.slot{n - 1}", globalActivityIndexZeroBased=h * 4 + n - 1,
                       activityId=act["activityId"], boundary=boundary, state=state, groups=groups)
            if status.get("saveBlocked") is True:
                row["warning"] = "recorded host saveBlocked; state match does not prove save succeeded"
            observations.append(row)
            streams[rid]["snapshots"].append(row)
            streams[rid]["points"][(h, n - 1)].append(row)
        except (ValueError, OSError, TypeError, KeyError) as exc:
            rejected.append({"file": str(p), "reason": str(exc)})
    reports = []
    for rid, stream in sorted(streams.items()):
        points = []
        for h in range(6):
            for i in range(4):
                rows = stream["points"].get((h, i), [])
                complete = [r for r in rows if r.get("boundary") == "COMPLETE"]
                states = [r["state"] for r in complete]
                point_state = ("MISMATCH" if "MISMATCH" in states else "MATCH" if "MATCH" in states
                               else "INCOMPLETE" if rows else "UNOBSERVED")
                points.append({"halfMonth": h, "slotIndex": i, "activityId": route["halves"][h]["activityIds"][i],
                               "state": point_state, "recordedSnapshots": len(rows),
                               "completeBoundarySnapshots": len(complete),
                               "evidenceFiles": [r["file"] for r in rows]})
        counts = Counter(p["state"] for p in points)
        # All24 must be observed completely. Never infer prior slots from a later cursor.
        route_state = ("MISMATCH" if counts["MISMATCH"] else
                       "OBSERVED_ARITHMETIC_MATCH" if counts["MATCH"] == 24 else "INCOMPLETE")
        reports.append({"runId": rid, "state": route_state,
                        "activityCoverage": {"matched": counts["MATCH"], "mismatched": counts["MISMATCH"],
                                             "incomplete": counts["INCOMPLETE"], "unobserved": counts["UNOBSERVED"], "required": 24},
                        "halfMonthBoundaries": [{"halfMonth": h, "state": points[h * 4 + 3]["state"],
                                                 "allFourActivityPointsObservedAndMatched": all(p["state"] == "MATCH" for p in points[h * 4:h * 4 + 4])}
                                                for h in range(6)], "activityPoints": points})
    if rejected or any(r["state"] == "MISMATCH" for r in reports):
        state = "REQUIRES_REVIEW"
    elif reports and all(r["state"] == "OBSERVED_ARITHMETIC_MATCH" for r in reports):
        state = "OBSERVED_ARITHMETIC_MATCH"
    else:
        state = "INCOMPLETE"
    report = {"schemaVersion": 1, "tool": "verify_route_snapshots.py", "state": state,
              "createdUtc": datetime.now(timezone.utc).isoformat(), "routeId": args.route,
              "selectedQaProduct": args.product, "expectedDeckCount": args.deck_count,
              "expectedContract": {"path": str(expected_path), "sha256": sha(expected_bytes)},
              "inputRootGuard": str(ROOT), "originalSavePathsOpened": 0, "uiCommandsSent": 0,
              "inputStatusSnapshots": len(observations), "rejectedEvidence": rejected, "ignoredInputs": ignored,
              "runs": reports, "observations": observations,
              "limits": ["Recorded-state arithmetic only. Not a proof of natural input or rendering.",
                         "No status/copy means UNOBSERVED; no missing field is assumed0.",
                         "Different runIds are never merged to complete24 activities.",
                         "Each of24 activity points needs its own completed-boundary observation.",
                         "A visit cost/XP receipt is distinct from actual dialogue/affinity completion.",
                         "A paired QA copy SHA is checked against recorded original disk status; original path is never opened.",
                         "This is not Unity's strict semantic save validator and does not replace it.",
                         "Deck0/1 are reported separately from owned1; deck guidance/unequip input requires UI evidence.",
                         "No C01/battle/ending completion claim is made by this24-activity comparison."]}
    return public(report)


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--route", choices=["A_people_balanced", "B_self_craft_deep"], required=True)
    parser.add_argument("--product", required=True, help="exact already-recorded DemoRouteV20_* product")
    parser.add_argument("--input", nargs="+", required=True, help="recorded status JSON/files under this v20 root")
    parser.add_argument("--run-id", help="optional exact recorded runId; never merges separate runs")
    parser.add_argument("--deck-count", choices=["any", "0", "1"], default="any")
    parser.add_argument("--output", help="optional NEW report under v20; refuses to overwrite any existing file")
    args = parser.parse_args()
    report = run(args)
    text = json.dumps(report, ensure_ascii=False, indent=2) + "\n"
    if args.output:
        output = inside(args.output)
        output.parent.mkdir(parents=True, exist_ok=True)
        with output.open("x", encoding="utf-8") as f:
            f.write(text)
        print(json.dumps({"state": report["state"], "report": str(output),
                          "runs": [{k: r[k] for k in ("runId", "state", "activityCoverage")} for r in report["runs"]]}, ensure_ascii=False))
    else:
        print(text, end="")
    return 1 if report["state"] == "REQUIRES_REVIEW" else 2 if report["state"] == "INCOMPLETE" else 0


if __name__ == "__main__":
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8")
    raise SystemExit(main())
