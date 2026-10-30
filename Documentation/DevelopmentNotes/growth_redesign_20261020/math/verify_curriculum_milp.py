"""Integer curriculum-choice feasibility on the fixed 480-action mode schedules.

Requires scipy (temporary install path is supplied, not installed into game).
This validates NEW PROPOSED XP curricula, not existing Unity actions. It does
not claim NPC-specific wages, unlock order, friendship conditions, or event
dates were validated. End-state XP caps commute, so aggregate fixed event
rewards suffice for final caps, while no annual rank conclusions are drawn.
"""
from __future__ import annotations

import csv
from collections import Counter, defaultdict
import json
from pathlib import Path
import sys

DEPS = Path("D:/CodexData/tmp/udt_growth_math_deps")
if DEPS.is_dir():
    sys.path.insert(0, str(DEPS))
import numpy as np
from scipy.optimize import Bounds, LinearConstraint, milp
from calculate_growth_redesign import cumulative, inverse

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent
STATS = ["STA", "AGI", "DEX", "KNOW", "OBS", "PRED", "EMP", "LEAD", "CREA"]
CAP_XP = cumulative("primary_1305", 100)
RATES = {"train": 16, "work": 14, "learn": 40, "friend": 8,
         "explore": 24, "request": 24, "visit": 0, "home": 0}


def vector(**kwargs: int) -> list[int]:
    return [kwargs.get(stat, 0) for stat in STATS]


def option(name: str, mode: str, **kwargs: int) -> dict:
    xp = vector(**kwargs)
    assert sum(xp) == RATES[mode]
    return {"name": name, "mode": mode, "xp": xp}


def curriculum(new_training: bool) -> list[dict]:
    rows = [
        option("기존_기초체력", "train", STA=8, AGI=4, PRED=4),
        option("기존_서책읽기", "train", KNOW=8, OBS=4, CREA=4),
        option("기존_민첩몸풀기", "train", AGI=8, CREA=4, STA=4),
        option("기존_손끝훈련", "train", DEX=8, OBS=4, CREA=4),
        option("기존_둘러보기", "train", OBS=8, EMP=4, CREA=4),
        option("기존_대화되짚기", "train", EMP=8, OBS=4, KNOW=4),
        option("기존_아이디어스케치", "train", CREA=8, PRED=4, KNOW=4),
    ]
    if new_training:
        rows.extend([
            option("신규_반복작업", "train", STA=8, AGI=4, DEX=4),
            option("신규_현장가설", "train", PRED=8, KNOW=4, OBS=4),
        ])
    # These are purpose-built proposed reward curricula inspired by jobs;
    # they are not assertions that these exact activities are implemented.
    npc_rows = [
        ("이드로", "LEAD", "EMP", "PRED"),
        ("가이오", "AGI", "OBS", "STA"),
        ("뵈뵈", "KNOW", "OBS", "EMP"),
        ("브나야", "STA", "AGI", "LEAD"),
        ("바룩", "KNOW", "OBS", "CREA"),
        ("요안나", "PRED", "OBS", "DEX"),
        ("루디아", "EMP", "PRED", "LEAD"),
        ("마르다", "EMP", "LEAD", "OBS"),
        ("후람", "DEX", "STA", "AGI"),
        ("다비다", "DEX", "CREA", "OBS"),
        ("디도", "AGI", "STA", "DEX"),
        ("에단", "OBS", "PRED", "AGI"),
        ("로다", "CREA", "LEAD", "EMP"),
    ]
    for npc, main, second, third in npc_rows:
        rows.append(option(f"{npc}_일하기", "work", **{main: 10, second: 4}))
        rows.append(option(f"{npc}_배우기", "learn", **{main: 28, second: 6, third: 6}))
    rows.extend([
        option("친구_지형산책", "friend", STA=4, OBS=2, EMP=2),
        option("친구_이야기구성", "friend", CREA=4, EMP=2, KNOW=2),
        option("친구_약속정리", "friend", LEAD=4, EMP=2, PRED=2),
        option("탐방_지형관측", "explore", OBS=12, PRED=8, STA=4),
        option("탐방_옛기록", "explore", KNOW=12, OBS=8, CREA=4),
        option("탐방_새길찾기", "explore", PRED=12, AGI=8, OBS=4),
        option("탐방_장터사람들", "explore", EMP=12, LEAD=8, CREA=4),
        option("탐방_공방관찰", "explore", DEX=12, KNOW=8, CREA=4),
        option("의뢰_장작운반", "request", STA=12, AGI=8, DEX=4),
        option("의뢰_흔적조사", "request", OBS=12, PRED=8, KNOW=4),
        option("의뢰_마을조율", "request", LEAD=12, PRED=8, EMP=4),
        option("의뢰_물품수선", "request", DEX=12, OBS=8, CREA=4),
        option("의뢰_행사구성", "request", CREA=12, EMP=8, LEAD=4),
        option("방문_XP없음", "visit"),
        option("집휴식_XP없음", "home"),
    ])
    return rows


