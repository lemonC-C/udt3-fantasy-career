"""Affinity soft-balance proposal; no Unity/Notion/original design edits.

Direct contact counts come from the prior480mode CSVs. Scene casts, gains,
initial affinity and quest reward gains below are explicit NEW assumptions.
Integer MILP compares attainable max counts and extra visit replacements.
Quest rewards require preceding30/60/90 gates, not prepaid bonuses.
"""
from __future__ import annotations

from collections import Counter
import csv
import json
from pathlib import Path
import re
import sys
import warnings

sys.path.insert(0, "D:/CodexData/tmp/udt_growth_math_deps")
import numpy as np
from scipy.optimize import Bounds, LinearConstraint, milp

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent
SCALE = 4
NPCS = ["이드로", "가이오", "뵈뵈", "브나야", "바룩", "요안나", "루디아", "마르다", "후람", "다비다", "디도", "에단", "로다"]
WORK = {2, 4, 5, 6, 7, 8, 9, 12}
LEARN = set(range(1, 13))
PLANS = {
    "slow_integer": {"visit": 3, "work": 1, "learn": 2, "friend": 3},
    "middle_fractional": {"visit": 3, "work": 1.5, "learn": 3, "friend": 3},
    "six_target_integer": {"visit": 4, "work": 2, "learn": 4, "friend": 4},
}
BONUSES = [2, 3, 4]


def mode_schedule(route: str) -> list[dict]:
    rows = []
    with (ROOT / "growth_redesign_20261020/routes" / f"A_{route}_numeric_schedule.csv").open(encoding="utf-8-sig", newline="") as handle:
        for half in csv.DictReader(handle):
            for mode in half["actions"].split(";"):
                rows.append({"year": int(half["year"]), "half": int(half["half"]), "mode": mode})
    assert len(rows) == 480
    return rows


def scene_catalog(wide: bool = False) -> list[dict]:
    scenes, core_index, seasonal_index, return_index = [], 0, 0, 0
    def add(year: int, slot: int, kind: str, awards: dict[int, float]) -> None:
        scenes.append({"year": year, "slot_after_action": (year - 1) * 96 + slot, "kind": kind,
                       "awards_quarters": {NPCS[n]: int(points * SCALE) for n, points in awards.items()}})
    for y in range(1, 6):
        for j in range([4, 4, 4, 4, 2][y - 1]):
            main = core_index % 13
            side = (core_index + 5) % 13
            add(y, [24, 48, 66, 84][j], "core", {main: 2, side: .5})
            core_index += 1
        for slot in [18, 42, 66, 90]:
            cast = list(range(13)) if wide else [seasonal_index % 13, (seasonal_index + 3) % 13]
            add(y, slot, "season", {n: .5 for n in cast})
            seasonal_index += 1
        add(y, 12, "festival", {n: .5 for n in [0, 4, 8, 11, 12]})
        add(y, 78, "birthday", {(y - 1) * 2 % 13: 1, ((y - 1) * 2 + 1) % 13: 1})
        for j in range([0, 2, 1, 2, 1][y - 1]):
            add(y, [30, 78][j], "return", {return_index % 13: 1})
            return_index += 1
    return sorted(scenes, key=lambda x: (x["slot_after_action"], x["kind"]))


def event_totals(scenes: list[dict]) -> list[int]:
    return [sum(s["awards_quarters"].get(n, 0) for s in scenes) for n in NPCS]


