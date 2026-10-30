"""Read production definitions; write design evidence only in this Review directory.

This is a resource-feasible model, not a full-game playthrough. Access gates,
quests, books, onboarding, absence, and other gold expenses are NOT simulated.
No Assets, settings, executables, or player saves are written.
"""
from pathlib import Path
from itertools import product
from collections import Counter
import csv
import hashlib
import json
import re

ROOT = Path('D:/unity/project/UDT3/UDT3')
OUT = Path(__file__).resolve().parent
CURRICULUM = ROOT / 'Assets/_UDT3/Resources/Growth/ProgressionCurriculumV17.json'
RESOURCE = ROOT / 'Assets/_UDT3/Data/System/LifeResources_Prototype.asset'
PROFILE = ROOT / 'Assets/_UDT3/Scripts/Runtime/ProgressionProfile.cs'
CALENDAR = Path('C:/Users/미디어사역자/Downloads/FF/udt_seed_calendar_resolver_v03.html')
definitions = json.loads(CURRICULUM.read_text(encoding='utf-8-sig'))['rows']
rows = {r['activityId']: r for r in definitions}
STAT_NAMES = dict(STAT_STAMINA='체력', STAT_AGILITY='기민', STAT_CRAFT='재주',
                  STAT_KNOWLEDGE='지식', STAT_OBSERVATION='관찰', STAT_INTUITION='예측',
                  STAT_EMPATHY='공감', STAT_LEADERSHIP='리더십', STAT_CREATIVITY='창의')
STATS = list(STAT_NAMES)
text = RESOURCE.read_text(encoding='utf-8-sig')
assert 'fatigueEnergyPenalties: [20, 50, 80]' in text
assert '"current_v17", 6, 5' in PROFILE.read_text(encoding='utf-8-sig')
wages = {m.group(1): (int(m.group(2)), int(m.group(3))) for m in re.finditer(
    r'- npcId:\s*\n\s+value: (\S+)\s*\n\s+baseWage: (\d+)\s*\n\s+fatigueDelta: (\d+)', text)}
resource_cards = {m.group(1): m.group(2) for m in re.finditer(
    r'- activityId:\s*\n\s+value: (\S+)\s*\n\s+ownerNpcId:\s*\n\s+value: (NPC_\S+)', text)}
T = sorted(k for k in rows if k.startswith('ACT_TRAIN_'))
W = sorted(k for k in rows if k.startswith('ACT_WORK_'))
L = sorted(k for k in rows if k.startswith('ACT_LEARN_'))
assert (len(T), len(W), len(L)) == (7, 8, 12)
assert all(sum(g['xp'] for g in rows[k]['current']) == n for ids, n in [(T, 16), (W, 14), (L, 40)] for k in ids)


def cost(value):
    assert 10 <= value < 100
    return 6 + (value - 10) // 5


def cumulative(value):
    return sum(cost(v) for v in range(10, value))


def evaluate(total):
    value, remainder = 10, total
    while value < 100 and remainder >= cost(value):
        remainder -= cost(value)
        value += 1
    return {'value': value, 'progress': remainder if value < 100 else 0,
            'discarded': remainder if value == 100 else 0}


def budget(fatigue):
    return 100 if fatigue < 30 else 80 if fatigue < 60 else 50 if fatigue < 80 else 20


def training_optimum():
    patterns = list(product('TR', repeat=4))
    scores, parents, prefix = {0: 0}, [], []
    for h in range(120):
        after, links = {}, {}
        for f, n in sorted(scores.items()):
            for p in patterns:
                count = p.count('T')
                if count * 18 > budget(f):
                    continue
                end = f
                for a in p:
                    end = min(100, end + 4) if a == 'T' else max(0, end - 50)
                total = n + count
                if total > after.get(end, -1):
                    after[end] = total
                    links[end] = (f, ''.join(p))
        scores = after
        parents.append(links)
        prefix.append(max(scores.values()))
    end = min(f for f, n in scores.items() if n == max(scores.values()))
    plans = []
    for h in range(119, -1, -1):
        before, p = parents[h][end]
        plans.append(p)
        end = before
    plans.reverse()
    f, count, replay = 0, 0, []
    for h, p in enumerate(plans):
        start = f
        assert 18 * p.count('T') <= budget(f)
        for a in p:
            f = min(100, f + 4) if a == 'T' else max(0, f - 50)
        count += p.count('T')
        replay.append(dict(half=h + 1, plan=p, beforeFatigue=start, energyBudget=budget(start),
                           afterFatigue=f, cumulativeTraining=count))
    assert count == prefix[-1]
    needed = (cumulative(100) + 7) // 8
    return dict(method='Exhaustive DP over 16 ordered T/R plans and 120 half-months; witness replayed.',
                maxTraining=count, rests=480-count, thresholdTrainingForPrimary100=needed,
                earliestHalfMonthPrimary100=next(i+1 for i, n in enumerate(prefix) if n >= needed),
                annualPrefixMax=[prefix[i] for i in (23,47,71,95,119)],
                prefixMax=prefix, schedule=replay)


