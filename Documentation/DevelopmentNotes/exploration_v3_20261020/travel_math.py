"""Exact integer-tile travel bounds for the proposed exploration v3 model.

Only writes travel_math.json beside this script. No game/Notion edits.
Movement time is rational seconds; the final tile count is an integer.
"""
from __future__ import annotations

from fractions import Fraction
import json
import math
from pathlib import Path

HERE = Path(__file__).resolve().parent
M_VALUES = [10, 20, 30, 50, 100]
MODELS = {
    "fixed_100_per_day": {"formula": "daily_tiles=100", "alpha": None},
    "linear_alpha_0_01": {"formula": "daily_tiles=100*(1+0.01*(M-10))", "alpha": Fraction(1, 100)},
    "linear_alpha_0_015": {"formula": "daily_tiles=100*(1+0.015*(M-10))", "alpha": Fraction(15, 1000)},
    "linear_alpha_0_02": {"formula": "daily_tiles=100*(1+0.02*(M-10))", "alpha": Fraction(2, 100)},
    "proportional_M": {"formula": "daily_tiles=10*M; baseline100/day when M=10", "alpha": None},
}


def daily_speed(model: str, maximum: int) -> Fraction:
    if model == "fixed_100_per_day":
        return Fraction(100)
    if model == "proportional_M":
        return Fraction(10 * maximum)
    return 100 * (1 + MODELS[model]["alpha"] * (maximum - 10))


