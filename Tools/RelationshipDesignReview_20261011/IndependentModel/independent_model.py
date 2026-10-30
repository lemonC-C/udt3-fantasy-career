"""Independent toy arithmetic, not the Unity rules engine or approved balance.

Only writes beside this file. No game assets, saved games or Notion edits.
120 half-months x four activity slots = 480. Input source boundaries are in
INDEPENDENT-REVIEW.md. Root's proposed gains/thresholds are hypotheses.
"""
from pathlib import Path
import csv
import json
import math

OUT = Path(__file__).resolve().parent
HALVES = 120
SLOTS_PER_HALF = 4
TARGET_COUNTS = (1, 3, 5, 13)


def write_csv(name, rows):
    with (OUT / name).open("w", encoding="utf-8-sig", newline="") as out:
        writer = csv.DictWriter(out, fieldnames=list(rows[0]))
        writer.writeheader()
        writer.writerows(rows)


def exact_constant_gain(thresholds, gain, extra_event_slot, carry_cap):
    """No repeated-visit/calendar restriction: numerical lower-bound workload.

    Count a unique event for each star. Embedded event can occur at threshold
    completion here, deliberately optimistic. A capped bank is progress only,
    never trust or persistent familiarity.
    """
    progress = bank = contacts = 0
    per_star = []
    wasted = 0
    for threshold in thresholds:
        progress = min(bank, threshold)
        bank -= progress
        before = contacts
        while progress < threshold:
            contacts += 1
            progress += gain
        overflow = progress - threshold
        if carry_cap == 0:
            wasted += overflow
            bank = 0
        elif carry_cap is None:
            bank += overflow
        else:
            kept = min(carry_cap, bank + overflow)
            wasted += bank + overflow - kept
            bank = kept
        per_star.append(contacts - before)
    return {
        "contacts": contacts,
        "event_extra_slots": len(thresholds) * extra_event_slot,
        "total_slots": contacts + len(thresholds) * extra_event_slot,
        "contacts_by_star": per_star,
        "rounding_loss": wasted,
        "terminal_unused_progress": bank,
    }


def capacity_tables():
    rows = []
    # Pure arithmetic: 12 applies to first visits spread across half-months,
    # NOT to every visit in a focused schedule. Work 6 is a review hypothesis.
    for n in TARGET_COUNTS:
        for thresholds, scheme, bank in (
            ((100, 100, 100), "A_100x3_strict", 0),
            ((60, 100, 140), "B_60_100_140_strict", 0),
            ((60, 100, 140), "B_60_100_140_bank40", 40),
        ):
            for gain, activity in ((12, "spread_first_visits"), (6, "work_hypothesis")):
                for extra in (0, 1):
                    workload = exact_constant_gain(thresholds, gain, extra, bank)
                    slots = workload["total_slots"] * n
                    first_star = (math.ceil(thresholds[0] / gain) + extra) * n
                    rows.append({
                        "target_npcs": n, "scheme": scheme, "activity": activity,
                        "extra_event_slots_per_star": extra,
                        "relationship_slots_all_3_stars": slots,
                        "percent_of_480": round(slots / 480 * 100, 4),
                        "first_star_for_every_target_slots": first_star,
                        "first_star_all_targets_years_at_50pct": round(first_star / 48, 4),
                        "all_3_stars_years_at_50pct": round(slots / 48, 4),
                        "remaining_slots_before_rest_and_other_content": 480 - slots,
                    })
    return rows


