"""Exploration v5 initial coefficients, exact travel, and discovery expectation.

Only writes math_checks.json beside this script. All coefficients remain
proposals. No Unity/Notion/source changes, map distances, or Monte Carlo.
"""
from __future__ import annotations

from fractions import Fraction
import json
import math
from pathlib import Path

HERE = Path(__file__).resolve().parent
LEVELS = [10, 30, 50, 70, 100]


def rates(level: int) -> dict:
    find = Fraction(1, 4) + Fraction(3 * (level - 10), 500)
    escape = Fraction(1, 5) + Fraction(3 * (level - 10), 500)
    return {
        "level": level,
        "normal_find": float(find),
        "real_unopened_chest_discovery_given_reached": float(find),
        "escape": float(escape),
        "escape_attempt_hours": .25,
        "escape_success_total_hours": .25,
        "escape_failure_total_hours": 1.25,
        "expected_escape_priority_encounter_hours": float(Fraction(5, 4) - escape),
        "confront_directly_hours": 1,
    }


def travel(E: int, I: int, C: int, hours: int, camp_hours: int = 6, battle_hours: Fraction | int = 0) -> dict:
    maximum = (E + I + C) // 3
    daily = Fraction(100) + Fraction(3 * (E - 10), 2)
    capacity = 10 * maximum
    choices = []
    for camps in range((hours - battle_hours) // camp_hours + 1):
        moving_hours = hours - battle_hours - camps * camp_hours
        time_bound = daily * moving_hours / 24
        distance = math.floor(min(time_bound, capacity * (camps + 1)))
        elapsed_hours = Fraction(distance * 24, 1) / daily + camps * camp_hours + battle_hours
        assert elapsed_hours <= hours
        assert distance <= capacity * (camps + 1)
        choices.append((distance, -camps, elapsed_hours))
    distance, negative_camps, elapsed = max(choices, key=lambda x: (x[0], x[1]))
    nodes = distance // 20
    p = rates(I)
    expected_candidates = distance / 20
    general = expected_candidates * p["normal_find"]
    return {
        "E": E, "I": I, "C": C, "M": maximum,
        "daily_tiles": float(daily), "continuous_tiles": capacity,
        "slot_hours": hours, "camp_hours": camp_hours, "battle_hours": float(battle_hours),
        "optimal_integer_distance": distance, "optimal_camps": -negative_camps,
        "elapsed_hours": float(elapsed), "elapsed_seconds_exact_fraction": str(elapsed * 3600),
        "comparison_only_fixed_20tile_checkpoint_count": nodes,
        "candidate_generation_probability_per_tile": .05,
        "expected_random_candidate_nodes": expected_candidates,
        "normal_find_probability": p["normal_find"],
        "expected_normal_find_events": general,
        "expected_normal_finds_if_N_saved_candidates_equal_fixed_checkpoint_count": nodes * p["normal_find"],
        "chest_probability_if_exactly_one_real_unopened_node_is_reached": p["real_unopened_chest_discovery_given_reached"],
        "escape_probability_for_one_attempt": rates(C)["escape"],
    }


def main() -> None:
    probability_table = [rates(x) for x in LEVELS]
    cases = [travel(E, I, C, h, camp, b) for E in LEVELS for I in LEVELS for C in LEVELS
             for h in [72, 96] for camp in [6, 8] for b in [0, 1]]
    escape_time_cases = [travel(E, I, C, h, camp, b) for E in LEVELS for I in LEVELS for C in LEVELS
                         for h in [72, 96] for camp in [6, 8] for b in [Fraction(1, 4), Fraction(5, 4)]]
    profiles = [{"name": f"balanced_{x}", "E": x, "I": x, "C": x} for x in LEVELS]
    for x in [30, 50, 70, 100]:
        for axis in ["E", "I", "C"]:
            profile = {"name": f"specialist_{axis}_{x}", "E": 10, "I": 10, "C": 10}
            profile[axis] = x
            profiles.append(profile)
    representative = []
    for p in profiles:
        representative.append({**p, "results": [r for r in cases if (r["E"], r["I"], r["C"]) == (p["E"], p["I"], p["C"])]})
    comparisons = []
    for x in [30, 50, 70, 100]:
        for h in [72, 96]:
            e, i = travel(x, 10, 10, h), travel(10, x, 10, h)
            ni, ne = i["expected_random_candidate_nodes"], e["expected_random_candidate_nodes"]
            required_p = ne * .25 / ni
            comparisons.append({"specialization_level": x, "hours": h, "camp_hours": 6,
                                "execution_specialist": e, "insight_specialist": i,
                                "minimum_insight_p_to_match_execution_expected_normal_finds": required_p,
                                "minimum_insight_slope_to_match_at_this_profile": (required_p - .25) / (x - 10),
                                "note": "Equal M because the same three-axis sum; faster E creates more random candidate-node opportunities. This does not imply identical routes or map availability."})
    # Independent minimum-camp calculation for all17 representative profiles.
    for profile in representative:
        for row in profile["results"]:
            cap = row["continuous_tiles"]
            daily = Fraction(100) + Fraction(3 * (row["E"] - 10), 2)
            exact_event_hours = Fraction(str(row["battle_hours"]))
            theoretical = math.floor(daily * (row["slot_hours"] - exact_event_hours) / 24)
            distances = []
            for d in range(theoretical + 1):
                camps = max(0, (d + cap - 1) // cap - 1)
                if Fraction(d * 24, 1) / daily + camps * row["camp_hours"] + exact_event_hours <= row["slot_hours"]:
                    distances.append(d)
            assert max(distances) == row["optimal_integer_distance"]
    for row in cases + escape_time_cases:
        assert 0 <= row["normal_find_probability"] <= 1
        assert 0 <= row["chest_probability_if_exactly_one_real_unopened_node_is_reached"] <= 1
        assert 0 <= row["escape_probability_for_one_attempt"] <= 1
    output = {
        "date": "2026-10-20", "status": "INITIAL PROPOSAL math; not implemented or locked",
        "axis_formulas": {"E": "(STA+AGI+DEX)/3", "I": "(KNOW+OBS+PRED)/3", "C": "(EMP+LEAD+CREA)/3",
                          "M": "floor((E+I+C)/3)=floor(mean of all9stats)",
                          "daily_tiles": "100+1.5*(E-10)", "continuous_tiles": "10*M"},
        "initial_probability_formulas": {"normal_find": "0.25+0.006*(I-10)",
                                         "real_unopened_chest_discovery_given_reached": "same p_find(I)",
                                         "escape_once": "0.20+0.006*(C-10)"},
        "probability_table": probability_table,
        "travel_formula": "For c camps: D=floor(min(Vday*(T-b-c*h)/24,10*M*(c+1))); maximize integer D, break ties by fewer camps.",
        "all_125_axis_profiles_8_travel_cases_each": cases,
        "additional_escape_success_and_failure_time_cases": escape_time_cases,
        "representative_profiles": representative,
        "execution_vs_insight_loot_comparisons": comparisons,
        "loot_models": {
            "shared_assumptions": [
                "Ordinary candidate location is random: each fresh traversed tile has q0.05 chance of one candidate, giving average one per20tiles. Seed at departure and save generated candidates during travel.",
                "The expected candidate count includes the final partial20tile segment: E[N]=D/20. If actual saved candidate countN is fixed, conditional expectation isN*p_find(I).",
                "Candidate locations must not reroll on save/load. Between-expedition ordinary-resource regeneration remains for later design; it is separate from the chest retry proposal.",
                "One successful normal-material roll means one find event, not a fixed item quantity. Expected material units additionally multiply by expected bundle size.",
                "Checks and popup collection cost zero time. At most one normal find event per generated ordinary candidate in this model.",
                "Each actual chest has its own unopened flag. Opening is once per chest per five-year playthrough; an opened chest has discovery probability0. This is not one chest total per expedition or per playthrough.",
            ],
            "ordinary_random_candidates": {
                "expected_candidates": "D*q=D/20",
                "expected_normal_find_events": "D*q*p_find(I)",
                "conditional_on_saved_actual_N": "N*p_find(I)",
                "per_fresh_tile_success_probability": "q*p_find(I)",
                "interpretation": "One random-location candidate generation followed by one insight find test. No chest is randomly created by this ordinary-candidate roll.",
            },
            "real_hidden_chest_nodes": {
                "conditional_on_reaching_one_unopened_node": "p_find(I)",
                "with_unresolved_location": "P(reach that real unopened node)*p_find(I)",
                "uniform_location_illustration_without_map_lengths": "Only if placement is randomized uniformly among K authored eligible chest locations: P(reach)=number of those locations reached/K. These locations are separate from ordinary random candidates; no K or map distance is assigned here.",
                "interpretation": "Initial chest-operation proposal: reaching a real unopened chest node triggers the same insight find probability, at most once per chest per expedition. Failure keeps it unopened and permits another check on a later expedition. Successful discovery automatically opens it, grants its reward and sets its opened flag atomically at zero time. Each chest opens once within the five-year playthrough; multiple distinct real chests may exist. Ordinary-resource regeneration is a separate later design.",
            },
            "rejected_alternative_not_adopted": "Do not roll a separate5~14percent chest-generation probability at every ordinary20tile opportunity. That would compound rarity over distance and is not the selected design.",
            "quest_limit": "These are ambient normal-find expectations. A prepared-parcel collection guarantee is a separate initial delivery proposal, not an adopted fact established by this probability table. If quest items use random discovery checks, the earlier19visit witness is conditional on its fixed baseline successful-target demands, not a guarantee of19actual expeditions.",
        },
        "coefficient_assessment": {
            "normal_find": "Updated0.25~0.79 draft makes the insight specialist's expected total ordinary finds exceed the execution specialist in the listed30/50/70/100 specialization comparisons at72/96hours, while execution still travels farther.",
            "chest": "Real unopened chest nodes use the same find probability; rarity comes from actual world placement and one opening per chest per playthrough, not another per20tile generation roll.",
            "escape": "Retained0.20~0.74 draft leaves26percent failure at C100. One escape attempt costs0.25h; success continues exploration, failure adds1h combat. Conditional on selecting '도망친다' at the monster encounter, expected encounter time is1.25-p_escape; this is not the overall average across menu choices or a guaranteed path length.",
        },
        "escape_flow_time": {"one_attempt_only": True, "success_hours": .25, "failure_hours": 1.25,
                             "confront_hours": 1, "expected_escape_priority_hours": "Conditional on selecting '도망친다' at the monster encounter: p*0.25+(1-p)*1.25=1.25-p; not the overall average across menu choices.",
                             "common_time_boundary_reserve_hours": 1.25,
                             "boundary_rule_proposal": "At a monster encounter, show '싸운다 / 도망친다'. Apply the common1.25h boundary to both choices: do not start a new encounter when less than1.25h remains. Continue movement and automatic finds during the remaining time, then automatically return at time0. Charge only the actually taken0.25/1/1.25h encounter flow; the threshold does not cause early return.",
                             "expectation_warning": "Expected event time cannot simply be inserted into the integer-distance/camp optimizer to claim an expected maximum distance; those nonlinearities require separate conditioning."},
        "assumptions_and_limits": [
            "Profiles are mathematical axis inputs, not verified five-year XP builds. M is always recomputed from the three actual axes, never set equal to the specialized axis.",
            "Encounter probability is stat-independent and is not used to randomize the zero/one-hour travel scenarios.",
            "Enemy vigorM+k does not establish win probability; k and battle behavior are unspecified. No damage or combat resource cost is invented.",
            "Field margin loses0.1per tile, retains internal fractions, starts atM and resets toM after a6/8hour camp.",
            "Proposed return-to-field margin preserves the pre-battle fractional valueF. Combat starts at round-half-up(F), then field margin becomesF+(combat_remaining-combat_start). This applies only the combat delta and never creates a pure-rounding field gain/loss. Travel cases isolate0/0.25/1/1.25hours of event time with zero combat delta.",
            "Zero field margin permits camping and is not KO. Camp can occur when needed; no supplies or safe-site restrictions are modeled.",
            "Auto return and collection take zero time. Exact movement time uses rational seconds; tile distances are integers, no per-tile time rounding.",
            "All displayed loot expectations are conditional on independent q0.05 fresh-tile candidate generation, equal insight probability and availability. No actual map length or direction-specific14region distance is fixed here.",
        ],
        "checks": "passed:2000case feasibility and probability bounds; independent distance enumeration for17representative zero/one-hour profiles including balanced and one-axis specialists",
    }
    path = HERE / "math_checks.json"
    path.write_text(json.dumps(output, ensure_ascii=False, indent=2), encoding="utf-8")
    reloaded = json.loads(path.read_text(encoding="utf-8"))
    assert len(reloaded["all_125_axis_profiles_8_travel_cases_each"]) == 1000
    print(json.dumps({"travel_cases": len(cases), "escape_time_cases": len(escape_time_cases), "representative_profiles": len(profiles), "checks": "passed"}))
    print(json.dumps(probability_table))
    for name in ["balanced_10", "balanced_30", "balanced_50", "balanced_70", "balanced_100", "specialist_E_70", "specialist_I_70", "specialist_C_70"]:
        p = next(p for p in representative if p["name"] == name)
        print(name, json.dumps([{k: r[k] for k in ["M", "slot_hours", "battle_hours", "optimal_integer_distance", "optimal_camps", "expected_random_candidate_nodes", "expected_normal_find_events"]} for r in p["results"] if r["camp_hours"] == 6]))


if __name__ == "__main__":
    main()
