"""Explicit source import. Never rewrites the approved source, old graph, or live catalog."""
import hashlib
import json
from pathlib import Path
import uuid
import yaml

project = Path('D:/unity/project/UDT3/UDT3')
source = Path('N:/개인/0게임개발/UDT3/output/core_event_rework/C01_Manuscript_Sequential_v2_20261018/C01_sequential_manuscript_v2_REVIEW.json')
packet = json.loads(source.read_text(encoding='utf-8-sig'))
groups = {g['id']: g for g in packet['groups']}
g1 = json.loads((project / 'Assets/_UDT3/Resources/CoreRework/C01_G1.json').read_text(encoding='utf-8-sig'))
sid = lambda value='': {'value': value}
nid = lambda value: 'N_C01_V3_' + value
cid = lambda value: 'CHO_C01_V3_' + value
opid = lambda value: 'OP_C01_V3_' + value
setid = lambda value: 'SET_C01_V3_' + value
gateid = lambda value: 'GATE_C01_V3_' + value
speakers = {'PLAYER': 'PLAYER', '가이오': 'NPC_COACHMAN', '디모데': 'FRIEND_TIMOTHY',
            '드보라': 'FRIEND_DEBORAH', '우리야': 'FRIEND_URIYA', '주민': '', '마부': ''}
data = dict(eventId=sid('EV_CORE_C01'), coreOrder=1, displayName='물이 넘친 날',
            contentSchemaVersion=2, contentVersion=3, locationId=sid('LOC_OUTER_WATERWAY_CROSSING'),
            openingNodeId=sid(nid('OPEN_WATER')), nodes=[], responsibilityChoiceSets=[],
            styleChoiceSets=[], statGates=[], resultOperations=[], dialoguePresentationBlocks=[],
            presentationTexts=[], completionPayloads=[])
nodes = {}
def text(key, value): data['presentationTexts'].append(dict(sourceId=sid(key), text=value))
def operation(key, kind, payload, value='', choice=''):
    data['resultOperations'].append(dict(operationId=sid(opid(key)), type=sid(kind),
        key=sid(payload), value=value, sourceEventId=sid('EV_CORE_C01'), sourceChoiceId=sid(choice)))
    return sid(opid(key))
def node(group_id, next_group='', kind='SCENE', choice='', gate='', ops=None):
    group = groups.get(group_id)
    source_beats = (group.get('sourceBeats') or group.get('sourceBeatIds') or []) if group else []
    if not source_beats and group:
        source_beats = [event['sourceBeatId'] for event in group.get('executionTimeline', [])]
    nodes[group_id] = item = dict(nodeId=sid(nid(group_id)), nodeType=sid(kind),
        sceneLocationId=sid('LOC_OUTER_WATERWAY_CROSSING'), dialogueBlockId=sid(),
        sceneCueIds=[sid('CUE_C01_V3_SOURCE_' + b) for b in source_beats], choiceSetId=sid(choice),
        conditionRoutes=[sid(gate)] if gate else [], resultOperationIds=ops or [],
        nextNodeId=sid(nid(next_group) if next_group else ''), presentationMode='ACTION_CARD')
    data['nodes'].append(item)
    if group and group.get('fragments'):
        lines = []
        for fragment in group['fragments']:
            speaker = fragment.get('speaker', '')
            spoken = fragment['mode'] == 'dialogue'
            lines.append(dict(speakerId=sid(speakers.get(speaker, '')), speakerLabel='[PLAYER_NAME]' if speaker == 'PLAYER' else speaker,
                displayRole='PLAYER_DIALOGUE' if speaker == 'PLAYER' else 'NPC_DIALOGUE' if spoken else 'NARRATION', text=fragment['text']))
        data['dialoguePresentationBlocks'].append(dict(dialogueBlockId=sid(), sourceNodeId=sid(nid(group_id)),
            variants=[dict(variantId=sid('DLG_C01_V3_' + group_id), priority=0, conditionType='ALWAYS', conditionKey=sid(),
                conditionValue='', secondaryConditionType='', secondaryConditionKey=sid(), secondaryConditionValue='', fallback=True, lines=lines)],
            allowNarrationGrouping=False))
    return item

opening = ['OPEN_WATER', 'OPEN_DEBORAH', 'OPEN_FRIEND_JOKE', 'OPEN_INCIDENT', 'OPEN_NEEDS']
for index, group in enumerate(opening):
    node(group, opening[index+1] if index+1 < len(opening) else '',
         kind='RESPONSIBILITY_CHOICE' if group == 'OPEN_NEEDS' else 'SCENE',
         choice=setid('RESP') if group == 'OPEN_NEEDS' else '')
