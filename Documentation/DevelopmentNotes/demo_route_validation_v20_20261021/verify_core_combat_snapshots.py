#!/usr/bin/env python3
"""Offline C01/combat reader for existing v20 status + SHA-matched Save23 copies.

Only files under this v20 directory are opened. Original disk paths are checked
as metadata, never followed. No Unity/IPC/UI/runtime API is contacted. Missing
fields stay NOT_OBSERVED. Derived combat replay is explicitly labelled and is
not Unity's save validator, a live observation, or a gameplay PASS.

Example:
 python verify_core_combat_snapshots.py --product DemoRouteV20_visit_normal \
   --run-id RECORDED_ID --input validation/native_ui/visit/051_NAME.json \
   --output validation/core_combat_observation_NEW.json

Optional --pair BEFORE.json AFTER.json compares recorded fields only; a normal
progression difference is not automatically a bug. Reports cannot be overwritten.
"""
from __future__ import annotations
import argparse
from datetime import datetime, timezone
import json
import sys

from verify_route_snapshots import ROOT, inside, sha, decode, qa_status, copied_observation, stable

AXES = ("execution", "insight", "connection")
PHASES = ("Battle", "RetreatNotice", "FaintNotice", "RecoveryDialogue", "AdvanceCalendar",
          "EndingNarration", "EndingThanks", "Completed")


def missing(reason):
    return {"state": "NOT_OBSERVED", "reason": reason}


def field(obj, key):
    return obj[key] if isinstance(obj, dict) and key in obj else missing("missing " + key)


def stable_field(obj, key):
    value = field(obj, key)
    if isinstance(value, dict) and "value" in value:
        return value["value"]
    return value if isinstance(value, str) else missing("missing stable field " + key)


def integer(v):
    return type(v) is int


def vector(obj):
    if not isinstance(obj, dict) or any(not integer(obj.get(k)) or obj[k] < 0 for k in AXES):
        raise ValueError("missing/invalid nonnegative combat vector")
    return obj


def replay(definition, decisions, awaiting):
    """Bounded independent projection of actual saved commands, not a new game simulation."""
    if definition.get("contentVersion") != 2 or definition.get("axisSelectionInput") is not True:
        return missing("this reader only derives current axis-selection combat")
    base, enemy = vector(definition.get("baseValues")), vector(definition.get("enemyValues"))
    cards, actions = definition.get("cards"), definition.get("actions")
    if not isinstance(cards, list) or not isinstance(actions, list) or len(actions) != 7:
        raise ValueError("missing/invalid combat cards/actions")
    if not isinstance(decisions, list) or len(decisions) > 7 or type(awaiting) is not bool:
        raise ValueError("missing/invalid saved decisions/awaitingAdvance")
    margin, spirit = definition.get("initialComposure"), definition.get("initialVigor")
    if not integer(margin) or not integer(spirit) or margin < 1 or spirit < 1:
        raise ValueError("missing/invalid initial composure/vigor")
    used, receipts, lost, finished = [False] * len(cards), [], False, False
    for turn, decision in enumerate(decisions):
        if finished or not isinstance(decision, dict):
            raise ValueError("saved decision follows finished combat or is not an object")
        axis, index, acting = decision.get("axis"), decision.get("cardIndex"), actions[turn].get("axis")
        if not integer(axis) or not 0 <= axis <= 2 or not integer(acting) or not 0 <= acting <= 2:
            raise ValueError("missing/invalid decision/action axis")
        if not integer(index) or index < -1 or index >= len(cards) or (index >= 0 and used[index]):
            raise ValueError("missing/reused/invalid decision card")
        boost = 0 if index < 0 else vector(cards[index].get("values"))[AXES[axis]]
        response, theirs = base[AXES[axis]] + boost, enemy[AXES[acting]]
        difference = (response if axis == acting else 0) - theirs
        before_margin, before_spirit = margin, spirit
        margin, spirit = max(0, margin + min(0, difference)), max(0, spirit - max(0, difference))
        if index >= 0:
            used[index] = True
        lost |= margin < before_margin
        receipts.append({"turn": turn, "playerAxis": axis, "enemyAxis": acting, "cardIndex": index,
                         "matchingAxis": axis == acting, "response": response, "enemyValue": theirs,
                         "difference": difference, "composureLost": before_margin - margin,
                         "enemyVigorLost": before_spirit - spirit})
        finished = margin == 0 or spirit == 0 or turn == 6
    if awaiting and not decisions or decisions and not awaiting and finished:
        raise ValueError("saved awaitingAdvance disagrees with finished/empty command ledger")
    turn_index = len(decisions) - (1 if awaiting else 0) if decisions else 0
    outcome = ("Pending" if not finished else "Faint" if margin == 0 else "PerfectResolve" if not lost
               else "Resolve" if spirit == 0 or margin > spirit else "Endure" if margin == spirit else "Retreat")
    return {"state": "DERIVED_FROM_SAVED_DEFINITION_AND_DECISIONS", "turnIndex": turn_index,
            "completedTurns": len(decisions), "awaitingAdvance": awaiting, "cardUsed": used,
            "currentComposure": margin, "currentEnemyVigor": spirit, "finished": finished,
            "outcome": outcome, "receipts": receipts}


