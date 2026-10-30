"""Independent arithmetic verification for experimental energy/fatigue overlays.

Imports the prior verifier's integer arithmetic, reads production authoring again,
then independently applies only the seven declared experiment overlays. It does not
accept Unity-exported activity resource values as its source of truth.
"""
from __future__ import annotations
import argparse
from collections import Counter
import copy
import importlib.util
import json
from pathlib import Path
import sys

sys.dont_write_bytecode=True

ROOT=Path('D:/unity/project/UDT3/UDT3')
REVIEW=Path('D:/unity/project/UDT3/Review/energy_balance_tuning_20261031')
ORIGINAL_REVIEW=Path('D:/unity/project/UDT3/Review/first_year_balance_20261031')
MODULE=ROOT/'Tools/FirstYearBalance_20261031/independent_verify.py'
spec=importlib.util.spec_from_file_location('first_year_independent',MODULE)
base=importlib.util.module_from_spec(spec)
assert spec.loader is not None
spec.loader.exec_module(base)

MODES=['TRAIN_SELF','WORK','LEARN','VISIT','REST_HOME','REST_FRIEND','EXPLORE','REQUEST_WORK']
CURRENT=[18,23,24,10,0,8,32,24]
ENERGY_A=[22,28,30,12,0,12,40,30]
ENERGY_B=[26,30,32,14,0,14,42,32]
EXPERIMENTS={
 'current':{'costs':CURRENT,'pressure':False},
 'energy_A':{'costs':ENERGY_A,'pressure':False},
 'energy_B':{'costs':ENERGY_B,'pressure':False},
 'fatigue_only':{'costs':CURRENT,'pressure':True},
 'A_plus_fatigue':{'costs':ENERGY_A,'pressure':True},
 'B_plus_fatigue':{'costs':ENERGY_B,'pressure':True},
 'A_refined':{'costs':[22,28,30,12,0,12,38,30],'pressure':True},
}
ORIGINAL_VARIANTS=set(EXPERIMENTS)-{'A_refined'}
PRESSURE={'TRAIN_SELF':5,'LEARN':8,'VISIT':2,'REST_HOME':-40,'REST_FRIEND':-15,'EXPLORE':12,'REQUEST_WORK':8}
PREFERRED={0:['WORK','TRAIN_SELF','REST_FRIEND','REST_HOME'],1:['WORK','TRAIN_SELF','TRAIN_SELF','REST_FRIEND'],
 2:['TRAIN_SELF','TRAIN_SELF','TRAIN_SELF','REST_FRIEND'],3:['WORK','WORK','WORK','REST_FRIEND'],
 4:['WORK','WORK','LEARN','REST_FRIEND'],5:['VISIT','VISIT','TRAIN_SELF','REST_FRIEND'],
 6:['EXPLORE','WORK','TRAIN_SELF','REST_FRIEND'],7:['WORK','REST_FRIEND','REST_HOME','REST_HOME'],
 8:['WORK','WORK','TRAIN_SELF','REST_FRIEND'],9:['WORK','TRAIN_SELF','TRAIN_SELF','REST_FRIEND'],
 10:['WORK','REST_FRIEND','REST_FRIEND','REST_FRIEND'],11:['WORK','TRAIN_SELF','TRAIN_SELF','REST_HOME']}

def source_for_variant(original:dict,variant_id:str)->dict:
    experiment=EXPERIMENTS[variant_id]
    source=copy.deepcopy(original)
    costs=dict(zip(MODES,experiment['costs']))
    for activity in source['activities'].values():
        mode=activity['mode'];activity['resource']['energyCost']=costs[mode]
        if experiment['pressure']:
            activity['resource']['fatigueDelta']=(activity['resource']['fatigueDelta']+2 if mode=='WORK' else PRESSURE[mode])
    return source