def read_schedule(route: str) -> list[dict]:
    path = ROOT / "routes" / f"A_{route}_numeric_schedule.csv"
    rows = []
    with path.open(encoding="utf-8-sig", newline="") as handle:
        for half in csv.DictReader(handle):
            for index, mode in enumerate(half["actions"].split(";"), 1):
                rows.append({"year": int(half["year"]), "half": int(half["half"]),
                             "action_in_half": index, "mode": mode})
    assert len(rows) == 480
    return rows


def event_catalog(eligible: list[int]) -> list[dict]:
    """Predeclare 64 fixed rewards; solver cannot edit any event vector.

    This rotation produces a uniform-stat control scenario or an alternative
    specialization-constrained reward catalog. Its per-event distributions
    are synthetic arithmetic designs; a real narrative reward map is separate.
    """
    types = [("core", [4, 4, 4, 4, 2], 30),
             ("season", [4, 4, 4, 4, 4], 12),
             ("festival", [1, 1, 1, 1, 1], 12),
             ("return", [0, 2, 1, 2, 1], 15),
             ("friend_growth", [2, 2, 2, 2, 1], 20),
             ("npc_personal", [2, 1, 1, 1, 1], 15)]
    rows, token = [], 0
    indices = Counter()
    for year in range(5):
        for kind, counts, amount in types:
            for _ in range(counts[year]):
                indices[kind] += 1
                values = [0] * 9
                for _ in range(amount):
                    values[eligible[token % len(eligible)]] += 1
                    token += 1
                rows.append({"name": f"{kind}_{indices[kind]:02d}", "year": year + 1,
                             "xp": values, "total": amount})
    assert len(rows) == 64 and sum(sum(row["xp"]) for row in rows) == 1200
    assert [sum(row["total"] for row in rows if row["year"] == year) for year in range(1, 6)] == [250, 265, 250, 265, 170]
    return rows