def extract(raw):
    memory, player = raw.get("memoryState"), raw.get("playerState")
    tags = memory.get("globalTags") if isinstance(memory, dict) else None
    tag_values = [stable(t) for t in tags] if isinstance(tags, list) else None
    if tag_values is not None and not all(isinstance(t, str) for t in tag_values):
        tag_values = None
    def tags_with(prefix):
        return sorted(t for t in tag_values if t.startswith(prefix)) if tag_values is not None else missing("globalTags")
    records = field(memory, "eventMemoryRecords")
    core = {"eventId": stable_field(raw, "currentEventId"), "nodeId": stable_field(raw, "currentNodeId"),
            "lifeCoreVisitActive": field(raw, "lifeCoreVisitActive"),
            "active": field(raw, "activeCoreEventState"), "migrationReceipts": field(raw, "coreMigrationReceipts"),
            "intentUseSkipTags": tags_with("MEM_C01_V3_DECISION_"),
            "actualActionTags": tags_with("MEM_C01_V3_ACTION_"), "doneTags": tags_with("MEM_C01_V3_DONE_"),
            "eventMemoryCount": len(records) if isinstance(records, list) else missing("eventMemoryRecords"),
            "eventMemoryRecords": records, "eventStates": field(raw, "eventStates")}
    combat = {"present": field(raw, "hasCombatProgress")}
    if raw.get("hasCombatProgress") is True:
        saved = raw.get("combatProgress")
        for key in ("schemaVersion", "blueprintId", "sourceHalfMonth", "combatGuideStep", "recoveryPage",
                    "awaitingAdvance", "outcomeShown", "familiarityGranted", "directDemoEnding", "decisions"):
            combat[key] = field(saved, key)
        phase = field(saved, "phase")
        combat["phase"] = {"raw": phase, "label": PHASES[phase] if integer(phase) and 0 <= phase < len(PHASES) else missing("known phase enum")}
        text = saved.get("definitionJson") if isinstance(saved, dict) else None
        if not isinstance(text, str) or not text:
            combat["definition"] = combat["replay"] = missing("definitionJson")
        else:
            definition = json.loads(text)
            if not isinstance(definition, dict):
                raise ValueError("definitionJson is not an object")
            combat["definitionSha256"] = sha(text.encode("utf-8"))
            combat["definition"] = definition
            try:
                combat["replay"] = replay(definition, saved.get("decisions"), saved.get("awaitingAdvance"))
            except (ValueError, TypeError, AttributeError, KeyError) as error:
                # An unavailable derived field must not erase the other raw observations
                # or be replaced by an initial/expected zero value.
                combat["replay"] = missing("cannot derive combat replay: " + str(error))
        combat["uncommittedBoostReservation"] = missing("pendingBoost/selectedAxis are presentation fields, not saved commands")
    else:
        combat["state"] = "OBSERVED_ABSENT" if raw.get("hasCombatProgress") is False else "NOT_OBSERVED"
        for key in ("phase", "definition", "replay", "recoveryPage", "familiarityGranted", "directDemoEnding"):
            combat[key] = missing("no active combat saved")
    relations = raw.get("relationStates", {}).get("npcRelations")
    innkeeper = [n for n in relations if stable(n.get("npcId")) == "NPC_INNKEEPER"] if isinstance(relations, list) else None
    affinities = raw.get("trustQuests", {}).get("affinityGains")
    recovery = [r for r in affinities if isinstance(r.get("sourceOccurrenceId"), str) and
                r["sourceOccurrenceId"].startswith("COMBAT_RECOVERY:")] if isinstance(affinities, list) else None
    stats = field(player, "stats")
    life = raw.get("lifeProgress")
    return {"run": {key: field(raw, key) for key in ("runId", "saveVersion", "runSeed", "halfMonthIndex", "progressionProfileId", "progressionDefinitionHash")},
            "player": {"gold": field(player, "gold"), "fatigue": field(player, "fatigue"), "statsWithResidualXp": stats},
            "life": {"hasSettlement": field(life, "hasSettlement"), "settlement": field(life, "settlement")},
            "core": core, "cards": field(raw, "memoryCards"), "combat": combat,
            "recovery": {"innkeeperRelation": innkeeper[0] if innkeeper and len(innkeeper) == 1 else missing("explicit unique innkeeper relation"),
                         "innkeeperRelationMatches": len(innkeeper) if innkeeper is not None else missing("npcRelations"),
                         "receipts": recovery if recovery is not None else missing("affinityGains"),
                         "receiptCount": len(recovery) if recovery is not None else missing("affinityGains")}}