def ceil_fraction(value: Fraction) -> int:
    return -(-value.numerator // value.denominator)


def optimize(maximum: int, time_hours: int, camp_hours: int, battle_hours: int,
             speed_per_day: Fraction, reserve_fraction: Fraction = Fraction(0)) -> dict:
    available = (time_hours - battle_hours) * 3600
    camp_seconds = camp_hours * 3600
    continuous_tiles = 10 * maximum
    required_reserve = maximum * reserve_fraction
    choices = []
    for camps in range(available // camp_seconds + 1):
        move_seconds_available = available - camps * camp_seconds
        time_bound = speed_per_day * move_seconds_available / 86400
        # c full-capacity earlier legs plus the final reserve-constrained leg.
        margin_bound = continuous_tiles * camps + 10 * (maximum - required_reserve)
        tiles = math.floor(min(time_bound, margin_bound))
        elapsed_move = Fraction(tiles * 86400, 1) / speed_per_day
        elapsed = elapsed_move + camps * camp_seconds + battle_hours * 3600
        assert elapsed <= time_hours * 3600
        assert tiles <= margin_bound and tiles <= time_bound
        # For a given camp count, consume earlier legs first. A camp at the
        # endpoint is valid when it is needed to preserve final margin.
        remaining, legs = tiles, []
        for _ in range(camps):
            leg = min(continuous_tiles, remaining)
            legs.append(leg); remaining -= leg
        legs.append(remaining)
        ending_margin = Fraction(maximum) - Fraction(legs[-1], 10)
        assert ending_margin >= required_reserve
        assert all(0 <= leg <= continuous_tiles for leg in legs)
        choices.append({
            "tiles": tiles, "camps": camps,
            "legs_tiles": legs,
            "time_bound_tiles_before_floor": float(time_bound),
            "margin_bound_tiles_before_floor": float(margin_bound),
            "movement_hours": float(elapsed_move / 3600),
            "camp_hours_total": camps * camp_hours,
            "battle_hours": battle_hours,
            "elapsed_seconds_exact_fraction": str(elapsed),
            "elapsed_seconds_rounded_up_for_display": ceil_fraction(elapsed),
            "elapsed_hours": float(elapsed / 3600),
            "remaining_seconds_exact_fraction": str(time_hours * 3600 - elapsed),
            "ending_margin_with_earlier_legs_filled": float(ending_margin),
        })
    # Maximum distance; fewer camps breaks ties. No gratuitous last camp.
    best = max(choices, key=lambda x: (x["tiles"], -x["camps"]))
    return {
        "M": maximum, "time_budget_hours": time_hours,
        "camp_duration_hours": camp_hours, "battle_time_hours": battle_hours,
        "reserve_fraction": float(reserve_fraction),
        "continuous_tiles_before_camp": continuous_tiles,
        "speed_tiles_per_day": float(speed_per_day),
        "speed_tiles_per_hour": float(speed_per_day / 24),
        "speed_tiles_per_day_exact_fraction": str(speed_per_day),
        "best": best,
        "candidates_examined": len(choices),
    }


def main() -> None:
    tables = {}
    for model in MODELS:
        rows = []
        for maximum in M_VALUES:
            for duration in [72, 96]:
                for camp in [6, 8]:
                    for battle in [0, 1]:
                        rows.append(optimize(maximum, duration, camp, battle, daily_speed(model, maximum)))
        tables[model] = rows
    reserve_tables = {}
    for model in ["fixed_100_per_day", "linear_alpha_0_01", "linear_alpha_0_015", "linear_alpha_0_02"]:
        reserve_tables[model] = [
            optimize(maximum, duration, camp, battle, daily_speed(model, maximum), Fraction(3, 10))
            for maximum in M_VALUES for duration in [72, 96]
            for camp in [6, 8] for battle in [0, 1]]

    # Independently check small models via distance feasibility enumeration.
    for model in ["fixed_100_per_day", "linear_alpha_0_015"]:
        for maximum in M_VALUES:
            for duration in [72, 96]:
                for camp in [6, 8]:
                    for battle in [0, 1]:
                        speed = daily_speed(model, maximum)
                        chosen = optimize(maximum, duration, camp, battle, speed)["best"]
                        theoretical_max = math.floor(speed * Fraction(duration - battle, 24))
                        feasible = []
                        for distance in range(theoretical_max + 1):
                            required_camps = max(0, ceil_fraction(Fraction(distance, 10 * maximum)) - 1)
                            hours = Fraction(distance * 24, 1) / speed + required_camps * camp + battle
                            if hours <= duration:
                                feasible.append(distance)
                        assert chosen["tiles"] == max(feasible)

    plateau = []
    for duration in [72, 96]:
        for battle in [0, 1]:
            tile_cap = math.floor(Fraction(100 * (duration - battle), 24))
            plateau.append({"hours": duration, "battle_hours": battle,
                            "time_only_cap_integer_tiles": tile_cap,
                            "minimum_integer_M_for_no_camp_time_cap": ceil_fraction(Fraction(tile_cap, 10)),
                            "camp6_and_camp8_agree_above_threshold": True})
    sensitivity = []
    for model, rows in tables.items():
        for maximum in M_VALUES:
            for duration in [72, 96]:
                for battle in [0, 1]:
                    c6 = next(r for r in rows if (r["M"], r["time_budget_hours"], r["battle_time_hours"], r["camp_duration_hours"]) == (maximum, duration, battle, 6))
                    c8 = next(r for r in rows if (r["M"], r["time_budget_hours"], r["battle_time_hours"], r["camp_duration_hours"]) == (maximum, duration, battle, 8))
                    sensitivity.append({"model": model, "M": maximum, "hours": duration,
                                        "battle_hours": battle, "camp6_tiles": c6["best"]["tiles"],
                                        "camp8_tiles": c8["best"]["tiles"],
                                        "camp6_camps": c6["best"]["camps"], "camp8_camps": c8["best"]["camps"],
                                        "distance_advantage_of_camp6": c6["best"]["tiles"] - c8["best"]["tiles"]})
    output = {
        "date": "2026-10-20", "status": "Proposed travel arithmetic; not applied to runtime or Notion",
        "model_formulas": {key: value["formula"] for key, value in MODELS.items()},
        "inputs": {"M_values": M_VALUES, "slot_hours": [72, 96], "camp_hours": [6, 8],
                   "battle_hours": [0, 1], "movement_margin_cost_per_tile": .1,
                   "auto_collection_hours": 0, "auto_return_hours": 0},
        "distance_formula": "D(c)=floor(min(v_day*(T-b-c*h)/24,10*M*(c+1-r))); maximize over integer c>=0 with T-b-c*h>=0. r is final reserve fraction; tie chooses fewer camps.",
        "rounding_policy": {
            "field": "Maintain fractional current margin while moving, do not round every tile.",
            "battle": "Round current margin half up once on battle entry; after battle apply integer remainder back to field. These distance tables isolate battle time only and assume zero net margin change from battle damage or rounding.",
            "unmodeled_distance_effect": "One battle-entry half-up can change margin by at most0.5, equivalent to at most5tiles before integer/tie details; no timing optimization is claimed.",
        },
        "assumptions": [
            "Start current margin equals maximumM. Continuous movement capacity is10M integer tiles.",
            "Every camp restores current margin toM; camping is allowed anywhere, including at zero margin outside combat. Zero field margin means camp is needed, not KO.",
            "Movement speed is constant for a given maximumM during the slot; it does not slow as current margin is consumed.",
            "Camps do not change speed or maximumM. Camp6/8hours, battle1hour, zero-time collection and zero-time automatic return share one72/96hour budget.",
            "No path detour, depth gate, weather, NPC interaction time, battle-induced margin loss, camp item restriction or encounter-rate model is included.",
            "Distances are integer tiles. Time is exact rational seconds internally; displaying ceil(total seconds) is separate from decision math. No per-tile duration rounding is performed.",
            "The30% final-margin tables are optional preservation scenarios, not a new mandatory return rule. Battles may still cause additional margin loss in actual play.",
            "Battles are allowed whenever specified; encounter location and encounter probability are not optimized.",
            "The proportional_M model means daily speed10M to preserve M10=100/day, rather than literally M tiles/hour which would violate the requested baseline.",
        ],
        "unreserved_results": tables,
        "optional_final_reserve_30_percent_results": reserve_tables,
        "fixed_speed_plateau": plateau,
        "camp6_vs_camp8": sensitivity,
        "recommendation": {
            "daily_speed_formula": "100*(1+alpha*(M-10))",
            "reasonable_alpha_range": [.01, .015],
            "why": "Preserves100/day atM10 and makes highM travel faster as well as longer. Alpha0.01~0.015 is an initial slower-growth option; the modeled M100 four-day no-battle speed-only range is760~940tiles, not a user-required limit.",
            "alpha_0_02_scale_comparison": "M100 daily280 yields1050tiles with one6hcamp, or1026tiles with one8hcamp, in96h. Crossing1000is a scale comparison, not a prohibition or evidence of unsuitability; map lengths remain to be designed.",
            "proportional_M_scale_comparison": "M100 daily1000 gives2500/3250tiles in72/96hours with6hcamping. This is a linear10x growth option; appropriateness depends on future map lengths.",
            "optional_design_reference": {
                "hypothetical_reference": "Only if a future design independently chooses a speed-only96h distance below1000tiles atM100; this is not a user requirement or an adopted distance cap.",
                "alpha_bound": "alpha<1/60 (approximately0.0166667); alpha0.015 gives940tiles.",
            },
        },
        "checks": "passed: exact rational-time feasibility, segment capacity and reserve checks; independent distance-by-distance minimum-camp enumeration for fixed and alpha0.015 models",
    }
    path = HERE / "travel_math.json"
    path.write_text(json.dumps(output, ensure_ascii=False, indent=2), encoding="utf-8")
    reloaded = json.loads(path.read_text(encoding="utf-8"))
    assert len(reloaded["unreserved_results"]) == 5
    print(json.dumps({"models": 5, "unreserved_cases": sum(len(x) for x in tables.values()),
                      "reserve_cases": sum(len(x) for x in reserve_tables.values()), "checks": "passed"}))
    for model in ["fixed_100_per_day", "linear_alpha_0_01", "linear_alpha_0_015", "linear_alpha_0_02", "proportional_M"]:
        print(model)
        for maximum in M_VALUES:
            summaries = []
            for duration in [72, 96]:
                for camp in [6, 8]:
                    pair = [next(r for r in tables[model] if (r["M"], r["time_budget_hours"], r["camp_duration_hours"], r["battle_time_hours"]) == (maximum, duration, camp, battle))["best"] for battle in [0, 1]]
                    summaries.append(f"{duration}h/c{camp}:{pair[0]['tiles']}({pair[0]['camps']})/{pair[1]['tiles']}({pair[1]['camps']})")
            print(maximum, " ".join(summaries))


if __name__ == "__main__":
    main()