def resources(card):
    if card == 'REST':
        return 0, -50, 0
    if card == 'VISIT':
        return 10, 2, 0
    if card in T:
        return 18, 4, 0
    if card in L:
        return 24, 6, -60
    if card in W:
        base, fatigue = wages[resource_cards[card]]
        return 23, fatigue, base
    raise ValueError(card)


def simulate(name, pattern, focus=False, reserve_visits=0):
    totals = Counter({s: 0 for s in STATS})
    counts, trace, annual = Counter(), [], []
    gold, fatigue, train_cursor, work_cursor, learn_cursor = 0, 0, 0, 0, 0
    gross = 0
    for h in range(120):
        if h < reserve_visits:
            plan = ['VISIT'] * 4  # explicit opportunity-cost sensitivity, not fake unlock evidence
        elif pattern == 'train':
            n = 4 if fatigue < 30 else 3
            plan = [T[(train_cursor+i) % len(T)] for i in range(n)] + ['REST']*(4-n)
            train_cursor += n
        else:
            work = ['ACT_WORK_BLACKSMITH_COLD_HORSESHOE_SORT']*2 if focus else [W[(work_cursor+i) % len(W)] for i in range(2)]
            work_cursor += 2
            learning = pattern == 'learn' and gold >= 60
            if learning:
                growth = 'ACT_LEARN_BLACKSMITH_FORGE_RING' if focus else L[learn_cursor % len(L)]
                learn_cursor += 1
            else:
                growth = 'ACT_TRAIN_SELF_CRAFT_BASIC' if focus else T[train_cursor % len(T)]
                train_cursor += 1
            plan = work + [growth] + ['REST' if fatigue >= 30 else 'VISIT']
        initial_gold, initial_fatigue = gold, fatigue
        assert sum(resources(c)[0] for c in plan) <= budget(fatigue)
        assert sum(max(0, -resources(c)[2]) for c in plan) <= initial_gold
        energy = budget(fatigue)
        paid = 0
        for card in plan:
            ec, fd, gd = resources(card)
            assert ec <= energy
            if card in W:
                stat = rows[card]['primaryStatId']
                stat_value = evaluate(totals[stat])['value']
                efficiency = 100 + 5 * sum(stat_value >= m for m in (20,40,60,80))
                year_percent = [100,108,116,124,132][h // 24]
                gd = (gd * year_percent * efficiency + 5000) // 10000
            gold += gd
            assert gold >= 0
            energy -= ec
            fatigue = max(0, min(100, fatigue + fd))
            mode = 'T' if card in T else 'W' if card in W else 'L' if card in L else card
            counts[mode] += 1
            for grant in rows.get(card, {}).get('current', []):
                totals[grant['statId']] += grant['xp']
                gross += grant['xp']
                paid += grant['xp']
        assert energy >= 0
        trace.append(dict(half=h+1, plan=plan, startGold=initial_gold, endGold=gold,
                          startFatigue=initial_fatigue, endFatigue=fatigue,
                          energyBudget=budget(initial_fatigue), usedEnergy=budget(initial_fatigue)-energy,
                          grossXp=paid))
        if (h+1) % 24 == 0:
            discarded = sum(evaluate(v)['discarded'] for v in totals.values())
            annual.append(dict(year=(h+1)//24, grossXp=gross, discardedXp=discarded,
                               effectiveXp=gross-discarded, gold=gold, counts=dict(counts),
                               stats={STAT_NAMES[s]: evaluate(totals[s])['value'] for s in STATS}))
    assert sum(counts.values()) == 480
    return dict(name=name, allRelevantActivitiesUnlocked=True, questBookAndStoryGoldExcluded=True,
                eventXpExcluded=True, initialVisitOnlyHalves=reserve_visits, counts=dict(counts),
                grossXp=gross, effectiveXp=annual[-1]['effectiveXp'],
                discardedXp=annual[-1]['discardedXp'], endGold=gold, endFatigue=fatigue,
                stats=annual[-1]['stats'], rawStatXp=dict(totals), annual=annual, trace=trace)


def event_budget():
    years=[]
    for y, u in enumerate((6,8,10,12,14), 1):
        years.append(dict(year=y, unit=u, base=3*u, first=u, second=u, resolution=u,
                          normalCore=4*u, maxCore=6*u, fourCoreNormal=16*u,
                          fourCoreMax=24*u, seasonal=4*u, festival=u))
    assert sum(r['fourCoreNormal'] for r in years) == 800
    assert sum(r['fourCoreMax'] for r in years) == 1200
    expected_core = sum(4*(4*r['unit'] + .60*r['unit'] + .25*r['unit']) for r in years)
    assert expected_core == 970
    return dict(years=years,
                assumptions=dict(coreCount=20, annualCoreCount=4, seasonalCount=20, festivalCount=5,
                                 returnCount=[6,8], calendarCombatCount=[6,10],
                                 allEventsAfterLifeSlots=True, allResolutionComponentsEarned=True,
                                 primaryRateSensitivity=.60, deepUnconditionalRateSensitivity=.25,
                                 ratesAreMeasuredPlayerProbabilities=False),
                coreNormal=800, coreMax=1200, coreRateSensitivity=970,
                seasonal=200, festival=50, birthday=0,
                returns=[36,48], calendarCombat=[72,120],
                allEventsNormal=[1158,1218], allEventsMax=[1558,1618],
                allEventsRateSensitivity=[1328,1388], seedCountXpDifference=60,
                full18Note='Actual runtime has 18 cores, not these proposed 20. Do not inject phantom C19/C20 XP.',
                demo=dict(c01Base=18, c01First=6, c01Second=6, finalBattleResolution=6,
                          c01NormalTotal=24, c01MaximumTotal=36,
                          c01BasicOnlyMaximum=30, noDuplicateStandaloneBattleReward=True))


def verify():
    for value in range(10, 101):
        n=value-10; q,r=divmod(n,5)
        assert cumulative(value) == 6*n + 5*q*(q-1)//2 + q*r
        assert evaluate(cumulative(value))['value'] == value
        if value > 10:
            assert evaluate(cumulative(value)-1)['value'] == value-1
    for xp in range(11746):
        result=evaluate(xp)
        assert cumulative(result['value']) + result['progress'] + result['discarded'] == xp
    assert [budget(f) for f in (0,29,30,59,60,79,80,100)] == [100,100,80,80,50,50,20,20]
    assert cumulative(100) == 1305


def save_csv(path, records):
    with path.open('w', newline='', encoding='utf-8-sig') as f:
        writer=csv.DictWriter(f, fieldnames=list(records[0]))
        writer.writeheader(); writer.writerows(records)


if __name__ == '__main__':
    verify()
    dp=training_optimum()
    scenarios=[simulate('수련7종 순환', 'train'), simulate('일·수련·관계 혼합', 'work'),
               simulate('일·수업·관계 혼합', 'learn'), simulate('재주 집중', 'learn', True),
               simulate('혼합·첫12슬롯 방문가정', 'learn', reserve_visits=3)]
    eb=event_budget()
    # Distribution stress test: all 20 hypothetical cores repeat the same three-stat
    # role, both checks use its main stat, resolution rewards its two support stats.
    # Base U/U/U; first U; second U; resolution U/2 + U/2 => 3U/1.5U/1.5U.
    focused_core_xp=[600,300,300]
    assert sum(focused_core_xp) == eb['coreMax']
    core_distribution=dict(method='Proposed split, hypothetical identical-role 20-core maximum; not authored current routes.',
                           statXp=focused_core_xp, values=[evaluate(x)['value'] for x in focused_core_xp],
                           singleStatMaximum=600, minimumRemainingMainXpTo100=1305-600,
                           additionalTrainingSessionsIfOnlyMain8Counts=(1305-600+7)//8)
    evidence=dict(date='2026-10-25', status='ARITHMETIC_MODEL_PASS_NOT_UNITY_PLAYTEST',
                  productionChanges=False,
                  assumptions=['120 halves x 4 life slots plus events; all 480 slots retained.',
                               'New fatigue budgets 100/80/50/20; rest -50; no XP fatigue multiplier.',
                               'Current profile only; legacy save growth is excluded.',
                               'Simulation grants use production current vectors and wages.',
                               'Access/absence/onboarding/quests/other spending not modeled.',
                               'Added event XP is NOT fed back into wages or activity choices.',
                               'Gross XP is not equivalent to effective XP when a stat caps.'],
                  curve=[dict(value=v, totalXp=cumulative(v)) for v in (10,15,16,20,25,28,30,40,50,60,70,80,90,100)],
                  trainingOptimum=dp, scenarios=scenarios, proposedEvents=eb,
                  coreDistributionStress=core_distribution,
                  sourceHashes={str(p): hashlib.sha256(p.read_bytes()).hexdigest() for p in (CURRICULUM,RESOURCE,PROFILE,CALENDAR)})
    (OUT/'calculations.json').write_text(json.dumps(evidence,ensure_ascii=False,indent=2),encoding='utf-8')
    save_csv(OUT/'연차별_코어_XP_제안.csv', eb['years'])
    save_csv(OUT/'성장곡선.csv', evidence['curve'])
    save_csv(OUT/'현재_생활_XP_42개.csv', [dict(activityId=r['activityId'],primaryStat=r['primaryStatId'],
             totalXp=sum(g['xp'] for g in r['current']),
             **{STAT_NAMES[s]:sum(g['xp'] for g in r['current'] if g['statId']==s) for s in STATS}) for r in definitions])
    summary=[]
    for s in scenarios:
        summary.append({k:s[k] for k in ('name','grossXp','effectiveXp','discardedXp','endGold','endFatigue')} | s['stats'])
    save_csv(OUT/'생활_모형_비교.csv', summary)
    print(json.dumps(dict(status=evidence['status'], dp={k:v for k,v in dp.items() if k not in ('prefixMax','schedule')},
                          scenarios=[{k:v for k,v in s.items() if k not in ('trace','annual','rawStatXp')} for s in scenarios],
                          proposedEvents=eb),ensure_ascii=False,indent=2))
