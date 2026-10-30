"""Independent growth redesign arithmetic; proposal data, no runtime writes.

Run with Python 3.10+. All profiles share ONE nine-stat XP budget. Activity
counts, event grants and free XP allocations are explicit design assumptions,
not a verified economy, legal action sequence, or a promise of actual rewards.
"""
from __future__ import annotations

import json
from fractions import Fraction
from pathlib import Path

HERE = Path(__file__).resolve().parent
START, CAP, STAT_COUNT, SLOTS_YEAR, YEARS = 10, 100, 9, 96, 5


def next_xp(name: str, stat: int) -> int:
    assert START <= stat < CAP
    if name == "original_2700":
        return 8 + (stat - 10) // 2
    if name == "gentle_1170":
        return 6 + (stat - 10) // 6
    if name == "recommended_1260":
        return 7 + (stat - 10) // 6
    if name == "primary_1305":
        return 6 + (stat - 10) // 5
    if name == "quadratic_1516":
        return 4 + (stat - 10) ** 2 // 200
    if name == "backloaded_2220":
        return 2 + ((stat - 10) // 10) ** 2
    raise KeyError(name)


FORMULAS = {
    "original_2700": "8 + floor((S-10)/2)",
    "gentle_1170": "6 + floor((S-10)/6)",
    "recommended_1260": "7 + floor((S-10)/6)",
    "primary_1305": "6 + floor((S-10)/5)",
    "quadratic_1516": "4 + floor((S-10)^2/200)",
    "backloaded_2220": "2 + floor((S-10)/10)^2",
}


def cumulative(name: str, target: int) -> int:
    assert START <= target <= CAP
    return sum(next_xp(name, stat) for stat in range(START, target))


def inverse(name: str, xp: Fraction | int) -> dict:
    assert xp >= 0
    stat, remainder = START, Fraction(xp)
    while stat < CAP and remainder >= next_xp(name, stat):
        remainder -= next_xp(name, stat)
        stat += 1
    return {
        "stat": stat,
        "allocated_xp": float(xp),
        "paid_xp": cumulative(name, stat),
        "progress_xp": float(remainder) if stat < CAP else 0,
        "cap_overflow_xp": float(remainder) if stat == CAP else 0,
    }


def profile(name: str, budget: Fraction | int, shares: list[Fraction]) -> dict:
    assert len(shares) == STAT_COUNT and sum(shares) == 1
    results = [inverse(name, Fraction(budget) * share) for share in shares]
    paid = sum(item["paid_xp"] for item in results)
    progress = sum(item["progress_xp"] for item in results)
    waste = sum(item["cap_overflow_xp"] for item in results)
    assert abs(float(budget) - paid - progress - waste) < 1e-7
    return {
        "budget": float(budget),
        "stats": [item["stat"] for item in results],
        "cap_count": sum(item["stat"] == CAP for item in results),
        "paid_xp": paid,
        "progress_xp": progress,
        "cap_overflow_xp": waste,
        "shares": [float(share) for share in shares],
        "field_geometric_means": [
            round((results[i]["stat"] * results[i + 1]["stat"] * results[i + 2]["stat"]) ** (1 / 3), 6)
            for i in (0, 3, 6)
        ],
        "music_arithmetic_mean": sum(item["stat"] for item in results[6:9]) / 3,
    }


RATES = {"train": 12, "work": 14, "learn": 40, "visit": 0,
         "home_rest": 0, "friend_rest": 8, "explore": 24, "quest": 24}
COUNTS = {
    "normal": {"train": 18, "work": 25, "learn": 4, "visit": 10,
               "home_rest": 16, "friend_rest": 8, "explore": 8, "quest": 7},
    "tight": {"train": 35, "work": 24, "learn": 10, "visit": 2,
              "home_rest": 10, "friend_rest": 4, "explore": 8, "quest": 3},
}
EVENT_XP_TOTAL = 1200


def target_cap_shares(name: str, total: int, count: int, indices: list[int]) -> list[Fraction]:
    assert len(indices) == count
    cap_xp = cumulative(name, CAP)
    remainder = total - count * cap_xp
    assert remainder >= 0
    return [Fraction(cap_xp, total) if i in indices else
            Fraction(remainder, total * (STAT_COUNT - count)) for i in range(STAT_COUNT)]


def main() -> None:
    for name in FORMULAS:
        costs = [next_xp(name, stat) for stat in range(10, 100)]
        assert all(a <= b for a, b in zip(costs, costs[1:]))
        for stat in range(10, 101):
            xp = cumulative(name, stat)
            assert inverse(name, xp)["stat"] == stat
            if stat > 10:
                assert inverse(name, Fraction(xp) - Fraction(1, 100))["stat"] == stat - 1

    routes = {}
    for route, counts in COUNTS.items():
        assert sum(counts.values()) == SLOTS_YEAR
        annual_activity = sum(counts[key] * RATES[key] for key in counts)
        routes[route] = {
            "counts_per_year": counts,
            "slot_total_five_years": sum(counts.values()) * YEARS,
            "activity_xp_per_year": annual_activity,
            "activity_xp_five_years": annual_activity * YEARS,
            "event_xp_five_years": EVENT_XP_TOTAL,
            "total_xp_five_years": annual_activity * YEARS + EVENT_XP_TOTAL,
        }
    assert routes["normal"]["total_xp_five_years"] == 6950
    assert routes["tight"]["total_xp_five_years"] == 8460

    result = {
        "date": "2026-10-20",
        "status": "Proposal arithmetic; no Notion, runtime, or original HTML was modified.",
        "stat_count": STAT_COUNT,
        "stat_count_note": "Current source has nine stats. User's expression 'ten' requires clarification; no tenth stat invented.",
        "start_stat": START, "cap": CAP, "years": YEARS,
        "slots_per_year": SLOTS_YEAR,
        "festival_elapsed_slots": [12 + year * SLOTS_YEAR for year in range(YEARS)],
        "assumptions": [
            "New activity rates and 1200 event XP are a provisional route-design scenario provided by the XP-route agent.",
            "No activity multiplier or reward is official until adopted. The 1200 event XP is not a sum of actual verified event rewards.",
            "Exact ordering, money, fatigue, prerequisites, route access and fixed XP secondary allocations are NOT validated here.",
            "Calendar model: March start, April midpoint festival, 12 elapsed slots. Exact approved festival half is unresolved.",
            "Uniform accrual is a comparison assumption; event timing sensitivity is separately shown.",
            "Nine stats share one budget. A stat reaching 100 consumes its full cumulative XP; overflow is not silently recycled.",
            "Target-cap profiles are allocation feasibility examples, not optimal executable life schedules.",
            "3 caps in ordinary play is an attainable target, not a hard mathematical maximum or an ending requirement.",
        ],
        "provisional_activity_xp_rates": RATES,
        "routes": routes,
        "candidate_curves": {},
        "recommended_profiles": {},
    }
    for name, formula in FORMULAS.items():
        cap_cost = cumulative(name, CAP)
        result["candidate_curves"][name] = {
            "formula": formula,
            "next_xp_at_10_30_50_70_90_99": [next_xp(name, stat) for stat in [10, 30, 50, 70, 90, 99]],
            "cumulative_anchors": {str(stat): cumulative(name, stat) for stat in range(10, 101, 10)},
            "three_caps_only": 3 * cap_cost,
            "six_caps_only": 6 * cap_cost,
            "seven_caps_only": 7 * cap_cost,
            "nine_caps_only": STAT_COUNT * cap_cost,
            "three_caps_other_six_50": 3 * cap_cost + 6 * cumulative(name, 50),
            "six_caps_other_three_50": 6 * cap_cost + 3 * cumulative(name, 50),
            "absolute_cap_count_upper_bound_by_route": {
                route: min(STAT_COUNT, data["total_xp_five_years"] // cap_cost)
                for route, data in routes.items()},
        }

    name = "recommended_1260"
    assert cumulative(name, 100) == 1260
    for route, cap_count, indices in [("normal", 3, [0, 1, 2]),
                                       ("normal_crossfield", 3, [0, 3, 6]),
                                       ("tight", 6, [0, 1, 2, 3, 4, 5])]:
        source_route = "normal" if route.startswith("normal") else route
        data = routes[source_route]
        total = data["total_xp_five_years"]
        shares = target_cap_shares(name, total, cap_count, indices)
        final = profile(name, total, shares)
        assert final["cap_count"] == cap_count and final["cap_overflow_xp"] == 0
        festivals = [
            {"festival": year + 1, "elapsed_slots": year * SLOTS_YEAR + 12,
             **profile(name, Fraction(total * (year * SLOTS_YEAR + 12), SLOTS_YEAR * YEARS), shares)}
            for year in range(YEARS)]
        annual_ends = [
            {"year": year, **profile(name, Fraction(total * year, YEARS), shares)}
            for year in range(1, YEARS + 1)]
        event_timing = []
        annual_event = Fraction(EVENT_XP_TOTAL, YEARS)
        for year in range(YEARS):
            past_activity = data["activity_xp_per_year"] * Fraction(year * SLOTS_YEAR + 12, SLOTS_YEAR)
            scenarios = {}
            for label, events in {
                "current_year_events_after_festival": annual_event * year,
                "events_uniform_in_year": annual_event * Fraction(year * SLOTS_YEAR + 12, SLOTS_YEAR),
                "current_year_events_before_festival": annual_event * (year + 1),
            }.items():
                scenarios[label] = profile(name, past_activity + events, shares)
            event_timing.append({"festival": year + 1, "scenarios": scenarios})
        result["recommended_profiles"][route] = {
            "target_indices": indices, "shares": [float(x) for x in shares],
            "final": final, "year_ends": annual_ends,
            "festivals_uniform_accrual": festivals, "event_timing_sensitivity": event_timing,
        }

    normal = routes["normal"]["total_xp_five_years"]
    tight = routes["tight"]["total_xp_five_years"]
    cap_xp = cumulative(name, 100)
    assert 6 * cap_xp <= tight < 7 * cap_xp
    assert tight < 9 * cap_xp
    result["concentration_requirements"] = {}
    for route, k in [("normal", 3), ("tight", 5), ("tight", 6)]:
        data = routes[route]
        needed = k * cap_xp
        evenly_shared_event_target_xp = Fraction(EVENT_XP_TOTAL * k, STAT_COUNT)
        result["concentration_requirements"][f"{route}_{k}_caps"] = {
            "target_cap_xp": needed,
            "share_of_all_xp": needed / data["total_xp_five_years"],
            "target_event_xp_if_uniform_across_nine": float(evenly_shared_event_target_xp),
            "required_activity_target_share_if_events_uniform": float((needed - evenly_shared_event_target_xp) / data["activity_xp_five_years"]),
            "required_activity_target_share_if_all_events_targeted": (needed - EVENT_XP_TOTAL) / data["activity_xp_five_years"],
        }

    result["cap_overflow_sensitivity"] = {
        "normal_75_percent_into_three_fixed_without_retarget": profile(
            name, normal, [Fraction(1, 4)] * 3 + [Fraction(1, 24)] * 6),
        "tight_90_percent_into_six_fixed_without_retarget": profile(
            name, tight, [Fraction(3, 20)] * 6 + [Fraction(1, 30)] * 3),
    }
    result["equal_allocation_comparison"] = {
        route: profile(name, data["total_xp_five_years"], [Fraction(1, STAT_COUNT)] * STAT_COUNT)
        for route, data in routes.items()
    }
    result["all_assertions"] = "passed: 455 inverse boundaries and just-below-boundary checks; monotone costs; 480-slot budgets; one-budget conservation; cap counts; no-overflow target profiles"
    HERE.mkdir(parents=True, exist_ok=True)
    (HERE / "growth_redesign_calculations.json").write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding="utf-8")
    lines = ["성장 재설계 독립 수학 검토 — 제안", "2026-10-20", "",
             "계산식 권고: NextXP(S)=7+floor((S-10)/6). 10→100 원가 1260XP.",
             "누적XP: " + ", ".join(f"{stat}: {cumulative(name, stat)}" for stat in range(10, 101, 10)),
             "", "아래 활동 횟수/XP와 사건1200은 루트 담당의 임시 검토안이며 확정 보상이 아니다."]
    for route, data in routes.items():
        lines.append(f"{route}: 연활동{data['activity_xp_per_year']}×5+사건1200={data['total_xp_five_years']}XP, 480슬롯")
    lines.extend(["", "하나의 9능력 예산으로 배분한 5년말 예시:"])
    for route, data in result["recommended_profiles"].items():
        lines.append(f"{route}: {data['final']['stats']}; cap={data['final']['cap_count']}; 낭비={data['final']['cap_overflow_xp']}")
        lines.append("  축제: " + " / ".join(str(p["stats"]) for p in data["festivals_uniform_accrual"]))
    lines.extend(["", "6cap=7560XP, 7cap=8820XP, 9cap=11340XP.",
                  "tight8460에서는 자유분배를 허용해도 최대6cap이며9cap은 불가능하다.",
                  "normal6950의 절대상한은5cap이다. 기본3cap을 설계목표로 둔 것이지3cap강제제한이 아니다.",
                  "6cap은 XP89.36%가6개타깃으로가야한다. 사건XP가9개균등이면 활동XP93.11%타깃집중이필요하다.",
                  "5cap은총XP74.47%로가능해루트조건이훨씬완화된다. 6cap은상한빌드,5cap은현실적집중목표로구분해야한다.",
                  "첫해축제는시작12슬롯후라는모형이다. 사건의실제발생일에따라첫해난도가크게바뀐다.",
                  "실제활동의경제·해금·보조XP고정분배검증은미완료이다. 이파일은총량·배분가능성계산이다.",
                  "검사: " + result["all_assertions"]])
    (HERE / "growth_redesign_math_summary.txt").write_text("\n".join(lines) + "\n", encoding="utf-8")
    print(json.dumps({"file": str(HERE / "growth_redesign_calculations.json"),
                      "recommended_cap_xp": cap_xp,
                      "routes": {r: d["total_xp_five_years"] for r, d in routes.items()},
                      "assertions": "passed"}, ensure_ascii=False))


if __name__ == "__main__":
    main()