def solve(schedule: list[dict], options: list[dict], events: list[dict], targets: list[int]) -> dict:
    counts = Counter(row["mode"] for row in schedule)
    n = len(options)
    k = len(targets)
    # Variables: integer action-option counts; target XP deficits; overflow XP.
    size = n + k + 9
    objective = np.zeros(size)
    objective[n:n + k] = 10000
    objective[n + k:] = 1
    event_total = np.array([sum(event["xp"][i] for event in events) for i in range(9)], dtype=float)
    constraints, lower, upper = [], [], []
    for mode, count in counts.items():
        row = np.zeros(size)
        row[:n] = [int(opt["mode"] == mode) for opt in options]
        constraints.append(row); lower.append(count); upper.append(count)
    for pos, stat in enumerate(targets):
        row = np.zeros(size)
        row[:n] = [opt["xp"][stat] for opt in options]
        row[n + pos] = 1
        constraints.append(row); lower.append(CAP_XP - event_total[stat]); upper.append(np.inf)
    for stat in range(9):
        row = np.zeros(size)
        row[:n] = [-opt["xp"][stat] for opt in options]
        row[n + k + stat] = 1
        constraints.append(row); lower.append(event_total[stat] - CAP_XP); upper.append(np.inf)
    # Total XP is invariant across all curricula of a mode. Overflow objective
    # therefore encourages use outside the targets once target caps are met.
    res = milp(objective, integrality=np.ones(size), bounds=Bounds(np.zeros(size), np.full(size, np.inf)),
               constraints=LinearConstraint(np.array(constraints), np.array(lower), np.array(upper)),
               options={"time_limit": 25, "mip_rel_gap": 0.0})
    if res.x is None:
        return {"optimizer_status": int(res.status), "optimizer_message": res.message, "witness_found": False}
    chosen = np.rint(res.x[:n]).astype(int)
    activity_xp = np.array([sum(int(chosen[j]) * options[j]["xp"][i] for j in range(n)) for i in range(9)])
    total = activity_xp + event_total.astype(int)
    deficits = [max(0, CAP_XP - int(total[i])) for i in targets]
    used = {options[j]["name"]: int(chosen[j]) for j in range(n) if chosen[j]}
    assert sum(used.values()) == len(schedule)
    for mode, count in counts.items():
        assert sum(int(chosen[j]) for j in range(n) if options[j]["mode"] == mode) == count
    return {
        "optimizer_status": int(res.status), "optimizer_message": res.message,
        "mip_gap": float(res.mip_gap), "witness_found": True,
        "all_targets_reach_100": not any(deficits),
        "minimum_extra_target_xp_under_this_curriculum": sum(deficits) if res.status == 0 else None,
        "target_deficits": dict(zip([STATS[i] for i in targets], deficits)),
        "action_counts": used, "option_counts_in_catalog_order": chosen.tolist(),
        "activity_xp_by_stat": activity_xp.tolist(), "event_xp_by_stat": event_total.astype(int).tolist(),
        "raw_total_xp_by_stat": total.tolist(),
        "capped_paid_xp_by_stat": [min(CAP_XP, int(x)) for x in total],
        "cap_overflow_xp": int(sum(max(0, int(x) - CAP_XP) for x in total)),
        "final_stats": [inverse("primary_1305", min(CAP_XP, int(x)))["stat"] for x in total],
        "final_cap_count": sum(int(x) >= CAP_XP for x in total),
        "total_stat_xp": int(sum(total)),
    }


def replay_and_save(label: str, schedule: list[dict], options: list[dict], events: list[dict], solved: dict) -> dict:
    remaining = solved["option_counts_in_catalog_order"][:]
    paid = [0] * 9
    overflow = [0] * 9
    rows = []
    for idx, action in enumerate(schedule, 1):
        available = [j for j, opt in enumerate(options) if opt["mode"] == action["mode"] and remaining[j] > 0]
        # Target-count solution is invariant to within-mode placement. Prefer
        # options with the least imminent cap waste, then catalog order.
        j = min(available, key=lambda j: (sum(max(0, paid[s] + options[j]["xp"][s] - CAP_XP) for s in range(9)), j))
        remaining[j] -= 1
        opt = options[j]
        waste_before = sum(overflow)
        for stat, xp in enumerate(opt["xp"]):
            overflow[stat] += max(0, paid[stat] + xp - CAP_XP)
            paid[stat] = min(CAP_XP, paid[stat] + xp)
        rows.append({"sequence": idx, **action, "curriculum": opt["name"],
                     **{STATS[i] + "_award": opt["xp"][i] for i in range(9)},
                     "paid_xp_after": "/".join(map(str, paid)),
                     "cap_waste_this_action": sum(overflow) - waste_before})
    assert not any(remaining)
    # Events are replayed after actions strictly to check the end-state
    # arithmetic. Their actual date/order is not claimed by this CSV.
    for event in events:
        for stat, xp in enumerate(event["xp"]):
            overflow[stat] += max(0, paid[stat] + xp - CAP_XP)
            paid[stat] = min(CAP_XP, paid[stat] + xp)
    assert paid == solved["capped_paid_xp_by_stat"]
    assert sum(overflow) == solved["cap_overflow_xp"]
    path = HERE / "milp_witnesses" / f"{label}_480_actions.csv"
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open("w", encoding="utf-8-sig", newline="") as handle:
        writer = csv.DictWriter(handle, fieldnames=list(rows[0]))
        writer.writeheader(); writer.writerows(rows)
    return {"action_sequence_csv": str(path), "cap_overflow_replay": sum(overflow),
            "event_timing_note": "Events replayed after actions only for commutative final-XP validation; no calendar claim."}


