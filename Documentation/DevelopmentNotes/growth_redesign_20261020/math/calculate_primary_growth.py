"""Final recommendation arithmetic, 2026-10-20; proposal, not applied.

This is the primary math entry point. calculate_growth_redesign.py and
calculate_route_variants.py preserve earlier candidate comparisons.
"""
from __future__ import annotations

from fractions import Fraction
from pathlib import Path
import json

from calculate_growth_redesign import FORMULAS, cumulative, inverse, next_xp, profile, target_cap_shares
from calculate_route_variants import counts_for, largest_remainder_split

HERE = Path(__file__).resolve().parent
CURVE = "primary_1305"
RATES = {"train": 16, "work": 14, "learn": 40, "visit": 0,
         "home_rest": 0, "friend_rest": 8, "explore": 24, "quest": 24}
SPLITS = {"train": [8, 4, 4], "work": [10, 4], "learn": [28, 6, 6],
          "friend_rest": [4, 2, 2], "explore": [12, 8, 4], "quest": [12, 8, 4]}
EVENTS = [
    {"route": "C01-C18", "count": 18, "xp_each": 30, "conditional": False},
    {"route": "C19-C20", "count": 2, "xp_each": 0, "conditional": False},
    {"route": "birthday", "count": 5, "xp_each": 0, "conditional": False},
    {"route": "seasonal", "count": 20, "xp_each": 12, "conditional": False},
    {"route": "festival participation", "count": 5, "xp_each": 12, "conditional": False},
    {"route": "return", "count": 6, "xp_each": 15, "conditional": False},
    {"route": "friend growth", "count": 9, "xp_each": 20, "conditional": True},
    {"route": "NPC relationship", "count": 6, "xp_each": 15, "conditional": True},
]
COMMON_EVENTS_BY_YEAR = [180, 210, 195, 210, 135]
CONDITIONAL_EVENTS_BY_YEAR = [70, 55, 55, 55, 35]


def candidate_table() -> dict:
    rows = {}
    for key, formula in FORMULAS.items():
        cap = cumulative(key, 100)
        rows[key] = {
            "formula": formula, "cumulative_anchors": {str(s): cumulative(key, s) for s in range(10, 101, 10)},
            "next_xp_at_10_30_50_70_90_99": [next_xp(key, s) for s in [10, 30, 50, 70, 90, 99]],
            "cost_3_caps": cap * 3, "cost_6_caps": cap * 6,
            "cost_7_caps": cap * 7, "cost_9_caps": cap * 9,
            "cost_3_caps_other_six_50": cap * 3 + 6 * cumulative(key, 50),
            "cost_6_caps_other_three_50": cap * 6 + 3 * cumulative(key, 50),
            "max_caps_at_normal_7310_upper_bound": 7310 // cap,
            "max_caps_at_tight_8880_upper_bound": 8880 // cap,
        }
    return rows


def build_route(route: str, events: int, target_count: int, target_indices: list[int]) -> dict:
    annual = []
    for y in range(5):
        counts = counts_for(route, y)
        if route == "normal" and y == 0:
            counts.update(train=19, learn=3)
        if route == "normal" and y == 4:
            counts.update(train=17, learn=5)
        assert sum(counts.values()) == 96
        annual.append({"year": y + 1, "counts": counts,
                       "activity_xp": sum(counts[key] * RATES[key] for key in counts)})
    yearly = [row["activity_xp"] for row in annual]
    activity_total = sum(yearly)
    total = activity_total + events
    cap = cumulative(CURVE, 100)
    shares = target_cap_shares(CURVE, total, target_count, target_indices)
    final = profile(CURVE, total, shares)
    assert final["cap_count"] == target_count and final["cap_overflow_xp"] == 0
    event_by_year = [COMMON_EVENTS_BY_YEAR[y] +
                     (CONDITIONAL_EVENTS_BY_YEAR[y] if events == 1200 else 0)
                     for y in range(5)]
    assert sum(event_by_year) == events
    festivals, ends, sensitivity = [], [], []
    for y in range(5):
        current_activity = Fraction(yearly[y], 8)
        past_activity = sum(yearly[:y])
        festival_budget = past_activity + current_activity + sum(event_by_year[:y])
        festivals.append({"festival": y + 1, "elapsed_slots": y * 96 + 12,
                          **profile(CURVE, festival_budget, shares),
                          "all_xp_into_single_stat_upper_bound": inverse(CURVE, festival_budget)["stat"]})
        ends.append({"year": y + 1,
                     **profile(CURVE, sum(yearly[:y + 1]) + sum(event_by_year[:y + 1]), shares)})
        # Keep first-festival event XP at zero for both endpoints. For later
        # years, permit the current year's average event allotment before April.
        maximum_current_events = Fraction(0) if y == 0 else event_by_year[y]
        sensitivity.append({"festival": y + 1,
                            "current_year_events_after": profile(CURVE, festival_budget, shares),
                            "current_year_average_events_before": profile(CURVE, festival_budget + maximum_current_events, shares)})
    even_event_target = Fraction(events * target_count, 9)
    return {
        "activity_rows": annual, "activity_xp_by_year": yearly,
        "activity_xp_five_years": activity_total,
        "event_xp_five_years": events, "total_xp_five_years": total,
        "event_xp_by_year": event_by_year,
        "slots_five_years": sum(sum(row["counts"].values()) for row in annual),
        "target_count": target_count, "target_indices": target_indices,
        "required_share_of_all_xp_into_targets": target_count * cap / total,
        "required_activity_target_share_if_event_xp_uniform": float((target_count * cap - even_event_target) / activity_total),
        "event_target_xp_if_uniform": float(even_event_target),
        "final_profile": final,
        "festival_profiles": festivals, "year_end_profiles": ends,
        "event_timing_sensitivity": sensitivity,
        "equal_all_nine_allocation": profile(CURVE, total, [Fraction(1, 9)] * 9),
        "absolute_cap_count_upper_bound_FOR_THIS_PRESET": total // cap,
        "ten_stat_sensitivity_remaining_stat": inverse(CURVE, Fraction(total - target_count * cap, 10 - target_count))["stat"],
    }


