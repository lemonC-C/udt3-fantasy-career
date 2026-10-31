"""Independently recalculate the actual six first-year Core XP model exports.

This reads owned audit JSON and explicit source data, never executes Unity or
reads Owner saves. Core rows are inserted at their actual half-month boundary;
they are not appended as a final-year hypothetical XP total.
"""
from __future__ import annotations

import argparse
from collections import Counter, defaultdict
from datetime import datetime, timezone
import hashlib
import importlib.util
import json
from pathlib import Path
import sys

sys.dont_write_bytecode=True
ROOT=Path('D:/unity/project/UDT3/UDT3')
REVIEW=Path('D:/unity/project/UDT3/Review/core_xp_apply_20261031')
SEED=Path('D:/unity/project/UDT3/Review/energy_balance_apply_20261031/actual-tutorial-seed.json')
DEFINITION=ROOT/'Assets/_UDT3/Resources/CoreRewards/FirstYearV1.json'
INVENTORY=ROOT/'Tools/CoreXpContract_20261031/branch-depth-inventory.json'
HARNESS=ROOT/'Tools/CoreXpApply_20261031/CoreXpFirstYearAudit.cs'
DEFINITION_SHA='7024058ca2f83a81cf2e225f4ea22950ee09bbc54c05e72d9f44d09e463b12f5'


def module(name,path):
    spec=importlib.util.spec_from_file_location(name,path)
    result=importlib.util.module_from_spec(spec);spec.loader.exec_module(result);return result


base=module('original_life_source',ROOT/'Tools/FirstYearBalance_20261031/independent_verify.py')
core=module('independent_core_arithmetic',ROOT/'Tools/CoreXpApply_20261031/independent_verify_core_xp.py')


def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()


def stats(snapshot):return {row['statId']:{'value':row['value'],'xp':row['xp']} for row in snapshot['stats']}