def verify_frozen_projection(verifier,scenario,source):
    """Rebuild pre-commit wage projection independently, including full Explore XP."""
    grouped={}
    for row in scenario['rows']:
        if row['kind']=='activity':grouped.setdefault(row['half'],[]).append(row)
    plans={p['half']:p for p in scenario.get('plans',[])}
    diagnostics=[]
    for half,rows in grouped.items():
        first=base.normalized_state(rows[0]['before'])
        projected=copy.deepcopy(first['stats'])
        energy=reserved=0
        for row in rows:
            card=source['activities'][row['activityId']]
            resource=card['resource']
            energy+=resource['energyCost'];reserved+=max(0,-resource['goldDeltaBase'])
            if resource['isWage']:
                expected=projected[resource['efficiencyStatId']]['value']
                verifier.check(row.get('wageProjectionValue')==expected,
                    scenario['id']+'/'+str(half)+': frozen wage projection differs from independent full-plan projection')
                verifier.coverage['independentWageProjections']+=1
            grants=copy.deepcopy(card['grants'])
            if row.get('birthdayXpBonus'):
                for grant in grants:grant['xp']+=grant['xp']*25//100
            # Explore initially reserves its complete vector. Its actual elapsed-time
            # scaling must not change later wages frozen when the plan was confirmed.
            for grant in grants:
                old=projected[grant['statId']]
                value,xp,_=base.growth(old['value'],old['xp'],grant['xp'],source['profile'])
                projected[grant['statId']]={'value':value,'xp':xp}
            if card['mode']=='EXPLORE':
                amount=scenario['explorationXp'];full=sum(g['xp'] for g in card['grants'])
                scaled=[g['xp']*amount//full for g in card['grants']]
                fractions=[g['xp']*amount%full for g in card['grants']]
                left=amount-sum(scaled)
                for i in sorted(range(len(scaled)),key=lambda i:(-fractions[i],i))[:left]:scaled[i]+=1
                expected={g['statId']:scaled[i] for i,g in enumerate(card['grants'])}
                verifier.check(base.canonical_grants(row['grants'])==expected,
                    scenario['id']+'/'+str(half)+': Explore largest-remainder allocation differs')
                verifier.coverage['independentExploreAllocations']+=1
        if half in plans:
            plan=plans[half]
            for key,value in [('budget',first.get('energyBudget',first['energy'])),('startGold',first['gold']),('energy',energy),('reservedGold',reserved),('unusedEnergy',rows[-1]['after']['energy'])]:
                verifier.check(plan[key]==value,scenario['id']+'/'+str(half)+': exported plan '+key+' differs from ledger')
            verifier.check(plan['activities']==[r['activityId'] for r in rows],scenario['id']+'/'+str(half)+': exported plan order differs')
            preferred_energy=sum(next(a['resource']['energyCost'] for a in source['activities'].values() if a['mode']==mode) for mode in PREFERRED[int(scenario['preset'])])
            verifier.check(plan['requestedEnergy']==preferred_energy,scenario['id']+'/'+str(half)+': declared preferred-mode cost differs')
            verifier.check(plan['requestedOverBudget']==(preferred_energy>first.get('energyBudget',first['energy'])),scenario['id']+'/'+str(half)+': declared preferred-mode over-budget flag differs')
        diagnostics.append({'half':half,'budget':first.get('energyBudget',first['energy']),'used':energy,
                            'unused':rows[-1]['after']['energy'],'startingFatigue':first['fatigue'],
                            'preferredModeComboOverBudget':preferred_energy>first.get('energyBudget',first['energy'])})
    capacity=sum(x['budget'] for x in diagnostics);spent=sum(x['used'] for x in diagnostics)
    return {'id':scenario['id'],'preset':scenario.get('preset'),'birthdayOffset':scenario.get('birthdayOffset'),
            'explorationXpInput':scenario.get('explorationXp'),'plans':len(diagnostics),'capacity':capacity,'used':spent,
            'unused':capacity-spent,'utilizationPercent':100*spent/capacity,
            'meanUnused':(capacity-spent)/len(diagnostics),
            'budgetHistogram':dict(Counter(str(x['budget']) for x in diagnostics)),
            'plansUnusedAtLeast20':sum(x['unused']>=20 for x in diagnostics),
            'plansAtLeast90Percent':sum(x['used']>=x['budget']*.9 for x in diagnostics),
            'preferredModeComboOverBudget':sum(x['preferredModeComboOverBudget'] for x in diagnostics),
            'maxStartFatigue':max(x['startingFatigue'] for x in diagnostics)}

def verify_baseline_parity(verifier,data):
    path=ORIGINAL_REVIEW/'models.json'
    original=json.loads(path.read_text(encoding='utf-8-sig'))
    verifier.check(original['status']=='PASS','Original controlled baseline is not complete')
    for key in ['xpToMaximum','definitionHash','tutorialXp']:
        verifier.check(data[key]==original[key],'Current replay changed baseline '+key)
    verifier.check(data['activities']==original['activities'],'Current replay changed original forty-six activity exports')
    by_id={s['id']:s for s in data['scenarios']}
    for old in original['scenarios']:
        new=by_id[old['id']]
        for key,value in old.items():
            if key in ('scope','name'):continue
            if key=='plans':
                stripped=[{k:p[k] for k in old_plan} for p,old_plan in zip(new['plans'],value)]
                verifier.check(len(new['plans'])==len(value) and stripped==value,'Current replay differs from original plan reservations '+old['id'])
            else:verifier.check(new[key]==value,'Current replay differs from original '+old['id']+'/'+key)
        verifier.coverage['currentBaselineParityScenarios']+=1
    return {'originalPath':str(path),'originalSha256':base.digest(path),'scenarios':len(original['scenarios']),
            'method':'All original numeric/ledger/plan/initial/final fields compared; display name, scope and newly added candidate metadata ignored.'}

def verify_variant(path:Path,variant_id:str,source:dict,expected_ids:set)->dict:
    data=json.loads(path.read_text(encoding='utf-8-sig'))
    expected=EXPERIMENTS[variant_id]
    variant_source=source_for_variant(source,variant_id)
    verifier=base.Verifier(variant_source)
    verifier.check(data.get('status') in ('PASS','Succeeded'),'Unity candidate export is incomplete or failed')
    tuning=data.get('tuning') or {}
    verifier.check(tuning.get('id')==variant_id,'Candidate ID differs from independent experiment declaration')
    verifier.check(tuning.get('costs')==expected['costs'],'Candidate energy vector differs from independent declaration')
    verifier.check(tuning.get('pressure') is expected['pressure'],'Candidate fatigue pressure switch differs from independent declaration')
    verifier.check(data.get('growthProfile')==source['profile']['id'],'Candidate changed growth profile')
    seed=json.loads((ORIGINAL_REVIEW/'actual-tutorial-seed.json').read_text(encoding='utf-8-sig'))
    seed_player=base.normalized_state(json.loads((ORIGINAL_REVIEW/'actual-tutorial-player.json').read_text(encoding='utf-8-sig')))
    verifier.check(data.get('definitionHash')==seed['progressionDefinitionHash'],'Candidate changed immutable growth definition hash')
    verifier.check(data.get('tutorialXp')==base.cumulative_state_xp(seed_player['stats'],source['profile']),'Candidate tutorial XP summary differs from independently priced seed stats')
    verifier.check(data.get('xpToMaximum')==sum(source['profile']['baseCost']+(v-10)//source['profile']['stepSize'] for v in range(10,100)),
                   'Candidate XP-to-cap summary differs from source arithmetic')
    verifier.catalog(data['activities'])
    for activity in data['activities']:
        card=variant_source['activities'][activity['id']]
        for key in ['isWage','efficiencyStatId','wageBonusPercent']:
            value=activity['resource'].get(key)
            if key=='efficiencyStatId':value=base.uid(value)
            verifier.check(value==card['resource'][key],'Candidate changed source resource identity '+activity['id']+'/'+key)
        verifier.check(activity['owner']==card['owner'],'Candidate changed activity NPC owner '+activity['id'])
    scenarios=data['scenarios']
    verifier.check(len(scenarios)==28,'Expected all twenty-eight original controlled policies')
    verifier.check({s['id'] for s in scenarios}==expected_ids,'Candidate dropped or renamed a controlled route')
    diagnostics=[]
    for scenario in scenarios:
        declared=scenario.get('variant',scenario.get('variance'))
        if declared is not None:verifier.check(declared==variant_id,'Scenario variant ID differs from enclosing experiment')
        verifier.scenario(scenario)
        diagnostics.append(verify_frozen_projection(verifier,scenario,variant_source))
    parity=verify_baseline_parity(verifier,data) if variant_id=='current' else None
    return {'status':'PASS' if not verifier.failures else 'FAIL','variantId':variant_id,'experiment':expected,
            'ledgerPath':str(path),'ledgerSha256':base.digest(path),'assertions':verifier.assertions,
            'coverage':dict(verifier.coverage),'failures':verifier.failures,'notes':verifier.notes,
            'routeMetrics':verifier.route_metrics,'energyDiagnostics':diagnostics,'currentBaselineParity':parity}

def main():
    parser=argparse.ArgumentParser()
    parser.add_argument('--source-root',type=Path,default=ROOT)
    parser.add_argument('--review-dir',type=Path,default=REVIEW)
    parser.add_argument('--output',type=Path)
    args=parser.parse_args();out=args.review_dir;out.mkdir(parents=True,exist_ok=True)
    output=args.output or out/'independent_tuning_verification.json'
    source=base.load_source(args.source_root)
    actual_costs=[next(m['energyCost'] for m in source['policy']['modes'] if base.uid(m['modeId'])==mode) for mode in MODES]
    if actual_costs!=CURRENT:raise ValueError('Production base energy costs changed before independent verification')
    old=json.loads((ORIGINAL_REVIEW/'independent_verification.json').read_text(encoding='utf-8-sig'))
    if old['sourceHashes']!=source['sourceHashes']:raise ValueError('Production source hashes changed from independently verified baseline')
    expected_ids={m['id'] for m in old['routeMetrics']}
    report={'status':'RUNNING','sourceHashes':source['sourceHashes'],'profile':source['profile'],
            'originalVerifierSha256':base.digest(MODULE),'candidateVerifierSha256':base.digest(Path(__file__)),
            'independentDeclarations':EXPERIMENTS,
            'pressureFatigueByMode':PRESSURE,'pressureWorkFatigueAdded':2,'variants':[],
            'productionNumbersChanged':False,'ownerSaveAccess':False,
            'limits':['Seven experimental overlays, not approved tuning or naturally observed user frequency.',
                      'Actual UI tutorial8 slots are common and unchanged. Subsequent88 slots use controlled domain policies.',
                      'Numeric gates, eligibility, authored dialogue and event-depth semantics retain their separate Unity/source audit.',
                      'Verifier reads current production authoring independently then applies a pinned candidate declaration; it does not trust exported candidate inputs.',
                      'Preferred-mode over-budget is a static desired-combination test. It is not the count of actual UI rejections: books, locked activities and affordability can also change the chosen plan.']}
    try:
        suite_path=out/'suite.json'
        suite=json.loads(suite_path.read_text(encoding='utf-8-sig'))
        if suite.get('status')!='PASS' or {v['id'] for v in suite.get('variants',[])}!=ORIGINAL_VARIANTS or any(v.get('status')!='PASS' or v.get('scenarios')!=28 for v in suite.get('variants',[])):
            raise ValueError('Original Unity candidate suite is incomplete or differs from declared six-variant experiment')
        report['suiteSha256']=base.digest(suite_path)
        refined_suite_path=out/'refined_suite.json'
        refined=json.loads(refined_suite_path.read_text(encoding='utf-8-sig'))
        if refined.get('status')!='PASS' or {v['id'] for v in refined.get('variants',[])}!={'A_refined'} or any(v.get('status')!='PASS' or v.get('scenarios')!=28 for v in refined.get('variants',[])):
            raise ValueError('Refined Unity candidate suite is incomplete or differs from the one declared addition')
        report['refinedSuiteSha256']=base.digest(refined_suite_path)
        preserved={}
        for variant_id in ORIGINAL_VARIANTS:
            previous_path=out/('independent_tuning_'+variant_id+'.json')
            if previous_path.exists():
                previous=json.loads(previous_path.read_text(encoding='utf-8-sig'))
                current_sha=base.digest(out/('variant_models_'+variant_id+'.json'))
                if previous.get('ledgerSha256')!=current_sha:raise ValueError('Original six-variant native ledger changed: '+variant_id)
                preserved[variant_id]=current_sha
        report['preservedOriginalLedgerHashes']=preserved
        for variant_id in EXPERIMENTS:
            path=out/('variant_models_'+variant_id+'.json')
            if not path.exists():raise FileNotFoundError('Candidate is not ready: '+path.name)
            result=verify_variant(path,variant_id,source,expected_ids)
            (out/('independent_tuning_'+variant_id+'.json')).write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
            report['variants'].append(result)
        report['assertions']=sum(r['assertions'] for r in report['variants'])
        coverage=Counter()
        for result in report['variants']:coverage.update(result['coverage'])
        report['coverage']=dict(coverage)
        report['status']='PASS' if all(r['status']=='PASS' for r in report['variants']) else 'FAIL'
    except Exception as error:
        report['status']='FAIL';report['failure']=str(error)
    output.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'status':report['status'],'assertions':report.get('assertions'),
                      'coverage':report.get('coverage'),'failure':report.get('failure'),
                      'variants':[{'id':r['variantId'],'status':r['status'],'failures':r['failures'][:10]} for r in report['variants']]},ensure_ascii=False))
    return 0 if report['status']=='PASS' else 1

if __name__=='__main__':raise SystemExit(main())
