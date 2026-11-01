from pathlib import Path
import collections,hashlib,json,re
HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[2]
source_path=ROOT/'Tools/W7WorldConnection_20261007/callback-source-inventory.json'
resource_path=HERE/'Assets/_UDT3/Resources/Callbacks/ApprovedSourceV1.json'
s=json.loads(source_path.read_text(encoding='utf-8-sig'));d=json.loads(resource_path.read_text(encoding='utf-8'))
checks=[]
def need(ok,label):
    checks.append(label)
    if not ok:raise AssertionError(label)
need(len(d['callbacks'])==len(s['callbacks'])==96,'All96 source entries supplied')
need(all(n==8 for n in collections.Counter(c['npcId'] for c in d['callbacks']).values()),'Exactly8 callbacks for each remaining NPC')
line_count=0
for original,actual in zip(s['callbacks'],d['callbacks']):
    label=actual['id']
    need(original['sourceLabel']==label,'Source order '+label)
    need(original['rows']==actual['sourceRows'],'All exact text/provenance rows '+label)
    need(original['notice']==actual['sourceNotice'],'Original authority notice '+label)
    for line in actual['lines']+actual['deferredVariantLines']:
        at=line['sourceRow'];row=original['rows'][at]
        need((line['source'],line['page'],line['line'])==(row['source'],row['page'],row['line']),'Exact speaker-row provenance '+label)
        text=row['text'];paired='|' not in text
        expected=original['rows'][at+1]['text'].strip() if paired else text.split('|',1)[1].strip()
        need(line['text']==expected,'Exact displayed line '+label);line_count+=1
    if not actual['automaticCurrentCoreWitness']:
        need(bool(actual['requiredContextFacts']) and bool(actual['conservativeReason']),'Unmodeled original context stays gated '+label)
    need(actual['policyStatus']=='CURRENT_DELEGATED_CONSERVATIVE_SOURCE_ADAPTATION_NOT_RETROACTIVE_APPROVAL','No retrospective approval claim '+label)
byid={c['id']:c for c in d['callbacks']}
need([l['text'] for l in byid['RHODA-CB4']['lines']]==['그 노래의 빠진 절은 아직 함부로 채우지 않았어.','남아 있는 부분으로 어떻게 이어갔는지는 따로 남겨뒀고.'],'Rhoda preserves exact missing-verse prose')
need(byid['RHODA-CB4']['coreProof']['eventId']=='EV_CORE_C03' and 'JOB_BARD' not in json.dumps(byid['RHODA-CB4'],ensure_ascii=False),'Rhoda is not reduced to Bard choice')
need(all(v==0 for v in d['rewards'].values()),'Every callback reward contract zero')
report={'status':'PASS_STATIC_SOURCE_FIDELITY_RUNTIME_NOT_EXECUTED','assertions':len(checks),'sourceEntries':96,
    'preservedSourceRows':sum(len(c['sourceRows']) for c in d['callbacks']),'verbatimMainAndDeferredLines':line_count,
    'automaticCoreWitnessEntries':sum(c['automaticCurrentCoreWitness'] for c in d['callbacks']),
    'conservativeContextEntries':sum(not c['automaticCurrentCoreWitness'] for c in d['callbacks']),
    'sourceInventorySha256':hashlib.sha256(source_path.read_bytes()).hexdigest(),
    'resourceSha256':hashlib.sha256(resource_path.read_bytes()).hexdigest(),
    'inventedDialogueLines':0,'runtimeExecuted':False,'ownerSaveRead':False}
out=Path('D:/unity/project/UDT3/Review/prepolish_completion_20261101/callback-source-verification.json')
out.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
print(json.dumps(report,ensure_ascii=False))
