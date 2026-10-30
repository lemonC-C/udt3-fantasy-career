"""Read-only REVIEW arithmetic. Not a Unity patch or production balance approval."""
import hashlib
import itertools
import json
import pathlib
import re
import time
from collections import Counter
from fractions import Fraction

ROOT = pathlib.Path(__file__).resolve().parents[2]
OUT = pathlib.Path(__file__).resolve().parent
STAT_IDS = ('STAT_STAMINA', 'STAT_KNOWLEDGE', 'STAT_AGILITY', 'STAT_CRAFT',
            'STAT_OBSERVATION', 'STAT_EMPATHY', 'STAT_LEADERSHIP', 'STAT_CREATIVITY', 'STAT_INTUITION')
GROUPS = ((0, 2, 3), (1, 4, 8), (5, 6, 7))
POLICIES = ('EnemyActingAxis', 'SameSelectedAxis')
RULE_SOURCE = ROOT / 'Assets/_UDT3/Scripts/Runtime/StatGrowthCalculator.cs'


def cumulative(value):
    return sum(8 + (n - 10) // 2 for n in range(10, value))


def value_from_xp(xp):
    value = 10
    while value < 100 and xp >= 8 + (value - 10) // 2:
        xp -= 8 + (value - 10) // 2
        value += 1
    return value


def quantize(total, denominator, policy):
    # Integer half-up, never Python banker rounding or intermediate stat rounding.
    if policy == 'floor':
        return total // denominator
    assert policy == 'nearest_half_up'
    return (2 * total + denominator) // (2 * denominator)


def axes(stats, policy):
    return tuple(quantize(sum(stats[i] for i in group), 30, policy) for group in GROUPS)


def battle(bases, choices, card_turn, composure=16, vigor=19, enemy=(3, 1, 3), policy='EnemyActingAxis', trace=False):
    initial = composure
    lost = False
    rows = []
    actions = (0, 1, 2, 0, 1, 2, 0)
    used = False
    for turn, (choice, action) in enumerate(zip(choices, actions)):
        boost = 1 if card_turn == turn else 0
        mine = bases[choice] + boost
        theirs = enemy[action if policy == 'EnemyActingAxis' else choice]
        delta = mine - theirs
        before_c, before_v = composure, vigor
        if delta < 0:
            composure = max(0, composure + delta)
            lost = True
        elif delta > 0:
            vigor = max(0, vigor - delta)
        used |= bool(boost)
        if trace:
            rows.append({'turn': turn + 1, 'playerAxis': choice, 'enemyActionAxis': action,
                         'base': bases[choice], 'boost': boost, 'mine': mine, 'enemyComparedValue': theirs,
                         'delta': delta, 'composureBefore': before_c, 'composureAfter': composure,
                         'vigorBefore': before_v, 'vigorAfter': vigor})
        if composure == 0 or vigor == 0:
            break
    result = ('Faint' if composure == 0 else 'PerfectResolve' if not lost else
              'Resolve' if vigor == 0 or composure > vigor else 'Endure' if composure == vigor else 'Retreat')
    return {'outcome': result, 'composure': composure, 'vigor': vigor,
            'turns': turn + 1, 'cardUsed': used, 'composureLost': initial - composure,
            **({'trace': rows} if trace else {})}


def main():
    started = time.time()
    source = RULE_SOURCE.read_text(encoding='utf-8-sig')
    assert 'return 8 + (value - StartingValue) / 2;' in source
    assert 'StartingValue = 10' in source and 'MaximumValue = 100' in source
    protected = []
    for name in ('Assets', 'Packages', 'ProjectSettings'):
        for path in (ROOT / name).rglob('*'):
            if path.is_file():
                protected.append({'path': path.relative_to(ROOT).as_posix(), 'sha256': hashlib.sha256(path.read_bytes()).hexdigest()})
    (OUT / 'GAME-FILES-BEFORE.json').write_text(json.dumps(protected, ensure_ascii=False, indent=2), encoding='utf8')

    costs = {v: cumulative(v) for v in range(10, 101)}
    minimum = {}
    rounded_differences = 0
    banker_differences = 0
    triple_checks = 0
    for triple in itertools.product(range(10, 101), repeat=3):
        total = sum(triple)
        cost = sum(costs[v] for v in triple)
        if total not in minimum or cost < minimum[total][0]:
            minimum[total] = (cost, triple)
        floored = quantize(total, 30, 'floor')
        rounded = quantize(total, 30, 'nearest_half_up')
        assert floored == int(Fraction(total, 30))
        expected = (Fraction(total, 30) + Fraction(1, 2)).numerator // (Fraction(total, 30) + Fraction(1, 2)).denominator
        assert rounded == expected and 1 <= floored <= rounded <= 10
        rounded_differences += floored != rounded
        # Exact ties only; avoid float ambiguity and document the .5 convention explicitly.
        if total % 30 == 15 and (total // 30) % 2 == 0:
            banker_differences += 1
        triple_checks += 1
    thresholds = []
    for target in range(1, 11):
        row = {'axisValue': target}
        for rounding in ('floor', 'nearest_half_up'):
            eligible = [(cost, values, total) for total, (cost, values) in minimum.items()
                        if quantize(total, 30, rounding) >= target]
            cost, values, total = min(eligible)
            row[rounding] = {'minimumTotalXp': cost, 'exampleStats': values, 'statSum': total,
                             'minimumStatSum': min(t for t in minimum if quantize(t, 30, rounding) >= target)}
        thresholds.append(row)

    # DP over all nine stat values gives an XP-only upper bound, not a feasible economy/unlock route.
    dp = {0: (0, ())}
    for _ in range(9):
        nxt = {}
        for total, (cost, stats) in dp.items():
            for v in range(10, 101):
                candidate = cost + costs[v]
                if candidate > 480:
                    break
                key = total + v
                if key not in nxt or candidate < nxt[key][0]:
                    nxt[key] = (candidate, stats + (v,))
        dp = nxt
    best_sum = max(dp)
    cost, best_stats = dp[best_sum]
    upper = {'xpBudget': 480, 'maximumStatSum': best_sum, 'meanExact': str(Fraction(best_sum, 9)),
             'minimumXpForThisSum': cost, 'exampleStats': best_stats,
             'composureFloor': quantize(best_sum, 9, 'floor'), 'composureHalfUp': quantize(best_sum, 9, 'nearest_half_up'),
             'anyAxisAtThreePossible': {rounding: thresholds[2][rounding]['minimumTotalXp'] <= 480
                                       for rounding in ('floor', 'nearest_half_up')},
             'scope': '24 activities * at most 20 base XP; excludes Core/NPC/event XP and bonuses; ignores money/unlocks/fatigue constraints'}

    training = ((0, 2, 8), (1, 4, 7), (2, 7, 0), (3, 4, 7), (4, 5, 7), (5, 4, 1), (7, 8, 1))
    def train(sequence):
        xp = [0] * 9
        for index in sequence:
            for stat, amount in zip(training[index], (4, 2, 2)):
                xp[stat] += amount
        return tuple(value_from_xp(v) for v in xp)
    single_learn = [10] * 9
    single_learn[0] = value_from_xp(24 * 20)
    spread_learn = tuple(value_from_xp((3 if i < 6 else 2) * 20) for i in range(9))
    profiles = [
        ('initial', (10,) * 9, 'All stats start at ten.'),
        ('body_training_24', train([0] * 24), '24 full 4/2/2 body-training XP awards; optimistic, no fatigue scaling.'),
        ('seven_training_cycle_24', train([i % 7 for i in range(24)]), 'All seven trainings assumed unlocked, no fatigue scaling.'),
        ('single_stat_learning_24', tuple(single_learn), '24 paid lessons in stamina; XP-only, not a feasible money plan.'),
        ('spread_learning_24', spread_learn, '24 lessons spread over stats; XP-only, not a feasible unlock/money plan.'),
        ('xp_only_max_mean_480', best_stats, 'DP bound only, not a realizable activity sequence.'),
        ('balanced_15', (15,) * 9, 'Illustrative threshold example.'),
        ('balanced_20', (20,) * 9, 'Historical 2/2/2 test equivalent, not a C01 progression claim.'),
        ('execution_specialized_40', (40, 10, 40, 40, 10, 10, 10, 10, 10), 'Later-state illustration outside demo budget.'),
    ]
    sample_rows = []
    for name, stats, scope in profiles:
        sample_rows.append({'name': name, 'stats': dict(zip(STAT_IDS, stats)), 'scope': scope,
                           'totalXpRequired': sum(costs[v] for v in stats),
                           'floorAxes': axes(stats, 'floor'), 'halfUpAxes': axes(stats, 'nearest_half_up'),
                           'composureFloor': quantize(sum(stats), 9, 'floor'),
                           'composureHalfUp': quantize(sum(stats), 9, 'nearest_half_up')})

    choices = tuple(itertools.product(range(3), repeat=7))
    exhaustive = []
    total_battles = 0
    for name, stats, scope in profiles:
        for rounding in ('floor', 'nearest_half_up'):
            bases = axes(stats, rounding)
            composure = quantize(sum(stats), 9, rounding)
            for policy in POLICIES:
                counts = Counter()
                examples = {}
                for card_turn in range(-1, 7):
                    for sequence in choices:
                        result = battle(bases, sequence, card_turn, composure, composure + 3, policy=policy)
                        outcome = result['outcome']
                        counts[outcome] += 1
                        if outcome not in examples:
                            examples[outcome] = {'choices': sequence, 'cardTurn': None if card_turn < 0 else card_turn + 1, **result}
                assert sum(counts.values()) == 17496
                total_battles += sum(counts.values())
                exhaustive.append({'profile': name, 'rounding': rounding, 'policy': policy, 'bases': bases,
                                   'initialComposure': composure, 'initialVigor': composure + 3,
                                   'axisSequenceCount': len(choices), 'cardScheduleCount': 8,
                                   'controlScheduleCount': 17496, 'outcomeCounts': dict(counts), 'examples': examples,
                                   'scope': scope})

    counterexample = {policy: battle((2, 2, 2), (1,) * 7, 2, policy=policy, trace=True) for policy in POLICIES}
    dominant = {policy: {str(axis): battle((4, 1, 2), (axis,) * 7, -1, 30, 33, policy=policy, trace=True)
                        for axis in range(3)} for policy in POLICIES}
    tutorial_traces = {'noCardInitial': battle((1, 1, 1), (0,) * 7, -1, 10, 13, trace=True),
                       'oneCardOnThirdTurn': battle((1, 1, 1), (0,) * 7, 2, 10, 13, trace=True),
                       'oneCardOnWeakSecondTurn': battle((1, 1, 1), (0,) * 7, 1, 10, 13, trace=True)}
    assert counterexample['EnemyActingAxis']['outcome'] == 'Retreat'
    assert counterexample['SameSelectedAxis']['outcome'] == 'PerfectResolve'
    assert tutorial_traces['noCardInitial']['outcome'] == 'Faint'
    assert tutorial_traces['oneCardOnThirdTurn']['outcome'] == 'Retreat'
    assert thresholds[1]['floor']['minimumTotalXp'] == 300
    assert thresholds[1]['nearest_half_up']['minimumTotalXp'] == 132
    assert thresholds[2]['floor']['minimumTotalXp'] == 750
    assert thresholds[2]['nearest_half_up']['minimumTotalXp'] == 507
    assert best_sum == 143
    final_changed = [row['path'] for row in protected if hashlib.sha256((ROOT / row['path']).read_bytes()).hexdigest() != row['sha256']]
    assert not final_changed
    result = {'status': 'PASS_REVIEW_ARITHMETIC_ONLY', 'triplesChecked': triple_checks,
              'floorVsHalfUpDifferingTriples': rounded_differences, 'bankerVsHalfUpDifferingTriples': banker_differences,
              'thresholds': thresholds, 'demoXpOnlyUpperBound': upper, 'profiles': sample_rows,
              'fullStrategyCases': total_battles, 'exhaustive': exhaustive, 'policyCounterexample': counterexample,
              'dominantAxisExamples': dominant, 'initialTutorialTraces': tutorial_traces,
              'countsAreNotProbabilities': True, 'candidateEnemy': (3, 1, 3),
              'candidateSequence': (0, 1, 2, 0, 1, 2, 0), 'candidateCard': (1, 1, 1),
              'candidateVigorRule': 'review composure + 3', 'noGameChange': {'filesChecked': len(protected), 'changed': final_changed},
              'unityRunThisTask': False, 'canonApprovedThisTask': False, 'elapsedSeconds': round(time.time() - started, 3)}
    (OUT / 'RESULTS.json').write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf8')
    print(json.dumps({k: result[k] for k in ('status', 'triplesChecked', 'fullStrategyCases', 'noGameChange', 'elapsedSeconds')}))


if __name__ == '__main__':
    main()
