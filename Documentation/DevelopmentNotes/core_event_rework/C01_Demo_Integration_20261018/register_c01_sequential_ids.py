"""Append the delegated C01 v3 IDs; retain every pre-existing ledger entry verbatim."""
import hashlib
import json
from pathlib import Path
import re

project = Path('D:/unity/project/UDT3/UDT3')
ledger_path = project / 'Tools/RegistryValidation_20261006/canon-source-ledger.json'
targets_path = project / 'Tools/RegistryValidation_20261006/semantic-targets.json'
seed_path = project / 'Assets/_UDT3/Resources/CoreEvents/C01_SequentialV3.seed.json'
seed = json.loads(seed_path.read_text(encoding='utf-8-sig'))
original_bytes = ledger_path.read_bytes()
text = original_bytes.decode('utf-8-sig')
newline = '\r\n' if '\r\n' in text else '\n'
original = json.loads(text)
known = {entry['id']: entry for entry in original['entries']}
adopted = {}
def infer(value):
    for prefix, kind in [('EV_CORE_', 'CoreEvent'), ('JOB_', 'Job'), ('STAT_', 'Stat'), ('AXIS_', 'StyleAxis'),
        ('STYLE_', 'StyleSide'), ('NPC_', 'Npc'), ('FRIEND_', 'Friend'), ('LOC_', 'Location'), ('N_', 'Node'),
        ('CHO_', 'Choice'), ('SET_', 'ChoiceSet'), ('OP_', 'Operation'), ('MEM_', 'Memory'), ('GATE_', 'Gate'),
        ('RES_', 'ResultState'), ('DLG_', 'Dialogue'), ('CUE_', 'SceneCue')]:
        if value.startswith(prefix): return kind
    raise ValueError('Unclassified delegated C01 ID: ' + value)
def add(value):
    if not value or value in {'SCENE', 'RESPONSIBILITY_CHOICE', 'STYLE_CHOICE', 'STAT_GATE_BASIC', 'STAT_GATE_DEEP',
        'RESULT', 'COMPLETE', 'BASIC', 'DEEP', 'ADD_JOB_SELECTION', 'ADD_STYLE_OBSERVATION', 'SET_MEMORY_TAG', 'SET_NPC_MEMORY_TAG'}: return
    if value in known:
        return
    kind = infer(value)
    assert re.fullmatch('[A-Z][A-Z0-9_]*', value), value
    if value in adopted: assert adopted[value]['kind'] == kind
    adopted[value] = {'id':value, 'kind':kind, 'status':'ApprovedExisting',
        'source':'Tools/CoreC01Sequential_20261018/delegated-id-adoption.json#exactIds',
        'notes':'Adopted under the existing owner delegation for C01 implementation IDs. New manuscript-v2/contentVersion3 identity only; legacy IDs and saved S/N/T/F evidence are preserved without aliasing. No new reward or relationship score.'}
def walk(value):
    if isinstance(value, dict):
        if set(value) == {'value'}: add(value['value'])
        else:
            for child in value.values(): walk(child)
    elif isinstance(value, list):
        for child in value: walk(child)
walk(seed)
for operation in seed['resultOperations']:
    if operation['type']['value'] == 'SET_NPC_MEMORY_TAG': add(operation['value'])
for node in seed['nodes']:
    if node['nodeType']['value'] != 'COMPLETE': add('MEM_C01_V3_DONE_' + node['nodeId']['value'].removeprefix('N_C01_V3_'))
for role in 'ABCD':
    for side in 'JP': add('MEM_C01_V3_ACTION_METHOD_' + role + '_' + side)
for action in ['REMOVE_HEAVY_BRANCH_WITH_LEVER_SUPPORT', 'ALIGN_EXISTING_GATE_PIN_GUIDE', 'TEST_ONE_GATE_OPEN_CLOSE', 'MOVE_LARGE_SUPPORT_STONE_TO_LOCAL_BASE']:
    add('MEM_C01_V3_ACTION_' + action)
for gate in ['A_BASIC', 'A_DEEP', 'B_BASIC']:
    for decision in ['USE', 'SKIP']: add('MEM_C01_V3_DECISION_' + gate + '_' + decision)
add('MEM_C01_V3_ENTERED')
add('MEM_C01_V3_NAME_WAS_KNOWN')

def guid(relative): return re.search(r'^guid: (\w+)', Path(str(project / relative)+'.meta').read_text(encoding='utf-8-sig'), re.M).group(1)
asset_path = 'Assets/_UDT3/Resources/CoreEvents/C01_SequentialV3.asset'
historical = [
    {'path':'Assets/_UDT3/Data/CoreEvents/C01_Phase7.asset', 'guid':guid('Assets/_UDT3/Data/CoreEvents/C01_Phase7.asset'),
     'source':'Tools/CoreC01Sequential_20261018/delegated-id-adoption.json#resumeOnlyAssets — contentVersion2 keeps its original S/N and T/F meaning for existing saves.'},
    {'path':'Assets/_UDT3/Data/CoreEvents/C01_Test.asset', 'guid':guid('Assets/_UDT3/Data/CoreEvents/C01_Test.asset'),
     'source':'Tools/CoreC01Sequential_20261018/delegated-id-adoption.json#resumeOnlyAssets — earlier preserved C01 test baseline; no fresh production entry or semantic rewrite.'}]
for item in historical:
    assert not any(old['path']==item['path'] and old['guid']!=item['guid'] for old in original.get('historicalCoreAssets',[]))
historical = [item for item in historical if not any(old['path']==item['path'] for old in original.get('historicalCoreAssets',[]))]

