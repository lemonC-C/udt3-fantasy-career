"""Read-only economy/XP proposal calculations; writes only beside this file.

This is a numeric resource model, not a Unity/full-content playthrough.
The proposed mode availability, training variants, and quest supply still need design.
"""
from __future__ import annotations

import csv
import itertools
import json
import math
import random
from pathlib import Path

OUT = Path(__file__).resolve().parent
MODES = ("train", "work", "learn", "visit", "home", "friend", "explore", "request")
YEARS = (100, 100, 100, 100, 100)
ENERGY = dict(zip(MODES, (18, 23, 24, 10, 0, 8, 32, 24)))
FATIGUE = dict(zip(MODES, (4, 0, 6, 2, -50, -20, 9, 6)))
# The eight work owners' actual resource table, rotated for an unbiased mixture.
WAGES = (14, 11, 12, 12, 13, 13, 12, 11)
WORK_FATIGUE = (8, 4, 5, 6, 7, 6, 6, 4)
WAGE_YEAR = (100, 108, 116, 124, 132)
CURRENT_XP = dict(zip(MODES, (8, 10, 20, 0, 0, 5, 15, 13)))
BASE_A = dict(zip(MODES, (16, 14, 40, 0, 0, 8, 24, 24)))
SPLITS_A = {
    "train": [8, 4, 4], "work": [10, 4], "learn": [28, 6, 6],
    "friend": [4, 2, 2], "explore": [12, 8, 4], "request": [12, 8, 4],
}
PROFILES_A = {
    "normal": [[19, 25, 3, 10, 16, 8, 8, 7], [18, 25, 4, 10, 16, 8, 8, 7],
               [18, 25, 4, 10, 16, 8, 8, 7], [18, 25, 4, 10, 16, 8, 8, 7],
               [17, 25, 5, 10, 16, 8, 8, 7]],
    "life": [[14, 22, 2, 12, 18, 12, 10, 6], [13, 22, 3, 12, 18, 12, 10, 6],
             [12, 22, 4, 12, 18, 12, 10, 6], [11, 22, 5, 12, 18, 12, 10, 6],
             [10, 22, 6, 12, 18, 12, 10, 6]],
    "story": [[10, 20, 1, 16, 20, 16, 8, 5], [9, 20, 2, 16, 20, 16, 8, 5],
              [8, 20, 3, 16, 20, 16, 8, 5], [7, 20, 4, 16, 20, 16, 8, 5],
              [6, 20, 5, 16, 20, 16, 8, 5]],
    "tight": [[35, 24, 3, 2, 10, 4, 8, 10], [35, 22, 4, 2, 10, 4, 8, 11],
              [35, 20, 4, 2, 10, 4, 8, 13], [35, 18, 4, 2, 10, 4, 8, 15],
              [35, 16, 5, 2, 10, 4, 8, 16]],
    "heavywork": [[8, 45, 2, 6, 15, 6, 8, 6]] * 5,
}


def half_up(numerator: int, denominator: int = 100) -> int:
    return (2 * numerator + denominator) // (2 * denominator)


def split_scaled(base_parts: list[int], percent: int) -> list[int]:
    total = half_up(sum(base_parts) * percent)
    raw = [part * total / sum(base_parts) for part in base_parts]
    result = [math.floor(part) for part in raw]
    order = sorted(range(len(raw)), key=lambda i: (-(raw[i] - result[i]), i))
    for i in order[: total - sum(result)]:
        result[i] += 1
    assert sum(result) == total
    return result


def xp_budget(profile: list[list[int]], base: dict[str, int]) -> list[int]:
    return [sum(n * half_up(base[mode] * YEARS[y]) for mode, n in zip(MODES, row))
            for y, row in enumerate(profile)]


def max_stamina_budget(fatigue: int) -> int:
    return 100 - 10 * sum(fatigue >= threshold for threshold in (30, 60, 80))


