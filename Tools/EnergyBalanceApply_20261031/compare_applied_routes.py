from pathlib import Path
import json,hashlib
OUT=Path('D:/unity/project/UDT3/Review/energy_balance_apply_20261031')
EXPECTED=Path('D:/unity/project/UDT3/Review/energy_balance_tuning_20261031/variant_models_A_refined.json')
actual=json.loads((OUT/'models.json').read_text(encoding='utf-8-sig'))
expected=json.loads(EXPECTED.read_text(encoding='utf-8-sig'))
receipt={'status':'RUNNING','assertions':0,'scenarios':0,'activities':0,'plans':0,'inputOverlay':False,'ownerSaveAccess':False,'differences':[]}
def need(value,label):
    receipt['assertions']+=1
    if not value:receipt['differences'].append(label)
def identity(s):return s['preset'],s['explorationXp'],s['birthdayOffset']
need(actual['status']==expected['status']=='PASS','Engine run status')
old={identity(s):s for s in expected['scenarios']}
need(len(actual['scenarios'])==len(old)==28,'28 matched scenario identities')
for s in actual['scenarios']:
    e=old[identity(s)]
    for key in ['initial','final','awardedXp','extraWages','extraXp','spendingOnBooks','requestedReplacements','budgetLimitedPlans','cashLimitedPlans','unlockedEnd','lessonCount','workCount','trainingCount','friendCount','visitCount','restCount','exploreCount','rows']:
        need(s[key]==e[key],f'{identity(s)}:{key}')
    need(len(s['plans'])==len(e['plans']),f'{identity(s)}:plan count')
    for i,(p,q) in enumerate(zip(s['plans'],e['plans'])):
        for key,value in p.items():need(value==q[key],f'{identity(s)}:plan{i}:{key}')
    receipt['scenarios']+=1;receipt['activities']+=s['modeledSlots'];receipt['plans']+=len(s['plans'])
receipt['status']='PASS' if not receipt['differences'] else 'FAIL'
receipt['expectedSha256']=hashlib.sha256(EXPECTED.read_bytes()).hexdigest()
receipt['appliedSha256']=hashlib.sha256((OUT/'models.json').read_bytes()).hexdigest()
(OUT/'applied-route-parity.json').write_text(json.dumps(receipt,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
print(json.dumps({k:v for k,v in receipt.items() if k not in ['expectedSha256','appliedSha256']},ensure_ascii=True))
assert receipt['status']=='PASS'
