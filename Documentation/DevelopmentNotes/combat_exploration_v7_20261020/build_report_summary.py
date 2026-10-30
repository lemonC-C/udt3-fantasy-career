"""Project calculated v7 evidence to a small review/notion input (no re-simulation)."""
import hashlib
import json
from pathlib import Path

HERE = Path(__file__).resolve().parent

def read(name):
    return json.loads((HERE / name).read_text(encoding="utf-8"))

def metrics(value):
    e = value["expected"]
    return {
        "continue_pct": 100 * value["continue_probability"],
        "resolve_pct": 100 * value["resolve_probability"],
        "retreat_pct": 100 * value["outcome_probabilities"]["Retreat"],
        "faint_pct": 100 * value["outcome_probabilities"]["Faint"],
        "loss": e["composure_lost"],
        "ending_composure": e["ending_composure"],
        "cards_used": e["cards_used"],
    }

def main():
    proposal = read("balance_proposal.json")
    combat = read("combat_balance_results.json")
    bridge = read("bridge_results.json")
    profiles = proposal["profiles"]
    main_rows = []
    for r in combat["expanded_1218_subset"]:
        main_rows.append({
            **{k: r[k] for k in ("profile_id", "region_id", "deck_id", "margin_id", "entry_composure", "M", "combat_axes")},
            **metrics(r["no_error"]),
        })
    selected = []
    wanted_profiles = {"baseline10", "early15", "balanced20", "balanced30", "balanced50", "three_caps_execution", "three_caps_spread", "six_caps"}
    for r in combat["cyclic_reference"]:
        if r["profile_id"] in wanted_profiles and r["deck_id"] in {"none", "return1"}:
            selected.append({
                **{k: r[k] for k in ("profile_id", "region_id", "deck_id", "margin_id", "entry_composure", "M", "combat_axes")},
                "no_error": metrics(r["no_error"]),
                "one_error_stress": metrics(r["one_error_stress"]),
            })
    linked = []
    for r in bridge["rows"]:
        linked.append({
            "profile_id": r["profile_id"], "target_region": r["target_region"],
            "hours": r["hours"], "deck_id": r["deck_id"],
            "choice": r["menu_choice_callback_at_actual_encounter"],
            "distance": r["expected_distance"],
            "distance_no_encounter": r["distance_without_encounter"],
            "target_reach_pct": 100*r["target_reach_probability"],
            "retreat_pct": 100*r["retreat_probability_per_outing"],
            "faint_pct": 100*r["faint_probability_per_outing"],
            "encounter_pct": 100*r["encounter_probability"],
            "battle_pct": 100*r["battle_probability_per_outing"],
            "escape_success_pct": 100*r["escape_success_probability_per_outing"],
            "loss": r["expected_actual_field_margin_lost_to_combat_per_outing"],
            "camps": r["expected_camps"],
            "prepared": r["prepared_parcel_reach_probability_if_that_quest_is_active"],
            "natural_quests": r["target_natural_quest_one_outing_completion_if_singly_tracked"],
        })
    source_check = []
    for path, original in combat["source_sha256"].items():
        p = Path(path)
        now = hashlib.sha256(p.read_bytes()).hexdigest() if p.exists() else None
        accepted = combat.get("accepted_non_numeric_input_change", {})
        source_check.append({"path": path, "original_sha256": original, "current_sha256": now, "same": now == original, "accepted_input_note": accepted if p.name == "balance_proposal.json" else None})
    result = {
        "date": "2026-10-20", "status": "Planning calculation, no Unity production edits",
        "regions": [{k:r[k] for k in ("region_id", "theme", "actor", "public_threat", "representative_axes", "hidden_pool", "vigor_bonus_values", "ordinary_action_axis_counts")} for r in proposal["regions"]],
        "profiles": profiles, "decks": proposal["decks"],
        "expanded_rows": main_rows,
        "cyclic_selected": selected,
        "bridge_rows": linked,
        "combat_checks": combat["calculation_checks"],
        "bridge_scope": bridge["scope"],
        "bridge_checks": bridge["checks_passed"],
        "bridge_cache": bridge["battle_cache"],
        "source_check": source_check,
        "limits": combat["limits"] + bridge["limits"],
    }
    (HERE / "report_summary.json").write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding="utf-8")
    print(json.dumps({"expanded_rows":len(main_rows), "cyclic_selected":len(selected), "bridge_rows":len(linked), "source_changed": [r["path"] for r in source_check if not r["same"]]}, ensure_ascii=False))

if __name__ == "__main__":
    main()
