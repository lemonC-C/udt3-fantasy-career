"""Independent Core XP arithmetic and source-preservation verification.

Reads explicit source, the approved frozen proposal, and owned audit exports only.
Writes one review JSON. It never executes gameplay, accesses Owner saves or writes
production files. 984 XP is an aggregate of mutually exclusive test fixtures.
"""
from __future__ import annotations

import argparse
from collections import Counter
from datetime import datetime, timezone
import hashlib
import json
from pathlib import Path
import re

import yaml

ROOT = Path('D:/unity/project/UDT3/UDT3')
REVIEW = Path('D:/unity/project/UDT3/Review/core_xp_apply_20261031')
MANIFEST = Path('D:/unity/project/UDT3/Review/energy_balance_tuning_20261031/source_manifest.json')
OVERLAY = Path('D:/unity/project/UDT3/Review/energy_balance_apply_20261031/integration_receipt.json')
VECTORS = ROOT/'Tools/CoreXpContract_20261031/proposed-base-vectors.json'
INVENTORY = ROOT/'Tools/CoreXpContract_20261031/branch-depth-inventory.json'
DEFINITION = 'Assets/_UDT3/Resources/CoreRewards/FirstYearV1.json'
PINNED_DEFINITION = '7024058ca2f83a81cf2e225f4ea22950ee09bbc54c05e72d9f44d09e463b12f5'
PINNED_VECTORS = 'e351aad876157324dd89bc6fd9c46718f2c104f74b2f8dc8858b517b003a92bf'
SCRIPTS = 'Assets/_UDT3/Scripts/'
ALLOWED_EXISTING = {SCRIPTS+path for path in (
    'State/RunState.cs','Runtime/RunStateJsonSerializer.cs','Runtime/CoreCompletionCommitter.cs',
    'Runtime/CoreEventRunner.cs','Runtime/PlanXpSettlement.cs','Runtime/HalfMonthXpProgression.cs',
    'Runtime/BirthdaySaveEnvelope.cs','Runtime/BirthdayService.cs','Debug/HalfMonthPlanPlayTest.cs',
    'Debug/HalfMonthPlanPlayTest.CoreReturn.cs','Debug/HalfMonthPlanPlayTest.DialoguePointer.cs','UI/DemoCombatFlow.cs')}
ADDED_FILES = [SCRIPTS+path for path in (
    'State/CoreXpRewardState.cs','Runtime/CoreXpRewardDefinition.cs','Runtime/CoreXpRewardService.cs',
    'Runtime/CoreXpSaveEnvelope.cs','Runtime/CoreXpPlanBaseline.cs','Debug/HalfMonthPlanPlayTest.CoreRewards.cs')]+[DEFINITION]
STAT_IDS = ('STAT_STAMINA','STAT_KNOWLEDGE','STAT_AGILITY','STAT_CRAFT','STAT_OBSERVATION',
            'STAT_EMPATHY','STAT_LEADERSHIP','STAT_CREATIVITY','STAT_INTUITION')
BONUSES = {'NONE':0,'BASIC':6,'DEEP':12}


def digest(path): return hashlib.sha256(path.read_bytes()).hexdigest()
def uid(value): return str((value.get('value') if isinstance(value,dict) else value) or '')
def authored(path):
    return yaml.safe_load('\n'.join(line for line in path.read_text(encoding='utf-8-sig').splitlines()
                                    if not line.startswith('%') and not line.startswith('--- !u!')))['MonoBehaviour']


