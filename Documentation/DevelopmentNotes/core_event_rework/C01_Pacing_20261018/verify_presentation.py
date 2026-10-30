"""Read-only source/candidate audit; writes its report beside this script only."""
from __future__ import annotations

import argparse
import hashlib
import json
import sys
from pathlib import Path

sys.dont_write_bytecode = True
ROOT = Path(__file__).resolve().parent
DEFAULT_SOURCE = ROOT.parent / "G1_20261017" / "C01_review_draft.json"


def read_json(path):
    return json.loads(Path(path).read_text(encoding="utf-8-sig"))


def registry(document):
    result = {}

    def visit(value, pointer=""):
        if isinstance(value, dict):
            if "id" in value and "player_visible" in value:
                key = value["id"]
                if key in result and result[key][0] != value:
                    raise ValueError("Conflicting source beat: " + key)
                result[key] = (value, pointer)
            for key, child in value.items():
                if key == "full_scene_routes":
                    continue
                escaped = str(key).replace("~", "~0").replace("/", "~1")
                visit(child, pointer + "/" + escaped)
        elif isinstance(value, list):
            for index, child in enumerate(value):
                visit(child, pointer + "/" + str(index))

    visit(document)
    return result


def verify(source_path, candidate_path):
    source, candidate = read_json(source_path), read_json(candidate_path)
    checks, route_metrics = [], []

    def check(condition, label, detail=None):
        item = {"check": label, "pass": bool(condition)}
        if detail is not None:
            item["detail"] = detail
        checks.append(item)

    source_hash = hashlib.sha256(Path(source_path).read_bytes()).hexdigest()
    check(candidate.get("source", {}).get("sha256") == source_hash,
          "canonical G1 source hash unchanged", source_hash)
    beats = registry(source)
    mapping = candidate.get("sourceBeatMap", {})
    check(set(mapping) == set(beats), "all canonical source beats represented exactly",
          {"source": len(beats), "candidate": len(mapping),
           "missing": sorted(set(beats) - set(mapping)),
           "unknown": sorted(set(mapping) - set(beats))})
    for beat_id in sorted(set(mapping) & set(beats)):
        mapped, (original, pointer) = mapping[beat_id], beats[beat_id]
        check(mapped.get("sourcePath") == pointer, beat_id + ": exact JSON source pointer")
        check(mapped.get("playerVisible") == original["player_visible"],
              beat_id + ": original visible text retained in source map")
        action = mapped.get("presentationAction")
        check(action in {"display", "omit_duplicate", "visual_only"},
              beat_id + ": supported presentation action")
        if action != "display":
            check(bool(mapped.get("reason")), beat_id + ": omission/visual reason recorded")

    group_list = candidate.get("presentationGroups", [])
    groups = {g["id"]: g for g in group_list}
    check(len(groups) == len(group_list), "presentation group IDs unique")
    coverage = []
    for group_id, group in groups.items():
        members = group.get("sourceBeats", [])
        displayed, omitted = group.get("displayBeatIds", []), group.get("omittedBeatIds", [])
        visual = [b for b in members if mapping.get(b, {}).get("presentationAction") == "visual_only"]
        coverage.extend(members)
        check(len(members) == len(set(members)), group_id + ": no duplicate source member")
        check(set(displayed).isdisjoint(omitted) and set(displayed).isdisjoint(visual)
              and set(omitted).isdisjoint(visual)
              and set(displayed + omitted + visual) == set(members),
              group_id + ": displayed/omitted/original visual members partition source beats")
        check(group.get("readingConfirmations") in {0, 1}, group_id + ": one confirmation maximum")
        fragments = group.get("fragments", [])
        check([f.get("sourceBeatId") for f in fragments] == displayed,
              group_id + ": fragment order equals displayed source order")
        for fragment in fragments:
            beat_id = fragment.get("sourceBeatId")
            original = beats.get(beat_id, ({}, ""))[0].get("player_visible", {})
            check({k: fragment.get(k) for k in ("mode", "speaker", "text")} == original,
                  group_id + "/" + str(beat_id) + ": fragment reuses exact original text and speaker")
        for beat_id in members:
            check(beat_id in mapping and mapping[beat_id].get("presentationGroupId") == group_id,
                  group_id + "/" + beat_id + ": source map points to its group")
            if beat_id in mapping:
                check((mapping[beat_id].get("presentationAction") == "display") == (beat_id in displayed),
                      group_id + "/" + beat_id + ": action agrees with display membership")
    check(len(coverage) == len(set(coverage)) and set(coverage) == set(beats),
          "each canonical beat has exactly one presentation group")

    original_routes = {r["id"]: r for r in source["full_scene_routes"]}
    routes = candidate.get("routes", [])
    check(len(routes) == 28 and {r.get("sourceRouteId") for r in routes} == set(original_routes),
          "all 28 canonical full-scene routes covered exactly")
    check(len({r.get("id") for r in routes}) == len(routes), "candidate route IDs unique")
    role_paths = set()
    for route in routes:
        route_id = route.get("id", "?")
        original = original_routes.get(route.get("sourceRouteId"))
        if original is None:
            check(False, route_id + ": source route exists")
            continue
        check(route_id == original["id"], route_id + ": route identity preserved")
        check(route.get("sourceSequenceBeatIds") == original["sequence_beat_ids"],
              route_id + ": original beat sequence retained")
        check(route.get("routeMatch") == original["route_match"], route_id + ": route match unchanged")
        check(route.get("statCondition") == original["stat_condition"], route_id + ": stat condition unchanged")
        check(route.get("recordOnSceneCompletion") == original["record_on_scene_completion"],
              route_id + ": canonical outcome/evidence record unchanged")
        group_ids = route.get("presentationGroupIds", [])
        check(all(g in groups for g in group_ids), route_id + ": all route groups exist")
        if any(g not in groups for g in group_ids):
            continue
        flattened = [beat for group_id in group_ids for beat in groups[group_id].get("sourceBeats", [])]
        check(flattened == original["sequence_beat_ids"], route_id + ": groups retain complete original beat order")
        readings = sum(groups[g].get("readingConfirmations", 0) for g in group_ids)
        check(10 <= readings <= 14, route_id + ": complete scene has 10-14 reading confirmations", readings)
        check(route.get("readingGroups") == readings, route_id + ": declared reading count matches groups")
        choices = route.get("choices", [])
        check(route.get("choiceInputs") == len(choices) == 2, route_id + ": exactly two choices")
        choice_positions = [group_ids.index(c["afterGroupId"]) if c.get("afterGroupId") in group_ids else -1
                            for c in choices]
        check(len(choice_positions) == 2 and 0 <= choice_positions[0] < choice_positions[1],
              route_id + ": responsibility precedes method")
        if len(choice_positions) == 2 and choice_positions[0] >= 0:
            pre_choice = sum(groups[g].get("readingConfirmations", 0)
                             for g in group_ids[:choice_positions[0] + 1])
            check(4 <= pre_choice <= 6, route_id + ": first responsibility after 4-6 readings", pre_choice)
        else:
            pre_choice = None
        match = original["route_match"]
        role = match["responsibility"]
        pole = match["selected_pole"]
        expected_method = next(r["method_choice"]["id"] for r in source["responsibilities"] if r["id"] == role)
        check([c.get("sourceChoiceId") for c in choices] == [source["responsibility_choice"]["id"], expected_method],
              route_id + ": correct responsibility/method choice IDs")
        if len(choice_positions) == 2 and choice_positions[0] >= 0:
            before_responsibility = [beat for group_id in group_ids[:choice_positions[0] + 1]
                                     for beat in groups[group_id].get("sourceBeats", [])]
            check(before_responsibility == [b["id"] for b in source["opening"]],
                  route_id + ": responsibility choice follows complete opening only")
        setup_ids = [b["id"] for r in source["responsibilities"] if r["id"] == role for b in r["setup"]]
        if len(choice_positions) == 2 and choice_positions[1] >= 0:
            before_method = [beat for group_id in group_ids[:choice_positions[1] + 1]
                             for beat in groups[group_id].get("sourceBeats", [])]
            check(before_method == [b["id"] for b in source["opening"]] + setup_ids,
                  route_id + ": method choice follows setup and precedes all execution")
        role_paths.add((role, pole, match["actual_completed_depth"]))
        performance_id = source["route_contract"]["first_performance_beats"][role + "_" + pole]
        performance_group = mapping.get(performance_id, {}).get("presentationGroupId")
        check(mapping.get(performance_id, {}).get("presentationAction") == "display",
              route_id + ": first actual performance remains visible", performance_id)
        check(performance_group in group_ids and len(choice_positions) == 2
              and group_ids.index(performance_group) > choice_positions[1],
              route_id + ": actual performance starts after method choice")
        name_ids = [b for b in flattened if b.startswith("NAME_")]
        check(bool(name_ids) and all(mapping.get(b, {}).get("presentationAction") == "display" for b in name_ids),
              route_id + ": canonical name introduction/recognition stays visible")
        if "H01" in flattened and name_ids:
            handoff = group_ids.index(mapping["H01"]["presentationGroupId"])
            name_start = min(group_ids.index(mapping[b]["presentationGroupId"]) for b in name_ids)
            check(handoff < name_start, route_id + ": naming follows completed world handoff")
        route_metrics.append({"id": route_id, "readingConfirmations": readings,
                              "choiceInputs": len(choices), "preResponsibilityReadings": pre_choice})
    check(len(role_paths) == 14, "all 14 responsibility/method/actual-depth combinations retained", len(role_paths))
    registry_choices = candidate.get("choicesRegistry", {})
    if isinstance(registry_choices, list):
        registry_choices = {c["id"]: c for c in registry_choices}
    source_choices = [source["responsibility_choice"]] + [r["method_choice"] for r in source["responsibilities"]]
    for choice in source_choices:
        entry = registry_choices.get(choice["id"], {})
        check(entry.get("prompt") == choice.get("prompt") and entry.get("options") == choice.get("options"),
              choice["id"] + ": original choice prompt/options unchanged")
    return {"status": "PASS" if all(c["pass"] for c in checks) else "FAIL",
            "scope": "Static source/presentation audit only; no Unity execution, no player timing or fun measurement.",
            "sourcePath": str(source_path), "sourceSha256": source_hash,
            "candidatePath": str(candidate_path), "checks": checks, "routes": route_metrics}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--source", type=Path, default=DEFAULT_SOURCE)
    parser.add_argument("--candidate", type=Path, default=ROOT / "presentation_candidate.json")
    parser.add_argument("--report", type=Path, default=ROOT / "presentation_verification.json")
    args = parser.parse_args()
    report_path = args.report.resolve()
    if not report_path.is_relative_to(ROOT):
        raise ValueError("Report must remain inside this task output folder")
    report = verify(args.source, args.candidate)
    report_path.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    failures = [c for c in report["checks"] if not c["pass"]]
    print(json.dumps({"status": report["status"], "checks": len(report["checks"]), "failures": failures,
                      "report": str(report_path)}, ensure_ascii=False))
    return 0 if not failures else 1


if __name__ == "__main__":
    raise SystemExit(main())
