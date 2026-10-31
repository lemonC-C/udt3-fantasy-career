"""Verify real API probe exports without executing Unity or applying candidate XP.

Current elapsed-clock awards were actually settled by the owned engine probe.
A0/A1/B/C below are independent retrospective calculations, never paid outcomes.
Synthetic quote0/12/24 cases intentionally bypass the host's normal quote source.
"""
from __future__ import annotations

from collections import Counter
from datetime import datetime, timezone
from fractions import Fraction as F
import hashlib
import importlib.util
import json
from pathlib import Path
import re
import sys

sys.dont_write_bytecode=True
ROOT=Path('D:/unity/project/UDT3/UDT3')
REVIEW=Path('D:/unity/project/UDT3/Review/exploration_xp_contract_20261031')
PROBE=REVIEW/'actual-api-probe.json'
CALCULATOR=ROOT/'Tools/ExplorationXpContract_20261031/independent_calculate.py'
SPEC=importlib.util.spec_from_file_location('independent_exploration_candidate',CALCULATOR)
CALC=importlib.util.module_from_spec(SPEC);SPEC.loader.exec_module(CALC)
CHECKS=0;FAILURES=[]


def check(condition,message):
    global CHECKS
    CHECKS+=1
    if not condition:FAILURES.append(message)


def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def rational(value):return F(str(value))
def same(left,right):return abs(float(left)-float(right))<=1e-6
def xp(hours,total):return max(0,min(24,CALC.floor(24*hours/total+F(1,10**9))))


