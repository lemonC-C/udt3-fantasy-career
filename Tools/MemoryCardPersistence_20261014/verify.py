from pathlib import Path
import hashlib,json,re,shutil
root=Path(__file__).resolve().parents[2];task=Path(__file__).resolve().parent
isolated=Path('D:/CodexData/temp/UDT3-Training422-20261013')
core_isolated=Path('D:/CodexData/temp/UDT3-SeedCalendar-Retry-20261006/Project')
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
before=json.loads((task/'GAME-BEFORE.json').read_text(encoding='utf-8'))
changed=[];protected=[];missing=[]
for rel,info in before.items():
    p=root/'Assets/_UDT3'/rel
    if not p.exists():missing.append(rel)
    elif digest(p)!=info['sha256']:changed.append('Assets/_UDT3/'+rel)
    else:protected.append(rel)
new=['Assets/_UDT3/'+str(p.relative_to(root/'Assets/_UDT3')).replace('\\','/') for p in (root/'Assets/_UDT3').rglob('*') if p.is_file() and str(p.relative_to(root/'Assets/_UDT3')).replace('\\','/') not in before]
source=sorted(changed+new)
parity=[]
for rel in source:
    p=root/rel;q=isolated/rel
    parity.append({'path':rel,'production':digest(p),'isolated':digest(q) if q.exists() else None,'match':q.exists() and digest(p)==digest(q)})
    output=task/'final-source'/rel;output.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,output)
owner=Path('C:/Users/미디어사역자/AppData/LocalLow/DefaultCompany/UDT3')
owner_before=json.loads((task/'OWNER-SAVES-BEFORE.json').read_text(encoding='utf-8'))
owner_after={str(p.relative_to(owner)).replace('\\','/'):{'sha256':digest(p),'mtime':p.stat().st_mtime_ns} for p in owner.rglob('*') if p.is_file()}
rule=(task/'rules06.log').read_text(encoding='utf-8-sig',errors='replace')
core=(task/'core03.log').read_text(encoding='utf-8-sig',errors='replace')
passes=[line for line in rule.splitlines() if '[UDT3]' in line and 'AUDIT PASS' in line]
core_passes=[line for line in core.splitlines() if '[UDT3]' in line and ('CANDIDATE AUDIT PASS' in line or 'MEMORY SAVE18 CORE REGRESSION PASS' in line)]
errors=[line for log in [rule,core] for line in log.splitlines() if re.search(r'error CS|InvalidOperationException:|AUDIT FAIL|Aborting batchmode',line)]
assert 'MEMORY SAVE18 REGRESSION SUITE PASS' in rule and 'return code 0' in rule
assert 'MEMORY SAVE18 CORE REGRESSION PASS' in core and 'return code 0' in core
assert not errors and not missing and all(x['match'] for x in parity) and owner_before==owner_after
assert all('/Scripts/' in x for x in changed+new), 'Unexpected gameplay content/scene change'
report={'status':'PASS','workflow':'W7 in progress; W8 persistence foundation prepared','completedMajorMilestones':7,'majorMilestoneTotal':13,'percentage':round(7/13*100,2),'saveVersion':18,
        'scope':'Generic ownership persistence, not prologue/card grants, deck or production combat connection',
        'ruleLog':'rules06.log','coreLog':'core03.log','checks':passes,'coreChecks':core_passes,
        'unexpectedErrors':errors,'existingProtectedFiles':len(protected),'changedFiles':changed,'newFiles':new,
        'sourceParityCount':len(parity),'sourceParity':parity,'ownerSaveFiles':len(owner_after),'ownerSaveContentAndMtimeUnchanged':True,
        'historicalFixtureProject':str(core_isolated),'currentRuleProject':str(isolated),
        'nativeUiRerun':False,'uiAndNarrativeDataChanges':False,'productionGrantConnected':False,'ownerPlayConfirmation':'NOT_REQUESTED_FOR_STORAGE_ONLY',
        'earlierFailuresPreserved':['rules01.log: invalid old-version fixture included modern dialogue state','core01.log: legacy audit required two-event catalog','core02.log: legacy registry fixture run against expanded current data','rules04.log: Unity silently initialized absent ownership field; fixed with structural raw JSON checks']}
(task/'FINAL-VERIFICATION.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
(task/'SOURCE-MANIFEST.json').write_text(json.dumps(parity,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:report[k] for k in ['status','saveVersion','existingProtectedFiles','sourceParityCount','ownerSaveFiles','ownerSaveContentAndMtimeUnchanged']},ensure_ascii=False))
