"""Resource-only v8 support; writes only resource_schedule_support.json.

Reuses the old numeric scheduler without invoking its writer. This is not an
NPC-unlock, quest/combat, affinity, event-calendar or XP feasibility proof.
"""
from __future__ import annotations

import collections
import csv
import hashlib
import importlib.util
import json
from pathlib import Path
import sys

sys.dont_write_bytecode = True
HERE = Path(__file__).resolve().parent
ROOT = HERE.parent.parent
OLD = ROOT / "output/growth_redesign_20261020/routes"
ACTUAL = Path("D:/unity/project/UDT3/UDT3/Assets/_UDT3/Data/System/LifeResources_Prototype.asset")
WITNESS = ROOT / "output/exploration_affinity_v2_20261020/affinity_normal_witness.csv"
NPC_WAGE_FATIGUE = {
    "후람": (14, 8), "바룩": (11, 4), "다비다": (12, 5), "뵈뵈": (12, 6),
    "요안나": (13, 7), "루디아": (13, 6), "마르다": (12, 6), "로다": (11, 4),
}


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def read_csv(path):
    with path.open(encoding="utf-8-sig", newline="") as handle:
        return list(csv.DictReader(handle))


def replay_old_order(module, rows, owners=None):
    gold, fatigue, work_index, book_due, action_index = 0, 0, 0, True, 0
    bad_energy, negative_gold, history = [], [], []
    minimum_gold, maximum_fatigue = 0, 0
    for row in rows:
        year, half = int(row["year"]), int(row["half"])
        budget = module.max_stamina_budget(fatigue)
        modes = ["explore" if mode == "request" else mode
                 for mode in row["actions"].split(";")]
        energy = sum(module.ENERGY[mode] for mode in modes)
        if energy > budget:
            bad_energy.append({"year": year, "half": half,
                               "energy_budget": budget, "energy_used": energy,
                               "excess": energy - budget})
        start_gold, start_fatigue = gold, fatigue
        for mode in modes:
            owner = owners[action_index]["owner"] if owners is not None else None
            action_index += 1
            if mode == "work":
                wage, delta = NPC_WAGE_FATIGUE[owner] if owner else (
                    module.WAGES[work_index % 8], module.WORK_FATIGUE[work_index % 8])
                gold += module.half_up(wage * module.WAGE_YEAR[year - 1])
                work_index += 1
            else:
                gold -= 60 if mode == "learn" else 5 if mode == "friend" else 0
                delta = module.FATIGUE[mode]
            if gold < 0:
                negative_gold.append({"action": action_index, "year": year,
                                      "half": half, "mode": mode, "gold": gold})
            if book_due and gold >= 50:
                gold -= 50
                book_due = False
            fatigue = max(0, min(100, fatigue + delta))
            minimum_gold = min(minimum_gold, gold)
            maximum_fatigue = max(maximum_fatigue, fatigue)
        history.append({"year": year, "half": half, "actions": modes,
                        "energy_budget": budget, "energy_used": energy,
                        "gold_before": start_gold, "gold_after": gold,
                        "fatigue_before": start_fatigue, "fatigue_after": fatigue})
    return {
        "resource_feasible_in_this_fixed_order": not bad_energy and not negative_gold,
        "invalid_energy_half_count": len(bad_energy), "invalid_energy_halves": bad_energy,
        "maximum_energy_excess": max((item["excess"] for item in bad_energy), default=0),
        "negative_gold_action_count": len(negative_gold), "first_negative_gold_actions": negative_gold[:5],
        "minimum_gold": minimum_gold, "max_fatigue_including_each_action": maximum_fatigue,
        "year_end_gold": [history[y * 24 + 23]["gold_after"] for y in range(5)],
        "year_end_fatigue": [history[y * 24 + 23]["fatigue_after"] for y in range(5)],
        "history": history,
    }