adoption_path = project / 'Tools/CoreC01Sequential_20261018/delegated-id-adoption.json'
adoption_path.parent.mkdir(parents=True, exist_ok=True)
adoption = {'artifactKind':'C01SequentialDelegatedIdAdoption', 'dateLocal':'2026-10-18 Asia/Seoul',
    'authority':'Existing user delegation of all new implementation IDs for C01; reconfirmed by root for this production integration. This records the delegation and the exact adopted IDs, not a new Notion Registry LOCK.',
    'scope':'Only C01 manuscript v2 / runtime contentVersion3 and its per-node/action/decision memory receipts. No changes to existing IDs, legacy raw observations, rewards or relationship scores.',
    'notionRegistryLockDeclared':False, 'contentSchemaVersion':2, 'contentVersion':3, 'eventId':'EV_CORE_C01',
    'manuscriptPath':'N:/개인/0게임개발/UDT3/output/core_event_rework/C01_Manuscript_Sequential_v2_20261018/C01_sequential_manuscript_v2_REVIEW.json',
    'manuscriptSha256':'1fe7a485b10d95ea7879895e86c5d87822c098e7c9354d36af5cea9c4ecd82c9',
    'currentAsset':{'path':asset_path,'guid':guid(asset_path),'selection':'C01ContentVersionResolver.ForNewEntry'},
    'resumeOnlyAssets':historical, 'exactIds':list(adopted.values()), 'exactIdCount':len(adopted),
    'existingLedgerEntriesBefore':len(original['entries']), 'existingLedgerEntriesPreserved':True,
    'runtimeSaveVersionChanged':False, 'seedSha256':hashlib.sha256(seed_path.read_bytes()).hexdigest()}
if adoption_path.exists(): raise RuntimeError('Adoption evidence already exists; inspect it rather than overwriting.')
adoption_path.write_text(json.dumps(adoption, ensure_ascii=False, indent=2)+'\n',encoding='utf-8')

def append_array(document, key, additions):
    if not additions: return document
    match = re.search(r'^  "'+re.escape(key)+r'":\s*\[',document,re.M)
    assert match, key
    start = document.index('[',match.start())
    previous,end = json.JSONDecoder().raw_decode(document[start:])
    close = start + end - 1
    prefix = document[:close].rstrip()
    content = [json.dumps(item, ensure_ascii=False, indent=2) for item in additions]
    rendered = (','+newline if previous else newline) + (','+newline).join(newline.join('    '+line for line in item.splitlines()) for item in content)
    return prefix + rendered + newline + '  ' + document[close:]
source = {'source':'Tools/CoreC01Sequential_20261018/delegated-id-adoption.json',
    'sha256':hashlib.sha256(adoption_path.read_bytes()).hexdigest(), 'declaredStatus':'OWNER_DELEGATED_C01_IMPLEMENTATION_ID_AUTHORITY',
    'scope':'C01 manuscript v2 / contentVersion3; current fresh-entry graph and exact legacy resume scopes only.', 'exactIdCount':len(adopted), 'cacheOnly':False}
text = append_array(text,'sources',[source])
text = append_array(text,'entries',list(adopted.values()))
text = append_array(text,'historicalCoreAssets',historical)
text = append_array(text,'sourceInputs',['Tools/CoreC01Sequential_20261018/delegated-id-adoption.json'])
result=json.loads(text)
assert result['entries'][:len(original['entries'])] == original['entries']
assert len({entry['id'] for entry in result['entries']}) == len(result['entries'])
ledger_path.write_bytes(text.encode('utf-8'))

# Historical semantic targets remain intact and receive an explicit version.
target_bytes = targets_path.read_bytes()
target_text = target_bytes.decode('utf-8-sig')
target_document = json.loads(target_text)
for expectation in [item for item in target_document['expectations'] if item['eventId']=='EV_CORE_C01']:
    block=json.dumps(expectation,ensure_ascii=False,indent=2)
    # Modify only the four exact C01 blocks, leaving their original values/order/source intact.
    pattern=r'(\{\s*"eventId": "EV_CORE_C01",\s*"selectorKind": "'+re.escape(expectation['selectorKind'])+r'",\s*"selectorId": "'+re.escape(expectation['selectorId'])+r'",)'
    target_text,count=re.subn(pattern,r'\1\n      "contentVersion": 2,',target_text,count=1)
    assert count==1,expectation['selectorId']
new_targets=[]
for role,job in zip('ABCD',['ARTISAN','GUARDIAN','TRADER','MESSENGER']):
    new_targets.append({'eventId':'EV_CORE_C01','contentVersion':3,'selectorKind':'Choice','selectorId':'CHO_C01_V3_RESP_'+role,
        'jobId':'JOB_'+job,'axisId':'AXIS_JP','source':'Tools/CoreC01Sequential_20261018/delegated-id-adoption.json; approved C01 sequential manuscript v2',
        'notes':'Fresh contentVersion3 role '+role+' uses J/P only after actual method performance. The v2 S/N or T/F records remain unchanged and resume with their own definition.'})
target_text=append_array(target_text,'expectations',new_targets)
after_targets=json.loads(target_text)
assert len(after_targets['expectations']) == len(target_document['expectations'])+4
targets_path.write_bytes(target_text.encode('utf-8'))
print(json.dumps({'addedIds':len(adopted),'ledgerEntries':len(result['entries']),'historicalScopesAdded':len(historical),
    'addedSemanticTargets':4,'existingIdsUnchanged':True,'seedChanged':False}))
