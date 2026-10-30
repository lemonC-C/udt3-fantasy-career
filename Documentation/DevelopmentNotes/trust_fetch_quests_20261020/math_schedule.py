"""Integer visit scheduling on normalized trust-fetch quest proposal.

Reads the proposal JSON, never edits it. Assumes affinity gates already met;
quest stage prerequisites, one direction/visit, three distinct targets/visit,
and at most one unit per quest per visit are enforced. MILP time limit <=55s.
"""
from __future__ import annotations

from collections import Counter
import hashlib
import json
import math
from pathlib import Path
import sys
import warnings

sys.path.insert(0, "D:/CodexData/tmp/udt_growth_math_deps")
import numpy as np
from scipy.optimize import Bounds, LinearConstraint, milp

HERE = Path(__file__).resolve().parent
SOURCE = HERE / "fetch_design_calculations.json"
DIRECTIONS = ["동쪽", "서쪽", "남쪽", "북쪽"]
ENCOUNTER = {"동쪽": .15, "서쪽": .30, "남쪽": .25, "북쪽": .40}


def optimize(quests: list[dict], length: int, timeout: int = 50) -> dict:
    nq, nd = len(quests), len(DIRECTIONS)
    nx = length * nq
    size = nx + length * nd
    cons, low, high = [], [], []
    for q, quest in enumerate(quests):
        row = np.zeros(size)
        row[q:nx:nq] = 1
        cons.append(row); low.append(quest["baseline_successful_visits"]); high.append(quest["baseline_successful_visits"])
    for t in range(length):
        row = np.zeros(size)
        row[nx + t * nd:nx + (t + 1) * nd] = 1
        cons.append(row); low.append(1); high.append(1)
        for d, direction in enumerate(DIRECTIONS):
            row = np.zeros(size)
            for q, quest in enumerate(quests):
                if quest["direction"] == direction:
                    row[t * nq + q] = 1
            row[nx + t * nd + d] = -3
            cons.append(row); low.append(-np.inf); high.append(0)
    by_key = {q["key"]: i for i, q in enumerate(quests)}
    for q, quest in enumerate(quests):
        if quest["stage"] == 1:
            continue
        prev = next(i for i, item in enumerate(quests) if item["npc"] == quest["npc"] and item["stage"] == quest["stage"] - 1)
        demand = quests[prev]["baseline_successful_visits"]
        for t in range(length):
            row = np.zeros(size)
            row[t * nq + q] = demand
            for before in range(t):
                row[before * nq + prev] = -1
            cons.append(row); low.append(-np.inf); high.append(0)
    # Direction lower bounds eliminate many equivalent impossible count splits.
    for d, direction in enumerate(DIRECTIONS):
        row = np.zeros(size)
        row[nx + d:size:nd] = 1
        minimum = math.ceil(sum(q["baseline_successful_visits"] for q in quests if q["direction"] == direction) / 3)
        cons.append(row); low.append(minimum); high.append(np.inf)
    # Break one harmless symmetry: first visit must work on a first-stage quest.
    # Already implied by precedence; force it nonempty to avoid wasted leading slots.
    row = np.zeros(size); row[:nq] = 1
    cons.append(row); low.append(1); high.append(3)
    with warnings.catch_warnings():
        warnings.filterwarnings("ignore", message="Unrecognized options detected.*")
        res = milp(np.zeros(size), integrality=np.ones(size), bounds=Bounds(np.zeros(size), np.ones(size)),
                   constraints=LinearConstraint(np.array(cons), np.array(low), np.array(high)),
                   options={"time_limit": timeout, "mip_rel_gap": 0.0, "threads": 1, "random_seed": 0})
    out = {"length_tested": length, "solver_status": int(res.status), "solver_message": res.message,
           "witness_found": res.x is not None}
    if res.x is None:
        return out
    x = np.rint(res.x[:nx]).astype(int).reshape((length, nq))
    y = np.rint(res.x[nx:]).astype(int).reshape((length, nd))
    progress = [0] * nq
    steps = []
    for t in range(length):
        direction = DIRECTIONS[int(np.argmax(y[t]))]
        selected = [q for q in range(nq) if x[t, q]]
        assert len(selected) <= 3
        assert len({quests[q]["npc"] for q in selected}) == len(selected)
        before = progress.copy()
        targets = []
        for q in selected:
            quest = quests[q]
            assert quest["direction"] == direction
            if quest["stage"] > 1:
                prev = next(i for i, item in enumerate(quests) if item["npc"] == quest["npc"] and item["stage"] == quest["stage"] - 1)
                assert before[prev] == quests[prev]["baseline_successful_visits"]
            progress[q] += 1
            assert progress[q] <= quest["baseline_successful_visits"]
            targets.append({"key": quest["key"], "npc": quest["npc"], "stage": quest["stage"],
                            "theme": quest["theme"], "depth": quest["depth"],
                            "progress_after": progress[q], "required": quest["baseline_successful_visits"],
                            "completed_on_this_visit": progress[q] == quest["baseline_successful_visits"]})
        steps.append({"visit": t + 1, "direction": direction,
                      "max_depth": max((quests[q]["depth"] for q in selected), default=0),
                      "target_count": len(selected), "targets": targets})
    assert progress == [q["baseline_successful_visits"] for q in quests]
    out.update({"schedule": steps, "visit_counts_by_direction": dict(Counter(step["direction"] for step in steps)),
                "total_target_units": sum(len(step["targets"]) for step in steps),
                "all_quest_demands_satisfied": True})
    return out