def main():
    inputs = [OLD / "calculate_routes.py", ACTUAL, WITNESS]
    inputs += [OLD / f"A_{name}_numeric_schedule.csv" for name in ("normal", "life", "tight")]
    before = {str(path): digest(path) for path in inputs}
    spec = importlib.util.spec_from_file_location("resource_support_readonly_routes", inputs[0])
    old = importlib.util.module_from_spec(spec)
    sys.modules[spec.name] = old
    spec.loader.exec_module(old)
    results = {}
    for index, name in enumerate(("normal", "life", "tight")):
        rows = read_csv(OLD / f"A_{name}_numeric_schedule.csv")
        original = [list(year) for year in old.PROFILES_A[name]]
        merged = [year[:6] + [year[6] + year[7], 0] for year in original]
        assert all(sum(year) == 96 for year in merged)
        # All request counts are now zero; only the existing EXPLORE32/+9 cost is used.
        seed = 810000 + index * 10000
        rescheduled = old.schedule_profile(merged, 60, seed)
        if rescheduled["numeric_resource_example_found"]:
            found = collections.Counter(action["mode"] for half in rescheduled["schedule"]
                                        for action in half["actions"])
            wanted = dict(zip(old.MODES, map(sum, zip(*merged))))
            assert all(found[mode] == count for mode, count in wanted.items())
            assert all(half["energy_used"] <= half["energy_budget"]
                       for half in rescheduled["schedule"])
            assert all(action["gold_after"] >= 0 for half in rescheduled["schedule"]
                       for action in half["actions"])
        results[name] = {
            "original_annual_counts": [dict(zip(old.MODES, row)) for row in original],
            "merged_annual_counts": [dict(zip(old.MODES, row)) for row in merged],
            "merged_total_counts": dict(zip(old.MODES, map(sum, zip(*merged)))),
            "fixed_original_order_with_merged_costs": replay_old_order(old, rows),
            "resource_only_reschedule_seed": seed,
            "same_annual_counts_resource_only_reschedule": rescheduled,
        }
    witness = read_csv(WITNESS)
    normal_rows = read_csv(OLD / "A_normal_numeric_schedule.csv")
    assert [mode for row in normal_rows for mode in row["actions"].split(";")] == [r["mode"] for r in witness]
    actual_owner_replay = replay_old_order(old, normal_rows, witness)
    after = {str(path): digest(path) for path in inputs}
    assert before == after
    output = {
        "date": "2026-10-20", "status": "V8_RESOURCE_SUPPORT_INITIAL_PROPOSAL_NOT_IMPLEMENTED",
        "reproduce": "python output/life_integration_v8_20261020/resource_schedule_support.py",
        "script_sha256": digest(Path(__file__)), "source_sha256_before": before,
        "source_sha256_after": after, "sources_unchanged": True,
        "assumptions": {
            "request_slots": "Replace every old request slot with one exploration slot, preserving all annual counts and 480 total slots.",
            "exploration_energy_fatigue": [32, 9], "start_gold": 0,
            "lesson_fee": 60, "friend_rest_fee": 5, "one_time_book_budget": 50,
            "handin": "Zero extra activity slot and zero separate XP; affinity bonuses2/3/4 remain an unadopted operating proposal.",
            "resource_only_work_model": "Original8-owner rotating wages/fatigue; not the chosen six-NPC affinity allocation.",
            "efficiency_wage_bonus": "Ignored conservatively; actual thresholds20/40/60/80 add5 percentage points per tier.",
        },
        "actual_npc_wage_fatigue_source": str(ACTUAL),
        "actual_npc_wage_fatigue": {npc: {"base_gold": values[0], "fatigue_delta": values[1]}
                                   for npc, values in NPC_WAGE_FATIGUE.items()},
        "profiles": results,
        "original_normal_affinity_owner_allocation_cost_replay": actual_owner_replay,
        "limits": [
            "Rescheduling proves only a numeric resource witness for unchanged annual MODE counts. It does not prove any actual provider, prerequisite or affinity path is available.",
            "The old scheduler is a seeded heuristic. A found witness is constructive evidence; failure would not prove impossibility.",
            "Work income/fatigue in the rescheduled witness still rotates eight owners. The separately named normal affinity replay uses the actual assigned NPC wages/fatigue but does not resolve initial access or learning-stage gates.",
            "Book purchase is simplified to the first action after cash reaches50; purchase location/access is not modeled.",
            "Combat, fainting/retreat schedule interruption, field composure, exploration loot income, actual fetch success, event casts/dates and XP distribution are not modeled.",
            "The current skill-based wage bonus is omitted. Exploration and quest income, gifts and festival prizes are zero here.",
            "Friend/exploration/fetch content and new affinity rates are proposed extensions; no Unity or Notion changes are performed.",
        ],
    }
    (HERE / "resource_schedule_support.json").write_text(
        json.dumps(output, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    for name, row in results.items():
        fixed = row["fixed_original_order_with_merged_costs"]
        new = row["same_annual_counts_resource_only_reschedule"]
        print(name, "invalid old halves", fixed["invalid_energy_half_count"],
              "max excess", fixed["maximum_energy_excess"],
              "reschedule found", new["numeric_resource_example_found"],
              "year-end gold", new.get("year_end_gold"))
    print("Named original affinity allocation replay:",
          actual_owner_replay["invalid_energy_half_count"], "invalid energy halves;",
          actual_owner_replay["negative_gold_action_count"], "negative-cash actions;",
          actual_owner_replay["year_end_gold"], "year-end gold")


if __name__ == "__main__":
    main()