def year_schedule(counts, year, gold_start, fatigue_start, work_index_start,
                  lesson_fee, books_pending, seed):
    """Find an example 24-half-month sequence; does not validate content gates."""
    combos = list(itertools.combinations_with_replacement(range(8), 4))
    initial = list(counts)
    for attempt in range(120):
        rng = random.Random(seed + attempt)
        remain = initial.copy()
        gold, fatigue, work_index = gold_start, fatigue_start, work_index_start
        book_due = books_pending
        history = []
        for half in range(24):
            candidates = []
            budget = max_stamina_budget(fatigue)
            for combo in combos:
                consumed = [combo.count(i) for i in range(8)]
                if any(take > have for take, have in zip(consumed, remain)):
                    continue
                energy = sum(ENERGY[MODES[i]] for i in combo)
                if energy > budget:
                    continue
                # Earn first, recover last. Player can choose this action order.
                ordered = sorted(combo, key=lambda i: ({"work": -2, "home": 2, "friend": 1}.get(MODES[i], 0), i))
                g, f, wi, bd = gold, fatigue, work_index, book_due
                entries = []
                valid = True
                for i in ordered:
                    mode = MODES[i]
                    before = g
                    if mode == "work":
                        g += half_up(WAGES[wi % 8] * WAGE_YEAR[year - 1])
                        delta_f = WORK_FATIGUE[wi % 8]
                        wi += 1
                    else:
                        g -= lesson_fee if mode == "learn" else 5 if mode == "friend" else 0
                        delta_f = FATIGUE[mode]
                    if g < 0:
                        valid = False
                        break
                    if bd and g >= 50:
                        g -= 50  # Both current prerequisite books, one-time.
                        bd = False
                    f = max(0, min(100, f + delta_f))
                    entries.append({"mode": mode, "gold_before": before, "gold_after": g,
                                    "fatigue_after": f})
                if not valid:
                    continue
                remaining = [r - c for r, c in zip(remain, consumed)]
                # Spread each mode across the year; discourage expensive late clumps.
                deviation = sum(((initial[i] - remaining[i]) - initial[i] * (half + 1) / 24) ** 2
                                for i in range(8))
                score = deviation + max(0, f - 35) * .25 + max(0, f - 60) * 2
                score += rng.random() * 1.2
                candidates.append((score, remaining, g, f, wi, bd, entries, energy))
            if not candidates:
                break
            choice = min(candidates, key=lambda item: item[0])
            _, remain, new_gold, new_fatigue, work_index, book_due, entries, energy = choice
            history.append({"year": year, "half_index": half + 1, "energy_budget": budget,
                            "energy_used": energy, "fatigue_before": fatigue,
                            "fatigue_after": new_fatigue, "gold_before": gold,
                            "gold_after": new_gold, "actions": entries})
            gold, fatigue = new_gold, new_fatigue
        if len(history) == 24 and not any(remain):
            return history, gold, fatigue, work_index, book_due
    return None


def schedule_profile(profile, lesson_fee, seed):
    history, gold, fatigue, work_index, book_due = [], 0, 0, 0, True
    for year, row in enumerate(profile, 1):
        result = year_schedule(row, year, gold, fatigue, work_index, lesson_fee,
                               book_due, seed + year * 1000)
        if result is None:
            return {"numeric_resource_example_found": False, "failed_year": year,
                    "verified_years": year - 1}
        entries, gold, fatigue, work_index, book_due = result
        history.extend(entries)
    return {"numeric_resource_example_found": True,
            "year_end_gold": [history[y * 24 + 23]["gold_after"] for y in range(5)],
            "year_end_fatigue": [history[y * 24 + 23]["fatigue_after"] for y in range(5)],
            "max_fatigue": max(a["fatigue_after"] for h in history for a in h["actions"]),
            "prerequisite_book_budget_spent": not book_due, "schedule": history}