responsibilities = []
for role in packet['sourceResponsibilities']:
    r = role['id']
    job = next(g['jobId'] for g in g1['roles'] if g['id'] == r)
    responsibilities.append(dict(choiceId=sid(cid('RESP_' + r)), branchId=r, displayTextKey=sid(cid('RESP_' + r)),
        jobId=sid('JOB_' + job), nextNodeId=sid(nid(r + '_SETUP'))))
    text(cid('RESP_' + r), role['button'])
    job_op = operation(r + '_ADD_JOB', 'ADD_JOB_SELECTION', 'JOB_' + job, choice=cid('RESP_' + r))
    node(r + '_SETUP', kind='STYLE_CHOICE', choice=setid(r + '_STYLE_JP'))
    options = []
    for method in role['methods']:
        side = method['side']
        mid = r + '_' + side
        first = mid + '_ACTION' if r in 'AB' or mid == 'C_J' else 'C_P_EXCHANGE' if mid == 'C_P' else 'D_J_RELAY' if mid == 'D_J' else 'D_P_FIRST_MESSAGE'
        style_op = operation(mid + '_OBSERVE', 'ADD_STYLE_OBSERVATION', 'AXIS_JP', 'STYLE_' + side, cid(mid))
        options.append(dict(choiceId=sid(cid(mid)), displayTextKey=sid(cid(mid)), actionDescriptionKey=sid(),
            styleSide=sid('STYLE_' + side), nextNodeId=sid(nid(first))))
        text(cid(mid), method['button'])
        if r in 'AB':
            node(first, kind='STAT_GATE_BASIC', gate=gateid(r + '_BASIC'), ops=[job_op, style_op])
        elif r == 'C':
            node(first, 'C_RESULT_BASE' if side == 'J' else 'C_P_ADJUST', ops=[job_op, style_op])
            if side == 'P': node('C_P_ADJUST', 'C_RESULT_BASE')
        else:
            node(first, 'D_RESULT_BASE' if side == 'J' else 'D_P_NEW_ARRIVAL', ops=[job_op, style_op])
            if side == 'P': node('D_P_NEW_ARRIVAL', 'D_RESULT_BASE')
    data['styleChoiceSets'].append(dict(choiceSetId=sid(setid(r + '_STYLE_JP')), branchId=r, axis=sid('AXIS_JP'),
        fitness=3, optionLeft=options[0], optionRight=options[1]))
data['responsibilityChoiceSets'].append(dict(choiceSetId=sid(setid('RESP')), options=responsibilities))

node('A_FIRST_RESULT_AND_DISCOVERY', kind='STAT_GATE_DEEP', gate=gateid('A_DEEP'))
for r, depths in [('A', ['BASE', 'BASIC', 'DEEP']), ('B', ['BASE', 'BASIC']), ('C', ['BASE']), ('D', ['BASE'])]:
    for depth in depths:
        group = r + '_RESULT_' + depth
        outcome_op = operation('OUTCOME_' + r + '_' + depth, 'SET_MEMORY_TAG', 'MEM_C01_V3_OUTCOME_' + r + '_' + depth, 'true')
        node(group, 'WORLD_HANDOFF', kind='RESULT', ops=[outcome_op])
        data['completionPayloads'].append(dict(sourceResultNodeId=sid(nid(group)), resultStateId=sid('RES_C01_V3_' + r + '_' + depth),
            statVariantId=sid('RES_C01_V3_' + r + '_' + depth if depth != 'BASE' else ''),
            notableMemoryTagIds=[sid('MEM_C01_V3_OUTCOME_' + r + '_' + depth), sid('MEM_C01_NAME_RECOGNIZED_LOCAL')],
            storyRevealIds=[], npcMemoryOperationId=sid(opid('BRANCH_MEMORY_' + r + '_' + depth)), npcMemoryNpcId=sid('NPC_COACHMAN'),
            npcMemoryTagId=sid('MEM_NPC_COACHMAN_C01_V3_' + r + '_' + depth)))