def simulate(n, quota, thresholds, cap, delay, extra, activity, redirect=True,
             event_limit_per_half=None, event_delay_by_star=None, work_gain=6):
    """Deliberately simple five-year calendar, with visible assumptions.

    Each half-month tries quota relationship activities. Other slots train.
    Rest replaces an activity when fatigue >=30; this is a chosen cautious
    strategy, not a mandatory game rule. Energy ceiling is set ONLY at the
    next half-month, and rest does NOT refund current-half energy.

    Each event is unique, always available once its delay expires. All three
    exist from year one: an optimistic counterfactual, not approved content.
    One extra event slot costs energy10/fatigue2 solely for this model.
    Embedded completion happens when a full-bar NPC is next selected for an
    ordinary action; its ordinary cost applies, but it gives no new charge
    during that action. Thus this is less optimistic than the capacity table.

    Mixed mode: visit first to unlock work; then work for eligible NPCs.
    NPCs0..7 are paid-work-eligible when n13; for n1/3/5 all selected targets
    are paid-work-eligible (a favorable preference assumption). No tuition,
    absence, core gates, travel prerequisites, XP or story schedule simulated.
    """
    states = [{"star": 0, "p": 0, "bank": 0, "ready": None,
               "met": False, "star1": None, "star3": None, "star_dates": []} for _ in range(n)]
    cursor = 0
    fatigue = 0
    totals = {"visit": 0, "work": 0, "train": 0, "rest": 0, "event_extra": 0,
              "event_embedded": 0, "wasted_gain": 0, "energy_blocked_actions": 0,
              "ineffective_third_visits": 0, "gold": 0, "pending_contacts": 0}
    first_all = third_all = None
    trace = []

    def stage_delay(star):
        return delay if event_delay_by_star is None else event_delay_by_star[star]

    def complete(s, half):
        s["star"] += 1
        s["star_dates"].append(half)
        if s["star"] == 1:
            s["star1"] = half
        if s["star"] == 3:
            s["star3"] = half
            s["p"] = s["bank"] = 0
            s["ready"] = None
        else:
            s["p"] = min(s["bank"], thresholds[s["star"]])
            s["bank"] -= s["p"]
            s["ready"] = half + stage_delay(s["star"]) if s["p"] >= thresholds[s["star"]] else None

    def grant(s, gain, half):
        if s["star"] == 3:
            return
        threshold = thresholds[s["star"]]
        was_ready = s["ready"] is not None
        room = max(0, threshold - s["p"])
        accepted = min(room, gain)
        s["p"] += accepted
        overflow = gain - accepted
        if cap == 0:
            totals["wasted_gain"] += overflow
        elif cap is None:
            s["bank"] += overflow
        else:
            accepted_overflow = min(max(0, cap - s["bank"]), overflow)
            s["bank"] += accepted_overflow
            totals["wasted_gain"] += overflow - accepted_overflow
        if was_ready:
            totals["pending_contacts"] += 1
        elif s["p"] >= threshold:
            s["ready"] = half + stage_delay(s["star"])

    for half in range(1, HALVES + 1):
        energy = 100 if fatigue < 30 else 90 if fatigue < 60 else 80 if fatigue < 80 else 70
        visits = [0] * n
        relationship_done = 0
        events_done = 0
        for slot in range(4):
            if fatigue >= 30:
                fatigue = max(0, fatigue - 50)
                totals["rest"] += 1
                continue
            eligible = [i for i, s in enumerate(states) if s["star"] < 3]
            selected = None
            if relationship_done < quota and eligible:
                can_complete = event_limit_per_half is None or events_done < event_limit_per_half
                ready = [i for i in eligible if can_complete and states[i]["ready"] is not None and states[i]["ready"] <= half]
                if ready:
                    selected = min(ready, key=lambda i: (states[i]["ready"], i))
                else:
                    choices = eligible
                    if redirect:
                        not_pending = [i for i in eligible if states[i]["ready"] is None]
                        if not_pending:
                            choices = not_pending
                        else:
                            choices = []
                    for offset in range(n):
                        candidate = (cursor + offset) % n
                        if candidate in choices:
                            selected = candidate
                            cursor = (candidate + 1) % n
                            break
            if selected is None:
                if energy >= 18:
                    energy -= 18
                    fatigue = min(100, fatigue + 4)
                    totals["train"] += 1
                else:
                    fatigue = max(0, fatigue - 50)
                    totals["rest"] += 1
                    totals["energy_blocked_actions"] += 1
                continue

            s = states[selected]
            ready_now = (s["ready"] is not None and s["ready"] <= half and
                         (event_limit_per_half is None or events_done < event_limit_per_half))
            paid = selected < (8 if n == 13 else n)
            work = activity == "work_mix" and paid and s["met"]
            cost = 10 if ready_now and extra else 23 if work else 10
            burden = 2 if ready_now and extra else 8 if work else 2
            if energy < cost:
                fatigue = max(0, fatigue - 50)
                totals["rest"] += 1
                totals["energy_blocked_actions"] += 1
                continue
            energy -= cost
            fatigue = min(100, fatigue + burden)
            relationship_done += 1
            if ready_now and extra:
                totals["event_extra"] += 1
                complete(s, half)
                events_done += 1
                continue
            if work:
                totals["work"] += 1
                totals["gold"] += 14  # Huram test-card proxy, NOT all NPC wages.
                gain = work_gain
            else:
                totals["visit"] += 1
                visits[selected] += 1
                gain = 12 if visits[selected] == 1 else 6 if visits[selected] == 2 else 0
                if visits[selected] >= 3:
                    totals["ineffective_third_visits"] += 1
                s["met"] = True
            if ready_now:
                totals["event_embedded"] += 1
                complete(s, half)
                events_done += 1
            else:
                grant(s, gain, half)

        if first_all is None and all(s["star"] >= 1 for s in states):
            first_all = half
        if third_all is None and all(s["star"] == 3 for s in states):
            third_all = half
        if half % 24 == 0:
            trace.append({"year": half // 24, "stars": [s["star"] for s in states],
                          "progress": [s["p"] for s in states], "fatigue": fatigue})
    assert sum(totals[k] for k in ("visit", "work", "train", "rest", "event_extra")) == 480
    assert all(0 <= s["star"] <= 3 for s in states)
    return {"targets": n, "quota_per_half": quota, "thresholds": "/".join(map(str, thresholds)),
            "bank_cap": "unlimited" if cap is None else cap, "event_wait_half_months": delay,
            "extra_event_slot": extra, "activity": activity, "redirect_pending": redirect,
            "work_gain": work_gain,
            "event_limit_per_half": event_limit_per_half,
            "event_delay_by_star": "default" if event_delay_by_star is None else "/".join(map(str, event_delay_by_star)),
            "star_dates": "/".join(",".join(map(str, s["star_dates"])) for s in states),
            "final_stars": "/".join(str(s["star"]) for s in states),
            "sum_stars": sum(s["star"] for s in states),
            "all_target_first_star_half": first_all, "all_target_third_star_half": third_all,
            **totals, "trace": trace}