def main():
    report=json.loads(PROBE.read_bytes());source=CALC.SOURCE
    manifest_path=REVIEW/'source_manifest_before.json'
    paths=[PROBE,CALCULATOR,ROOT/'Tools/ExplorationXpContract_20261031/ExplorationCurrentAudit.cs',
           ROOT/'Tools/ExplorationXpContract_20261031/ExplorationCurrentAudit.PolicyProbes.cs',
           ROOT/'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.TrustQuests.cs',
           ROOT/'Assets/_UDT3/Scripts/Runtime/ExplorationSlotSession.cs',
           ROOT/'Assets/_UDT3/Scripts/State/ExplorationProgressState.cs',
           ROOT/'Assets/_UDT3/Scripts/State/ExplorationXpOutcomeState.cs',manifest_path]
    hashes={str(path):sha(path) for path in paths}
    check(report['status']=='PASS' and not report.get('failure'),'Actual engine domain probe completed')
    for field in ('productionChanged','ownerSaveAccess','physicalUiInputExecuted','hostCombatUnlockModeled'):
        check(report.get(field) is False,'Probe scope explicitly preserves '+field)
    check(len(report['routes'])==22,'Exactly twenty-two actual route fixtures')
    check(len({row['name'] for row in report['routes']})==22,'Actual route identities unique')
    main_keys={(row['initialStat'],row['totalHours'],row['name'].split('-')[0]) for row in report['routes'] if row['name'].startswith(('patrol-','frontier-'))}
    check(main_keys=={(value,hours,kind) for value in (10,25,50,100) for hours in (72,96) for kind in ('patrol','frontier')},
          'Actual four profiles/two durations/two routes cover sixteen cases')
    rows=[];totals=Counter();capacity_differences=0
    for row in report['routes']:
        label=row['name'];hours=F(row['totalHours']);s=row['execSum'];m=row['moved'];u=row['uniqueMoves']
        check(s==3*row['initialStat'] and 30<=s<=300,label+' synthetic equal-profile execution sum')
        tiles=F(510+3*s,10);tile_hours=24/tiles;capacity=CALC.floor(hours*tiles/24)
        walk=m*tile_hours
        rest=rational(row['restHours']);escape=rational(row['escapeHours']);combat=rational(row['combatHours'])
        move_padding=rational(row['movementPaddingHours']);rest_padding=rational(row['restPaddingHours']);elapsed=rational(row['elapsed'])
        check(same(row['tilesPerDay'],tiles),label+' exact frozen manual speed')
        check(row['movementCapacity']==capacity and 0<=u<=m<=capacity,label+' exact whole-step capacity and movement bounds')
        check(same(row['walkingHours'],walk),label+' actual successful steps times frozen step-hours')
        check(same(rest,F(6*row['camps'])),label+' complete camp count times six hours')
        if label.startswith('faint-wrong-axis'):
            check(escape==0 and same(combat,row['encounters']),label+' actual direct battle entry without escape attempts')
            check(row['lastOutcome']=='Faint' and elapsed<hours,label+' actual early Faint endpoint')
        else:check(same(escape,F(row['encounters'],4)),label+' actual one pre-combat escape attempt per encounter')
        check(combat>=0 and same(combat,round(float(combat))) and combat<=row['encounters'],label+' actual failed-escape battle entry hours')
        check(0<=elapsed<=hours and min(walk,rest,escape,combat,move_padding,rest_padding)>=0,label+' time buckets nonnegative and bounded')
        check(same(walk+rest+escape+combat+move_padding+rest_padding,elapsed),label+' exact total time bucket conservation')
        check(move_padding<tile_hours+F(1,10**6) and rest_padding<6,label+' source terminal padding bounds')
        check(not (move_padding>F(1,10**6) and rest_padding>F(1,10**6)),label+' only one terminal padding cause')
        current=xp(elapsed,hours);a0=xp(walk,hours);a1=min(24,24*m//capacity)
        b0=xp(walk+escape+combat,hours)
        b1=max(0,min(24,CALC.floor(24*(F(m)+(escape+combat)/tile_hours)/capacity)))
        c1=max(0,min(24,CALC.floor(24*(F(u)+F(m-u,2))/capacity)))
        naive=xp(elapsed-F(6*row['camps']),hours)
        check(row['currentXp']==current,label+' actual current elapsed-clock state award')
        check(row['settledXp']==current,label+' actual paid reward equals current state quote')
        check(row['exactMovementXp']==a0,label+' independently recomputed exact walking candidate')
        check(row['normalizedMovementXp']==a1,label+' independently recomputed normalized A1 candidate')
        check(row['activeXp']==b0,label+' independently recomputed probe exact-active candidate')
        check(0<=a1-a0<=1 and a1<=b1<=24,label+' normalized floor/active ordering')
        capacity_differences+=a1!=a0
        for field in ('valid','roundTrip','lifeRestored'):check(row[field] is True,label+' reported actual engine '+field)
        vector=CALC.scaled(current)
        growth=CALC.growth_at_equal_profile(row['initialStat'],vector)
        check(row['discardedXp']==growth['discardedXp'],label+' independent current_v17 cap discard')
        if label.startswith('patrol-'):check(u==1,label+' actual two-cell loop has one new cell')
        if label.startswith('late-camp-padding'):
            check(row['camps']==0 and rest_padding>0 and naive> b0,label+' actual sub-six-hour padding is not a completed camp')
        if label.startswith('early-return'):
            check(40<=m<=48 and elapsed<hours and move_padding==rest_padding==0,label+' actual village-boundary partial return without a time fill')
        entry={'name':label,'syntheticInitialStat':row['initialStat'],'hours':int(hours),'executionSum':s,'capacity':capacity,
               'moved':m,'newCellsExcludingSpawn':u,'actualMaterials':row['materials'],'actualCurrentPaidXp':current,
               'actualDiscardedXp':row['discardedXp'],'actualRetainedXp':growth['retainedXp'],
               'time':{'walking':float(walk),'completeCamping':float(rest),'escape':float(escape),'battleEntry':float(combat),
                       'movePadding':float(move_padding),'campPadding':float(rest_padding),'elapsed':float(elapsed)},
               'candidateCalculationOnly':{'A0_exact_walk':a0,'A1_normalized_walk':a1,'B0_exact_active_from_probe':b0,
                                            'B1_normalized_active':b1,'C1_new_full_revisit_half':c1,
                                            'naive_elapsed_minus_6camp_REJECTED':naive},
               'A1VectorIfLaterApproved':CALC.scaled(a1),'candidateAlreadyPaid':False}
        rows.append(entry)
        totals.update({'currentPaidRawXp':current,'currentRetainedXp':growth['retainedXp'],'A1CalculationRawXp':a1,
                       'A0CalculationRawXp':a0,'B0CalculationRawXp':b0,'B1CalculationRawXp':b1,'C1CalculationRawXp':c1})

    camp_rows=[]
    check(len(report['camping'])==2,'Two real stationary72/96 camp fixtures')
    for row in report['camping']:
        hours=row['totalHours'];label='camp'+str(hours)
        check(hours in (72,96) and row['camps']==hours//6,label+' complete six-hour camp clock')
        check(row['movedTiles']==row['encounters']==row['collectedQuantity']==0,label+' actual no movement/encounter/material')
        check(row['finalXp']==row['settledXp']==24,label+' actual current stationary24 XP paid')
        check(row['initialMarginFull'] and row['firstCampWhileFullAccepted'] and row['domainStateValid'] and row['settled'],label+' actual full-composure camp accepted')
        check(row['fatigueAfterSettlement']==12 and row['energyAfterSettlement']==62,label+' actual cost38 and fatigue12')
        for step in row['steps']:
            check(same(step['elapsedHours'],6*step['count']) and step['xp']==24*6*step['count']//hours,label+' actual six-hour step XP')
            check(step['movedTiles']==step['encounters']==0,label+' no hidden movement')
        camp_rows.append({'hours':hours,'actualCurrentPaidXp':24,'A1CalculationOnly':0,'B1CalculationOnly':0,'C1CalculationOnly':0})

    quotes=report['settlementCrosschecks'];check(len(quotes)==3,'Three bounded synthetic quote fixtures')
    check({row['quotedXp'] for row in quotes}=={0,12,24},'Explicit synthetic0/12/24 quotes')
    for row in quotes:
        label='synthetic quote'+str(row['quotedXp'])
        check(row['stateDerivedXp']==24 and row['paidXp']==row['quotedXp'],label+' generic API pays the supplied bounded quote')
        for field in ('actualApiQuoteAccepted','settled','serialized','deserialized','upgraded','lifeRestored'):
            check(row[field] is True,label+' reported '+field)
        check('Synthetic mismatched numeric quote' in row['scope'] and 'not the production UI path' in row['scope'],label+' explicit non-UI scope')
    host=paths[4].read_text(encoding='utf-8-sig')
    check(re.search(r'TryResolveExplorationSlot\(state\.SlotIndex,\s*state\.AwardedXp,',host) is not None,
          'Normal host supplies the actual exploration state award, not an arbitrary quote')
    check(len(report['resources'])==11,'Eleven actual resource-policy fixtures')
    for row in report['resources']:
        fatigue=row['initialFatigue'];energy=BASE_BUDGET=CALC.BASE.energy_budget(fatigue,source['policy']);label=row['name']
        check(row['initialBudget']==energy,label+' actual initial fatigue budget')
        for index,activity_id in enumerate(row['activities']):
            resource=source['activities'][activity_id]['resource'];energy-=resource['energyCost']
            fatigue=max(0,min(100,fatigue+resource['fatigueDelta']))
            check(row['energyAfterEach'][index]==energy and row['fatigueAfterEach'][index]==fatigue,label+' resource step'+str(index))
        check(row['finalFatigue']==fatigue and row['finalEnergy']==energy,label+' final resource endpoint')
        check(row['nextPlanEnergy']==CALC.BASE.energy_budget(fatigue,source['policy']),label+' next fatigue budget')
    manifest=json.loads(manifest_path.read_bytes())
    source_inventory=[]
    for row in manifest['files']:
        check(row['path'].startswith('Assets/_UDT3/') and '..' not in Path(row['path']).parts,'Read-only manifest source scope')
        current_hash=sha(ROOT/row['path'])
        check(current_hash==row['sha256'],'Production remained unchanged: '+row['path'])
        source_inventory.append({'path':row['path'],'sha256':current_hash})
    for path,h in hashes.items():check(sha(Path(path))==h,'Input unchanged while verifying '+path)
    actual_comparisons=[]
    for value in (10,25,50,100):
        for hours in (72,96):
            patrol=next(r for r in rows if r['name']==f'patrol-{value}-{hours}')
            frontier=next(r for r in rows if r['name']==f'frontier-{value}-{hours}')
            actual_comparisons.append({'initialStat':value,'hours':hours,'patrolCurrentPaid':patrol['actualCurrentPaidXp'],
                                      'frontierCurrentPaid':frontier['actualCurrentPaidXp'],
                                      'patrolA1Calculation':patrol['candidateCalculationOnly']['A1_normalized_walk'],
                                      'frontierA1Calculation':frontier['candidateCalculationOnly']['A1_normalized_walk'],
                                      'patrolC1Calculation':patrol['candidateCalculationOnly']['C1_new_full_revisit_half'],
                                      'frontierC1Calculation':frontier['candidateCalculationOnly']['C1_new_full_revisit_half'],
                                      'patrolMaterialsObserved':patrol['actualMaterials'],'frontierMaterialsObserved':frontier['actualMaterials']})
    result={'status':'PASS' if not FAILURES else 'FAIL','createdUtc':datetime.now(timezone.utc).isoformat(),'assertions':CHECKS,'failures':FAILURES,
            'inputSha256':hashes,'currentSourceSha256':source['sourceHashes'],'actualEngineRouteCount':22,
            'actualClockSettlementVerified':not FAILURES,'candidateImplemented':False,'rows':rows,'stationaryCases':camp_rows,
            'patrolFrontierObservedComparisons':actual_comparisons,'mutuallyExclusiveFixtureTotals':dict(totals),
            'observedA1MinusA0NonzeroCases':capacity_differences,
            'productionSourceProtection':{'baselineCommit':manifest['baselineCommit'],'unchangedFiles':len(source_inventory),'files':source_inventory},
            'syntheticQuoteCrosschecks':{'count':3,'quotes':[0,12,24],'stateDerived':24,'normalUiQuoteSource':'state.AwardedXp',
                                       'scope':'Intentionally mismatched bounded API fixtures. They show caller/settlement binding behavior, not a reachable UI exploit, a cheat, or an implemented candidate policy.'},
            'limits':['Actual domain API paths use synthetic initial stats and a deterministic input policy, not physical UI input or natural-player frequencies.',
                      'These fixtures do not validate the full game post-C01 combat exploration unlock.',
                      'The eighteen full-duration routes paid24XP each; early-return routes paid5/4 and Faint routes6/4 for72/96h. A0/A1/B/C were only retrospectively recalculated, never paid.',
                      'The probe activeXp field is B0 exact active time. B1 is an additional normalized alternative; matching values here do not make their formulas identical.',
                      'These observed routes have no A1-vs-A0 rounding difference; the separate542-boundary arithmetic audit establishes the substep edge case.',
                      'Fixture totals combine mutually exclusive profiles/routes and are not a player-run budget or expected reward.',
                      'Patrol loot0 is observed in this fixed probe. The mechanic guarantees no repeated roll on revisited cells, not universally zero loot on its first new cell.',
                      'All-nine100 profiles discard actual XP; their raw reward values do not represent further growth.',
                      'The upper-clamp-named resource fixture currently contains only rest. It verifies recovery from100 and no immediate energy refund, not a positive-fatigue upper-clamp action.'],
            'productionChanged':False,'unityExecutedByVerifier':False,'ownerSaveRead':False}
    (REVIEW/'independent_actual_comparison.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    lines=['실제 탐방 API 프로브 독립 대조','',f"{result['status']} / 독립 확인 {CHECKS}개 / 오류 {len(FAILURES)}개 / 실제 경로22개",'',
           '실제로 지급한 것은 현행 경과시간 XP입니다. 아래 A1/B/C는 관찰값을 이용한 후보 계산이며 지급·생산 적용하지 않았습니다.',
           '수동 이동·휴식·도주·전투 API를 실행한 격리 fixture이며, 실제 UI 클릭/자연스러운 플레이/사전 해금 검수는 아닙니다.','',
           '능력 | 시간 | 왕복 A1 / 신규우선 A1 | 왕복 C1 / 신규우선 C1 | 관찰 재료 왕복/신규']
    for row in actual_comparisons:
        lines.append(f"{row['initialStat']} | {row['hours']} | {row['patrolA1Calculation']} / {row['frontierA1Calculation']} | "+
                     f"{row['patrolC1Calculation']} / {row['frontierC1Calculation']} | {row['patrolMaterialsObserved']}/{row['frontierMaterialsObserved']}")
    lines += ['', '현행은 위16경로와 마지막 휴식 패딩2경로 모두24XP를 지급했습니다. 실제 A1 후보값은20~23입니다.',
              '별도의 실제 제자리 휴식72/96시간 두 경우도24XP를 지급했으며 후보A1은0입니다.',
              '추가 실제 조기귀환42칸은72/96시간에서 현행5/4XP, 실제 잘못된 축 선택으로 기절한45칸은6/4XP이며 A1 후보값도 같습니다.',
              '이22경로에서 A0와 A1 값은 같습니다. 능력25/72시간의 완전 무조우 온칸 완주 경계는 별도 정수 산술 검증입니다.',
              '마지막6시간 미만 휴식은 완료 휴식 횟수가 늘지 않아 elapsed−campCount×6 단순식에 남습니다. 실제 패딩2건에서 이 식은24를 남기지만 유효 이동/조우 기준은22입니다.',
              '합성0/12/24 quote 점검은 정상 UI가 보내는 state.AwardedXp와 일부러 다른 숫자를 API에 준 시험입니다. 실제 UI 경로, 치트 시연 또는 후보 지급 결과로 설명하면 안 됩니다.',
              '같은 새 칸을 재방문하면 재료를 재추첨하지 않는 것은 소스로 확인했고, 왕복0개/신규우선 획득은 이 고정 프로브의 관찰 결과입니다.','',
              '생산/Owner 저장 변경 없음. 시간 항목 합계, M×24/속도, 정수capacity, current_v17 폐기와 자원11개 순차 정산은 JSON 참조.']
    (REVIEW/'independent_actual_comparison.txt').write_text('\n'.join(lines)+'\n',encoding='utf-8')
    print(json.dumps({'status':result['status'],'assertions':CHECKS,'failures':FAILURES,'actualRoutes':22,
                      'mutuallyExclusiveFixtureTotals':dict(totals),'A0A1ObservedDifferences':capacity_differences,
                      'output':str(REVIEW/'independent_actual_comparison.json')},ensure_ascii=True))
    raise SystemExit(0 if not FAILURES else 1)


if __name__=='__main__':main()
