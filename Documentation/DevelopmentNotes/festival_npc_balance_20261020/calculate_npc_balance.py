"""Evaluate proposed festival NPC inputs without editing the input or game.

All event scores are dimensionless comparison indices, not final production
counts, performance points, combat results, or overall championship results.
Run: python calculate_npc_balance.py
"""
from __future__ import annotations

import hashlib
import json
import math
from fractions import Fraction
from pathlib import Path

from growth.calculate_growth import cumulative_xp, stat_from_xp

HERE = Path(__file__).resolve().parent
INPUT = HERE / "npc_balance_inputs.json"
EVENTS = {"wood": slice(0, 3), "fishing": slice(3, 6), "music": slice(6, 9)}
EVENT_LABELS = {"wood": "장작", "fishing": "낚시", "music": "음악"}
OFFSETS = (8, 12, 16)
PLAYER = "플레이어"


def exact_shares(values: list[float]) -> list[Fraction]:
    assert len(values) == 9
    assert all(0 <= value <= 1 for value in values)
    assert math.isclose(sum(values), 1, rel_tol=0, abs_tol=1e-12)
    shares = [Fraction(str(value)).limit_denominator(1_000_000) for value in values]
    assert sum(shares) == 1, "XP shares must consume exactly one shared budget"
    return shares