def cumulative(snapshot):
    return sum(sum(6+(value-10)//5 for value in range(10,row['value']))+row['xp'] for row in snapshot['stats'])


def canonical(snapshot):
    result={key:snapshot[key] for key in ('gold','energy','energyBudget','fatigue')}
    result['stats']=stats(snapshot)
    result['inventory']=sorted(snapshot.get('inventory',[]))
    result['relations']={r['npcId']:{'familiarity':r['familiarity'],'stage':r['stage']} for r in snapshot.get('relations',[])}
    return result


def grants(rows):
    result=Counter()
    for row in rows:
        if row['statId'] not in core.STAT_IDS or not isinstance(row['xp'],int) or row['xp']<0:
            raise ValueError('Invalid raw XP grant in actual audit export/source')
        result[row['statId']]+=row['xp']
    return +result


class Audit:
    def __init__(self):self.assertions=0;self.failures=[];self.transitions=Counter()
    def check(self,condition,message):
        self.assertions+=1
        if not condition:self.failures.append(message)
    def growth(self,before,after,awards,label,kind):
        old,new=stats(before),stats(after)
        self.check(len(before['stats'])==len(after['stats'])==9 and set(old)==set(new)==set(core.STAT_IDS),label+' original9 stat identities')
        discarded=0
        for sid in core.STAT_IDS:
            if sid not in old or sid not in new:continue
            try:value,xp,waste=core.growth(old[sid]['value'],old[sid]['xp'],awards[sid])
            except ValueError as err:self.check(False,label+'/'+sid+' '+str(err));continue
            self.check(new[sid]=={'value':value,'xp':xp},label+'/'+sid+' independent current_v17 growth')
            discarded+=waste;self.transitions[kind]+=1
        self.check(cumulative(after)-cumulative(before)==sum(awards.values())-discarded,label+' raw/retained/discard conservation')
        return discarded
    def no_resource_change(self,before,after,label):
        for field in ('gold','energy','energyBudget','fatigue'):
            self.check(before[field]==after[field],label+' unchanged '+field)


def verify_scenario(audit,scenario,source,definition,actual_offsets,route_labels):
    sid=scenario['id'];enabled=scenario['coreRewardsEnabled'];policy=source['policy']
    audit.check(scenario['modeledSlots']==88 and scenario['fullYearSlots']==96 and scenario['tutorialSlots']==8,sid+' actual88+8 activity scope')
    audit.check(scenario['birthdayOffset']==5 and scenario['explorationXp']==0,sid+' declared birthday/exploration policy')
    audit.check(scenario['roundTrips']==44 and scenario['coreCheckpoints']>0,sid+' actual restore/checkpoint coverage')
    audit.check(cumulative(scenario['initial'])==70,sid+' actual tutorial70 XP seed')
    rows=scenario['rows'];cores=scenario['cores'];pending={row['half']:row for row in cores}
    audit.check(len(cores)==len(pending)==4,sid+' exactly four distinct Core boundaries')
    audit.check({r['eventId'] for r in cores}=={'EV_CORE_C01','EV_CORE_C02','EV_CORE_C03','EV_CORE_C04'},sid+' original four Cores only')
    initial=canonical(scenario['initial']);cursor=initial
    inserted=set();life_xp=core_xp=discard=0;activity_count=birthday_count=combat_count=0
    activity_by_slot={};gold_by_mode=defaultdict(int);purchase_gold=other_gold=0;core_details=[]
    def insert_core(half):
        nonlocal cursor,core_xp,discard
        row=pending.get(half)
        if row is None or half in inserted:return
        inserted.add(half);label=sid+'/core/'+row['eventId']
        audit.check(canonical(row['before'])==cursor,label+' actual pre-Core chronology')
        audit.check(row['half']==row['scheduledHalf']==actual_offsets[row['eventId']],label+' actual frozen seeded date')
        audit.check(row['depth']=='NONE' and row['rewardEnabled']==enabled,label+' deliberate NONE policy')
        audit.check(row['definitionHash']==DEFINITION_SHA,label+' pinned definition')
        key=(row['eventId'],row['method'],row['resultStateId'])
        expected=definition[key]
        audit.check(expected['depth']=='NONE' and expected['bonusXp']==0,label+' existing NONE source route')
        audit.check(row['contentVersion']==expected['contentVersion'] and row['branch']==route_labels[key],label+' original version and responsibility')
        expected_grants=grants(expected['baseAmounts']) if enabled else Counter()
        audit.check(grants(row['grants'])==expected_grants,label+' actual basic6/6/6 or disabled0 vector')
        audit.check(row['awardedXp']==(18 if enabled else 0),label+' raw event total')
        waste=audit.growth(row['before'],row['after'],expected_grants,label,'core')
        audit.check(row['discardedXp']==waste,label+' actual Core discard amount')
        audit.no_resource_change(row['before'],row['after'],label)
        for claim in ('samePlayer','restoredCompletedLife','duplicateUnchanged'):
            audit.check(row.get(claim) is True,label+' reported engine '+claim)
        core_xp+=sum(expected_grants.values());discard+=waste;cursor=canonical(row['after'])
        core_details.append({'eventId':row['eventId'],'half':half,'method':row['method'],'rawXp':sum(expected_grants.values()),
                             'discardedXp':waste,'preCoreStats':stats(row['before']),'postCoreStats':stats(row['after'])})
    for index,row in enumerate(rows):
        kind=row['kind'];label=sid+'/'+str(index)+'/'+kind
        if kind in ('first_combat','birthday'):insert_core(row['half'])
        elif kind=='plan_start':insert_core(row['half']-1)
        audit.check(canonical(row['before'])==cursor,label+' continuous actual state chronology')
        before,after=row['before'],row['after'];actual_grants=grants(row.get('grants',[]))
        if kind=='activity':
            activity_count+=1;activity=source['activities'][row['activityId']]
            awards=grants(activity['grants'])
            if row['birthdayXpBonus']:
                audit.check(activity['mode']=='LEARN',label+' birthdayXP only on actual learning')
                awards=Counter({stat:amount+amount//4 for stat,amount in awards.items()})
            audit.check(actual_grants==awards,label+' current source life XP vector')
            discard+=audit.growth(before,after,awards,label,'activity');life_xp+=sum(awards.values())
            resource=row['resource'];expected_resource=activity['resource']
            for field in ('goldDeltaBase','energyCost','fatigueDelta','isWage','efficiencyStatId'):
                audit.check(resource[field]==expected_resource[field],label+' current A_refined resource '+field)
            audit.check(resource['wageBonusPercent'] in (0,25),label+' only approved birthday wage bonus')
            if resource['isWage']:
                efficiency=stats(before)[resource['efficiencyStatId']]['value']
                audit.check(row['wageProjectionValue']==efficiency,label+' actual pre-XP wage projection value')
                ordinary,extra=base.wage(resource['goldDeltaBase'],efficiency,row['year'],policy,resource['wageBonusPercent'])
                delta_gold=ordinary+extra
            else:
                audit.check(resource['wageBonusPercent']==0,label+' no bonus on non-wage input')
                delta_gold=resource['goldDeltaBase']
            audit.check(after['gold']==before['gold']+delta_gold,label+' independent wage/tuition/friend gold')
            audit.check(after['energy']==before['energy']-resource['energyCost'],label+' actual planning energy charge')
            fatigue=max(policy['fatigueMinimum'],min(policy['fatigueMaximum'],before['fatigue']+resource['fatigueDelta']))
            audit.check(after['fatigue']==fatigue and after['energyBudget']==before['energyBudget'],label+' clamped fatigue/frozen plan budget')
            slot_key=(row['half'],row['slot']);audit.check(slot_key not in activity_by_slot,label+' no duplicated activity slot')
            activity_by_slot[slot_key]=row;gold_by_mode[activity['mode']]+=delta_gold
        else:
            audit.check(not actual_grants,label+' no invented non-activity XP')
            discard+=audit.growth(before,after,Counter(),label,'non_xp')
            if kind=='birthday':
                birthday_count+=1
                audit.check(row['half']==5 and after['fatigue']==0,label+' actual May31 birthday fatigue recovery')
                for field in ('gold','energy','energyBudget'):audit.check(before[field]==after[field],label+' birthday preserves '+field)
            elif kind=='plan_start':
                audit.check(row['slot']==-1 and row['half']>=3,label+' next-half boundary')
                budget=base.energy_budget(after['fatigue'],policy)
                audit.check(after['energy']==after['energyBudget']==budget,label+' fatigue-derived next budget')
                for field in ('gold','fatigue'):audit.check(before[field]==after[field],label+' next plan preserves '+field)
            elif kind=='purchase':
                purchase_gold+=after['gold']-before['gold']
                audit.check(row['amount']>0 and after['gold']==before['gold']-row['amount'],label+' actual book cost')
                for field in ('energy','energyBudget','fatigue'):audit.check(before[field]==after[field],label+' book preserves '+field)
            elif kind in ('visit','visit_unavailable','first_combat'):
                audit.no_resource_change(before,after,label)
                if kind=='first_combat':combat_count+=1;audit.check(row['half']==actual_offsets['EV_CORE_C01'],label+' combat at actual C01 boundary')
            else:audit.check(False,label+' unrecognized actual row kind')
            if kind not in ('purchase','plan_start'):other_gold+=after['gold']-before['gold']
        cursor=canonical(after)
    for half in pending:insert_core(half)
    audit.check(len(inserted)==4 and scenario['coreCompletedCount']==4,sid+' all four seeded Cores actually traversed')
    audit.check(activity_count==88 and birthday_count==1 and combat_count==1,sid+' actual88 activities/birthday/first combat')
    audit.check(len(activity_by_slot)==88 and {h for h,_ in activity_by_slot}==set(range(2,24)),sid+' exact22-half slot coverage')
    audit.check(cursor==canonical(scenario['final']),sid+' year-end snapshot equals last actual transition')
    audit.check(life_xp==scenario['awardedXp'] and core_xp==scenario['coreAwardedXp']==(72 if enabled else 0),sid+' separate life/Core raw XP accounting')
    audit.check(cumulative(scenario['final'])-cumulative(scenario['initial'])==life_xp+core_xp-discard,sid+' entire year XP conservation')
    audit.check(scenario['final']['gold']-scenario['initial']['gold']==sum(gold_by_mode.values())+purchase_gold+other_gold,sid+' entire year money conservation')
    audit.check(-purchase_gold==scenario['spendingOnBooks'],sid+' reported book spending')
    audit.check(len(scenario['plans'])==22,sid+' actual22 plans')
    for plan in scenario['plans']:
        half=plan['half'];actual=[activity_by_slot[(half,slot)] for slot in range(4)]
        audit.check(plan['activities']==[row['activityId'] for row in actual],sid+' plan exact activity IDs')
        energy=sum(source['activities'][row['activityId']]['resource']['energyCost'] for row in actual)
        reserve=sum(max(0,-source['activities'][row['activityId']]['resource']['goldDeltaBase']) for row in actual)
        audit.check(plan['energy']==energy<=plan['budget'],sid+' plan energy within actual budget')
        audit.check(plan['reservedGold']==reserve<=plan['startGold']==actual[0]['before']['gold'],sid+' current cash reserve, no future wages')
        audit.check(plan['unusedEnergy']==actual[-1]['after']['energy'],sid+' actual unused energy')
    return {'scenarioId':sid,'preset':int(scenario['preset']),'enabled':enabled,'activityCount':activity_count,'coreCount':len(inserted),
            'lifeXp':life_xp,'coreXp':core_xp,'discardedXp':discard,'finalGold':scenario['final']['gold'],
            'goldByActivityMode':dict(gold_by_mode),'purchaseGold':purchase_gold,'otherGold':other_gold,
            'coreEvents':core_details,'initial':scenario['initial'],'final':scenario['final'],'activityBySlot':activity_by_slot}


def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--models',type=Path,default=REVIEW/'first-year-models.json')
    parser.add_argument('--output',type=Path,default=REVIEW/'independent-first-year-models.json')
    args=parser.parse_args();audit=Audit()
    source=base.load_source(ROOT)
    report=json.loads(args.models.read_bytes());definition_data=json.loads(DEFINITION.read_bytes());inventory=json.loads(INVENTORY.read_bytes())
    seed=json.loads(SEED.read_bytes())
    hashes={str(path):sha(path) for path in (args.models,SEED,DEFINITION,INVENTORY,HARNESS)}
    audit.check(sha(DEFINITION)==DEFINITION_SHA,'Frozen approved definition unchanged')
    audit.check(report['status']=='PASS' and not report.get('failure'),'Engine first-year harness must finish successfully')
    audit.check(report['growthProfile']=='current_v17' and report['definitionHash']=='a13ae74c7df413dd0cbb4ed6b9414140bdde78ca73ff701c1c6aecb8bbf0bf27',
                'Actual growth profile definition')
    audit.check(report['tutorialXp']==70 and report['xpToMaximum']==1305,'Actual starting and cap growth parameters')
    audit.check(report.get('ownerSaveAccess') is False and report.get('productionNumbersChanged') is False,'Owned fixture/source-write scope')
    actual_offsets={row['eventId']:row['halfMonthOffset'] for row in seed['calendarPlacements']['placements']}
    route_labels={}
    for event in inventory['currentC01ToC04']:
        for branch in event['branches']:
            for ending in branch['endings']:
                route_labels[(event['eventId'],ending['styleChoiceId'],ending['resultStateId'])]=branch['branchId']
    definitions={}
    for event in definition_data['events']:
        branches={row['responsibilityChoiceId']:row for row in event['branches']}
        for route in event['routes']:
            key=(event['eventId'],route['styleChoiceId'],route['resultStateId'])
            definitions[key]={**route,'contentVersion':event['contentVersion'],'baseAmounts':branches[route['responsibilityChoiceId']]['baseAmounts']}
    scenarios=report['scenarios'];audit.check(len(scenarios)==6,'Exactly three on/off policy pairs')
    summaries=[verify_scenario(audit,row,source,definitions,actual_offsets,route_labels) for row in scenarios]
    audit.check(sum(row['activityCount'] for row in summaries)==528 and sum(row['coreCount'] for row in summaries)==24,'Actual528 activities/24 Core completions')
    audit.check(audit.transitions['activity']==4752 and audit.transitions['core']==216,'Original9 stats for every activity/Core transition')
    pair_evidence=[]
    for preset in (0,1,4):
        pair=[(s,r) for s,r in zip(scenarios,summaries) if int(s['preset'])==preset]
        audit.check(len(pair)==2 and {r['enabled'] for _,r in pair}=={False,True},'Exact on/off pair '+str(preset))
        if len(pair)!=2:continue
        off_s,off=next(x for x in pair if not x[1]['enabled']);on_s,on=next(x for x in pair if x[1]['enabled'])
        label='pair'+str(preset)
        audit.check(canonical(off['initial'])==canonical(on['initial']),label+' exact common tutorial initial state')
        audit.check(canonical(off_s['cores'][0]['before'])==canonical(on_s['cores'][0]['before']),label+' exact equal state before first treatment')
        for off_core,on_core in zip(off_s['cores'],on_s['cores']):
            for field in ('eventId','half','scheduledHalf','branch','method','resultStateId','depth'):
                audit.check(off_core[field]==on_core[field],label+' same actual Core schedule/choice '+field)
        changed_slots=[];wage_changes=[]
        for slot,off_row in off['activityBySlot'].items():
            on_row=on['activityBySlot'][slot]
            if off_row['activityId']!=on_row['activityId']:
                changed_slots.append({'half':slot[0],'slot':slot[1],'control':off_row['activityId'],'reward':on_row['activityId']})
            elif off_row['resource']['isWage']:
                off_gold=off_row['after']['gold']-off_row['before']['gold'];on_gold=on_row['after']['gold']-on_row['before']['gold']
                if off_gold!=on_gold:
                    wage_changes.append({'half':slot[0],'slot':slot[1],'activityId':off_row['activityId'],'controlGold':off_gold,'rewardGold':on_gold,
                                         'controlEfficiencyStat':off_row['wageProjectionValue'],'rewardEfficiencyStat':on_row['wageProjectionValue'],
                                         'controlBonusPercent':off_row['resource']['wageBonusPercent'],'rewardBonusPercent':on_row['resource']['wageBonusPercent']})
        modes=set(off['goldByActivityMode'])|set(on['goldByActivityMode'])
        mode_difference={mode:on['goldByActivityMode'].get(mode,0)-off['goldByActivityMode'].get(mode,0) for mode in sorted(modes)}
        gold_delta=on['finalGold']-off['finalGold'];purchase_delta=on['purchaseGold']-off['purchaseGold'];other_delta=on['otherGold']-off['otherGold']
        audit.check(gold_delta==sum(mode_difference.values())+purchase_delta+other_delta,label+' independent money-difference decomposition')
        result={'preset':preset,'controlId':off['scenarioId'],'rewardId':on['scenarioId'],'coreXpDifference':on['coreXp']-off['coreXp'],
                'lifeXpDifference':on['lifeXp']-off['lifeXp'],'goldDifference':gold_delta,'bookSpendingDifference':-purchase_delta,
                'activityGoldDifferences':mode_difference,'purchaseGoldDifference':purchase_delta,'otherGoldDifference':other_delta,
                'changedActivitySlots':changed_slots,'sameJobSlotWageDifferences':wage_changes,
                'interpretation':'Paired deterministic model treatment is Core-XP enablement. Actual later choices/wages may change; this is not end-of-ledger addition or a player-population estimate.'}
        reported=next((r for r in report['pairs'] if r['preset']==preset),None)
        audit.check(reported is not None,label+' engine pair summary present')
        if reported:
            for field in ('coreXpDifference','lifeXpDifference','goldDifference'):
                audit.check(reported[field]==result[field],label+' independently reproduced pair '+field)
            audit.check(reported['spendingDifference']==result['bookSpendingDifference'],label+' independently reproduced book difference')
        pair_evidence.append(result)
    for path,original in hashes.items():audit.check(sha(Path(path))==original,'Input changed while auditing: '+path)
    for summary in summaries:summary.pop('activityBySlot')
    result={'status':'PASS' if not audit.failures else 'FAIL','createdUtc':datetime.now(timezone.utc).isoformat(),'assertions':audit.assertions,
            'failures':audit.failures,'inputSha256':hashes,'currentSourceSha256':source['sourceHashes'],'coverage':dict(audit.transitions),
            'actualActivities':sum(r['activityCount'] for r in summaries),'actualCores':sum(r['coreCount'] for r in summaries),
            'aggregateRawCoreXp':sum(r['coreXp'] for r in summaries),'coreXpAggregateMeaning':'216 XP across three mutually exclusive reward-on annual fixtures, never one player run',
            'scenarios':summaries,'pairEvidence':pair_evidence,
            'limits':['The Unity/domain runner was executed by the parent workflow; this verifier only independently recalculates its exported numbers.',
                      'Three fixed policies and one frozen seed are controlled examples, not all routes or player frequencies.',
                      'Only deliberate NONE endings are used; BASIC/DEEP are covered by the separate48-route audit.',
                      'No production source or Owner save was written/read by this verifier.'],
            'ownerSaveRead':False,'productionWrittenByVerifier':False,'unityExecutedByVerifier':False}
    args.output.parent.mkdir(parents=True,exist_ok=True);args.output.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'status':result['status'],'assertions':audit.assertions,'failureCount':len(audit.failures),'failures':audit.failures[:35],
                      'activities':result['actualActivities'],'cores':result['actualCores'],'coverage':dict(audit.transitions),'output':str(args.output)},ensure_ascii=True))
    raise SystemExit(0 if result['status']=='PASS' else 1)


if __name__=='__main__':main()