def differences(before, after, path=""):
    if isinstance(before, dict) and before.get("state") == "NOT_OBSERVED" or isinstance(after, dict) and after.get("state") == "NOT_OBSERVED":
        return [{"field": path, "state": "NOT_OBSERVED"}]
    if isinstance(before, dict) and isinstance(after, dict):
        rows = []
        for key in sorted(set(before) | set(after)):
            rows += differences(before.get(key, missing(key)), after.get(key, missing(key)), path + "." + key if path else key)
        return rows
    same = type(before) is type(after) and before == after
    return [{"field": path, "state": "UNCHANGED" if same else "DIFFERENT", "before": before, "after": after}]


def main():
    p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    p.add_argument("--product", required=True)
    p.add_argument("--run-id", required=True, help="exact runId already recorded in paired status and copy")
    p.add_argument("--input", nargs="+", required=True, help="selected status JSON copies under v20")
    p.add_argument("--pair", nargs=2, action="append", default=[], metavar=("BEFORE", "AFTER"))
    p.add_argument("--output", help="NEW report under v20; existing files are never replaced")
    a = p.parse_args()
    contract_path = inside("routes_expected.json")
    contract = decode(contract_path.read_bytes())
    profiles = {json.dumps(r["profile"], sort_keys=True) for r in contract["routes"]}
    if len(profiles) != 1:
        raise ValueError("v20 route profiles differ; do not guess a selected contract")
    profile = json.loads(next(iter(profiles)))
    paths = sorted({inside(v) for v in a.input + [v for pair in a.pair for v in pair]})
    observations, rejected, indexed = [], [], {}
    for path in paths:
        try:
            if path.suffix != ".json" or path.name.endswith(".save.json") or not path.is_file():
                raise ValueError("select a paired status JSON file, not a save/directory")
            data = path.read_bytes(); doc = decode(data)
            status = doc.get("status", doc) if isinstance(doc, dict) else None
            errors = qa_status(status, a.product)
            if errors:
                raise ValueError("; ".join(errors))
            if not inside(path.with_name(path.stem + ".save.json")).is_file():
                raise ValueError("no paired QA save copy; original disk paths are never followed")
            observed, provenance = copied_observation(path, status, sha(data), profile)
            raw = observed["raw"]
            if not raw or raw.get("runId") != a.run_id or status.get("disk", {}).get("runId") != a.run_id:
                raise ValueError("selected runId does not exactly match paired raw/disk status")
            live = status.get("memory")
            if isinstance(live, dict) and live.get("available") is True and live.get("runId") != a.run_id:
                raise ValueError("live status runId differs from selected paired disk runId")
            row = {"file": str(path), "utc": status.get("utc"), "frame": status.get("frame"),
                   "state": "VERIFIED_COPY_SUMMARIZED", "provenance": provenance, "observed": extract(raw)}
            observations.append(row); indexed[str(path)] = row
        except (ValueError, TypeError, KeyError, AttributeError, OSError) as error:
            rejected.append({"file": str(path), "state": "REJECTED", "reason": str(error)})
    pairs = []
    for before, after in a.pair:
        keys = [str(inside(before)), str(inside(after))]
        if any(k not in indexed for k in keys):
            pairs.append({"before": keys[0], "after": keys[1], "state": "NOT_OBSERVED", "reason": "one or both inputs were rejected"})
            continue
        rows = differences(indexed[keys[0]]["observed"], indexed[keys[1]]["observed"])
        changed = [r for r in rows if r["state"] == "DIFFERENT"]
        pairs.append({"before": keys[0], "after": keys[1],
                      "state": "DIFFERENT_RECORDED_FIELDS" if changed else "UNCHANGED_RECORDED_FIELDS",
                      "unchangedFields": sum(r["state"] == "UNCHANGED" for r in rows),
                      "notObservedFields": sum(r["state"] == "NOT_OBSERVED" for r in rows),
                      "differences": changed, "notObserved": [r for r in rows if r["state"] == "NOT_OBSERVED"],
                      "limit": "Comparison does not prove that a disk restart occurred or that a gameplay transition was correct."})
    report = {"schemaVersion": 1, "tool": "verify_core_combat_snapshots.py",
              "state": "REQUIRES_REVIEW" if rejected else "VERIFIED_COPIES_SUMMARIZED" if observations else "NOT_OBSERVED",
              "createdUtc": datetime.now(timezone.utc).isoformat(), "selectedProduct": a.product, "selectedRunId": a.run_id,
              "profileContractSource": str(contract_path), "profileContract": profile,
              "uiCommandsSent": 0, "originalSavePathsOpened": 0, "editorOperations": 0,
              "observations": observations, "rejectedInputs": rejected, "pairs": pairs,
              "limits": ["Offline copies only; no natural input, rendering, restart or ending PASS is claimed.",
                         "Only SHA/namespace/run/profile-matched paired Save23 copies are accepted.",
                         "Raw missing fields stay NOT_OBSERVED; pending UI boost reservations are not saved.",
                         "Combat replay is an explicitly derived reader of existing definitions/commands, not Unity semantic validation.",
                         "Actual restart before/after intent must be established by independent GUI evidence."]}
    text = json.dumps(report, ensure_ascii=False, indent=2) + "\n"
    if a.output:
        output = inside(a.output); output.parent.mkdir(parents=True, exist_ok=True)
        with output.open("x", encoding="utf-8") as stream:
            stream.write(text)
        print(json.dumps({"state": report["state"], "report": str(output), "observations": len(observations), "rejected": len(rejected)}, ensure_ascii=False))
    else:
        print(text, end="")
    return 1 if rejected else 0 if observations else 2


if __name__ == "__main__":
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8")
    try:
        raise SystemExit(main())
    except (ValueError, OSError, KeyError, TypeError) as error:
        print(json.dumps({"state": "REJECTED", "error": str(error)}, ensure_ascii=False), file=sys.stderr)
        raise SystemExit(1)