def solve(counts: Counter, gains: dict, scenes: list[dict], initial: int = 0,
          required_cards: int | None = None, max_extra_visits: int = 0) -> dict:
    # x(mode,npc)=39 integer counts;39 quest completion binaries;13 card
    # binaries; optional extra visits replacing self-training only.
    n = 13
    modes = ["visit", "work", "learn"]
    quest_start, card_start, extra_index, size = 39, 78, 91, 92
    obj = np.zeros(size)
    obj[extra_index] = 10000 if required_cards is not None else 0
    if required_cards is None:
        obj[card_start:card_start + n] = -10000
    obj[:39] = np.tile(np.arange(n), 3) * .0001
    lower, upper = np.zeros(size), np.full(size, np.inf)
    upper[quest_start:extra_index] = 1
    upper[extra_index] = max_extra_visits
    for i in range(n):
        if i not in WORK:
            upper[n + i] = 0
        if i not in LEARN:
            upper[2 * n + i] = 0
    rows, lows, highs = [], [], []
    for mode_pos, mode in enumerate(modes):
        row = np.zeros(size); row[mode_pos * n:(mode_pos + 1) * n] = 1
        if mode == "visit":
            row[extra_index] = -1
        rows.append(row); lows.append(counts[mode]); highs.append(counts[mode])
    ev = event_totals(scenes)
    for i in range(n):
        external = np.zeros(size)
        for pos, mode in enumerate(modes):
            external[pos * n + i] = int(gains[mode] * SCALE)
        for stage, threshold in enumerate([30, 60, 90]):
            row = external.copy()
            for prior in range(stage):
                row[quest_start + prior * n + i] = BONUSES[prior] * SCALE
            row[quest_start + stage * n + i] = -10000
            rows.append(row); lows.append(threshold * SCALE - initial * SCALE - ev[i] - 10000); highs.append(np.inf)
            if stage:
                row = np.zeros(size)
                row[quest_start + stage * n + i] = 1
                row[quest_start + (stage - 1) * n + i] = -1
                rows.append(row); lows.append(-np.inf); highs.append(0)
        row = external.copy()
        for stage in range(3):
            row[quest_start + stage * n + i] = BONUSES[stage] * SCALE
        row[card_start + i] = -10000
        rows.append(row); lows.append(100 * SCALE - initial * SCALE - ev[i] - 10000); highs.append(np.inf)
    if required_cards is not None:
        row = np.zeros(size); row[card_start:card_start + n] = 1
        rows.append(row); lows.append(required_cards); highs.append(np.inf)
    with warnings.catch_warnings():
        warnings.filterwarnings("ignore", message="Unrecognized options detected.*")
        res = milp(obj, integrality=np.ones(size), bounds=Bounds(lower, upper),
                   constraints=LinearConstraint(np.array(rows), np.array(lows), np.array(highs)),
                   options={"time_limit": 8, "threads": 1, "random_seed": 0, "mip_rel_gap": 0})
    out = {"optimizer_status": int(res.status), "found": res.x is not None,
           "initial_affinity": initial, "required_cards": required_cards}
    if res.x is None:
        return out
    x = np.rint(res.x).astype(int)
    allocations, final = [], []
    for i, name in enumerate(NPCS):
        direct = sum(x[pos * n + i] * gains[mode] for pos, mode in enumerate(modes))
        completed = [bool(x[quest_start + stage * n + i]) for stage in range(3)]
        external = initial + ev[i] / SCALE + direct
        # Replay the gates independently. Completion is allowed only after all
        # preceding hand-ins; no bonus is counted before the threshold.
        value, handins = external, []
        for stage in range(3):
            if completed[stage]:
                assert stage == 0 or completed[stage - 1]
                assert value >= [30, 60, 90][stage]
                value += BONUSES[stage]
                handins.append(stage + 1)
        value = min(100, value)
        final.append(value)
        allocations.append({"npc": name, **{mode: int(x[pos * n + i]) for pos, mode in enumerate(modes)},
                            "event_affinity": ev[i] / SCALE, "direct_affinity": direct,
                            "quest_stages_completed": handins, "final_affinity": value,
                            "card": bool(x[card_start + i])})
    cards = sum(bool(x[card_start + i]) for i in range(n))
    assert all(row["final_affinity"] == 100 for row in allocations if row["card"])
    out.update({"cards": cards, "extra_visits": int(x[extra_index]), "allocations": allocations,
                "direct_affinity_budget": sum(row["direct_affinity"] for row in allocations),
                "event_affinity_budget": sum(ev) / SCALE,
                "conditional_quest_bonus_budget": sum(sum(BONUSES[s - 1] for s in row["quest_stages_completed"]) for row in allocations)})
    return out


