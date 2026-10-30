"""Independent arithmetic replay; never imports the forecast implementation.

Only reads Unity resources. Candidate 4/2/2 awards never modify game content.
"""
from collections import Counter
from fractions import Fraction
from itertools import combinations, product
import hashlib
import json
from pathlib import Path
import sys
import yaml

ROOT = Path(__file__).resolve().parents[2]
OUT = Path(__file__).resolve().parent
GROUPS = ((0, 2, 8), (1, 4, 7), (2, 7, 0), (3, 4, 7),
          (4, 5, 7), (5, 4, 1), (7, 8, 1))
TRAINED = (0, 1, 2, 3, 4, 5, 7, 8)
LABELS = ('체력', '지식', '기민', '재주', '관찰', '공감', '리더십', '창의', '예측')
STATS = ('STAMINA', 'KNOWLEDGE', 'AGILITY', 'CRAFT', 'OBSERVATION', 'EMPATHY',
         'LEADERSHIP', 'CREATIVITY', 'INTUITION')


def resource_sources():
    def asset(name):
        content = (ROOT / 'Assets/_UDT3/Data/System' / name).read_text(encoding='utf-8-sig')
        return yaml.safe_load(content[content.index('MonoBehaviour:'):])['MonoBehaviour']
    resources = asset('LifeResources_Prototype.asset')
    catalog = asset('ActivityPlanCatalog.asset')
    calendar = asset('LifeCalendar.asset')
    modes = {r['modeId']['value']: r for r in resources['modes']}
    wages = {r['npcId']['value']: r for r in resources['wages']}
    learn = {STATS.index(c['primaryStatId']['value'][5:]): c['primaryXp']
             for c in catalog['cards'] if c['modeId']['value'] == 'LEARN'}
    assert set(learn) == set(TRAINED), 'Only catalog-supported learning targets allowed'
    assert set(learn.values()) == {20}
    work = [c for c in catalog['cards'] if c['modeId']['value'] == 'WORK']
    assert len(work) == 1
    assert work[0]['primaryStatId']['value'] == 'STAT_CRAFT'
    assert work[0]['primaryXp'] == 10
    assert work[0]['ownerNpcId']['value'] == 'NPC_BLACKSMITH'
    assert calendar['yearCount'] == 5 and calendar['activitiesPerHalfMonth'] == 4
    return resources, modes, wages['NPC_BLACKSMITH'], learn, work[0]['primaryXp']


def replay(record, sources):
    resources, modes, wage_rule, learn_awards, work_xp = sources
    assert record['capMode'] in ('require_decision', 'preserve_projection')
    assert len(record['actions']) == 480
    assert record['startGold'] >= 0
    xp, gold, fatigue = [0] * 9, record['startGold'], 0
    counts, annual, caps = Counter(), [], {}
    for half_month in range(120):
        year = 1 + half_month // 24
        penalty_steps = len([threshold for threshold in resources['fatigueThresholds']
                             if fatigue >= threshold])
        budget = resources['baseEnergyBudget'] - min(resources['maximumEnergyPenalty'],
            penalty_steps * resources['energyPenaltyPerStep'])
        energy = budget
        for slot in range(4):
            index = 4 * half_month + slot
            action = record['actions'][index]
            increments = [0] * 9
            if action == 'W':
                mode = modes['WORK']
                before_craft = value_for_total(xp[3])
                tier = sum(before_craft >= threshold for threshold in resources['efficiencyThresholds'])
                efficiency = 100 + tier * resources['efficiencyBonusPerTierPercent']
                change_gold = rounded_wage(wage_rule['baseWage'], resources['wageYearPercents'][year - 1], efficiency)
                change_fatigue = wage_rule['fatigueDelta']
                increments[3] = work_xp
            elif action == 'R':
                mode = modes['REST_HOME']
                change_gold, change_fatigue = mode['goldDelta'], mode['fatigueDelta']
            elif action.startswith('T'):
                training = int(action[1:])
                assert 0 <= training < 7
                mode = modes['TRAIN_SELF']
                change_gold, change_fatigue = mode['goldDelta'], mode['fatigueDelta']
                for stat, amount in zip(GROUPS[training], (4, 2, 2)):
                    increments[stat] += amount
                assert sum(increments) == 8
            elif action.startswith('L'):
                target = int(action[1:])
                assert target in learn_awards, 'Learning has no current leadership card'
                mode = modes['LEARN']
                change_gold, change_fatigue = mode['goldDelta'], mode['fatigueDelta']
                increments[target] = learn_awards[target]
            else:
                raise AssertionError(f'Unknown action: {action}')
            if index < record['delaySlots']:
                assert action == 'R', 'Unlock delay sensitivity only reserves rest slots'
            assert mode['energyCost'] <= energy, f"{record['id']} unaffordable energy at {index + 1}"
            assert gold + change_gold >= 0, f"{record['id']} unaffordable gold at {index + 1}"
            if record['capMode'] == 'require_decision':
                assert all(old + amount <= CAP_THRESHOLD
                           for old, amount in zip(xp, increments)), f"{record['id']} strict cap blocked at {index + 1}"
            xp = [old + amount for old, amount in zip(xp, increments)]
            gold += change_gold
            energy -= mode['energyCost']
            fatigue = max(resources['fatigueMinimum'],
                          min(resources['fatigueMaximum'], fatigue + change_fatigue))
            counts[action] += 1
            for stat, total in enumerate(xp):
                if total >= CAP_THRESHOLD and LABELS[stat] not in caps:
                    caps[LABELS[stat]] = index + 1
        if half_month % 24 == 23:
            annual.append(dict(year=year, xp=list(xp), values=[value_for_total(total) for total in xp],
                               gold=gold, fatigue=fatigue))
    assert counts == record['counts'], f"{record['id']} wrong activity counts"
    assert xp == record['xp'], f"{record['id']} wrong XP"
    assert [value_for_total(total) for total in xp] == record['values'], f"{record['id']} wrong final values"
    assert gold == record['gold'] and fatigue == record['fatigue'], f"{record['id']} wrong final resources"
    assert annual == record['annual'], f"{record['id']} wrong annual checkpoints"
    if 'capReachedAtActivity' in record:
        assert caps == record['capReachedAtActivity']
    return len(record['actions'])