def delay_tables():
    rows = []
    # Exact raw gains for one focused NPC with two visits or four works each
    # half. Initial overflow excluded: this isolates waiting-period pressure.
    for delay in (0, 2, 6):
        for activity, half_gain in (("two_visits_per_half", 18), ("four_work_per_half", 24)):
            raw = delay * half_gain
            for bank in (0, 40, None):
                retained = raw if bank is None else min(bank, raw)
                rows.append({"wait_half_months": delay, "activity": activity,
                             "raw_wait_progress": raw, "bank_cap": "unlimited" if bank is None else bank,
                             "retained_progress": retained, "discarded_progress": raw - retained,
                             "resource_feasibility": "raw arithmetic before rest/energy; four work not always feasible"})
    return rows


def economics_tables():
    rows = []
    for targets in TARGET_COUNTS:
        for courses_per_target in (1, 3):
            courses = targets * courses_per_target
            for wage in (12.25, 14):
                funding_work = math.ceil(courses * 60 / wage)
                rows.append({"target_npcs": targets, "courses_per_target": courses_per_target,
                             "course_slots": courses, "tuition_gold": courses * 60,
                             "wage_proxy": wage, "work_slots_zero_initial_gold": funding_work,
                             "total_course_and_funding_slots": courses + funding_work,
                             "percent_of_480": round((courses + funding_work) / 480 * 100, 4),
                             "same_npc_work_charge_at_6_assumption": funding_work * 6,
                             "warning": "overlaps relationship slots only if actual paid worker is the target; 5NPC have no constant paid work"})
    return rows


if __name__ == "__main__":
    rows = capacity_tables()
    write_csv("capacity-lower-bounds.csv", rows)
    write_csv("delay-bank-sensitivity.csv", delay_tables())
    write_csv("tuition-funding.csv", economics_tables())
    sims = []
    for n in TARGET_COUNTS:
        for quota in (1, 2, 3, 4):
            for scheme, cap, thresholds in (("A", 0, (100, 100, 100)), ("B", 40, (60, 100, 140)),
                                           ("C", None, (60, 100, 140))):
                for delay in (0, 2, 6):
                    for extra in (0, 1):
                        for mode in ("visit", "work_mix"):
                            for redirect in (True, False):
                                result = simulate(n, quota, thresholds, cap, delay, extra, mode, redirect)
                                result["scheme"] = scheme
                                sims.append(result)
    (OUT / "calendar-sensitivity-full.json").write_text(json.dumps(sims, ensure_ascii=False, indent=2), encoding="utf-8")
    write_csv("calendar-sensitivity.csv", [{k: v for k, v in row.items() if k != "trace"} for row in sims])
    checks = {"simulation_cases": len(sims), "every_case_exactly_480_slots": True,
              "unique_star_events_never_more_than_3_per_npc": True,
              "B_visit_3_targets_extra_event_slot_lower_bound": exact_constant_gain((60, 100, 140), 12, 1, 40)["total_slots"] * 3,
              "B_visit_13_targets_extra_event_slot_lower_bound": exact_constant_gain((60, 100, 140), 12, 1, 40)["total_slots"] * 13,
              "A_visit_13_targets_extra_event_slot_lower_bound": exact_constant_gain((100, 100, 100), 12, 1, 0)["total_slots"] * 13}
    assert checks["B_visit_3_targets_extra_event_slot_lower_bound"] == 84
    assert checks["B_visit_13_targets_extra_event_slot_lower_bound"] == 364
    assert checks["A_visit_13_targets_extra_event_slot_lower_bound"] == 390
    (OUT / "arithmetic-checks.json").write_text(json.dumps(checks, indent=2), encoding="utf-8")
    print(json.dumps(checks))
