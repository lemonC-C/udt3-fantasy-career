"""Independently verify the staged full-game reward contract and optional runner output.

Uses completion tables and gate ownership, not the generation traversal, for
route coverage. No production write, Unity execution, or Owner-save access.
"""
from pathlib import Path
from collections import Counter
import argparse,hashlib,json,re
import yaml
ROOT=Path('D:/unity/project/UDT3/UDT3')
HERE=Path(__file__).resolve().parent
OUT=Path('D:/unity/project/UDT3/Review/prepolish_completion_20261101/core-growth')
def uid(x):return str((x.get('value') if isinstance(x,dict) else x) or '')
def authored(path):return yaml.safe_load('\n'.join(l for l in path.read_text(encoding='utf-8-sig').splitlines() if not l.startswith(('%','--- !u!'))))['MonoBehaviour']
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def grow(value,xp,amount):
    remaining=xp+amount
    while value<100:
        cost=6+(value-10)//5
        if remaining<cost:return value,remaining,0
        remaining-=cost;value+=1
    return 100,0,remaining
class Verify:
    def __init__(self):self.checks=0;self.failures=[]
    def need(self,valid,message):
        self.checks+=1
        if not valid:self.failures.append(message)
def main():
    parser=argparse.ArgumentParser();parser.add_argument('--engine',type=Path);args=parser.parse_args()
    v=Verify();known={'STAT_STAMINA','STAT_AGILITY','STAT_CRAFT','STAT_KNOWLEDGE','STAT_OBSERVATION','STAT_INTUITION','STAT_EMPATHY','STAT_LEADERSHIP','STAT_CREATIVITY'}
    legacy_path=ROOT/'Assets/_UDT3/Resources/CoreRewards/FirstYearV1.json'
    path=HERE/'Assets/_UDT3/Resources/CoreRewards/FullGameV2.json'
    old=json.loads(legacy_path.read_bytes());new=json.loads(path.read_bytes())
    v.need(sha(legacy_path)=='7024058ca2f83a81cf2e225f4ea22950ee09bbc54c05e72d9f44d09e463b12f5','Legacy resource bytes changed')
    v.need(new['schemaVersion']==2 and new['definitionVersion']==2 and len(new['events'])==18,'New header/scope mismatch')
    versions={};expected={};sources=[];actual_depths=Counter();years=[]
    for number,event in enumerate(new['events'],1):
        eid=f'EV_CORE_C{number:02d}';year=(number-1)//4+1;unit=6+2*(year-1)
        v.need(event['eventId']==eid and event['year']==year,'Event/year sequence mismatch '+eid)
        v.need([event[k] for k in ('baseXp','basicBonusXp','deepBonusXp')]==[3*unit,unit,2*unit],'Year budget mismatch '+eid)
        if number<=4:
            preserved={k:value for k,value in event.items() if k not in ('year','baseXp','basicBonusXp','deepBonusXp')}
            v.need(preserved==old['events'][number-1],'A first-year vector or route was changed '+eid)
        source=ROOT/(f'Assets/_UDT3/Data/CoreEvents/C{number:02d}_Phase7.asset' if number!=1 else 'Assets/_UDT3/Resources/CoreEvents/C01_SequentialV3.asset')
        data=authored(source);sources.append({'path':str(source.relative_to(ROOT)).replace('\\','/'),'sha256':sha(source)})
        v.need(uid(data['eventId'])==eid and data['contentVersion']==event['contentVersion'],'Content identity mismatch '+eid)
        branches={uid(b['choiceId']):b for s in data['responsibilityChoiceSets'] for b in s['options']}
        methods={uid(o['choiceId']):(s,o) for s in data['styleChoiceSets'] for o in (s['optionLeft'],s['optionRight'])}
        payloads={uid(p['sourceResultNodeId']):p for p in data['completionPayloads']}
        v.need(len(branches)==len(event['branches'])==4,'Responsibility scope mismatch '+eid)
        seen=set()
        for b in event['branches']:
            cid=b['responsibilityChoiceId'];owner=branches.get(cid);stats=[a['statId'] for a in b['baseAmounts']]
            v.need(owner is not None and b['jobId']==uid(owner['jobId']),'Responsibility job identity mismatch '+cid)
            v.need(len(stats)==len(set(stats))==3 and set(stats)<=known and all(a['xp']==unit for a in b['baseAmounts']),'Three-stat vector invalid '+cid)
            if number>=5:
                bid=owner['branchId'];source_rows=[p for p in payloads.values() if uid(p['sourceResultNodeId']).startswith(f'N_C{number:02d}_{bid}_RESULT_')]
                method_ids=[uid(o['choiceId']) for s in data['styleChoiceSets'] if s['branchId']==bid for o in (s['optionLeft'],s['optionRight'])]
                v.need(len(method_ids)==2 and len(source_rows)>0,'Actual ending ownership missing '+cid)
                route_keys={(r['styleChoiceId'],r['resultNodeId']) for r in event['routes'] if r['responsibilityChoiceId']==cid}
                v.need(route_keys=={(m,uid(p['sourceResultNodeId'])) for m in method_ids for p in source_rows},'Both methods must cover exactly the actual completion payloads '+cid)
                for gate in data['statGates']:
                    if f'_{bid}_' in uid(gate['gateId']):v.need(uid(gate['statId']) in stats,'Used gate stat absent from vector '+cid)
        for r in event['routes']:
            key=(eid,r['styleChoiceId'],r['resultStateId']);v.need(key not in seen,'Repeated ending route');seen.add(key)
            b=next((b for b in event['branches'] if b['responsibilityChoiceId']==r['responsibilityChoiceId']),None)
            owner=branches.get(r['responsibilityChoiceId']);method=methods.get(r['styleChoiceId']);payload=payloads.get(r['resultNodeId'])
            v.need(b is not None and owner is not None and r['jobId']==b['jobId'],'Route owner mismatch')
            v.need(method is not None and method[0]['branchId']==owner['branchId'] and uid(method[0]['axis'])==r['styleAxis'] and uid(method[1]['styleSide'])==r['styleSide'],'Route method mismatch')
            v.need(payload is not None and uid(payload['resultStateId'])==r['resultStateId'] and uid(payload['statVariantId'])==r['statVariantId'],'Actual payload differs')
            depth=r['depth'];used=r['statIdUsed'];actual_depths[depth]+=1
            v.need(depth in ('NONE','BASIC','DEEP'),'Unknown ending depth')
            v.need(r['bonusXp']==({'NONE':0,'BASIC':unit,'DEEP':2*unit}[depth]),'Bonus policy mismatch')
            if depth=='NONE':v.need(not used and not r['statVariantId'],'NONE route claims a stat use')
            else:
                v.need(used in {a['statId'] for a in b['baseAmounts']} and any(uid(g['stage'])==depth and uid(g['statId'])==used for g in data['statGates']),'Actual used gate absent')
            grants=Counter({a['statId']:a['xp'] for a in b['baseAmounts']})
            if used:grants[used]+=r['bonusXp']
            v.need(sum(grants.values())==event['baseXp']+r['bonusXp'],'Vector total conservation')
            expected[key]={'baseXp':event['baseXp'],'bonusXp':r['bonusXp'],'totalXp':event['baseXp']+r['bonusXp'],'amounts':grants,'route':r}
            # Numeric endpoint/cap tests over controlled synthetic stats; no play forecast.
            for start in (10,26,50,70,99,100):
                for amount in grants.values():
                    value,xp,discard=grow(start,0,amount)
                    v.need(10<=value<=100 and (xp==0 if value==100 else 0<=xp<6+(value-10)//5),'Growth endpoint bounds')
                    spent=sum(6+(n-10)//5 for n in range(start,value))
                    v.need(spent+xp+discard==amount,'Growth XP conservation including cap discard')
    v.need(len(expected)==242 and actual_depths=={'NONE':144,'BASIC':74,'DEEP':24},'Actual route/depth count mismatch')
    v.need(sum(e['baseXp'] for e in new['events'])==516,'Base annual total differs')
    v.need(sum(max(e['baseXp']+r['bonusXp'] for r in e['routes']) for e in new['events'])==782,'Existing-depth structural cap differs')
    csharp=(HERE/'Assets/_UDT3/Scripts/Runtime/CoreXpRewardDefinition.cs').read_text(encoding='utf-8-sig')
    v.need('PinnedDefinitionHash = "'+sha(path)+'"' in csharp,'Pinned V2 digest differs')
    v.need('LegacyDefinitionHash = "'+sha(legacy_path)+'"' in csharp,'Pinned V1 digest differs')
    aggregate=sum(x['totalXp'] for x in expected.values());v.need(aggregate==8040,'Mutually exclusive fixture sum differs')
    engine_scope='Not executed by this verifier; root installs and executes owned actual-runner audit.'
    if args.engine:
        engine=json.loads(args.engine.read_text(encoding='utf-8-sig'))
        v.need(engine['status']=='PASS' and engine['paths']==242,'Actual engine suite failed or incomplete')
        v.need(engine['ownerSaveAccess'] is False and engine['productionChanged'] is False,'Engine scope violation')
        v.need(engine['definitionHash']==sha(path),'Engine used another pinned policy')
        seen=set()
        for row in engine['rows']:
            key=(row['eventId'],row['method'],row['resultStateId']);v.need(key not in seen and key in expected,'Unexpected/repeated engine route');seen.add(key)
            ex=expected[key]
            v.need(all(row[k]==ex[k] for k in ('baseXp','bonusXp')) and row['awardedXp']==ex['totalXp'],'Engine reward mismatch')
            for stat in row['stats']:
                amount=ex['amounts'].get(stat['statId'],0);endpoint=grow(stat['beforeValue'],stat['beforeXp'],amount)
                v.need((stat['afterValue'],stat['afterXp'],stat['discardedXp'])==endpoint and stat['awardedXp']==amount,'Actual stat endpoint differs from independent growth')
            for key_bool in ('completionPair','oneReceipt','samePlayerReference','duplicateUnchanged','serialized','restoredLifeBaseline','resumedOwnedRunner','pendingRestored','ackRestored','resourcesUnchanged'):
                v.need(row[key_bool] is True,'Actual engine failed '+key_bool)
        v.need(seen==set(expected),'Engine missed an authored reward ending')
        for field in ('oldV1ResourceRetained','oldV1EntryFinishesV1','oldV1ReceiptUnchanged','mixedVersionsRestore','alreadyEnteredUnsupportedC05KeepsZero','unknownDefinitionRejected'):
            v.need(engine.get(field) is True,'Version compatibility check missing '+field)
        engine_scope='Actual242 owned runner fixture rows independently recalculated; synthetic stat70 is not natural progression.'
    report={'status':'PASS' if not v.failures else 'FAIL','checks':v.checks,'failures':v.failures,
        'policyStatus':'DELEGATED_DEVELOPMENT_POLICY_20261101_CANDIDATE','v1Sha256':sha(legacy_path),'v2Sha256':sha(path),
        'sourceFiles':sources,'routeCount':len(expected),'depthCounts':dict(actual_depths),'fixtureAggregateXp':aggregate,
        'baseOnlyOneRunTotal':516,'existingDepthStructuralCap':782,'engineScope':engine_scope,
        'engineRead':bool(args.engine),'productionChanged':False,'unityExecuted':False,'ownerSaveRead':False,
        'limits':['782 is a structural opportunity upper bound, not proof a natural run reaches all gates','8040 combines242 mutually exclusive fixtures, never one run','C19/C20 new XP remains0','V1 resource and first-year16 vectors preserved']}
    OUT.mkdir(parents=True,exist_ok=True);target=OUT/('independent-core-growth-engine.json' if args.engine else 'independent-core-growth-static.json')
    target.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({k:report[k] for k in ('status','checks','routeCount','depthCounts','engineRead')},ensure_ascii=False))
    if v.failures:print('\n'.join(v.failures[:12]));raise SystemExit(1)
if __name__=='__main__':main()