def sequential_witness(schedule: list[dict], allocation: dict, gains: dict, scenes: list[dict]) -> dict:
    """Try a chronological assignment of the solved per-owner action counts.

    Quest progress uses the proposed fixed directions and target-visit demands;
    normal/explore/request modes all cost one already scheduled activity.
    """
    source = json.loads((ROOT / "trust_fetch_quests_20261020/fetch_design_calculations.json").read_text(encoding="utf-8"))
    quests = {npc["name"]: npc["quests"] for npc in source["npcs"]}
    remaining = {row["npc"]: {mode: row[mode] for mode in ["visit", "work", "learn"]} for row in allocation["allocations"]}
    targets = {row["npc"] for row in allocation["allocations"] if row["card"]}
    affinity = {name: float(allocation["initial_affinity"]) for name in NPCS}
    stars, progress = dict.fromkeys(NPCS, 0), dict.fromkeys(NPCS, 0)
    gate_records, handins, cards, actions = [], [], [], []
    gates_seen = set()
    for idx, action in enumerate(schedule, 1):
        mode, owner = action["mode"], None
        if mode in ["visit", "work", "learn"]:
            candidates = [name for name in NPCS if remaining[name][mode]]
            owner = min(candidates, key=lambda name: (name not in targets, affinity[name], NPCS.index(name)))
            remaining[owner][mode] -= 1
            affinity[owner] = min(100, affinity[owner] + gains[mode])
        if mode in ["explore", "request"]:
            ready = [name for name in NPCS if stars[name] < 3 and affinity[name] >= [30, 60, 90][stars[name]]]
            groups = {}
            for name in ready:
                groups.setdefault(quests[name][stars[name]]["direction"], []).append(name)
            if groups:
                direction = max(sorted(groups), key=lambda d: (sum(name in targets for name in groups[d][:3]), min(3, len(groups[d])), sum(stars[name] for name in groups[d])))
                selected = sorted(groups[direction], key=lambda name: (name not in targets, -stars[name], NPCS.index(name)))[:3]
                for name in selected:
                    q = quests[name][stars[name]]
                    progress[name] += 1
                    if progress[name] == q["baseline_successful_visits"]:
                        stage = stars[name]
                        assert affinity[name] >= [30, 60, 90][stage]
                        before = affinity[name]
                        affinity[name] = min(100, affinity[name] + BONUSES[stage])
                        stars[name] += 1; progress[name] = 0
                        handins.append({"action": idx, "npc": name, "stage": stage + 1,
                                        "affinity_before": before, "affinity_after": affinity[name]})
        for scene in [s for s in scenes if s["slot_after_action"] == idx]:
            for name, quarter in scene["awards_quarters"].items():
                affinity[name] = min(100, affinity[name] + quarter / SCALE)
        for name in NPCS:
            for gate in [30, 60, 90]:
                if affinity[name] >= gate and (name, gate) not in gates_seen:
                    gates_seen.add((name, gate)); gate_records.append({"action": idx, "npc": name, "gate": gate})
            if affinity[name] >= 100 and name not in cards:
                cards.append(name)
        actions.append({"action": idx, **action, "owner": owner,
                        "affinities": affinity.copy(), "stars": stars.copy()})
    assert all(not value for modes in remaining.values() for value in modes.values())
    return {"cards": cards, "card_count": len(cards), "expected_target_cards": sorted(targets),
            "all_target_cards_reached": targets.issubset(cards),
            "final_affinities": affinity, "final_stars": stars,
            "first_gate_arrivals": gate_records, "quest_handins": handins, "actions": actions}