def growth(value, xp, grant):
    if not (10<=value<=100 and xp>=0 and grant>=0 and (xp==0 if value==100 else xp<6+(value-10)//5)):
        raise ValueError('Invalid current_v17 starting stat')
    remaining=xp+grant
    while value<100:
        cost=6+(value-10)//5
        if remaining<cost: return value,remaining,0
        remaining-=cost
        value+=1
    return 100,0,remaining


class Verifier:
    def __init__(self): self.assertions=0;self.failures=[]
    def check(self,condition,message):
        self.assertions+=1
        if not condition:self.failures.append(message)


def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--ledger',type=Path,default=REVIEW/'grant-paths.json')
    parser.add_argument('--output',type=Path,default=REVIEW/'independent-core-xp.json')
    args=parser.parse_args()
    verify=Verifier()
    proposal=json.loads(VECTORS.read_bytes());inventory=json.loads(INVENTORY.read_bytes())
    definition_path=ROOT/DEFINITION;definition=json.loads(definition_path.read_bytes())
    engine=json.loads(args.ledger.read_bytes())
    inputs=[MANIFEST,OVERLAY,VECTORS,INVENTORY,definition_path,args.ledger]
    input_hashes={str(path):digest(path) for path in inputs}
    verify.check(digest(VECTORS)==PINNED_VECTORS,'Approved source vector bytes changed')
    verify.check(digest(definition_path)==PINNED_DEFINITION,'Runtime reward definition bytes differ from approved pinned hash')
    verify.check(definition.get('schemaVersion')==1 and definition.get('definitionVersion')==1,'Reward schema/version differs')
    verify.check([definition.get(k) for k in ('baseXp','basicBonusXp','deepBonusXp')]==[18,6,12],'Reward amounts differ')
    verify.check(engine.get('status')=='PASS' and not engine.get('failure'),'Engine audit did not complete successfully')
    verify.check(engine.get('definitionHash')==PINNED_DEFINITION,'Engine used another reward definition')
    verify.check(engine.get('ownerSaveAccess') is False and engine.get('productionChanged') is False,'Engine fixture scope violation')
    verify.check(len(proposal['proposals'])==16 and len(definition['events'])==4,'Exactly sixteen first-year base vectors required')
    proposed={(r['eventId'],r['responsibilityChoiceId']):r for r in proposal['proposals']}
    verify.check(len(proposed)==16,'Approved proposal repeats a responsibility identity')
    live={r['eventId']:r for r in inventory['currentC01ToC04']}
    verify.check(set(live)=={'EV_CORE_C01','EV_CORE_C02','EV_CORE_C03','EV_CORE_C04'},'Inventory first-year scope differs')
    expected_routes={};source_assets=[];proposal_rows=[]
    for event_id,record in live.items():
        path=ROOT/record['source']['path']
        verify.check(digest(path)==record['source']['sha256'],'Core content/manuscript changed: '+event_id)
        content=authored(path)
        verify.check(uid(content['eventId'])==event_id and content['contentVersion']==record['contentVersion'],'Core identity/version differs: '+event_id)
        source_assets.append({'path':record['source']['path'],'sha256':digest(path)})
        for branch in record['branches']:
            responsibility=branch['responsibilityChoiceId']
            source_proposal=proposed[(event_id,responsibility)]
            verify.check(source_proposal['jobIdForIdentificationOnly']==branch['jobId'],'Responsibility owner job differs')
            verify.check(source_proposal['contentVersion']==record['contentVersion'],'Proposal content version differs')
            amounts=[{'statId':r['statId'],'xp':r['xp']} for r in source_proposal['baseVector']]
            verify.check(len(amounts)==3 and len({a['statId'] for a in amounts})==3 and all(a['xp']==6 and a['statId'] in STAT_IDS for a in amounts),
                         'Approved vector must be three distinct existing stats at6')
            methods={option['choiceId']:(choice['axis'],option['side']) for choice in branch['styleChoices'] for option in choice['options']}
            verify.check(set(source_proposal['applicableMethodChoices'])==set(methods),'Method IDs differ from proposal')
            for ending in branch['endings']:
                method=ending['styleChoiceId'];depth=ending['actualEndingDepth']
                axis,side=methods[method]
                key=(event_id,method,ending['resultStateId'])
                verify.check(key not in expected_routes,'Inventory repeats an ending route')
                used=ending['actualUsedStatId'] or ''
                verify.check((depth=='NONE' and not used) or (depth in ('BASIC','DEEP') and used in {a['statId'] for a in amounts}),
                             'Actual ability bonus recipient missing from base vector')
                expected_routes[key]={'eventId':event_id,'contentVersion':record['contentVersion'],'branch':branch['branchId'],
                    'responsibilityChoiceId':responsibility,'jobId':branch['jobId'],'styleChoiceId':method,
                    'styleAxis':axis,'styleSide':side,'resultNodeId':ending['resultNodeId'],'resultStateId':ending['resultStateId'],
                    'statVariantId':ending['statVariantId'] or '','depth':depth,'statIdUsed':used,'bonusXp':BONUSES[depth],
                    'baseAmounts':amounts}
            proposal_rows.append({'eventId':event_id,'responsibilityChoiceId':responsibility,'baseAmounts':amounts})
    verify.check(len(expected_routes)==48,'Source inventory does not contain exactly48 endings')
    definition_routes={};definition_branches={}
    for event in definition['events']:
        eid=event['eventId']
        verify.check(eid in live and event['contentVersion']==live[eid]['contentVersion'],'Runtime introduced another event/version')
        for branch in event['branches']:
            key=(eid,branch['responsibilityChoiceId'])
            verify.check(key not in definition_branches,'Runtime repeats a base vector')
            definition_branches[key]=branch
            expected=proposed.get(key)
            verify.check(expected is not None,'Runtime invented a responsibility base vector')
            if expected:
                amounts=[{'statId':a['statId'],'xp':a['xp']} for a in expected['baseVector']]
                verify.check(branch['baseAmounts']==amounts,'Runtime base vector differs from approved proposal: '+str(key))
                verify.check(branch['jobId']==expected['jobIdForIdentificationOnly'],'Runtime changed job identity')
        for route in event['routes']:
            key=(eid,route['styleChoiceId'],route['resultStateId'])
            verify.check(key not in definition_routes,'Runtime repeats an ending route')
            definition_routes[key]=route
            expected=expected_routes.get(key)
            verify.check(expected is not None,'Runtime invented an ending route')
            if expected:
                for field,value in route.items():
                    verify.check(field in expected and expected[field]==value,'Runtime route field differs: '+str(key)+'/'+field)
    verify.check(set(definition_branches)==set(proposed),'Sixteen production vectors do not exactly cover approved proposals')
    verify.check(set(definition_routes)==set(expected_routes),'Production routes do not exactly cover48 source endings')

    rows=engine['rows'];seen=set();depth_counts=Counter();recalculated=[];aggregate=0;cap_rows=0
    boolean_fields=('completionPair','oneReceipt','samePlayerReference','duplicateUnchanged','serialized',
                    'restoredLifeBaseline','resumedOwnedRunner','pendingRestored','ackRestored','resourcesUnchanged')
    for index,row in enumerate(rows):
        key=(row['eventId'],row['method'],row['resultStateId']);label=str(index)+':'+str(key)
        verify.check(key not in seen,'Engine repeated fixture route '+label);seen.add(key)
        expected=expected_routes.get(key)
        verify.check(expected is not None,'Engine recorded an invented route '+label)
        if expected is None:continue
        depth_counts[row['depth']]+=1
        for field in ('branch','depth','contentVersion','bonusXp'):
            verify.check(row[field]==expected[field],'Engine identity/depth differs '+label+'/'+field)
        verify.check(row['definitionHash']==PINNED_DEFINITION,'Engine row definition hash differs '+label)
        total=18+expected['bonusXp'];aggregate+=total
        verify.check(row['baseXp']==18 and row['expectedXp']==total and row['awardedXp']==total,'Engine row reward total differs '+label)
        for field in boolean_fields:verify.check(row.get(field) is True,'Reported engine contract failed '+label+'/'+field)
        verify.check(row['checkpoints']>0 and row['performedNodes']>=0,'Missing actual runner/checkpoint evidence '+label)
        amounts=Counter({a['statId']:a['xp'] for a in expected['baseAmounts']})
        if expected['statIdUsed']:amounts[expected['statIdUsed']]+=expected['bonusXp']
        stat_rows={s['statId']:s for s in row['stats']}
        verify.check(len(row['stats'])==9 and set(stat_rows)==set(STAT_IDS),'Fixture must contain exactly9 original stats '+label)
        results=[]
        for stat_id in STAT_IDS:
            stat=stat_rows.get(stat_id)
            if stat is None:continue
            raw=amounts[stat_id]
            verify.check(stat['awardedXp']==raw,'Raw stat grant differs from approved vector+actual ability '+label+'/'+stat_id)
            try:after_value,after_xp,discarded=growth(stat['beforeValue'],stat['beforeXp'],raw)
            except ValueError as err:verify.check(False,str(err)+' '+label+'/'+stat_id);continue
            verify.check((stat['afterValue'],stat['afterXp'],stat['discardedXp'])==(after_value,after_xp,discarded),
                         'Independent current_v17 growth mismatch '+label+'/'+stat_id)
            results.append({'statId':stat_id,'rawXp':raw,'afterValue':after_value,'afterXp':after_xp,'discardedXp':discarded})
            if raw and stat['beforeValue']>=99:cap_rows+=1
        verify.check(sum(s['awardedXp'] for s in row['stats'])==total,'Stat raw grants do not conserve event total '+label)
        recalculated.append({'eventId':row['eventId'],'method':row['method'],'resultStateId':row['resultStateId'],
                             'depth':row['depth'],'statIdUsed':expected['statIdUsed'],'rawTotalXp':total,'stats':results})
    verify.check(seen==set(expected_routes),'Engine fixtures do not exactly cover48 original source routes')
    verify.check(depth_counts=={'NONE':32,'BASIC':12,'DEEP':4},'Fixture depth counts differ from32/12/4')
    verify.check(len(rows)==engine.get('paths')==48 and aggregate==engine.get('aggregateFixtureXp')==984,'Aggregate fixture accounting differs')
    verify.check(engine.get('pinnedDefinitionRejectsMutation') is True and engine.get('allMethodPairsShareBaseVector') is True,
                 'Engine pinned-definition/method-vector contract failed')
    combat=engine.get('mandatoryCombat',{})
    verify.check(all(combat.get(k) is True for k in ('playerUnchanged','replayValid','recoveryExactlyOnce')),'Separate mandatory fight changed player/recovery contract')

    baseline=json.loads(MANIFEST.read_bytes());overlay=json.loads(OVERLAY.read_bytes())
    overlay_rows={r['path']:r for r in overlay['productionChanged']};baseline_hashes={r['path']:r['sha256'] for r in baseline['files']}
    verify.check(len(baseline_hashes)==559 and len(overlay_rows)==2,'Pre-Core source baseline scope differs')
    for path,row in overlay_rows.items():
        verify.check(baseline_hashes.get(path)==row['before'],'A_refined baseline overlay before hash differs')
        baseline_hashes[path]=row['after']
    source_rows=[];changed=[]
    for path,before in baseline_hashes.items():
        current=digest(ROOT/path);did_change=current!=before
        verify.check(not did_change or path in ALLOWED_EXISTING,'Unapproved existing source/data changed: '+path)
        if did_change:changed.append(path)
        source_rows.append({'path':path,'beforeCoreSha256':before,'currentSha256':current,'changed':did_change,
                            'explicitlyAllowed':path in ALLOWED_EXISTING})
    added=[]
    for path in ADDED_FILES:
        for relative in (path,path+'.meta'):
            target=ROOT/relative
            verify.check(target.exists(),'Required Core XP source/resource or meta missing: '+relative)
            if target.exists():added.append({'path':relative,'sha256':digest(target)})
    definition_source=(ROOT/(SCRIPTS+'Runtime/CoreXpRewardDefinition.cs')).read_text(encoding='utf-8-sig')
    verify.check(re.search(r'PinnedDefinitionHash\s*=\s*"'+PINNED_DEFINITION+r'"',definition_source) is not None,
                 'Runtime does not pin approved raw reward definition')
    profile_source=(ROOT/(SCRIPTS+'Runtime/ProgressionProfile.cs')).read_text(encoding='utf-8-sig')
    verify.check(re.search(r'Current\s*\{\s*get;\s*\}\s*=\s*new ProgressionProfile\("current_v17",\s*6,\s*5',profile_source) is not None,
                 'Current progression profile parameters changed')
    policy=authored(ROOT/'Assets/_UDT3/Data/System/LifeResources_Prototype.asset')
    verify.check([r['energyCost'] for r in policy['modes']]==[22,28,30,12,0,12,38,30],'Approved A_refined energy costs changed')
    verify.check(policy['fatigueThresholds']==[30,60,80] and policy['fatigueEnergyPenalties']==[20,50,80] and policy['baseEnergyBudget']==100,
                 'Approved fatigue/energy policy changed')
    # An arithmetic reference test demonstrates this verifier's discard rule;
    # it does not claim the48 engine fixtures themselves exercised the cap.
    verify.check(growth(99,22,12)==(100,0,11) and growth(100,0,18)==(100,0,18),'Independent cap/discard reference rule failed')
    for path,original in input_hashes.items():verify.check(digest(Path(path))==original,'Input changed during independent verification: '+path)
    result={'status':'PASS' if not verify.failures else 'FAIL','createdUtc':datetime.now(timezone.utc).isoformat(),
            'assertions':verify.assertions,'failures':verify.failures,'inputSha256':input_hashes,
            'definitionHash':PINNED_DEFINITION,'approvedVectorHash':PINNED_VECTORS,
            'exactApprovedBaseVectors':proposal_rows,'independentRecalculatedRoutes':recalculated,
            'coverage':{'routes':len(rows),'depthCounts':dict(depth_counts),'statTransitions':sum(len(row['stats']) for row in rows),
                        'fixtureRawXpSum':aggregate,'fixtureCapRecipientRows':cap_rows,
                        'aggregateMeaning':'984 XP is48 mutually exclusive synthetic fixtures, never one run reward'},
            'sourceProtection':{'baselineSourceCount':559,'ARefinedOverlayCount':2,'allowedExistingChanges':sorted(ALLOWED_EXISTING),
                                'actualExistingChanges':changed,'unchangedCount':559-len(changed),'inventory':source_rows,
                                'newCoreFiles':added,'originalCoreAssets':source_assets},
            'reportedEngineContracts':{'rowBooleanFields':list(boolean_fields),'mandatoryCombat':combat,
                                       'meaning':'Engine report claims checked as present/true; independent numeric proof is the separate growth/vector recomputation'},
            'limits':['Before stat40 fixture setup is synthetic and bypasses natural growth timing; no player frequency or difficulty claim.',
                      'The verifier does not replay UI, owned runner, save loading or engine behavior itself.',
                      'No fictitious C05-C18 rewards or absent first-year deep routes are added.',
                      'Cap formula reference checks are independent arithmetic; actual engine cap coverage is reported separately.',
                      'XP totals are raw awarded grants; overflow remains discarded under current_v17.'],
            'ownerSaveRead':False,'productionWrittenByVerifier':False}
    args.output.parent.mkdir(parents=True,exist_ok=True)
    args.output.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'status':result['status'],'assertions':verify.assertions,'failureCount':len(verify.failures),
                      'failures':verify.failures,'coverage':result['coverage'],'changed':changed,'output':str(args.output)},ensure_ascii=True))
    raise SystemExit(0 if result['status']=='PASS' else 1)


if __name__=='__main__':main()