def main() -> None:
    for key in FORMULAS:
        for stat in range(10, 101):
            xp = cumulative(key, stat)
            assert inverse(key, xp)["stat"] == stat
            if stat > 10:
                assert inverse(key, Fraction(xp) - Fraction(1, 100))["stat"] == stat - 1
    assert cumulative(CURVE, 100) == 1305
    # Independent closed form of the five-point bands: n = target - 10,
    # full bands q and remainder r. This does not use the per-point sum.
    for stat in range(10, 101):
        n = stat - 10
        q, r = divmod(n, 5)
        assert cumulative(CURVE, stat) == 6 * n + 5 * q * (q - 1) // 2 + q * r
    assert [cumulative(CURVE, s) for s in range(20, 101, 10)] == [65, 150, 255, 380, 525, 690, 875, 1080, 1305]
    for key, split in SPLITS.items():
        assert sum(split) == RATES[key]
        assert largest_remainder_split(RATES[key], split) == split
    common_events = sum(row["count"] * row["xp_each"] for row in EVENTS if not row["conditional"])
    optional_events = sum(row["count"] * row["xp_each"] for row in EVENTS if row["conditional"])
    assert (common_events, optional_events) == (930, 270)
    full_events = common_events + optional_events
    result = {
        "date": "2026-10-20",
        "primary_recommendation": True,
        "status": "PROPOSED; original HTML, Unity data and Notion were not changed",
        "curve": FORMULAS[CURVE], "cap_xp": cumulative(CURVE, 100),
        "next_xp_at_stat_10_99": [6, 23],
        "stat_count": 9, "start_stat": 10, "cap": 100,
        "stat_count_warning": "The current nine-stat design is confirmed. No tenth stat is added. Any retained ten-stat sensitivity is an unused alternative arithmetic check only.",
        "activity_xp_rates": RATES, "activity_xp_splits": SPLITS,
        "year_xp_multipliers": "none; same action XP in all five years",
        "event_routes_proposed": EVENTS,
        "event_common_opportunity_budget": common_events,
        "event_conditional_opportunity_budget": optional_events,
        "event_common_xp_by_year": COMMON_EVENTS_BY_YEAR,
        "event_conditional_xp_by_year": CONDITIONAL_EVENTS_BY_YEAR,
        "important_assumptions": [
            "Every number is a proposal until adopted. Counts of opportunities are not promises that every player triggers them.",
            "Annual activity counts and total XP are scenario inputs, not proof of each template's availability or fixed XP target slots.",
            "Exact three-cap and six-cap profiles allocate one shared XP budget across nine stats, with no extra XP or silent overflow transfer.",
            "Festival profiles use March start, April midpoint after 12 activities. Exact festival half is not newly fixed.",
            "No event XP is paid before the first festival. Annual event budget follows the proposed type counts: common180/210/195/210/135 plus conditional70/55/55/55/35.",
            "Sample festival dates receive prior years' events, with this year's events after the festival. This conservative timing is not the authored event calendar; sensitivity allows this year's budget before later festivals.",
            "Equal XP shares are allocation targets, not an executable activity sequence. Forced secondary XP and cap waste remain separate route-validation work.",
            "Three caps are a normal specialization target, not a guarantee for arbitrary play or a career/ending condition.",
            "Six caps require most XP to reach six chosen stats; it is a conditional upper-end build. Five caps need less concentration.",
            "A preset below seven-cap cost proves no seven caps for that preset only; it does not prove the global maximum over every legal life plan.",
            "The 60G lesson scenario's economy is checked by the XP-route agent, not duplicated here.",
        ],
        "candidate_comparison": candidate_table(),
        "primary_routes": {},
    }
    for events_label, events in [("common_930", common_events), ("full_1200", full_events)]:
        result["primary_routes"][events_label] = {
            "normal_three_same_field_caps": build_route("normal", events, 3, [0, 1, 2]),
            "normal_three_crossfield_caps": build_route("normal", events, 3, [0, 3, 6]),
            "tight_six_caps": build_route("tight", events, 6, [0, 1, 2, 3, 4, 5]),
            "tight_five_caps": build_route("tight", events, 5, [0, 1, 2, 3, 4]),
        }
    primary_normal = result["primary_routes"]["full_1200"]["normal_three_same_field_caps"]
    primary_tight = result["primary_routes"]["full_1200"]["tight_six_caps"]
    assert primary_normal["total_xp_five_years"] == 7310
    assert primary_tight["total_xp_five_years"] == 8880
    assert primary_normal["final_profile"]["stats"] == [100] * 3 + [62] * 6
    assert primary_tight["final_profile"]["stats"] == [100] * 6 + [47] * 3
    assert primary_tight["total_xp_five_years"] < 7 * cumulative(CURVE, 100)
    result["required_xp_totals"] = {str(k) + "_caps_only": k * cumulative(CURVE, 100) for k in range(1, 10)}
    result["cap_overflow_examples"] = {
        "normal_fixed_75_percent_to_three_no_retarget": profile(CURVE, 7310, [Fraction(1, 4)] * 3 + [Fraction(1, 24)] * 6),
        "tight_fixed_90_percent_to_six_no_retarget": profile(CURVE, 8880, [Fraction(3, 20)] * 6 + [Fraction(1, 30)] * 3),
    }
    result["checks"] = "passed: six curve inverse boundaries, independent primary closed form and cumulative anchors, activity split conservation, 480-slot profiles, common/optional event sums, one-budget conservation, cap counts and zero-overflow target allocations"
    (HERE / "primary_growth_calculations.json").write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding="utf-8")
    lines = ["성장 재설계 최종 우선안 독립 수학 — 아직 미적용", "2026-10-20", "",
             "우선안: NextXP(S)=6+floor((S-10)/5), 시작10/상한100, 연차별XP배율없음.",
             "누적XP: " + ", ".join(f"{s}={cumulative(CURVE, s)}" for s in range(20, 101, 10)),
             "", "활동단가: 수련16(8/4/4), 일14(10/4), 배우기40(28/6/6), 친구8(4/2/2), 탐방24(12/8/4), 의뢰24(12/8/4).",
             "사건기회예산: 공통930 + 조건부친구/NPC270 = 최대1200. 실제발생보장액이아니다.",
             "공통: 코어18×30=540, 계절20×12=240, 축제5×12=60, Return6×15=90.",
             "조건부: 친구성장9×20=180, NPC관계6×15=90. C19/C20 2회와생일5회는각각0XP.",
             "", "총XP와예시배분(9개모두같은예산에서지급):"]
    for event_label, profiles in result["primary_routes"].items():
        lines.append(event_label)
        for label, data in profiles.items():
            lines.append(f"  {label}: 생활{data['activity_xp_by_year']}+사건{data['event_xp_five_years']}={data['total_xp_five_years']}, 5년말{data['final_profile']['stats']}")
            lines.append("    축제타깃: " + str([row["stats"][0] for row in data["festival_profiles"]]))
    lines.extend(["", "아래는full1200의우선비교다.",
                  "normal:3개100+나머지6개62; tight:6개100+나머지3개47. 이는타깃XP배분이가능한총량상예시이다.",
                  "3개를한분야에몰면그종목성적,각분야하나씩이면3종목의고른성적에유리하다. cap수와종합우승가능성은같지않다.",
                  "3cap3915 / 5cap6525 / 6cap7830 / 7cap9135 / 9cap11745XP.",
                  f"6cap은총XP{7830/8880:.4%}가타깃6개에필요. 사건이9개균등이면생활XP{(7830-Fraction(1200*6,9))/7680:.4%}가타깃에필요.",
                  f"5cap은총XP{6525/8880:.4%}로가능하므로6cap보다실행여지가크다.",
                  "8880<9135이므로이프리셋은7cap불가. 모든합법루트에대한전역상한은증명하지않았다.",
                  "모든9능력을균등성장시키면normal76/tight85이며100은없다. 기본3cap은특화하는정상생활의목표다.",
                  "사건연도배분공통[180,210,195,210,135]+조건부[70,55,55,55,35]=전체[250,265,250,265,170].",
                  "첫축제전사건0,당해사건을축제이후에받는보수적모형이다. 정확스탯은JSON의festival_profiles/year_end_profiles를참고한다.",
                  "실제이벤트발생일·보조능력고정분배·활동해금·cap낭비를반영한완성루트는root의별도검증자료를보아야한다.",
                  result["checks"]])
    (HERE / "primary_growth_math_summary.txt").write_text("\n".join(lines) + "\n", encoding="utf-8")
    print(json.dumps({"primary_curve": FORMULAS[CURVE], "cap_xp": cumulative(CURVE, 100),
                      "normal_total": 7310, "tight_total": 8880, "event_common": 930,
                      "event_conditional": 270, "checks": "passed"}, ensure_ascii=False))


if __name__ == "__main__":
    main()