for key, stat, stage, value, enabled, locked in [
    ('A_BASIC', 'CRAFT', 'BASIC', 16, 'A_FIRST_RESULT_AND_DISCOVERY', 'A_RESULT_BASE'),
    ('A_DEEP', 'CRAFT', 'DEEP', 28, 'A_RESULT_DEEP', 'A_RESULT_BASIC'),
    ('B_BASIC', 'STAMINA', 'BASIC', 16, 'B_RESULT_BASIC', 'B_RESULT_BASE')]:
    choice = packet['abilityChoices'][{'A_BASIC':'A_TIER1_V2','A_DEEP':'A_TIER2_V2','B_BASIC':'B_TIER1_V2'}[key]]
    text(gateid(key), choice['options'][0]['text'])
    text(nid(locked), choice['options'][1]['text'])
    data['statGates'].append(dict(gateId=sid(gateid(key)), stage=sid(stage), statId=sid('STAT_' + stat), requiredValue=value,
        displayWhenLocked=True, publicRequirementTextKey=sid(gateid(key)), enabledNextNodeId=sid(nid(enabled)), lockedNextNodeId=sid(nid(locked))))
name_op = operation('NAME_MEMORY', 'SET_NPC_MEMORY_TAG', 'NPC_COACHMAN', 'MEM_NPC_COACHMAN_C01_V3_NAME_EXCHANGED')
local_name_op = operation('NAME_LOCAL', 'SET_MEMORY_TAG', 'MEM_C01_NAME_RECOGNIZED_LOCAL', 'true')
node('WORLD_HANDOFF', 'NAME_ASK')
node('NAME_KNOWN', 'CLOSE_FRIEND_EXIT', ops=[name_op, local_name_op])
node('NAME_ASK', 'NAME_INTRODUCTION')
node('NAME_INTRODUCTION', 'CLOSE_FRIEND_EXIT', ops=[name_op, local_name_op])
node('CLOSE_FRIEND_EXIT', 'CLOSE_NAME_ECHO')
node('CLOSE_NAME_ECHO', 'COMPLETE')
node('COMPLETE', kind='COMPLETE')

out = project / 'Assets/_UDT3/Resources/CoreEvents'
out.mkdir(parents=True, exist_ok=True)
seed = out / 'C01_SequentialV3.seed.json'
asset = out / 'C01_SequentialV3.asset'
seed.write_text(json.dumps(data, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
wrapper = dict(m_ObjectHideFlags=0, m_CorrespondingSourceObject={'fileID':0}, m_PrefabInstance={'fileID':0},
    m_PrefabAsset={'fileID':0}, m_GameObject={'fileID':0}, m_Enabled=1, m_EditorHideFlags=0,
    m_Script={'fileID':11500000,'guid':'9bebda6e1b3c83b45aaf83e28278aaf8','type':3},
    m_Name='C01_SequentialV3', m_EditorClassIdentifier='Assembly-CSharp::UDT3.Core.CoreEventDefinition', **data)
class Dumper(yaml.SafeDumper):
    def ignore_aliases(self, _): return True
# Unity's text serializer stores bool fields as numeric 0/1, not YAML true/false.
Dumper.add_representer(bool, lambda dumper, value: dumper.represent_int(int(value)))
asset.write_text('%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n--- !u!114 &11400000\n' +
    yaml.dump({'MonoBehaviour':wrapper}, Dumper=Dumper, allow_unicode=True, sort_keys=False, width=160), encoding='utf-8')
for path in [seed, asset]:
    meta = Path(str(path) + '.meta')
    if not meta.exists():
        importer = 'NativeFormatImporter:\n  externalObjects: {}\n  mainObjectFileID: 11400000\n' if path == asset else 'TextScriptImporter:\n  externalObjects: {}\n'
        meta.write_text('fileFormatVersion: 2\nguid: ' + uuid.uuid4().hex + '\n' + importer + '  userData: \n  assetBundleName: \n  assetBundleVariant: \n', encoding='utf-8')
manifest = dict(version='C01_PRODUCTION_SEQUENTIAL_V3', sourcePath=str(source),
    sourceSha256=hashlib.sha256(source.read_bytes()).hexdigest(), contentSchemaVersion=2, contentVersion=3,
    seedPath=str(seed), seedSha256=hashlib.sha256(seed.read_bytes()).hexdigest(), assetPath=str(asset),
    nodes=len(data['nodes']), groups=len(data['dialoguePresentationBlocks']), gates=len(data['statGates']),
    rewardDelta=dict(xp=0,gold=0,trust=0,cards=0), preservedLegacyCatalog=True)
Path(__file__).with_name('c01_data_import_manifest.json').write_text(json.dumps(manifest, ensure_ascii=False, indent=2)+'\n', encoding='utf-8')
print(json.dumps(manifest, ensure_ascii=False))