def simple_greedy(quests: list[dict]) -> dict:
    """Certificate fallback; no claim of optimality."""
    progress = [0] * len(quests)
    schedule = []
    while any(progress[i] < q["baseline_successful_visits"] for i, q in enumerate(quests)):
        ready = []
        for i, q in enumerate(quests):
            if progress[i] >= q["baseline_successful_visits"]:
                continue
            prev = next((j for j, r in enumerate(quests) if r["npc"] == q["npc"] and r["stage"] == q["stage"] - 1), None)
            if prev is None or progress[prev] == quests[prev]["baseline_successful_visits"]:
                ready.append(i)
        groups = {d: [i for i in ready if quests[i]["direction"] == d] for d in DIRECTIONS}
        # Favor early stages unlocking other directions and larger current pools.
        direction = max(DIRECTIONS, key=lambda d: (min(3, len(groups[d])), sum(4 - quests[i]["stage"] for i in groups[d]), -DIRECTIONS.index(d)))
        selected = sorted(groups[direction], key=lambda i: (quests[i]["stage"], -quests[i]["baseline_successful_visits"] + progress[i], i))[:3]
        assert selected
        targets = []
        for i in selected:
            progress[i] += 1
            q = quests[i]
            targets.append({"key": q["key"], "npc": q["npc"], "stage": q["stage"],
                            "theme": q["theme"], "depth": q["depth"], "progress_after": progress[i],
                            "required": q["baseline_successful_visits"],
                            "completed_on_this_visit": progress[i] == q["baseline_successful_visits"]})
        schedule.append({"visit": len(schedule) + 1, "direction": direction,
                         "max_depth": max(quests[i]["depth"] for i in selected),
                         "target_count": len(selected), "targets": targets})
    return {"length_tested": len(schedule), "solver_status": None,
            "solver_message": "constructive fallback, no optimality claim", "witness_found": True,
            "schedule": schedule, "visit_counts_by_direction": dict(Counter(s["direction"] for s in schedule)),
            "total_target_units": sum(s["target_count"] for s in schedule), "all_quest_demands_satisfied": True}


def sensitivity(counts: dict) -> list[dict]:
    rows = []
    for abort in [.25, .50]:
        details = []
        for direction in DIRECTIONS:
            n = counts.get(direction, 0)
            p = ENCOUNTER[direction]
            failure = p * .5 * abort
            attempts = n / (1 - failure)
            encounters = attempts * p
            interruptions = encounters * abort
            lost = interruptions * 1.5
            details.append({"direction": direction, "successful_visits_required": n,
                            "encounter_probability_per_visit": p, "pre_collection_failure_probability": failure,
                            "expected_visit_attempts": attempts, "expected_encounters": encounters,
                            "expected_interruptions": interruptions, "expected_lost_opportunity_slots": lost})
        total_visits = sum(x["expected_visit_attempts"] for x in details)
        loss = sum(x["expected_lost_opportunity_slots"] for x in details)
        rows.append({"abort_probability_given_encounter": abort, "pre_collection_encounter_share": .5,
                     "lost_slots_per_interruption_assumed": 1.5, "by_direction": details,
                     "expected_visit_attempts_total": total_visits,
                     "expected_encounters_total": sum(x["expected_encounters"] for x in details),
                     "expected_interruptions_total": sum(x["expected_interruptions"] for x in details),
                     "expected_lost_opportunity_slots_total": loss,
                     "combined_slots_ONLY_if_loss_is_a_distinct_runtime_charge": total_visits + loss})
    return rows


