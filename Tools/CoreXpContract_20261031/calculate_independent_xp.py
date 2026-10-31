"""Design-only arithmetic: old, unapproved core-XP amounts vs applied life ledgers.

No runtime replay, production authoring write, manuscript edit or Owner save read.
End-state additions are explicitly static allocation sensitivities; they do not
claim to predict changed gates, wages, activity choices or future resource use.
"""
from __future__ import annotations

from collections import Counter
from datetime import datetime, timezone
import hashlib
import json
from pathlib import Path
import re

import yaml

ROOT = Path('D:/unity/project/UDT3/UDT3')
REVIEW = Path('D:/unity/project/UDT3/Review/core_xp_contract_20261031')
MODELS = Path('D:/unity/project/UDT3/Review/energy_balance_apply_20261031/models.json')
V2 = Path('D:/unity/project/UDT3/Review/xp_reward_design_20261025/XP_보상_설계안_v2.txt')
INVENTORY = ROOT / 'Tools/CoreXpContract_20261031/branch-depth-inventory.json'
SCHEDULE = ROOT / 'Assets/_UDT3/Data/System/LifeCoreSchedule_Full18.asset'
CATALOG = ROOT / 'Assets/_UDT3/Data/CoreEvents/CoreEventCatalog_Full18.asset'
PROFILE = ROOT / 'Assets/_UDT3/Scripts/Runtime/ProgressionProfile.cs'
STAT_NAMES = {'STAT_STAMINA':'체력','STAT_KNOWLEDGE':'지식','STAT_AGILITY':'기민','STAT_CRAFT':'재주',
              'STAT_OBSERVATION':'관찰','STAT_EMPATHY':'공감','STAT_LEADERSHIP':'리더십','STAT_CREATIVITY':'창의','STAT_INTUITION':'예측'}


def sha(path): return hashlib.sha256(path.read_bytes()).hexdigest()
def uid(value): return str((value.get('value') if isinstance(value, dict) else value) or '')
def authoring(path):
    return yaml.safe_load('\n'.join(x for x in path.read_text(encoding='utf-8-sig').splitlines()
                                    if not x.startswith('%') and not x.startswith('--- !u!')))['MonoBehaviour']


def growth(value, progress, amount, base=6, step=5):
    remain, previous = progress + amount, value
    while value < 100:
        cost = base + (value - 10) // step
        if remain < cost: return {'value':value,'xp':remain,'gain':value-previous,'discarded':0}
        remain -= cost
        value += 1
    return {'value':100,'xp':0,'gain':100-previous,'discarded':remain}