def validate_runs():
    sources = resource_sources()
    count = activities = 0
    cap_modes = Counter()
    with (OUT / 'runs.jsonl').open(encoding='utf-8') as rows:
        for line in rows:
            if not line.strip():
                continue
            record = json.loads(line)
            activities += replay(record, sources)
            count += 1
            cap_modes[record['capMode']] += 1
    assert count > 0
    checked_growth = 0
    for total in range(0, 3201):
        value, remaining = 10, total
        while value < 100 and remaining >= 8 + (value - 10) // 2:
            remaining -= 8 + (value - 10) // 2
            value += 1
        assert value_for_total(total) == value
        checked_growth += 1
    assert total_for_value(100) == 2700
    result = dict(status='PASS', method='Independent complete action replay using source YAML, direct cumulative growth sum, pre-XP wage efficiency and integer quotient/remainder half-up rounding.',
                  runCount=count, activityCount=activities, capModes=dict(cap_modes), growthComparisons=checked_growth,
                  minimumTrainingAllocation=allocation_insight(),
                  limitations=['Numeric-only conditional schedule; no Unity Play or unlock provenance simulated.',
                               'Preserve projection is sensitivity arithmetic, not production XP overflow approval.',
                               'All actual actions checked; omitted alternative choices do not prove global optimum.'],
                  sourceSha256={name: hashlib.sha256((ROOT / name).read_bytes()).hexdigest()
                      for name in ('Assets/_UDT3/Data/System/LifeResources_Prototype.asset',
                                   'Assets/_UDT3/Data/System/ActivityPlanCatalog.asset',
                                   'Assets/_UDT3/Data/System/LifeCalendar.asset')})
    (OUT / 'independent-verification.json').write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
    print(json.dumps(result, ensure_ascii=False, indent=2))