def main() -> None:
    scenarios = []
    targets_list = [
        ("normal_execution3", "normal", [0, 1, 2]),
        ("normal_crossfield3", "normal", [0, 5, 7]),
        ("tight_physical_insight6", "tight", [0, 1, 2, 3, 4, 5]),
        ("tight_physical_insight5", "tight", [0, 1, 2, 3, 4]),
    ]
    event_catalogs = {}
    for new_training in [False, True]:
        options = curriculum(new_training)
        for target_label, route, targets in targets_list:
            schedule = read_schedule(route)
            for event_case, eligible in [("uniform9", list(range(9))), ("target_only", targets)]:
                label = f"{'new9train' if new_training else 'old7train'}_{target_label}_{event_case}"
                events = event_catalog(eligible)
                event_catalogs[label] = events
                solved = solve(schedule, options, events, targets)
                row = {"label": label, "route": route, "new_training": new_training,
                       "target_stats": [STATS[i] for i in targets], "event_case": event_case,
                       **solved}
                if solved.get("witness_found"):
                    row.update(replay_and_save(label, schedule, options, events, solved))
                    assert row["total_stat_xp"] == (7310 if route == "normal" else 8880)
                scenarios.append(row)
                print(json.dumps({k: row.get(k) for k in ["label", "all_targets_reach_100", "final_stats", "minimum_extra_target_xp_under_this_curriculum", "cap_overflow_xp"]}, ensure_ascii=False), flush=True)
    output = {
        "date": "2026-10-20", "status": "PROPOSED curricula feasibility, no runtime or Notion mutations",
        "stat_order": STATS, "cap_xp": CAP_XP,
        "solver": "scipy.optimize.milp / HiGHS; integer action counts and integer target shortfalls",
        "interpretation": [
            "Each existing 480-action mode schedule remains fixed, with exactly the same mode XP totals.",
            "Work/learning/friend/explore/request curricula are NEW proposed rewards, not facts about current runtime templates.",
            "Old training means current secondary pattern with rewards scaled to 8/4/4. New training adds only two specific options.",
            "Events are 64 fixed vectors per catalog totaling1200, cannot be retargeted by the optimizer.",
            "Uniform9 is a synthetic uniform control catalog; target_only is an alternative specialization-restricted catalog, not an approved narrative reward map.",
            "A status0 solution with zero target deficit proves final caps under this exact curriculum. A positive minimal deficit gives an exact missing-XP lower bound for this model.",
            "NPC-specific wages, available activities, skill unlocks, relationship gates and actual event timing are NOT proven.",
            "XP capping is min(1305,total awards), so final XP and cap waste commute over event/action order. CSV replays actions then events for that end-state check only.",
            "Annual rank goals need separate event dates and NPC/player growth traces; this end-state MILP does not validate annual festival outcomes.",
        ],
        "catalog_old_training": curriculum(False),
        "catalog_new_training": curriculum(True),
        "event_catalogs": event_catalogs,
        "scenarios": scenarios,
    }
    (HERE / "curriculum_milp_results.json").write_text(json.dumps(output, ensure_ascii=False, indent=2), encoding="utf-8")
    lines = ["9能力 실제분배 검증 — 고정480모드일정+제안curriculum MILP", "2026-10-20", "",
             "기존7수련/신규2수련추가를비교. 일·배움등보상은새제안이며원게임사실이아니다.",
             "균등사건/타깃한정사건은각각고정64보상벡터이며최적화중바꾸지않는다.",
             "타깃한정사건은유리한별도보상설계시나리오이며이미확정된사건분배로해석하면안된다.", ""]
    for row in scenarios:
        lines.append(f"{row['label']}: caps가능={row.get('all_targets_reach_100')}, 최종={row.get('final_stats')}, 추가필요XP={row.get('minimum_extra_target_xp_under_this_curriculum')}, cap낭비={row.get('cap_overflow_xp')}")
    lines.extend(["", *output["interpretation"]])
    (HERE / "curriculum_milp_summary.txt").write_text("\n".join(lines) + "\n", encoding="utf-8")
    reloaded = json.loads((HERE / "curriculum_milp_results.json").read_text(encoding="utf-8"))
    assert len(reloaded["scenarios"]) == 16


if __name__ == "__main__":
    main()