def cumulative(stats):
    return sum(sum(6 + (v-10)//5 for v in range(10, row['value'])) + row['xp'] for row in stats)


def allocation_result(stats, total, focus=None):
    allocations = {row['statId']: 0 for row in stats}
    if focus: allocations[focus] = total
    else:
        # Integer-preserving even distribution, deterministic displayed stat order.
        for i, row in enumerate(stats): allocations[row['statId']] = total // len(stats) + (i < total % len(stats))
    assert sum(allocations.values()) == total
    after = {row['statId']: growth(row['value'],row['xp'],allocations[row['statId']]) for row in stats}
    crosses = [{'statId':row['statId'],'threshold':threshold} for row in stats for threshold in (16,20,28,30,40,42,48,54,56,60,64,80)
               if row['value'] < threshold <= after[row['statId']]['value']]
    return {'allocation':allocations,'after':after,'totalValueGain':sum(row['gain'] for row in after.values()),
            'discardedXp':sum(row['discarded'] for row in after.values()),'thresholdCrossings':crosses}


def main():
    model = json.loads(MODELS.read_bytes())
    inv = json.loads(INVENTORY.read_bytes())
    schedule, catalog = authoring(SCHEDULE), authoring(CATALOG)
    profile_text = PROFILE.read_text(encoding='utf-8-sig')
    assert re.search(r'Current\s*\{\s*get;\s*\}\s*=\s*new ProgressionProfile\("current_v17",\s*6,\s*5',profile_text)
    assert model['status'] == 'PASS' and model['growthProfile'] == 'current_v17'
    assert model['tutorialXp'] == 70 and model['xpToMaximum'] == sum(6+(v-10)//5 for v in range(10,100)) == 1305
    assert len(model['scenarios']) == 28
    source_before = {str(path):sha(path) for path in (MODELS,V2,INVENTORY,SCHEDULE,CATALOG,PROFILE)}
    current = {row['eventId']:row for row in inv['currentC01ToC04']}
    future = {row['eventId']:row for row in inv['C05ToC18']}
    meta_guids = {}
    for directory in ('Assets/_UDT3/Data/CoreEvents','Assets/_UDT3/Resources/CoreEvents'):
        for path in (ROOT/directory).rglob('*.asset.meta'):
            match = re.search(r'^guid: (\w+)$',path.read_text(encoding='utf-8-sig'),re.M)
            if match: meta_guids[match[1]]=path.with_suffix('')
    assert len(schedule['entries']) == len(catalog['coreEvents']) == 18
    assert {row['coreEvent']['guid'] for row in schedule['entries']} == {row['guid'] for row in catalog['coreEvents']}
    event_rows, checks = [], 0
    for entry in schedule['entries']:
        scheduled_path = meta_guids[entry['coreEvent']['guid']]
        scheduled = authoring(scheduled_path)
        event_id, year = uid(scheduled['eventId']), entry['year']
        record = current.get(event_id) or future[event_id]
        path = ROOT / record['source']['path']
        assert sha(path) == record['source']['sha256']
        actual = authoring(path)
        assert uid(actual['eventId']) == event_id
        gates = {uid(row['stage']) for row in actual['statGates']}
        if event_id in current:
            depths = {ending['actualEndingDepth'] for branch in record['branches'] for ending in branch['endings']}
            assert depths == {'NONE'} | gates
        else:
            depths = {'NONE'} | gates
            assert gates == {row['stage'] for row in record['statGates']}
        unit = 6 + (year-1)*2
        base, basic, deep = 3*unit, 4*unit, 5*unit
        event_rows.append({'eventId':event_id,'year':year,'sourcePath':str(path.relative_to(ROOT)),
                           'sourceSha256':sha(path),'depths':sorted(depths),
                           'v2Base':base,'v2Unit':unit,
                           'maxWithoutDeep':basic if 'BASIC' in depths else base,
                           'maxWithExistingDepths':deep if 'DEEP' in depths else basic if 'BASIC' in depths else base,
                           'endingPathsInspected':event_id in current,'liveCompletionProven':False,
                           'futureScope':record.get('scope')})
        checks += 3
    assert Counter(row['year'] for row in event_rows) == {1:4,2:4,3:4,4:4,5:2}
    years = []
    for year in range(1,6):
        rows = [row for row in event_rows if row['year']==year]
        years.append({'year':year,'coreCount':len(rows), 'minimumBase':sum(row['v2Base'] for row in rows),
                      'maximumWithoutDeep':sum(row['maxWithoutDeep'] for row in rows),
                      'maximumExistingDepths':sum(row['maxWithExistingDepths'] for row in rows),
                      'hypotheticalAllDeepRegardlessOfAvailability':sum(5*row['v2Unit'] for row in rows),
                      'hypotheticalAllCoreCombatUnits':sum(row['v2Unit'] for row in rows)})
    totals = {key:sum(row[key] for row in years) for key in ('coreCount','minimumBase','maximumWithoutDeep','maximumExistingDepths',
               'hypotheticalAllDeepRegardlessOfAvailability','hypotheticalAllCoreCombatUnits')}
    assert [years[0][key] for key in ('minimumBase','maximumWithoutDeep','maximumExistingDepths')] == [72,96,108]
    assert [totals[key] for key in ('coreCount','minimumBase','maximumWithoutDeep','maximumExistingDepths')] == [18,516,674,782]
    checks += 7

    route_rows, selected = [], []
    sensitivity_rows = []
    for scenario in model['scenarios']:
        awards = sum(grant['xp'] for row in scenario['rows'] for grant in row['grants'])
        assert awards == scenario['awardedXp']
        assert cumulative(scenario['initial']['stats']) == model['tutorialXp']
        assert cumulative(scenario['final']['stats']) - cumulative(scenario['initial']['stats']) == awards
        checks += 3
        full = model['tutorialXp'] + awards
        representative = scenario['birthdayOffset']>=0 and (int(scenario['preset'])!=6 or scenario['explorationXp']==12)
        row = {'scenarioId':scenario['id'],'preset':scenario['preset'],'birthdayEnabled':scenario['birthdayOffset']>=0,
               'explorationXpAssumption':scenario['explorationXp'],'representative':representative,
               'tutorialXp':70,'modeled88ActivityXp':awards,'fullYear96ActivityXp':full,
               'coreAdditionComparisons':[{'coreXp':amount,'ratioToLifeXpPercent':round(100*amount/full,6),
                                           'shareOfHypotheticalCombinedPercent':round(100*amount/(full+amount),6),
                                           'accountingCombinedXpOnly':full+amount} for amount in (72,96,108)]}
        route_rows.append(row)
        if representative:
            selected.append(row)
            for amount in (72,96,108):
                concentrated = {stat['statId']:allocation_result(scenario['final']['stats'],amount,stat['statId'])
                                for stat in scenario['final']['stats']}
                balanced = allocation_result(scenario['final']['stats'],amount)
                sensitivity_rows.append({'scenarioId':scenario['id'],'coreXp':amount,
                                          'mode':'Frozen end-state allocation sensitivity, no timeline replay',
                                          'concentratedByRecipient':concentrated,'evenNineStats':balanced})
    assert len(selected)==12 and sum(len(s['plans']) for s in model['scenarios'] if any(r['scenarioId']==s['id'] for r in selected))==264
    fresh = [{'statId':stat_id,'value':10,'xp':0} for stat_id in STAT_NAMES]
    fresh_sensitivity = [{'xp':amount,'concentrated':allocation_result(fresh,amount,'STAT_CRAFT'),
                          'evenNineStats':allocation_result(fresh,amount)} for amount in (72,96,108)]
    ratio_range = [{'coreXp':amount, 'minimumLifeRatioPercent':min(r['coreAdditionComparisons'][i]['ratioToLifeXpPercent'] for r in selected),
                    'maximumLifeRatioPercent':max(r['coreAdditionComparisons'][i]['ratioToLifeXpPercent'] for r in selected)}
                   for i,amount in enumerate((72,96,108))]
    limitations = [
        'Every core XP amount remains an old, unapproved design candidate; nothing was awarded or implemented.',
        'Existing separate post-C01 demo combat retains approved XP0/Gold0. The old +6 contradicts this lock and is counterfactual only.',
        '72/96/108 are first-year conditional totals if all four cores complete at the stated available endings; not observed user frequencies.',
        'C01-C04 ending paths were statically inspected, not live-completed here. C05-C18 ceilings use authored gate presence; no completion-path or joint-run reachability proof is claimed.',
        'No C19/C20, absent deep branch, invented core combat, birthday or held seasonal reward is included.',
        'Ratios use actual tutorial70 + actual88 modeled-slot awards. Equal treatment of 12 policy examples is not a player-population estimate.',
        'Sensitivity adds XP to frozen year-end stat states only. It does not rerun changed gates, wages, purchases, available activities or fatigue routes.',
        'Additional stat XP does not directly change the fatigue-only planning energy tiers100/80/50/20; changed choices can indirectly change future fatigue.',
        'One-stat and even-nine allocation are artificial bounding examples. Neither is an approved destination mapping; integer remainders are preserved.',
        'The actual role-related three-stat base reward mapping, depth bonus recipient and completion transaction remain undecided.',
        '1305XP max threshold and Discard overflow are preserved; excess XP is not reassigned to another stat.'
    ]
    result = {'status':'DESIGN_ARITHMETIC_VERIFIED_NOT_APPLIED','createdUtc':datetime.now(timezone.utc).isoformat(),
              'sourceHashes':source_before,'growthProfile':{'id':'current_v17','start':10,'cap':100,'baseCost':6,'stepSize':5,'xpToMaximum':1305},
              'assertions':checks,'actual18CoreYearCounts':[row['coreCount'] for row in years],
              'eventBudgets':event_rows,'yearBudgets':years,'full18Totals':totals,
              'combatPolicy':{'currentSeparateDemoCombatXp':0,'currentSeparateDemoCombatGold':0,
                              'ownerLockNotionPage':'3f85072731a781ac821ff466427e5d76',
                              'oldV2FirstYearCombat6':'Conflicts with approved separate demo fight; unapproved counterfactual only',
                              'firstYearCounterfactual6Totals':[78,102,114],
                              'firstYearAllFourDeepPlus6':{'xp':126,'attainable':False,'reason':'C03/C04 have no deep ending and demo fight XP0 is locked'}},
              'representativeSelection':'birthday on; exploration policy12XP; other policy examples once each',
              'representativeLifeXpRange':[min(r['fullYear96ActivityXp'] for r in selected),max(r['fullYear96ActivityXp'] for r in selected)],
              'coreToLifeRatioRange':ratio_range,'routes':route_rows,'freshValue10Sensitivities':fresh_sensitivity,
              'yearEndAllocationSensitivities':sensitivity_rows,'limitations':limitations,
              'productionChanged':False,'manuscriptChanged':False,'ownerSaveRead':False,'engineReplayPerformed':False}
    assert all(sha(Path(path))==original for path,original in source_before.items())
    REVIEW.mkdir(parents=True,exist_ok=True)
    (REVIEW/'independent_xp_calculations.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
    lines=['코어 XP 독립 계산 — 실제 지급 미반영','',
           'v2 미승인 수치를 적용할 경우의 조건부 총량을 계산했습니다. 실제 플레이 재실행이 아닙니다.',
           '데모 첫 전투는 기존 승인 XP0 / Gold0을 보존합니다. 이전 +6 제안은 본 계산에 합산하지 않습니다.','',
           '연차 | 실제 코어 수 | 전부 기본 | 존재하는 1차까지 상한 | 존재하는 심화까지 구조상 상한']
    for row in years: lines.append(f"{row['year']} | {row['coreCount']} | {row['minimumBase']} | {row['maximumWithoutDeep']} | {row['maximumExistingDepths']}")
    lines += [f"합계 | 18 | {totals['minimumBase']} | {totals['maximumWithoutDeep']} | {totals['maximumExistingDepths']}",'',
              '첫해 C01/C02 심화30씩, C03/C04 1차24씩이므로 실제 분기 상한은108XP입니다.',
              '18개 전체 782XP는 각 사건 최고 깊이의 합입니다. 한 회차에서 전부 달성 가능한지는 별도 검증해야 합니다.',
              '20개 사건 가정이나 존재하지 않는 심화는 제외했습니다.','','첫해 생활 XP 비교: 온보딩70 + 나머지88개 활동. 생일 포함 대표12정책/264계획 기준.',
              f"생활 XP 범위 {result['representativeLifeXpRange'][0]}~{result['representativeLifeXpRange'][1]}XP."]
    for row in ratio_range: lines.append(f"코어 {row['coreXp']}XP 추가는 생활 XP 대비 {row['minimumLifeRatioPercent']:.2f}~{row['maximumLifeRatioPercent']:.2f}%.")
    lines += ['', '72/96/108XP의 새 능력10에서 민감도(획득 XP를 마지막에만 가산한 산술):']
    for row in fresh_sensitivity:
        focus=row['concentrated']['after']['STAT_CRAFT']; balanced=row['evenNineStats']['after']
        lines.append(f"{row['xp']}XP 한 능력 집중: 10→{focus['value']} / 잔여XP{focus['xp']}; 9능력 균등: "+
                     ', '.join(f"{STAT_NAMES[sid]} {v['value']}({v['xp']}XP)" for sid,v in balanced.items()))
    lines += ['', '실제 첫해 종료 능력 상태별 같은 민감도도 JSON에 함께 저장했습니다.',
              'XP가 늘면 능력치·여유·임금 효율·능력 게이트에 영향을 줄 수 있지만, 기력100/80/50/20은 피로로 결정됩니다.',
              '따라서 이번 끝가산 계산으로 이후 활동·임금·피로·해금을 실제 재생했다고 해석하면 안 됩니다.','',
              '배분 미정: 기본 보상 역할관련3능력 분배, 능력 종료 추가분의 수령 능력, 실제 지급 거래/중복방지 계약.',
              '현재 생산/원고/Owner 저장 변경 없음. 입력 SHA 및 세부 검산은 JSON 참조.']
    (REVIEW/'independent_xp_calculations.txt').write_text('\n'.join(lines)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'status':result['status'],'checks':checks,'yearTotals':years,'full18':totals,
                      'lifeRange':result['representativeLifeXpRange'],'ratios':ratio_range},ensure_ascii=True))


if __name__=='__main__': main()