def main() -> None:
    source_bytes = SOURCE.read_bytes()
    source = json.loads(source_bytes.decode("utf-8"))
    quests = [q for npc in source["npcs"] for q in npc["quests"]]
    units = {d: sum(q["baseline_successful_visits"] for q in quests if q["direction"] == d) for d in DIRECTIONS}
    lower_by_direction = {d: math.ceil(units[d] / 3) for d in DIRECTIONS}
    lower = sum(lower_by_direction.values())
    assert len(quests) == 39 and sum(units.values()) == 51 and lower == 19
    optimized = optimize(quests, lower, timeout=50)
    witness = optimized if optimized["witness_found"] else simple_greedy(quests)
    length = len(witness["schedule"])
    out = {"date": "2026-10-20", "status": "PROPOSAL schedule proof; no original source or Notion changes",
           "source_path": str(SOURCE), "source_sha256": hashlib.sha256(source_bytes).hexdigest(),
           "total_quests": len(quests), "total_successful_target_units": 51,
           "units_by_direction": units, "capacity_lower_bound_by_direction": lower_by_direction,
           "lower_bound_visits": lower, "proven_constructive_upper_bound_visits": length,
           "optimality_proven": length == lower, "optimality_gap_visits": length - lower,
           "optimization_attempt": {k: v for k, v in optimized.items() if k != "schedule"},
           "witness": witness,
           "conditional_encounter_sensitivity": sensitivity(witness["visit_counts_by_direction"]),
           "assumptions_and_limits": [
               "All affinity30/60/90 thresholds and regional access are already available; this does not prove they occur in an actual life schedule.",
               "One visit chooses one direction and up to three distinct quest targets; within that direction any listed depth is reachable.",
               "Each quest advances at most once per visit. An NPC's next stage starts only after the previous stage is complete and the visit has returned.",
               "The baseline successful-visit requirements are the normalized proposal's1/2 values, not the obsolete universal1/2/3 stage assumption.",
               "The19-visit optimum applies only to fixed assigned quest routes and each quest's baseline target-visit demand. It is not an absolute minimum for the live game: shared-resource leftovers or freely substituting alternate collection sites may reduce visits.",
               "Depth and movement have no added cost or separate visits in this combinatorial model; enemy frequency and energy/fatigue are not part of the optimality proof.",
               "Sensitivity assumes half of encounters occur before useful collection, and interruption probability conditional on encounter is25% or50%; these are scenarios, not actual win rates.",
               "Expected visits n/(1-p*0.5*a) treats each scheduled visit as all-or-nothing and ignores partial preservation and exact route acquisition order.",
               "Encounter counts, interruption counts, and1.5-slot opportunity loss are separate estimates. Adding opportunity loss to visits is valid only if the runtime actually charges a distinct extra loss; avoid double counting.",
               "The existing75/105 exploration-action budgets and XP totals do not establish energy/fatigue/combat feasibility for this new schedule.",
           ]}
    path = HERE / "math_schedule.json"
    path.write_text(json.dumps(out, ensure_ascii=False, indent=2), encoding="utf-8")
    reloaded = json.loads(path.read_text(encoding="utf-8"))
    assert reloaded["witness"]["total_target_units"] == 51
    assert SOURCE.read_bytes() == source_bytes
    print(json.dumps({"lower": lower, "upper": length, "optimal": out["optimality_proven"],
                      "solver_status": optimized["solver_status"],
                      "direction_counts": witness["visit_counts_by_direction"],
                      "sensitivity": [{k: row[k] for k in ["abort_probability_given_encounter", "expected_visit_attempts_total", "expected_encounters_total", "expected_lost_opportunity_slots_total"]} for row in out["conditional_encounter_sensitivity"]]}, ensure_ascii=False))


if __name__ == "__main__":
    main()