def main() -> None:
    normal, tight = mode_schedule("normal"), mode_schedule("tight")
    counts = {"normal": Counter(a["mode"] for a in normal), "tight": Counter(a["mode"] for a in tight)}
    relation = counts["normal"].copy(); relation["train"] -= 10; relation["visit"] += 10
    counts["relation_plus10_visits"] = relation
    assert all(sum(v.values()) == 480 for v in counts.values())
    scenes = scene_catalog(False)
    results = {}
    for plan, gains in PLANS.items():
        results[plan] = {}
        for route, ct in counts.items():
            maximum = solve(ct, gains, scenes)
            for k in [6, 7]:
                maximum[f"minimum_extra_visits_for_{k}_cards"] = solve(ct, gains, scenes, required_cards=k, max_extra_visits=ct["train"])
            results[plan][route] = maximum
            print(json.dumps({"plan": plan, "route": route, "cards": maximum.get("cards"),
                              "extra6": maximum["minimum_extra_visits_for_6_cards"].get("extra_visits"),
                              "extra7": maximum["minimum_extra_visits_for_7_cards"].get("extra_visits")}), flush=True)
    base = results["six_target_integer"]["normal"]
    witness = sequential_witness(normal, base, PLANS["six_target_integer"], scenes)
    sensitivity = []
    for initial in [0, 5, 10]:
        for wide in [False, True]:
            row = solve(counts["normal"], PLANS["six_target_integer"], scene_catalog(wide), initial)
            sensitivity.append({"initial": initial, "all13_in_all_seasonal_scenes": wide, "result": row})
    friend_sensitivity = []
    for route, ct in counts.items():
        for gain in [2, 3, 4]:
            total = ct["friend"] * gain
            friend_sensitivity.append({"route": route, "friend_actions": ct["friend"], "gain_per_action": gain,
                                       "friend_point_budget": total, "friends_100_with_no_other_gains_upper_bound": min(3, total // 100),
                                       "notes": "Separate three-friend pool; actual friend scenes/initial affinities may raise this. Not a decision to grant or withhold NPC representative cards from friends."})
    output = {"date": "2026-10-20", "status": "PROPOSED affinity arithmetic, not applied",
              "scope": "Thirteen NPCs with trust fetch quests; friend memories are sensitivity only, no scope expansion assumed.",
              "npc_order": NPCS, "quarter_point_unit": SCALE,
              "gain_plans": PLANS, "trust_quest_completion_gains": BONUSES,
              "fixed_actor_scene_example": scenes,
              "scene_affinity_by_npc": dict(zip(NPCS, [x / SCALE for x in event_totals(scenes)])),
              "mode_counts": {k: dict(v) for k, v in counts.items()}, "results": results,
              "normal_chronological_witness": witness,
              "initial_and_crowd_sensitivity": sensitivity,
              "friend_pool_sensitivity": friend_sensitivity,
              "limits": [
                  "Initial affinity0 is a proposal;5/10 are sensitivity cases, not source facts.",
                  "Scene casts and every gain are new assumptions. Actual18core/20season/fivefestivals/fivebirthdays/sixreturns are occurrence budgets; exact actor exposure is not yet locked.",
                  "Every relationship NPC participating in the shared scene receives points, including non-speaking participants. Offscene residents do not. Casts are explicit assumptions, not a restriction on quiet NPCs.",
                  "One scene awards once per participating NPC; do not duplicate it because multiple UI labels refer to the same interaction.",
                  "The aggregate MILP is a final-budget upper-bound model. The chronological witness separately tests actual gate-before-hand-in ordering on one resource-mode sequence.",
                  "Quest gathering uses normalized fixed-route demands and assumes successful exploration. Six optional NPC-personal events are not prepaid in the base scene catalog; the six Return scenes are included explicitly.",
                  "Visit all13/work existing8/learn existing12 provider eligibility is enforced, but unlock dates, energy/fatigue after new exploration costs, combat interruption and actual NPC wages are unvalidated.",
                  "Extra visits replace self-training one for one: each costs16statXP plus the changed action-resource effects. They are not free additional activities.",
                  "No hard six-person cap is imposed. A maximum from one allocation/gain/exposure scenario does not prove a global six-person limit.",
                  "All thirteen at100 requires distribution per NPC, not simply1300total points; likewise600total never by itself proves six cards.",
              ]}
    HERE.mkdir(parents=True, exist_ok=True)
    path = HERE / "affinity_calculations.json"
    path.write_text(json.dumps(output, ensure_ascii=False, indent=2, default=lambda value: value.item()), encoding="utf-8")
    assert len(json.loads(path.read_text(encoding="utf-8"))["results"]) == 3
    summary = ["친밀도100 / 약6NPC 소프트밸런스 계산 — 제안", "2026-10-20", "",
               "범위: 신뢰의뢰가있는13NPC. 친구기억카드의대상범위확장여부는이계산으로결정하지않는다.",
               "우선정수안: 초기0,방문4/일2/배움4,신뢰반납2/3/4. 사건주대상2(생일·귀환1),실제동석0.5.",
               "샘플사건노출총합93.5를NPC별로고정했다. 실제캐스트정본이아니며모든주민자동동석이아니다.",
               "공동장면에함께있는관계NPC는말하지않는참여자도모두상승한다. 장면밖주민은상승하지않는다. 샘플캐스트는가정이며조용한NPC를제외하는규칙이아니다.", ""]
    for route, row in results["six_target_integer"].items():
        summary.append(f"{route}: 기본{row['cards']}명100,6명추가방문{row['minimum_extra_visits_for_6_cards'].get('extra_visits')},7명추가방문{row['minimum_extra_visits_for_7_cards'].get('extra_visits')}")
    summary.extend(["", "일반195직접접촉의6명배분(방문/일/배움):"])
    for row in base["allocations"]:
        if row["card"]:
            summary.append(f"{row['npc']}: {row['visit']}/{row['work']}/{row['learn']}, 사건{row['event_affinity']}, 최종{row['final_affinity']}")
    summary.extend(["", f"기존480모드순서재생: 실제100도달{witness['card_count']}명,선반영없이목표6명전원충족={witness['all_target_cards_reached']}",
                    "일반7명은추가방문14회(수련14회대체,224statXP기회비용)로도달가능하다는조건부집계결과다. 하드6인상한이아니다.",
                    "성장집중은기본3명,6명까지추가45방문(720XP),7명까지66방문(1056XP)이필요하다.",
                    "관계형은일반수련10회→방문10회전환,기본6명/7명까지추가4방문. 생활자원과능력치성장동시최적경로는별도검증대상.",
                    "느린정수3/1/2는일반3명·집중2명,소수3/1.5/3은일반4명·집중2명이다.",
                    "친구와쉬기40/20회는별도친구풀민감도로기록했다. 친구카드대상확정또는제외를뜻하지않는다.",
                    "계절사건20회모두13NPC에게0.5씩주면같은일반직접기회로7명이100가능해진다. 초기10+그다인노출이면8명이다.",
                    "노션/Unity/원본일정수정없음. 실제캐스트·초기친밀·NPC임금·새탐방자원·실제해금은미검증."])
    (HERE / "affinity_summary.txt").write_text("\n".join(summary) + "\n", encoding="utf-8")
    with (HERE / "affinity_normal_witness.csv").open("w", encoding="utf-8-sig", newline="") as handle:
        fields = ["action", "year", "half", "mode", "owner"] + NPCS
        writer = csv.DictWriter(handle, fieldnames=fields)
        writer.writeheader()
        for row in witness["actions"]:
            writer.writerow({key: row[key] for key in fields[:5]} | row["affinities"])
    print(json.dumps({"normal_replay_cards": witness["card_count"], "all_aggregate_targets_met_in_replay": witness["all_target_cards_reached"],
                      "final": witness["final_affinities"]}, ensure_ascii=False), flush=True)


if __name__ == "__main__":
    main()
