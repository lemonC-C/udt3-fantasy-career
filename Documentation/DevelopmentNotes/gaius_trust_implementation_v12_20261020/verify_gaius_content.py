import json
import hashlib
import re
from pathlib import Path

PROJECT = Path('D:/unity/project/UDT3/UDT3')
OUTPUT = Path(__file__).resolve().parent
DRAFT_PATH = OUTPUT.parent / 'gaius_trust_quest_v11_20261020/gaius_dialogue_draft.json'
source = json.loads(DRAFT_PATH.read_text(encoding='utf-8'))
drafts = source['routine_revisit_drafts'] + [next(n for n in source['draft_nodes'] if n['draft_node_key'] == 'revisit')]
filenames = ['GaiusRoutineRope.json', 'GaiusRoutineWheel.json', 'GaiusRoutineHorseRest.json', 'GaiusRoutineAfterFirstTrust.json']
checks = []


def check(label, success):
    assert success, label
    checks.append(label)


new_ids = set()
new_guids = set()
for filename, draft in zip(filenames, drafts):
    path = PROJECT / 'Assets/_UDT3/Resources/RoutineDialogues' / filename
    raw = path.read_text(encoding='utf-8')
    data = json.loads(raw)
    check(filename + ': ordinary repeat contract', data['ordinaryRevisit'] and data['repeatable'] and data['choiceFree'])
    check(filename + ': actual first conversation prerequisite', data['requiredCompletedSceneId'] == 'DLG_COACHMAN_FIRST_VISIT')
    check(filename + ': explicit pre/post first trust branch', data.get('afterFirstTrust', False) == (filename == 'GaiusRoutineAfterFirstTrust.json'))
    check(filename + ': no ordinal, name or added effect', data['requiredVisitOrdinal'] == 0 and not data.get('requiresActualPlayerName') and not data.get('completionGlobalTagId') and not data.get('situationText'))
    check(filename + ': exact approved draft lines', [x['text'] for x in data['nodes'][0]['lines']] == [x['text'] for x in draft['lines']])
    check(filename + ': single terminal no control input', len(data['nodes']) == 1 and data['nodes'][0]['kind'] == 'End' and not data['nodes'][0]['choices'])
    for key in [data['sceneId'], data['nodes'][0]['nodeId']]:
        check(key + ': unique new identity', key not in new_ids)
        new_ids.add(key)
    guid = re.search(r'^guid: ([0-9a-f]{32})$', path.with_suffix('.json.meta').read_text(), re.M).group(1)
    check(filename + ': distinct import GUID', guid not in new_guids)
    new_guids.add(guid)
    check(filename + ': valid Korean UTF-8 text', '\ufffd' not in raw and not re.search('[\u3040-\u30ff]', raw))

catalog_path = PROJECT / 'Assets/_UDT3/Data/System/ActivityPlanCatalog.asset'
catalog = catalog_path.read_text(encoding='utf-8')
block = re.search(r'  - activityId:\n      value: ACT_LEARN_COACHMAN_CART_ROUTE\n.*?(?=  - activityId:|\Z)', catalog, re.S).group(0)
check('Gaius lesson exact 28+6+6 XP', 'primaryXp: 28' in block and 'STAT_OBSERVATION' in block and 'STAT_INTUITION' in block and block.count('xp: 6') == 2)
check('Gaius lesson affinity4 and new trust star1 only', 'familiarityGain: 4' in block and 'requirementKind: 5' in block and 'requiredRelationStage: 0' in block and 'requiredTrustStars: 1' in block)
before_catalog = (OUTPUT / 'before_content/Assets/_UDT3/Data/System/ActivityPlanCatalog.asset').read_text(encoding='utf-8')
for old in re.findall(r'  - activityId:\n      value: ACT_LEARN_(?!COACHMAN_CART_ROUTE).*?(?=  - activityId:|\Z)', before_catalog, re.S):
    # Root's shared familiarity migration changes every lesson's affinity1 to4.
    # Their XP and old access gates must otherwise retain the exact original block.
    expected = old.replace('    familiarityGain: 1\n', '    familiarityGain: 4\n')
    check('Other lesson XP/access preserved with shared affinity4: ' + old.splitlines()[1].strip(), expected in catalog)
resource = (PROJECT / 'Assets/_UDT3/Data/System/LifeResources_Prototype.asset').read_text(encoding='utf-8')
check('Existing lesson cost remains 60G, energy24, fatigue6', bool(re.search(r'value: LEARN\n    goldDelta: -60\n    energyCost: 24\n    fatigueDelta: 6', resource)))
ledger = json.loads((PROJECT / 'Tools/GAIUS-TRUST-V12-ROUTINE-STABLE-ID-ADDENDUM.json').read_text(encoding='utf-8'))
check('All eight new identities have source-backed local registration', {x['id'] for x in ledger['registeredIds']} == new_ids and ledger['sourceSha256'] == hashlib.sha256(DRAFT_PATH.read_bytes()).hexdigest())
result = {'status': 'STATIC_CONTENT_CHECKS_PASS_NOT_UNITY_EXECUTION', 'count': len(checks), 'checks': checks,
          'limits': 'Source/asset structure only. Runtime eligibility, serialization and UI require isolated Unity acceptance audit.',
          'new_resource_count': 4, 'new_ids': sorted(new_ids), 'new_meta_guids': sorted(new_guids)}
(OUTPUT / 'content_checks.json').write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
print(json.dumps({'status': result['status'], 'checks': len(checks)}, ensure_ascii=True))
