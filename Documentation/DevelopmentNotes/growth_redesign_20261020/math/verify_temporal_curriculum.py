"""Final caps plus April-stat bands in the SAME proposed activity sequence.

Uses ten phases (first12 / last84 activities per year), fixed resource-mode
schedules and uniform nine-stat fixed event rewards paid at each year end.
No runtime templates, unlocks, specific wages or real event dates are inferred.
"""
from __future__ import annotations

import csv
from collections import Counter
import json
from pathlib import Path
import sys
import warnings

sys.path.insert(0, "D:/CodexData/tmp/udt_growth_math_deps")
import numpy as np
from scipy.optimize import Bounds, LinearConstraint, milp
from calculate_growth_redesign import cumulative, inverse
from verify_curriculum_milp import CAP_XP, STATS, curriculum, event_catalog, read_schedule

HERE = Path(__file__).resolve().parent


def augmented_schedule(route: str) -> list[dict]:
    rows = read_schedule(route)
    for i, row in enumerate(rows):
        within_year = i % 96
        row["phase"] = (row["year"] - 1) * 2 + int(within_year >= 12)
    return rows


def solve_case(route: str, targets: list[int], means: list[int], side_bounds: bool,
               soft_snapshot_bands: bool = False, common_only: bool = False) -> dict:
    opts = curriculum(False)
    events = event_catalog(list(range(9)))
    if common_only:
        events = [e for e in events if not e["name"].startswith(("friend_growth_", "npc_personal_"))]
        assert sum(sum(e["xp"]) for e in events) == 930
    schedule = augmented_schedule(route)
    n = len(opts)
    nx = 10 * n
    no = nx
    # Optional snapshot-bound slacks: low/high for all fifteen/thirty target bands.
    ns = 10 * len(targets) if soft_snapshot_bands else 0
    size = nx + 9 + ns
    objective = np.zeros(size)
    objective[no:no + 9] = 1
    if ns:
        objective[no + 9:] = 10000
    cons, lbs, ubs = [], [], []
    for phase in range(10):
        counts = Counter(row["mode"] for row in schedule if row["phase"] == phase)
        for mode in sorted({opt["mode"] for opt in opts}):
            row = np.zeros(size)
            row[phase * n:(phase + 1) * n] = [int(opt["mode"] == mode) for opt in opts]
            cons.append(row); lbs.append(counts[mode]); ubs.append(counts[mode])
    final_event_xp = np.array([sum(e["xp"][s] for e in events) for s in range(9)])
    for stat in range(9):
        row = np.zeros(size)
        row[:nx] = [opts[i % n]["xp"][stat] for i in range(nx)]
        if stat in targets:
            cons.append(row.copy()); lbs.append(CAP_XP - final_event_xp[stat]); ubs.append(np.inf)
        row[no + stat] = -1
        cons.append(row); lbs.append(-np.inf); ubs.append(CAP_XP - final_event_xp[stat])

    primary = json.loads((HERE / "primary_growth_calculations.json").read_text(encoding="utf-8"))
    key = "normal_three_same_field_caps" if route == "normal" else "tight_six_caps"
    side_reference = primary["primary_routes"]["common_930" if common_only else "full_1200"][key]["festival_profiles"]
    for y in range(5):
        endpoint = 2 * y
        prior_event_xp = [sum(e["xp"][s] for e in events if e["year"] < y + 1) for s in range(9)]
        for pos, stat in enumerate(targets):
            row = np.zeros(size)
            row[:(endpoint + 1) * n] = [opts[i % n]["xp"][stat] for i in range((endpoint + 1) * n)]
            low_stat, high_stat = max(10, means[y] - 3), min(99, means[y] + 3)
            lo = cumulative("primary_1305", low_stat) - prior_event_xp[stat]
            hi = cumulative("primary_1305", high_stat + 1) - 1 - prior_event_xp[stat]
            if soft_snapshot_bands:
                low_row, hi_row = row.copy(), row.copy()
                slack_index = no + 9 + (y * len(targets) + pos) * 2
                low_row[slack_index] = 1
                hi_row[slack_index + 1] = -1
                cons.append(low_row); lbs.append(lo); ubs.append(np.inf)
                cons.append(hi_row); lbs.append(-np.inf); ubs.append(hi)
            else:
                cons.append(row); lbs.append(lo); ubs.append(hi)
        if side_bounds:
            for stat in range(9):
                if stat in targets:
                    continue
                mean = side_reference[y]["stats"][stat]
                low_stat, high_stat = max(10, mean - 10), min(99, mean + 10)
                row = np.zeros(size)
                row[:(endpoint + 1) * n] = [opts[i % n]["xp"][stat] for i in range((endpoint + 1) * n)]
                cons.append(row)
                lbs.append(cumulative("primary_1305", low_stat) - prior_event_xp[stat])
                ubs.append(cumulative("primary_1305", high_stat + 1) - 1 - prior_event_xp[stat])
    # scipy forwards unrecognized solver options to HiGHS. Single-thread and
    # fixed seed make the selected witness reproducible among equal optima.
    with warnings.catch_warnings():
        warnings.filterwarnings("ignore", message="Unrecognized options detected.*")
        res = milp(objective, integrality=np.ones(size), bounds=Bounds(np.zeros(size), np.full(size, np.inf)),
                   constraints=LinearConstraint(np.array(cons), np.array(lbs), np.array(ubs)),
                   options={"time_limit": 35, "mip_rel_gap": 0.0, "threads": 1, "random_seed": 0})
    result = {"route": route, "targets": [STATS[s] for s in targets],
              "common_only": common_only,
              "target_stat_centers": means, "target_stat_tolerance": 3,
              "side_band_tolerance": 10 if side_bounds else None,
              "soft_snapshot_bands": soft_snapshot_bands,
              "optimizer_status": int(res.status), "optimizer_message": res.message,
              "witness_found": res.x is not None}
    if res.x is None:
        return result
    counts = np.rint(res.x[:nx]).astype(int).reshape((10, n)).tolist()
    allocated, paid, waste = [0] * 9, [0] * 9, 0
    trace, festivals, year_ends = [], [], []
    for idx, action in enumerate(schedule, 1):
        phase = action["phase"]
        available = [j for j, opt in enumerate(opts) if opt["mode"] == action["mode"] and counts[phase][j] > 0]
        j = min(available, key=lambda j: (sum(max(0, paid[s] + opts[j]["xp"][s] - CAP_XP) for s in range(9)), j))
        counts[phase][j] -= 1
        before = waste
        for stat, xp in enumerate(opts[j]["xp"]):
            allocated[stat] += xp
            waste += max(0, paid[stat] + xp - CAP_XP)
            paid[stat] = min(CAP_XP, paid[stat] + xp)
        trace.append({"sequence": idx, **action, "curriculum": opts[j]["name"],
                      **{STATS[s] + "_award": opts[j]["xp"][s] for s in range(9)},
                      "stats_after_action": "/".join(str(inverse("primary_1305", x)["stat"]) for x in paid),
                      "cap_waste_this_action": waste - before})
        if (idx - 1) % 96 == 11:
            stats = [inverse("primary_1305", x)["stat"] for x in paid]
            festivals.append({"year": action["year"], "elapsed_slots": idx,
                              "stats": stats, "paid_xp": paid.copy(),
                              "raw_allocated_xp": allocated.copy()})
        if idx % 96 == 0:
            for event in [e for e in events if e["year"] == action["year"]]:
                for stat, xp in enumerate(event["xp"]):
                    allocated[stat] += xp
                    waste += max(0, paid[stat] + xp - CAP_XP)
                    paid[stat] = min(CAP_XP, paid[stat] + xp)
            year_ends.append({"year": action["year"], "stats": [inverse("primary_1305", x)["stat"] for x in paid],
                              "paid_xp": paid.copy(), "raw_allocated_xp": allocated.copy()})
    assert not any(x for row in counts for x in row)
    assert all(paid[s] == CAP_XP for s in targets)
    if not soft_snapshot_bands:
        assert all(abs(row["stats"][s] - means[y]) <= 3 for y, row in enumerate(festivals) for s in targets)
    if side_bounds:
        assert all(abs(row["stats"][s] - side_reference[y]["stats"][s]) <= 10
                   for y, row in enumerate(festivals) for s in range(9) if s not in targets)
    assert sum(allocated) == (6110 if route == "normal" else 7680) + (930 if common_only else 1200)
    assert sum(paid) + waste == sum(allocated)
    output_csv = HERE / "milp_witnesses" / f"{'common_' if common_only else ''}temporal_{route}_{'side10' if side_bounds else 'free_side'}{'_soft' if soft_snapshot_bands else ''}_480_actions.csv"
    with output_csv.open("w", encoding="utf-8-sig", newline="") as handle:
        writer = csv.DictWriter(handle, fieldnames=list(trace[0]))
        writer.writeheader(); writer.writerows(trace)
    result.update({"mip_gap": float(res.mip_gap), "festival_snapshots": festivals,
                   "year_end_snapshots": year_ends,
                   "final_stats": year_ends[-1]["stats"], "cap_waste_xp": waste,
                   "raw_allocated_xp": allocated, "total_xp": sum(allocated),
                   "action_sequence_csv": str(output_csv),
                   "curriculum_counts": dict(Counter(row["curriculum"] for row in trace))})
    if soft_snapshot_bands:
        result["minimum_total_snapshot_bound_relaxation_xp"] = int(round(sum(res.x[no + 9:])))
    return result