def run():
    out = {
        "status": "DESIGN PROPOSAL, NOT APPLIED TO UNITY OR NOTION",
        "current": {"activity_xp_total": CURRENT_XP, "lesson_fee": 60,
                    "start_gold": 0, "energy": ENERGY, "fatigue": FATIGUE,
                    "work_wages": WAGES, "work_fatigue": WORK_FATIGUE,
                    "wage_year_percents": WAGE_YEAR},
        "event_budget_proposal": {
            "core_C01_C18": {"count": 18, "xp_each": 30, "total": 540},
            "core_C19_C20": {"count": 2, "xp_each": 0, "total": 0},
            "seasonal": {"count": 20, "xp_each": 12, "total": 240},
            "festival": {"count": 5, "xp_each": 12, "total": 60,
                         "one_award_for_whole_festival": True,
                         "no_rank_bonus": True},
            "return": {"count": 6, "xp_each": 15, "total": 90,
                       "extra_two_return_scenes_max": 30},
            "friend_growth": {"count": 9, "xp_each": 20, "total": 180},
            "npc_relationship_action": {"count": 6, "xp_each": 15, "total": 90},
            "birthday": {"count": 5, "xp_each": 0, "total": 0},
            "total_assuming_listed_events": 1200,
            "baseline_listed_event_budget": 930,
            "conditional_friend_and_npc_budget": 270,
            "maximum_with_8_returns": 1230,
            "example_annual_counts": {
                "core_C01_C18": [4, 4, 4, 4, 2], "seasonal": [4, 4, 4, 4, 4],
                "festival": [1, 1, 1, 1, 1], "return": [0, 2, 1, 2, 1],
                "friend_growth": [2, 2, 2, 2, 1], "npc_relationship": [2, 1, 1, 1, 1]},
            "baseline_annual_xp": [180, 210, 195, 210, 135],
            "conditional_annual_xp": [70, 55, 55, 55, 35],
            "example_annual_xp": [250, 265, 250, 265, 170],
            "no_extra_activity_slots": True,
            "first_festival_pre_event_xp_test": 0,
        },
        "annual_xp_percent_proposal": YEARS,
        "rounding": "Each activity total: positive half-up, then largest-remainder split; no fractional carry.",
        "A": {"formula": "NextXP(S)=6+floor((S-10)/5)", "cap_xp": 1305,
              "base_xp": BASE_A, "base_split": SPLITS_A, "lesson_fee": 60, "profiles": {}},
        "limits": [
            "Resource schedules ignore NPC relationship, trust, stage, lesson access and mode release gates.",
            "The full 8 work cards are present in the catalog, but currently only one is available for the production onboarding route.",
            "Friend rest, explore, requests, personal events, seasonal and festival content are not a verified complete five-year game loop.",
            "No quest income, performance wage bonus, birthday gift money, festival prize money or free lessons is assumed.",
            "A basic zero-cost exploration path is assumed. Optional preparation, equipment, and advanced lesson fees are omitted.",
            "Request availability of 10-16 per year in tight A is a new content-supply requirement, not an existing guarantee.",
            "The proposed distribution templates, especially leadership supply, require new/reworked life content.",
            "1200 event XP is a complete listed-action scenario, not a free annual allocation or a guarantee for every run.",
        ],
    }
    for option, profiles, base, fee in (("A", PROFILES_A, BASE_A, 60),):
        for index, (name, profile) in enumerate(profiles.items()):
            assert all(sum(row) == 96 for row in profile)
            values = xp_budget(profile, base)
            resources = schedule_profile(profile, fee, 9000 + index * 271)
            out[option]["profiles"][name] = {
                "annual_slots": [dict(zip(MODES, row)) for row in profile],
                "total_slots": 480, "annual_activity_xp": values,
                "activity_xp_total": sum(values), "activity_plus_listed_event_xp": sum(values) + 1200,
                "numeric_resource_model": resources,
            }
            print(option, name, values, sum(values), sum(values) + 1200,
                  resources.get("year_end_gold", resources))
    out["A"]["scaled_activity_xp"] = {
        mode: [half_up(value * p) for p in YEARS] for mode, value in BASE_A.items()}
    out["A"]["scaled_splits"] = {
        mode: [split_scaled(parts, p) for p in YEARS] for mode, parts in SPLITS_A.items()}
    OUT.mkdir(parents=True, exist_ok=True)
    (OUT / "route_calculations.json").write_text(json.dumps(out, ensure_ascii=False, indent=2), encoding="utf-8")
    for option in ("A",):
        for name, data in out[option]["profiles"].items():
            resource = data["numeric_resource_model"]
            if not resource["numeric_resource_example_found"]:
                continue
            with (OUT / f"{option}_{name}_numeric_schedule.csv").open("w", encoding="utf-8-sig", newline="") as fh:
                writer = csv.writer(fh)
                writer.writerow(("year", "half", "actions", "energy_budget", "energy_used",
                                 "fatigue_before", "fatigue_after", "gold_before", "gold_after"))
                for h in resource["schedule"]:
                    writer.writerow((h["year"], h["half_index"], ";".join(a["mode"] for a in h["actions"]),
                                     h["energy_budget"], h["energy_used"], h["fatigue_before"],
                                     h["fatigue_after"], h["gold_before"], h["gold_after"]))
    # Meaningful invariants: no extra slots, no negative cash, no energy-budget violations.
    for option in ("A",):
        for data in out[option]["profiles"].values():
            resource = data["numeric_resource_model"]
            if resource["numeric_resource_example_found"]:
                assert len(resource["schedule"]) == 120
                for h in resource["schedule"]:
                    assert len(h["actions"]) == 4 and h["energy_used"] <= h["energy_budget"]
                    assert h["gold_after"] >= 0
                    assert all(a["gold_after"] >= 0 for a in h["actions"])
    assert sum(CURRENT_XP[m] * n for m, n in zip(MODES, (18, 25, 4, 10, 16, 8, 8, 7))) == 725
    assert sum(sum(y) for y in PROFILES_A["tight"]) == 480
    assert out["A"]["profiles"]["tight"]["activity_plus_listed_event_xp"] < 7 * 1305
    assert out["A"]["profiles"]["normal"]["activity_plus_listed_event_xp"] == 7310
    assert out["A"]["profiles"]["tight"]["activity_plus_listed_event_xp"] == 8880
    event = out["event_budget_proposal"]
    counts = event["example_annual_counts"]
    for i in range(5):
        baseline = counts["core_C01_C18"][i] * 30 + counts["seasonal"][i] * 12 + counts["festival"][i] * 12 + counts["return"][i] * 15
        optional = counts["friend_growth"][i] * 20 + counts["npc_relationship"][i] * 15
        assert baseline == event["baseline_annual_xp"][i]
        assert optional == event["conditional_annual_xp"][i]
        assert baseline + optional == event["example_annual_xp"][i]
    assert sum(event["example_annual_xp"]) == 1200
    print("Invariant checks PASS. Output:", OUT / "route_calculations.json")


if __name__ == "__main__":
    run()
