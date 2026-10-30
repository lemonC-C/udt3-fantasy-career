from pathlib import Path
import json,hashlib
P=Path(__file__).parent
old=json.loads((P.parent/'C05ResonanceContentReview_20261007/content-review.json').read_text(encoding='utf-8'))['drafts']
old.pop('status')
lock=json.loads((P/'content-lock.json').read_text(encoding='utf-8'))
data=json.loads((P/'binding-review.json').read_text(encoding='utf-8'))
checks=[]
def check(name,passed):
    checks.append({'check':name,'passed':bool(passed)})
    assert passed,name
check('approved text exactly equals previous proposal',lock['content']==old)
check('content hash matches',lock['contentSha256']==hashlib.sha256(json.dumps(old,ensure_ascii=False,sort_keys=True).encode()).hexdigest())
ids=[r['candidate'] for r in data['candidates']]
check('27 unique candidate IDs',len(ids)==len(set(ids))==27)
registry=json.loads((P.parent/'RegistryValidation_20261006/audit-02/registry-report.json').read_text(encoding='utf-8'))
registrytext=json.dumps(registry)
canonical=json.dumps(json.loads((P/'notion-sources.json').read_text(encoding='utf-8')))
sourceFiles=[f for f in (P.parents[1]/'Assets/_UDT3').rglob('*') if f.is_file() and f.suffix in ['.cs','.asset','.json']]
sourceTexts=[f.read_text(encoding='utf-8-sig',errors='replace') for f in sourceFiles]
for r in data['candidates']:
    check(r['candidate']+' unregistered in audited Registry and current Assets',r['candidate'] not in registrytext and not any(r['candidate'] in t for t in sourceTexts))
    check(r['candidate']+' explicitly candidate',r['status']=='CANDIDATE_NOT_REGISTERED')
check('exactly 3 operations',len(data['operations'])==3)
for op in data['operations']:
    check(op['operationId']+' references declared candidates',all(op[k] in ids for k in ['operationId','sourceChoiceId','atNode']))
    check(op['operationId']+' event is C05',op['sourceEventId']=='EV_CORE_C05')
for op in data['operations'][1:]:
    check(op['operationId']+' style payload matches existing convention',op['type']=='ADD_STYLE_OBSERVATION' and op['key']=='AXIS_JP' and op['value'] in ['STYLE_J','STYLE_P'])
check('no axis approval inferred',data['axisProposal']['approved'] is False)
check('no runtime ready claim',data['runtimeReady'] is False)
check('shared bindings explicitly unbound',data['unboundExistingCommonNode'] is None and data['unboundExistingResponsibilitySet'] is None)
for name in ['EV_CORE_C05','JOB_GUARDIAN','AXIS_JP','STYLE_J','STYLE_P']:
    check(name+' exists in CURRENT Notion Registry',name in canonical)
assets=P.parents[1]/'Assets'
before=json.loads((P/'production-before.json').read_text(encoding='utf-8'))
after={str(f.relative_to(assets)).replace('\\','/'):hashlib.sha256(f.read_bytes()).hexdigest() for f in assets.rglob('*') if f.is_file()}
check('all Production Assets preserved',before==after)
report={'status':'PASS_DOCUMENT_CONTRACT_ONLY','checksPassed':len(checks),'candidateIds':len(ids),'operationCandidates':3,'assetsCompared':len(after),'changedAssets':0,'saveVersion':16,'runtimeActivated':False,'checks':checks}
(P/'validation.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:v for k,v in report.items() if k!='checks'}))
