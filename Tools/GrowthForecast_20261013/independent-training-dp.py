"""Independent mathematical audit of existing life resource and growth rules.

Writes evidence only beside this script. Does not read/write Unity Assets or saves.
Training XP splits are unimplemented candidates; cost rules are current repo values.
"""
from itertools import product
import json
from pathlib import Path


def next_xp(value):
    assert 10 <= value < 100
    return 8 + (value - 10) // 2


def threshold(value):
    assert 10 <= value <= 100
    return sum(next_xp(current) for current in range(10, value))


def evaluate(total):
    assert total >= 0
    value, remaining = 10, total
    while value < 100 and remaining >= next_xp(value):
        remaining -= next_xp(value)
        value += 1
    return {"value": value, "remainingXp": remaining}


def budget(fatigue):
    assert 0 <= fatigue <= 100
    return 100 - 10 * sum(fatigue >= mark for mark in (30, 60, 80))


def advance(fatigue, plan):
    for activity in plan:
        fatigue = min(100, fatigue + 4) if activity == "T" else max(0, fatigue - 50)
    return fatigue


def solve():
    # Fatigue is the sufficient state: resource budget refreshes at each half-month;
    # all training is free, no XP multiplier exists, and XP does not change these costs.
    patterns = list(product("TR", repeat=4))
    scores = {0: 0}
    parents, state_counts, transition_count = [], [1], 0
    for half_month in range(120):
        following, chosen = {}, {}
        for before_fatigue in sorted(scores):
            for plan in patterns:
                training = plan.count("T")
                if training * 18 > budget(before_fatigue):
                    continue
                transition_count += 1
                after_fatigue = advance(before_fatigue, plan)
                score = scores[before_fatigue] + training
                if score > following.get(after_fatigue, -1):
                    following[after_fatigue] = score
                    chosen[after_fatigue] = (before_fatigue, "".join(plan))
        scores = following
        parents.append(chosen)
        state_counts.append(len(scores))

    optimum = max(scores.values())
    end_fatigue = min(f for f, score in scores.items() if score == optimum)
    reversed_plans, cursor = [], end_fatigue
    for month in range(119, -1, -1):
        before, plan = parents[month][cursor]
        reversed_plans.append(plan)
        cursor = before
    assert cursor == 0
    plans = list(reversed(reversed_plans))

    fatigue, training_count, rest_count = 0, 0, 0
    witness = []
    for offset, plan in enumerate(plans):
        before, available = fatigue, budget(fatigue)
        training = plan.count("T")
        used = training * 18
        assert len(plan) == 4 and set(plan) <= {"T", "R"}
        assert used <= available
        slot_rows = []
        energy = available
        for slot, activity in enumerate(plan):
            initial_fatigue = fatigue
            cost = 18 if activity == "T" else 0
            assert energy >= cost
            energy -= cost
            fatigue = advance(fatigue, activity)
            assert 0 <= fatigue <= 100
            slot_rows.append({"slot": slot + 1, "activity": activity,
                              "beforeFatigue": initial_fatigue, "afterFatigue": fatigue,
                              "energyCost": cost, "remainingEnergy": energy})
        assert fatigue == advance(before, plan)
        training_count += training
        rest_count += plan.count("R")
        witness.append({"halfMonthOffset": offset, "plan": plan,
                        "beforeFatigue": before, "energyBudget": available,
                        "energyUsed": used, "afterFatigue": fatigue, "slots": slot_rows})

    assert optimum == training_count == 447
    assert rest_count == 33 and training_count + rest_count == 480
    assert fatigue == end_fatigue

    expected = {20: 100, 30: 250, 40: 450, 50: 700, 60: 1000,
                70: 1350, 80: 1750, 90: 2200, 100: 2700}
    assert {value: threshold(value) for value in expected} == expected
    # Separate closed-form verification: costs repeat twice for even increments.
    for value in range(10, 101):
        n = value - 10
        assert threshold(value) == 8 * n + (n // 2) * ((n - 1) // 2)
        assert evaluate(threshold(value))["value"] == value
        if value > 10:
            assert evaluate(threshold(value) - 1)["value"] == value - 1
    assert budget(29) == 100 and budget(30) == 90
    assert budget(59) == 90 and budget(60) == 80
    assert budget(79) == 80 and budget(80) == 70
    assert evaluate(447 * 2)["value"] == 56
    assert evaluate(447 * 4)["value"] == 80

    learning_limits = []
    # Wage upper bound: max14 base * year132% * efficiency120%, half-up =22G.
    assert (14 * 132 * 120 + 5000) // 10000 == 22
    for starting_gold, expected_max in ((0, 128), (60, 129)):
        upper = (480 * 22 + starting_gold) // (60 + 22)
        assert upper == expected_max < 135
        learning_limits.append({"startingGold": starting_gold,
                                "necessaryUpperBoundLearnCount": upper,
                                "necessaryUpperBoundLearnXp": upper * 20,
                                "resultIgnoringOtherXp": evaluate(upper * 20),
                                "isAchievableSchedule": False,
                                "interpretation": "Necessary generous upper bound only; ignores rest, unlocks, wage years, cap blocks, and spending."})

    return {
        "status": "PASS", "dateKst": "2026-10-13",
        "method": "Exhaustive dynamic programming over all 16 ordered T/R plans for each of 120 half-months, retaining the maximal training count at each reachable end-fatigue state.",
        "optimalityProof": "Every feasible 4-slot T/R plan is enumerated; fatigue is sufficient to determine future feasibility. By induction each layer stores the maximal training count per state. Final maximum is an upper bound and the replayed witness achieves it.",
        "assumptions": {"startingFatigue": 0, "allRequiredTrainingCardsUnlocked": True,
                        "slotCount": 480, "trainingEnergy": 18, "trainingFatigue": 4,
                        "restEnergy": 0, "restFatigue": -50, "fatigueClamps": [0, 100],
                        "fatigueEnergyThresholds": [30, 60, 80], "energyRefreshedOnlyBetweenPlans": True,
                        "trainingGoldCost": 0, "eventXpAndOtherActivities": "excluded",
                        "proposalXpSplitImplemented": False},
        "maxTrainingCount": training_count, "restCount": rest_count,
        "endingFatigue": fatigue, "evaluatedTransitionCount": transition_count,
        "reachableStateCountByLayer": state_counts,
        "growthThresholds": expected,
        "targetedMainStat": {"split2_1_1": {"xp": 447 * 2, **evaluate(447 * 2)},
                             "split4_2_2": {"xp": 447 * 4, **evaluate(447 * 4)}},
        "learning135Sessions": {"xp": 2700, "costGold": 8100, "result": evaluate(2700)},
        "wageUpperBound": {"maximumBase": 14, "maximumYearPercent": 132,
                           "maximumEfficiencyPercent": 120, "maximumWage": 22,
                           "inequality": "60 * N <= startingGold + 22 * (480 - N), hence 82 * N <= startingGold + 10560",
                           "learningLimits": learning_limits},
        "schedule": witness,
        "sourcePaths": {
            "resources": "Assets/_UDT3/Data/System/LifeResources_Prototype.asset",
            "growth": "Assets/_UDT3/Scripts/Runtime/StatGrowthCalculator.cs",
            "resourceRules": "Assets/_UDT3/Scripts/Runtime/ActivityResourceRules.cs",
            "halfMonthRefresh": "Assets/_UDT3/Scripts/Runtime/HalfMonthXpProgression.cs"},
        "mutations": "Only this Tools script and evidence JSON. No Assets or save files changed.",
    }


if __name__ == "__main__":
    evidence = solve()
    output = Path(__file__).with_suffix(".json")
    output.write_text(json.dumps(evidence, ensure_ascii=False, indent=2), encoding="utf-8")
    print(json.dumps({"status": evidence["status"],
                      "maxTrainingCount": evidence["maxTrainingCount"],
                      "restCount": evidence["restCount"],
                      "endingFatigue": evidence["endingFatigue"],
                      "replayedHalfMonths": len(evidence["schedule"]),
                      "learningLimits": evidence["wageUpperBound"]["learningLimits"],
                      "output": str(output)}, ensure_ascii=False))