def total_for_value(value):
    return sum(8 + (current - 10) // 2 for current in range(10, value))


THRESHOLDS = tuple((value, total_for_value(value)) for value in range(100, 9, -1))
CAP_THRESHOLD = total_for_value(100)


def value_for_total(total):
    # Direct cumulative table, independent of forecast closed-form/bisect.
    for value, threshold in THRESHOLDS:
        if total >= threshold:
            return value
    raise AssertionError('Negative total XP')


def rounded_wage(base, year_percent, efficiency_percent):
    whole, remainder = divmod(base * year_percent * efficiency_percent, 10000)
    return whole + (remainder >= 5000)


def solve_linear(matrix, rhs, rational=False):
    number = Fraction if rational else float
    rows = [[number(v) for v in row] + [number(b)] for row, b in zip(matrix, rhs)]
    n = len(rows)
    for column in range(n):
        pivot = max(range(column, n), key=lambda r: abs(rows[r][column]))
        if abs(rows[pivot][column]) < (Fraction(1, 10**15) if rational else 1e-9):
            return None
        rows[column], rows[pivot] = rows[pivot], rows[column]
        divider = rows[column][column]
        rows[column] = [v / divider for v in rows[column]]
        for r in range(n):
            if r != column:
                factor = rows[r][column]
                rows[r] = [v - factor * p for v, p in zip(rows[r], rows[column])]
    return [row[-1] for row in rows]


def allocation_insight(training_count=447):
    # Seven training count variables and minimum XP m. Each stat >= m.
    awards = [[0] * 7 for _ in range(9)]
    for activity, group in enumerate(GROUPS):
        for stat, amount in zip(group, (4, 2, 2)):
            awards[stat][activity] = amount
    constraints = []
    for stat in TRAINED:
        constraints.append((awards[stat] + [-1], 0))
    for activity in range(7):
        row = [0] * 8
        row[activity] = 1
        constraints.append((row, 0))
    best = None
    for active in combinations(range(len(constraints)), 7):
        matrix = [[1] * 7 + [0]] + [constraints[i][0] for i in active]
        rhs = [training_count] + [constraints[i][1] for i in active]
        solution = solve_linear(matrix, rhs)
        if solution is None or any(v < -1e-7 for v in solution[:7]):
            continue
        if any(sum(a * b for a, b in zip(row, solution)) < -1e-7 for row, _ in constraints):
            continue
        if best is None or solution[7] > best[0][7]:
            best = solution, matrix, rhs
    assert best is not None
    rational = solve_linear(best[1], best[2], rational=True)
    assert all(sum(Fraction(a) * b for a, b in zip(row, rational)) >= 0
               for row, _ in constraints)
    # All XP totals are even; nearest feasible integer allocations provide a witness.
    ranges = [range(max(0, int(x) - 3), int(x) + 5) for x in rational[:6]]
    integer_best = None
    for first in product(*ranges):
        final = training_count - sum(first)
        if final < 0:
            continue
        allocation = first + (final,)
        xp = [sum(a * count for a, count in zip(row, allocation)) for row in awards]
        objective = min(xp[s] for s in TRAINED)
        if integer_best is None or objective > integer_best[0]:
            integer_best = objective, allocation, xp
    optimum, counts, xp = integer_best
    # Exact dual certificate, independent of floating-point vertex enumeration:
    # 2*K + 2*A + 2*Craft + Empathy + 2*Prediction <= 8*N.
    # The coefficients sum to 9, so if all trainable stats have XP >= m,
    # then 9*m <= 8*N. Every training card satisfies the weighted bound.
    dual_weights = (0, 2, 2, 2, 0, 1, 0, 0, 2)
    per_action_weighted = [sum(dual_weights[s] * awards[s][a] for s in range(9))
                           for a in range(7)]
    assert max(per_action_weighted) == 8 and sum(dual_weights) == 9
    exact_upper = Fraction(8 * training_count, 9)
    assert exact_upper == rational[7]
    # Continuous LP vertex enumeration is exhaustive; an integer witness matching
    # the highest possible even objective proves the integer optimum too.
    even_bound = int(rational[7]) // 2 * 2
    return dict(trainingCount=training_count, trainedStats=list(TRAINED),
                continuousUpperBound=str(rational[7]),
                continuousAllocation=[str(v) for v in rational[:7]],
                integerWitnessCounts=list(counts), xp=xp,
                values=[value_for_total(v) for v in xp], minimumXp=optimum,
                integerEvenUpperBound=even_bound,
                integerOptimalityProven=optimum == even_bound,
                exactDualProof=dict(statWeights=list(dual_weights),
                                    perTrainingWeightedAwards=per_action_weighted,
                                    inequality='9 * minimumXp <= 8 * trainingCount'),
                caveat='All seven training cards already unlocked. 447 training/33 rest feasibility independently proved by prior T/R DP. Leadership excluded because no training awards it.')


if __name__ == '__main__':
    if '--allocation' in sys.argv:
        print(json.dumps(allocation_insight(), ensure_ascii=False, indent=2))
    else:
        validate_runs()
