"""Refine growth arithmetic using the economy agent's 60G lesson scenario.

All values are proposals. Annual XP multipliers are a separately selectable
design option; showing them does not adopt them. The route does not establish
which real activity templates can deliver the required target allocation.
"""
from fractions import Fraction
from pathlib import Path
import json

from calculate_growth_redesign import cumulative, inverse, profile, target_cap_shares

HERE = Path(__file__).resolve().parent
CURVE = "recommended_1260"
RATES = {"train": 14, "work": 14, "learn": 40, "visit": 0,
         "home_rest": 0, "friend_rest": 8, "explore": 24, "quest": 24}
MULTIPLIERS = [60, 80, 100, 115, 130]
NORMAL = {"train": 18, "work": 25, "learn": 4, "visit": 10,
          "home_rest": 16, "friend_rest": 8, "explore": 8, "quest": 7}


def round_half_up(numerator: int, denominator: int = 100) -> int:
    return (2 * numerator + denominator) // (2 * denominator)


def largest_remainder_split(total: int, weights: list[int]) -> list[int]:
    denominator = sum(weights)
    base = [total * weight // denominator for weight in weights]
    remaining = total - sum(base)
    order = sorted(range(len(weights)), key=lambda i: (-(total * weights[i] % denominator), i))
    for i in order[:remaining]:
        base[i] += 1
    assert sum(base) == total
    return base


def counts_for(route: str, year_index: int) -> dict:
    if route == "normal":
        return dict(NORMAL)
    return {"train": 35, "work": [24, 22, 20, 18, 16][year_index],
            "learn": [3, 4, 4, 4, 5][year_index], "visit": 2, "home_rest": 10,
            "friend_rest": 4, "explore": 8, "quest": [10, 11, 13, 15, 16][year_index]}


def main() -> None:
    cap = cumulative(CURVE, 100)
    result = {
        "date": "2026-10-20",
        "status": "Scenario arithmetic, not adopted game rules",
        "curve": "NextXP=7+floor((S-10)/6)", "cap_xp": cap,
        "base_activity_xp": RATES,
        "proposed_activity_splits": {"train": [7, 4, 3], "work": [10, 4],
                                      "learn": [28, 6, 6], "friend_rest": [4, 2, 2],
                                      "explore": [12, 8, 4], "quest": [12, 8, 4]},
        "rounding": "Round each action's total XP half up, then split by largest remainder; ties use listed slot order.",
        "event_budget_assumption": 1200,
        "event_budget_warning": "1200 is proposed aggregate, not a verified sum of all current reward definitions. Count and timing must be reconciled with actual event sources.",
        "festival_timing_assumption": "April midpoint after 12 elapsed activity slots; 240 event XP each year, after that year's festival. Real authored event dates are not known here.",
        "variants": {},
    }
    for name, multipliers in {"A_fixed_activity_xp": [100] * 5,
                              "A_optional_year_multipliers": MULTIPLIERS}.items():
        variant = {}
        for route in ("normal", "tight"):
            yearly, rows = [], []
            for y, pct in enumerate(multipliers):
                counts = counts_for(route, y)
                assert sum(counts.values()) == 96
                rates = {key: round_half_up(base * pct) for key, base in RATES.items()}
                xp = sum(counts[key] * rates[key] for key in counts)
                yearly.append(xp)
                splits = {
                    key: largest_remainder_split(rates[key], weights)
                    for key, weights in result["proposed_activity_splits"].items()}
                rows.append({"year": y + 1, "activity_counts": counts,
                             "multiplier_percent": pct, "rounded_activity_xp": rates,
                             "conserved_action_splits": splits, "annual_activity_xp": xp})
            total = sum(yearly) + 1200
            k = 3 if route == "normal" else 6
            shares = target_cap_shares(CURVE, total, k, list(range(k)))
            finals = profile(CURVE, total, shares)
            festivals = []
            for y in range(5):
                # Prior years' proposed event budget is paid, this year's is not.
                budget = Fraction(sum(yearly[:y]) + y * 240) + Fraction(yearly[y], 8)
                festivals.append({"festival": y + 1, "elapsed_slots": y * 96 + 12,
                                  **profile(CURVE, budget, shares),
                                  "single_stat_all_xp_upper_bound": inverse(CURVE, budget)["stat"]})
            annual_ends = [
                {"year": y + 1, **profile(CURVE, sum(yearly[:y + 1]) + (y + 1) * 240, shares)}
                for y in range(5)]
            uniform_event_target = Fraction(1200 * k, 9)
            variant[route] = {
                "annual_rows": rows, "activity_xp_by_year": yearly,
                "activity_xp_five_years": sum(yearly), "total_xp_five_years": total,
                "cap_target_count": k, "target_share_of_all_xp": float(Fraction(k * cap, total)),
                "activity_target_share_if_events_uniform_nine": float(Fraction(k * cap - uniform_event_target, sum(yearly))),
                "absolute_cap_count_upper_bound_for_THIS_PRESET": total // cap,
                "all_target_indices_are_abstract": True,
                "final_nine_stat_profile": finals,
                "festivals_after_prior_events": festivals,
                "year_ends": annual_ends,
                "ten_stat_sensitivity_other_stat": inverse(CURVE, Fraction(total - k * cap, 10 - k))["stat"],
            }
            assert finals["cap_count"] == k and finals["cap_overflow_xp"] == 0
            assert k * cap <= total < 7 * cap
        result["variants"][name] = variant

    assert result["variants"]["A_fixed_activity_xp"]["normal"]["total_xp_five_years"] == 7130
    assert result["variants"]["A_fixed_activity_xp"]["tight"]["total_xp_five_years"] == 8530
    assert result["variants"]["A_optional_year_multipliers"]["normal"]["total_xp_five_years"] == 6901
    assert result["variants"]["A_optional_year_multipliers"]["tight"]["total_xp_five_years"] == 8296
    result["checks"] = "passed: exact 96 slots/year, round-half-up and split conservation, 480-slot totals, target caps and zero cap waste, preset <7cap bound"
    (HERE / "route_variants_calculations.json").write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding="utf-8")
    lines = ["60G 배우기 유지 경제루트의 성장 수학 비교 — 제안", "2026-10-20", "",
             "본 파일은 초기6950/8460 임시예산 이후 검토한 수련14XP 및 연차별 활동편성 시나리오다.",
             "모든 활동 단가·XP분배·사건1200XP는 새 제안이다. 실제 템플릿 접근과 사건 시점은 별도 검증이 필요하다.",
             "연차보정은 선택안이다. 액션 총XP를 먼저 0.5올림한 뒤 주·보조 분배 합계를 보존한다.",
             "사건은 연240을 해당 축제 뒤에 받는다는 비교 모형이며 실제 저작된 일정표가 아니다."]
    for name, variant in result["variants"].items():
        lines.extend(["", name])
        for route, data in variant.items():
            lines.append(f"{route}: 생활연{data['activity_xp_by_year']} + 사건1200 = {data['total_xp_five_years']}XP")
            lines.append(f"  5년말 예시: {data['final_nine_stat_profile']['stats']}")
            lines.append("  축제 타깃 스탯: " + str([item["stats"][0] for item in data["festivals_after_prior_events"]]))
            lines.append("  연말 타깃 스탯: " + str([item["stats"][0] for item in data["year_ends"]]))
            lines.append(f"  사건균등이면 활동XP 타깃집중 필요비율: {data['activity_target_share_if_events_uniform_nine']:.4%}")
    lines.extend(["", "3cap/6cap 예시는 타깃배분이 가능한 총량 예시다. 임의의 실제 활동을 골라도 이 벡터가 나온다는 뜻이 아니다.",
                  "해당 프리셋의 총XP가8820미만이라7cap은 불가능하다. 게임 전체 모든 합법루트의7cap 불가능을 증명한 것은 아니다.",
                  "특히6cap은총XP약90%가목표6개에들어가야하므로부가성장/보조고정분배/사건보상의누수를검증해야한다.",
                  result["checks"]])
    (HERE / "route_variants_summary.txt").write_text("\n".join(lines) + "\n", encoding="utf-8")
    print(json.dumps({name: {route: data["total_xp_five_years"] for route, data in variant.items()}
                      for name, variant in result["variants"].items()}, ensure_ascii=False))


if __name__ == "__main__":
    main()