def combat(stats: list[int]) -> dict:
    assert len(stats) == 9 and all(10 <= stat <= 100 for stat in stats)
    # Integer arithmetic equals floor(sum(three stats)/30 + 0.5).
    return {"execution": (sum(stats[:3]) + 15) // 30,
            "insight": (sum(stats[3:6]) + 15) // 30,
            "connection": (sum(stats[6:]) + 15) // 30,
            "composure": sum(stats) // 9}


def index_key(stats: list[int], event: str, method: str = "baseline") -> int:
    values = stats[EVENTS[event]]
    if event != "music" and method == "baseline":
        return math.prod(values)
    return sum(values)


def displayed_index(key: int, event: str, method: str = "baseline") -> float:
    if event != "music" and method == "baseline":
        return key ** (1 / 3)
    return key / 3


def indices(stats: list[int]) -> dict:
    return {event: {"baseline_index": displayed_index(index_key(stats, event), event),
                    "arithmetic_index": sum(stats[EVENTS[event]]) / 3,
                    "baseline_exact_key": index_key(stats, event),
                    "arithmetic_exact_key": sum(stats[EVENTS[event]])}
            for event in EVENTS}


def project(annual: int, shares: list[Fraction], elapsed_slots: int,
            initial_xp: list[int] | None = None) -> dict:
    initial = list(initial_xp or [0] * 9)
    assert len(initial) == 9 and all(xp >= 0 for xp in initial)
    growth_budget = Fraction(annual * elapsed_slots, 96)
    allocated = [Fraction(xp) + growth_budget * share for xp, share in zip(initial, shares)]
    total_budget = sum(initial) + growth_budget
    assert sum(allocated) == total_budget, "No separate XP budget per field"
    stats = [stat_from_xp(xp)["stat"] for xp in allocated]
    spent = sum(cumulative_xp(stat) for stat in stats)
    assert spent <= total_budget
    assert all(10 <= stat <= 100 for stat in stats)
    return {"elapsed_slots": elapsed_slots, "growth_xp_budget": float(growth_budget),
            "initial_xp_budget": sum(initial), "total_xp_budget": float(total_budget),
            "allocated_xp_by_stat": [float(xp) for xp in allocated],
            "stats": stats, "spent_xp_to_displayed_stats": spent,
            "xp_remaining_or_capped": float(total_budget - spent),
            "indices": indices(stats), "combat_axes": combat(stats)}


def rank(entries: list[tuple[str, list[int]]], event: str, method: str) -> dict:
    names = [name for name, _ in entries]
    assert len(names) == len(set(names))
    keyed = [(name, index_key(stats, event, method)) for name, stats in entries]
    ordered = sorted(keyed, key=lambda item: -item[1])
    ranking = []
    for name, value in ordered:
        position = 1 + sum(other > value for _, other in ordered)
        ranking.append({"name": name, "rank": position, "exact_comparison_key": value,
                        "index": displayed_index(value, event, method)})
    player = next(item for item in ranking if item["name"] == PLAYER)
    return {"participant_count": len(ranking), "player_rank": player["rank"],
            "player_index": player["index"], "player_is_podium": player["rank"] <= 3,
            "player_is_first": player["rank"] == 1,
            "ranking": ranking}


def podium_names(result: dict) -> list[str]:
    return sorted(item["name"] for item in result["ranking"] if item["rank"] <= 3)


def milestone(results: list[dict]) -> dict:
    podium_years = [year for year, value in enumerate(results, 1) if value["player_rank"] <= 3]
    wins = [year for year, value in enumerate(results, 1) if value["player_rank"] == 1]
    return {"ranks": [value["player_rank"] for value in results],
            "first_podium_festival": min(podium_years) if podium_years else None,
            "last_podium_festival": max(podium_years) if podium_years else None,
            "podium_festivals": podium_years,
            "first_first_place_festival": min(wins) if wins else None,
            "first_place_festivals": wins,
            "podium_never_in_five_festivals": not bool(podium_years)}


def main() -> None:
    raw = INPUT.read_bytes()
    source = json.loads(raw.decode("utf-8-sig"))
    adults = source["adults"]
    friends = source["friends"]
    profiles = source["player_profiles"]
    assert len(adults) == 13 and len(friends) == 3
    adult_map = {npc["name"]: npc for npc in adults}
    friend_map = {npc["name"]: npc for npc in friends}
    assert len(adult_map) == 13 and len(friend_map) == 3
    assert not set(adult_map) & set(friend_map)
    assert source["annual_total_xp"] == 725
    assert source["festival_elapsed_slots"] == [12 + 96 * year for year in range(5)]
    for npc in adults:
        assert len(npc["stats"]) == 9 and all(10 <= stat <= 100 for stat in npc["stats"])
    # These exclusions are proposed operating rules, not character-stat facts.
    required_exclusions = {"wood": {"후람"}, "fishing": {"에단"},
                           "music": {"로다", "이드로", "바룩"}}
    for event, excluded in required_exclusions.items():
        assert all(event in adult_map[name]["excluded_events"] for name in excluded)
    selected = source["proposed_entry_pools"]["selected"]
    for event, names in selected.items():
        assert len(names) == len(set(names))
        assert all(name in adult_map or name in friend_map for name in names)
        assert not set(names) & required_exclusions.get(event, set())
    assert len(selected["combat"]) + 1 == 8

    npc_stats = [{"name": npc["name"], "job": npc["job"], "stats": npc["stats"],
                  "sum_all_nine": sum(npc["stats"]),
                  "mean_all_nine": sum(npc["stats"]) / 9,
                  "xp_equivalent_from_10": sum(cumulative_xp(stat) for stat in npc["stats"]),
                  "indices": indices(npc["stats"]), "combat_axes": combat(npc["stats"]),
                  "excluded_events": npc["excluded_events"]} for npc in adults]

    friend_growth = {}
    player_growth = {}
    for npc in friends:
        shares = exact_shares(npc["shares"])
        friend_growth[npc["name"]] = {
            "initial_stats": [stat_from_xp(Fraction(xp))["stat"] for xp in npc["initial_xp"]],
            "annual_total_xp": npc["annual_total_xp"], "initial_xp": npc["initial_xp"],
            "shares": [str(share) for share in shares],
            "by_april_offset": {str(offset): [
                {"festival": year, **project(npc["annual_total_xp"], shares,
                                             96 * (year - 1) + offset, npc["initial_xp"])}
                for year in range(1, 6)] for offset in OFFSETS}}
    for profile in profiles:
        shares = exact_shares(profile["shares"])
        player_growth[profile["key"]] = {
            "label": profile["label"], "shares": [str(share) for share in shares],
            "by_april_offset": {str(offset): [
                {"festival": year, **project(source["annual_total_xp"], shares,
                                             96 * (year - 1) + offset)}
                for year in range(1, 6)] for offset in OFFSETS}}

    pools = {"all_eligible_adults_plus_friends": {}, "selected_plus_friends": {}}
    for event in EVENTS:
        pools["all_eligible_adults_plus_friends"][event] = [
            npc["name"] for npc in adults if event not in npc["excluded_events"]] + list(friend_map)
        pools["selected_plus_friends"][event] = list(selected[event])
        for pool in pools.values():
            assert not set(pool[event]) & required_exclusions[event]
            assert set(friend_map) <= set(pool[event])

    rankings = {}
    formula_changes = []
    timing_changes = []
    milestones = {}
    for pool_key, event_pools in pools.items():
        rankings[pool_key] = {}
        milestones[pool_key] = {}
        for profile in profiles:
            profile_key = profile["key"]
            rankings[pool_key][profile_key] = {}
            milestones[pool_key][profile_key] = {}
            for offset in OFFSETS:
                offset_key = str(offset)
                years = []
                for year in range(1, 6):
                    current = {"festival": year, "elapsed_slots": 96 * (year - 1) + offset}
                    for event, names in event_pools.items():
                        entries = []
                        for name in names:
                            stats = (adult_map[name]["stats"] if name in adult_map else
                                     friend_growth[name]["by_april_offset"][offset_key][year - 1]["stats"])
                            entries.append((name, stats))
                        player_stats = player_growth[profile_key]["by_april_offset"][offset_key][year - 1]["stats"]
                        entries.append((PLAYER, player_stats))
                        current[event] = {"baseline": rank(entries, event, "baseline"),
                                          "arithmetic": rank(entries, event, "arithmetic")}
                        base, alt = current[event]["baseline"], current[event]["arithmetic"]
                        if (base["player_rank"] != alt["player_rank"] or
                                podium_names(base) != podium_names(alt)):
                            formula_changes.append({"pool": pool_key, "profile": profile_key,
                                                    "april_offset": offset, "festival": year, "event": event,
                                                    "baseline_player_rank": base["player_rank"],
                                                    "arithmetic_player_rank": alt["player_rank"],
                                                    "baseline_podium_names": podium_names(base),
                                                    "arithmetic_podium_names": podium_names(alt)})
                    years.append(current)
                rankings[pool_key][profile_key][offset_key] = years
                milestones[pool_key][profile_key][offset_key] = {
                    event: {method: milestone([item[event][method] for item in years])
                            for method in ("baseline", "arithmetic")} for event in EVENTS}
            for year in range(1, 6):
                for event in EVENTS:
                    values = {str(offset): rankings[pool_key][profile_key][str(offset)][year - 1][event]["baseline"]["player_rank"]
                              for offset in OFFSETS}
                    if len(set(values.values())) > 1:
                        timing_changes.append({"pool": pool_key, "profile": profile_key,
                                               "festival": year, "event": event,
                                               "baseline_rank_by_april_offset": values})

    # Meaningful invariants for ranks, ties and non-competing judges/hosts.
    assert rank([("테스트A", [30] * 9), (PLAYER, [30] * 9)], "wood", "baseline")["player_rank"] == 1
    assert rank([("테스트A", [31] * 9), (PLAYER, [30] * 9)], "wood", "baseline")["player_rank"] == 2
    assert combat([10] * 9) == {"execution": 1, "insight": 1, "connection": 1, "composure": 10}
    for pool_results in rankings.values():
        for profile_results in pool_results.values():
            for years in profile_results.values():
                for year in years:
                    for event in EVENTS:
                        for method in ("baseline", "arithmetic"):
                            value = year[event][method]
                            assert 1 <= value["player_rank"] <= value["participant_count"]
                            assert not {item["name"] for item in value["ranking"]} & required_exclusions[event]
                            for item in value["ranking"]:
                                expected = 1 + sum(other["exact_comparison_key"] > item["exact_comparison_key"]
                                                   for other in value["ranking"])
                                assert item["rank"] == expected

    result = {
        "status": source["status"],
        "input_path": str(INPUT), "input_sha256": hashlib.sha256(raw).hexdigest(),
        "stat_order": source["stat_order"], "annual_total_player_xp": source["annual_total_xp"],
        "comparison_formulas": source["comparison_formulas"],
        "calculation_notes": [
            "All indices are dimensionless comparisons, not actual firewood counts, fish counts or locked jury points.",
            "Fixed adult stats are proposal values, not canonical numeric NPC facts.",
            "March-start calendar, April offsets 8/12/16; XP uniform per elapsed slot is an assumption.",
            "Friends receive their initial XP plus one shared annual 600-XP budget split across nine stats.",
            "Player receives one shared annual 725-XP budget split across nine stats.",
            "Projected growth profiles obey total XP budgets, but actual legal activity and currency paths are not certified.",
            "Competition rank uses exact integer product or integer sum; displayed floating indices never decide ties.",
            "Ties share minimum rank (1,1,3); the proposed contest tie-resolution rule remains undecided.",
            "Top-three membership can include more than three people if unresolved ties occur.",
            "No stochastic roll model is added, so these are deterministic conditional comparison ranks, not expected random win probabilities.",
            "Combat columns only reproduce basic axes/composure; no combat winner or overall champion is computed.",
        ],
        "limits_from_input": source["limits"],
        "adult_table": npc_stats, "friend_growth": friend_growth, "player_growth": player_growth,
        "entry_pools_without_player": pools,
        "proposed_combat_roster_with_player": selected["combat"] + [PLAYER],
        "rankings": rankings, "milestones": milestones,
        "arithmetic_formula_changes": formula_changes,
        "festival_date_sensitivity_changes": timing_changes,
        "validation": {"status": "passed", "adult_count": len(adults),
                       "friend_count": len(friends), "player_profile_count": len(profiles),
                       "offsets": list(OFFSETS), "festivals": 5,
                       "assertions": ["nine stat bounds", "single XP budget", "exact share sums",
                                      "jury and host exclusions", "unique entrant names",
                                      "correct minimum-rank ties", "formula-independent music arithmetic",
                                      "combat axes base case"]},
    }
    # Music uses the same arithmetic formula in baseline and sensitivity.
    assert all(item["event"] != "music" for item in formula_changes)
    target = HERE / "balance_calculations.json"
    target.write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding="utf-8")

    lines = ["새봄 대축제 NPC 제안 수치 계산 요약", "계산일: 2026-10-20", "",
             "주의: 지수는 단위 없는 비교값이다. 실제 장작·물고기 개수와 확정 심사점수가 아니다.",
             "성인 수치·참가명단·친구 성장·비교식은 제안이다. 실제 경기식과 무예 승패·종합우승은 계산하지 않았다.",
             "공동순위는 최저 순위를 공유한다(예: 1,1,3). 판정 랜덤을 추가하지 않은 조건부 비교다.", "",
             "성인 13명: 능력치 순서=" + "/".join(source["stat_order"]),
             "이름 | 9능력 | 장작/낚시/음악 비교지수 | 실행/통찰/연결 전투평정 | 시작여유"]
    for adult in npc_stats:
        axes = adult["combat_axes"]
        event_scores = "/".join(f'{adult["indices"][event]["baseline_index"]:.3f}' for event in EVENTS)
        lines.append(f'{adult["name"]} | {adult["stats"]} | {event_scores} | '
                     f'{axes["execution"]}/{axes["insight"]}/{axes["connection"]} | {axes["composure"]}')
    lines += ["", "친구 3명: 4월중간(12슬롯) 1~5회 축제 능력치"]
    for name, growth in friend_growth.items():
        lines.append(name + ": " + " → ".join(str(item["stats"]) for item in growth["by_april_offset"]["12"]))
    for pool_key in pools:
        lines += ["", "참가명단=" + pool_key + " / 4월중간12슬롯 / 기하평균 기본안"]
        for event, names in pools[pool_key].items():
            lines.append(EVENT_LABELS[event] + f" ({len(names) + 1}명): " + ", ".join(names) + ", 플레이어")
        lines.append("프로필 | 장작 1~5회 순위 | 낚시 1~5회 순위 | 음악 1~5회 순위")
        for profile in profiles:
            key = profile["key"]
            columns = ["/".join(str(rank) for rank in milestones[pool_key][key]["12"][event]["baseline"]["ranks"])
                       for event in EVENTS]
            lines.append(profile["label"] + " | " + " | ".join(columns))
        lines.append("입상 시작/마지막 시점(1~5회차; 없음은 다섯 번 모두 입상하지 못함)")
        for profile in profiles:
            key = profile["key"]
            columns = []
            for event in EVENTS:
                value = milestones[pool_key][key]["12"][event]["baseline"]
                first, last = value["first_podium_festival"], value["last_podium_festival"]
                columns.append(f'{EVENT_LABELS[event]}={first if first else "없음"}~{last if last else "없음"}')
            lines.append(profile["label"] + ": " + ", ".join(columns))
    lines += ["", f"산술 대안으로 플레이어 순위 또는 입상자 집합이 달라지는 경우: {len(formula_changes)}건",
              "각 건은 JSON arithmetic_formula_changes에 기록(같은 사건의 8/12/16슬롯 계산 포함)."]
    for item in formula_changes:
        if item["april_offset"] == 12 and item["baseline_player_rank"] != item["arithmetic_player_rank"]:
            lines.append(f'{item["pool"]}/{item["profile"]}/{item["festival"]}회/{item["event"]}: '
                         f'{item["baseline_player_rank"]}위 → {item["arithmetic_player_rank"]}위')
    lines += ["", f"축제 8/12/16슬롯 시점에 따라 플레이어 순위가 달라지는 경우: {len(timing_changes)}건"]
    for item in timing_changes:
        values = item["baseline_rank_by_april_offset"]
        lines.append(f'{item["pool"]}/{item["profile"]}/{item["festival"]}회/{item["event"]}: '
                     f'8슬롯={values["8"]},12슬롯={values["12"]},16슬롯={values["16"]}')
    lines += ["", "검증: 13명 성인·3명 친구·8개 플레이어 배분·5회 축제·3개 개최시점·2개 참가안·비교식 대안.",
              "9능력 범위, XP 예산, 배분 합계, 심사위원·주최자 제외, 중복 없는 명단, 공동순위 경계 검증 통과.",
              "게임 코드·입력 JSON·노션은 수정하지 않았다."]
    summary = HERE / "balance_calculations_summary.txt"
    summary.write_text("\n".join(lines) + "\n", encoding="utf-8")
    print(json.dumps({"json": str(target), "summary": str(summary), "assertions": "passed",
                      "formula_changes": len(formula_changes), "timing_changes": len(timing_changes)}, ensure_ascii=False))


if __name__ == "__main__":
    main()