def main() -> None:
    results = []
    for route, targets, means in [("normal", [0, 1, 2], [14, 42, 61, 76, 90]),
                                   ("tight", [0, 1, 2, 3, 4, 5], [14, 42, 61, 76, 89])]:
        bounded = solve_case(route, targets, means, True)
        results.append(bounded)
        print(json.dumps({"route": route, "side10": True, "found": bounded["witness_found"],
                          "status": bounded["optimizer_status"], "final": bounded.get("final_stats")}), flush=True)
        if not bounded["witness_found"]:
            free = solve_case(route, targets, means, False)
            results.append(free)
            print(json.dumps({"route": route, "side10": False, "found": free["witness_found"],
                              "status": free["optimizer_status"], "final": free.get("final_stats")}), flush=True)
            if not free["witness_found"]:
                soft = solve_case(route, targets, means, False, True)
                results.append(soft)
                print(json.dumps({"route": route, "soft": True, "found": soft["witness_found"],
                                  "relaxation_xp": soft.get("minimum_total_snapshot_bound_relaxation_xp")}), flush=True)
    output = {"date": "2026-10-20", "status": "Temporal proposal curriculum feasibility only",
              "stat_order": STATS, "cap_xp": CAP_XP,
              "curriculum": curriculum(False), "events_fixed_uniform9": event_catalog(list(range(9))),
              "assumptions": [
                  "Existing480mode actions retained; phase counts fixed for first12 and remaining84 actions per year.",
                  "Old7training patterns scaled to8/4/4, with newly proposed13NPC work/learning and other reward curricula.",
                  "Fixed64uniform-stat event vectors, annual XP250/265/250/265/170, paid at year end as a conservative synthetic timing.",
                  "April target stat bands are center±3, final target caps1305XP. Side stats±10 attempted separately.",
                  "This verifies one proposed reward/action path can meet April growth bands AND final caps together.",
                  "Annual ranks are not computed here; actual nine-stat festival snapshots are supplied for NPC comparison.",
                  "NPC-specific wages, unlock dates and relationship gates are still unvalidated; this is not runtime behavior proof.",
              ], "cases": results}
    path = HERE / "temporal_curriculum_results.json"
    path.write_text(json.dumps(output, ensure_ascii=False, indent=2), encoding="utf-8")
    json.loads(path.read_text(encoding="utf-8"))
    summary = ["축제시점 성장구간 + 최종cap 동시 충족 MILP", "2026-10-20", "", *output["assumptions"], ""]
    for case in results:
        summary.append(f"{case['route']} side={case['side_band_tolerance']} soft={case['soft_snapshot_bands']} found={case['witness_found']} status={case['optimizer_status']}")
        if case["witness_found"]:
            summary.append("  축제9능력: " + str([r["stats"] for r in case["festival_snapshots"]]))
            summary.append("  연말9능력: " + str([r["stats"] for r in case["year_end_snapshots"]]))
            summary.append(f"  최종={case['final_stats']}, 총XP={case['total_xp']}, cap낭비={case['cap_waste_xp']}")
    (HERE / "temporal_curriculum_summary.txt").write_text("\n".join(summary) + "\n", encoding="utf-8")
    assert len(json.loads(path.read_text(encoding="utf-8"))["cases"]) == len(results)


if __name__ == "__main__":
    main()
