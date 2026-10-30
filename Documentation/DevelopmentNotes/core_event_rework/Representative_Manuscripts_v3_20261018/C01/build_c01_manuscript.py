import copy
import hashlib
import json
import os
import uuid
from pathlib import Path
from collections import Counter

BASE = Path(r'N:\개인\0게임개발\UDT3\output\core_event_rework')
OUT = BASE / 'Representative_Manuscripts_v3_20261018' / 'C01'
OLD_DIR = BASE / 'C01_Manuscript_Sequential_v2_20261018'
SOURCE_PATHS = [
    OLD_DIR / 'C01_sequential_manuscript_v2_REVIEW.json',
    OLD_DIR / 'C01_원고개정_v2_전체검토본.txt',
    OLD_DIR / 'manuscript_route_recipes.json',
    BASE / 'Event_Manuscript_Framework_v2_20261018' / 'event_manuscript_framework_v2_REVIEW.json',
    BASE / 'Event_Manuscript_Framework_v2_20261018' / 'writing_contract.json',
]
EXPECTED_BYTES = {}
EXPECTED_JSON = {}


def readj(p):
    return json.loads(p.read_text(encoding='utf-8-sig'))


def sha(p):
    return hashlib.sha256(p.read_bytes()).hexdigest()


def write_atomic(name, content):
    target = OUT / name
    payload = content.encode('utf-8') if isinstance(content, str) else content
    temporary = OUT / ('c01write_' + uuid.uuid4().hex + '.tmp')
    try:
        with temporary.open('xb') as handle:
            written = handle.write(payload)
            assert written == len(payload), f'Incomplete write: {name}'
            handle.flush()
            os.fsync(handle.fileno())
        assert temporary.read_bytes() == payload, f'Temporary readback mismatch: {name}'
        os.replace(temporary, target)
        assert target.read_bytes() == payload, f'Target readback mismatch: {name}'
    finally:
        if temporary.exists():
            temporary.unlink()
    EXPECTED_BYTES[name] = bytes(payload)


def writej(name, value):
    serialized = json.dumps(value, ensure_ascii=False, indent=2) + '\n'
    write_atomic(name, serialized)
    expected = json.loads(serialized)
    observed = readj(OUT / name)
    assert observed == expected, f'JSON object readback mismatch: {name}'
    EXPECTED_JSON[name] = expected


def verify_all_saved():
    receipts = []
    for name, expected in EXPECTED_BYTES.items():
        target = OUT / name
        observed = target.read_bytes()
        assert observed == expected, f'Cross-file overwrite or disk mismatch: {name}'
        if name in EXPECTED_JSON:
            assert readj(target) == EXPECTED_JSON[name], f'Final schema/value mismatch: {name}'
        receipts.append({'file': name, 'bytes': len(observed), 'sha256': hashlib.sha256(observed).hexdigest(), 'matchesIntendedBytesAndValue': True})
    manuscript = readj(OUT / 'C01_representative_manuscript_v3_REVIEW.json')
    source_receipt = readj(OUT / 'C01_v3_source_preservation_receipt.json')
    assert manuscript['version'] == 'C01_REPRESENTATIVE_MANUSCRIPT_V3_20261018'
    assert all(key in manuscript for key in ('pages', 'routes', 'roleStructures', 'abilityChoices'))
    assert len(manuscript['routes']) == 28 and len(manuscript['profileInventory']) == 44
    assert source_receipt['before'] == source_receipt['after'] and source_receipt['allPreserved']
    return receipts


OUT.mkdir(parents=True, exist_ok=True)
before = {str(p): sha(p) for p in SOURCE_PATHS}
old = readj(SOURCE_PATHS[0])
old_groups = {g['id']: g for g in old['groups']}
old_routes = readj(SOURCE_PATHS[2])['routes']
framework = readj(SOURCE_PATHS[3])
c01_framework = next(e for e in framework['events'] if e['sourceIdentity']['eventId'] == 'C01')
pages = {}


def page(local_id, mode, speaker, text, sources, direction='', changes='REVISED_REVIEW'):
    assert local_id not in pages
    assert mode in ('narration', 'dialogue')
    assert (mode == 'narration' and not speaker) or (mode == 'dialogue' and speaker)
    p = {
        'localId': local_id,
        'mode': mode,
        'speaker': speaker,
        'text': text,
        'sourceBeatIds': sources,
        'textStatus': changes,
        'display': {
            'position': 'CENTER' if mode == 'narration' else 'BOTTOM',
            'portrait': 'NONE' if mode == 'narration' or speaker == 'PLAYER' else 'CURRENT_SPEAKER_ONLY',
            'dialogueBox': mode == 'dialogue',
            'otherTextAndPortraits': 'HIDE',
            'background': 'CURRENT_STATIC_BACKGROUND',
        },
        'authorDirectionNotSpoken': direction,
    }
    pages[local_id] = p
    return local_id


# 현재 사건을 먼저 한 번에 보여 주고 친구의 기존 농담은 보존한다.
opening = [
    page('O01', 'narration', '', '봄비가 그친 농로. 가지에 막힌 물이 길 위로 넘쳐, 가이오의 수레가 멈춰 섰다.', ['O01', 'O06'],
         '두 원문 상황 문장을 같은 현재 상태로 합쳤다. 가지가 돌 틈에 걸린 물목, 안쪽 발판, 멈춘 큰 수레가 보인다. 원인 추가 없음.'),
    page('O02', 'dialogue', '디모데', '비는 그쳤는데 물은 아직 많네.', ['O02'], changes='REUSED_VERBATIM'),
    page('O03', 'dialogue', '드보라', '그러니까 가장자리로 가지 마.', ['O03'], changes='REUSED_VERBATIM'),
    page('O04', 'dialogue', '우리야', '역시 디모데, 평범한 길로는 안 간다 이거야?', ['O04'], changes='SPACING_ONLY_REVIEW'),
    page('O05', 'dialogue', '디모데', '나 아직 아무 데도 안 갔거든.', ['O05'], changes='REUSED_VERBATIM'),
    page('O06', 'dialogue', '가이오', '수레는 내가 잡을게. 짐은 수레에 있어. 길가도 쓸리고 있으니, 뒤 수레는 여기서 세워 줘.', ['O07', 'O08'],
         '기존 두 요청을 한 발화로 다시 썼다. 말과 수레의 통제는 가이오 몫이다. 책임 선택창은 이 발화가 끝난 뒤 같은 화면 위에 뜬다.'),
]

page('A_SETUP', 'dialogue', '디모데', '이 안쪽에서 잔가지부터 치우면 되겠어.', ['A_SETUP'],
     '안전한 안쪽 발판에서 손 닿는 잔가지만 기본 작업 대상으로 보인다. 굵은 가지와 가이오가 허락한 기존 지렛대·받침은 남아 있다. 물속 진입과 수문 구조 변경을 요구하지 않는다.')
page('A_J_DO', 'narration', '', '얽힌 잔가지를 차례로 걷어 냈다. 갈라진 물줄기가 본래 물길로 모였다.', ['A_J02'],
     'J는 풀 순서를 먼저 정한 뒤 그 순서로 실제 작업한다. 기본 물길만 회복한다. 굵은 가지와 핀·가이드는 아직 손대지 않았다.')
page('A_P_DO', 'narration', '', '잔가지를 걷자 물이 옆 틈으로 몰렸다. 그 흐름을 따라 걸림을 풀자 물줄기가 본래 길로 모였다.', ['A_P02'],
     'P는 첫 정리 후 물 흐름을 확인하며 같은 기본 작업을 잇는다. 안전·도구·성과는 J와 같다. 위험한 시행착오로 쓰지 않는다.')
page('A_BASE_SHOW', 'narration', '', '남은 굵은 가지에 표시를 묶었다. 물은 길가를 넘지 않고 물목으로 빠졌다.', ['A_BASE01_MARK_ONLY_V2', 'A_J02', 'A_P02'],
     '1차 SKIP 뒤에만 재생. 굵은 가지 제거와 수문 완전 개폐를 수행하거나 기록하지 않는다.')
page('A_BASE_ACK', 'dialogue', '가이오', '물이 제 길로 가네. 큰 가지는 사람 불러서 보자.', ['A_BASE02'], changes='REUSED_VERBATIM')
page('A_FIRST_AND_REVEAL', 'narration', '', '받침에 지렛대를 대고 힘을 주자, 굵은 가지가 물목에서 빠졌다.\n수문을 살짝 움직여 보니 아래쪽 핀과 가이드가 걸렸다.', ['A_BASIC01', 'A_DEEP_REVEAL_V2'],
     '1차 직접 USE의 실제 성과와 원래 가려져 있던 걸림을 한 화면에 제시한다. 원문과 같이 압력이 줄고 안정된 발판·받침이 확보된 범위다. 새 고장·완전 개폐 시험·핀 정렬을 완료하지 않는다. 문구 완료 후 별도 다음 입력 없이 2차 선택창을 붙인다.')
page('A_BASIC_ACK', 'dialogue', '가이오', '좋아. 남은 건 점검 맡기자.', ['A_BASIC_ACK_V2'],
     '2차 SKIP 뒤의 최종 반응이다. 중간 칭찬으로 재생하지 않는다. 남은 점검은 의뢰 예정이며 완료로 기록하지 않는다.', 'REUSED_VERBATIM')
page('A_DEEP_SHOW', 'narration', '', '핀과 가이드를 제자리에 맞추자 손잡이가 풀렸다. 수문을 한 번 열고 닫아도 걸리지 않았다.', ['A_DEEP01_TRIM_V2'],
     '1차 제거 실제 완료 후 2차 직접 USE에서만 재생. 기존 부품의 위치를 맞추고 같은 수문을 한 번 개폐한다. 새 기구·새 부품·전 구간 복구를 만들지 않는다.')
page('A_DEEP_ACK', 'dialogue', '가이오', '손잡이까지 돌아오네. 다음에 물 조절할 사람이 한결 편하겠어.', ['A_DEEP02'], changes='REUSED_VERBATIM')

page('B_SETUP', 'dialogue', '우리야', '사람들은 안쪽으로 돌렸어. 여기만 더 쓸리지 않게 받치자.', ['B_SETUP'], changes='REUSED_VERBATIM')
page('B_J_DO', 'narration', '', '정한 선을 따라 받침과 표시를 놓았다. 주민들이 표시 안쪽으로 건너갔다.', ['B_J02'],
     '받칠 범위를 먼저 정한 뒤 같은 안전 구간을 차례로 보강한다. 범위 밖의 길이나 큰 수레의 운행 재개를 약속하지 않는다.')
page('B_P_DO', 'narration', '', '첫 받침 옆으로 흙이 밀렸다. 받침을 조금 옮겨 버티는 걸 확인하고 표시를 이었다.', ['B_P02'],
     '첫 지점의 흙 흐름을 확인해 같은 안전 구간의 받침 위치를 조정한다. 더 위험하거나 더 성실한 방법으로 평가하지 않는다.')
page('B_BASE_SHOW', 'narration', '', '물에 밀리던 흙이 받침 뒤에 머물렀다.', ['B_BASE01'],
     '선택 방법에서 받침·표시의 실제 설치를 이미 보였으므로 같은 설치를 다시 서술하지 않고 남은 상태만 확인한다.')
page('B_BASE_ACK', 'dialogue', '가이오', '사람들 발 디딜 곳은 지켰네. 수레는 여기서 기다릴게.', ['B_BASE02'], changes='REUSED_VERBATIM')
page('B_BASIC_SHOW', 'narration', '', '들돌을 밑부분에 받쳤다. 흙을 누르던 작은 받침도 제자리를 지켰다.', ['B_BASIC01'],
     '체력16 직접 USE 뒤 기존 들돌을 같은 밑부분으로 실제 옮긴다. 그 위의 받침이 남는 것이 추가 성과다. 안전 범위를 넓히지 않는다.')
page('B_BASIC_ACK', 'dialogue', '가이오', '밑에 돌도 하나 더 댔네. 오늘 수레는 저 선 넘지 않을게.', ['B_BASIC02'], changes='REUSED_VERBATIM')

page('C_SETUP', 'dialogue', '가이오', '저쪽엔 밧줄하고 널빤지. 아래 밭엔 씨앗. 들고 갈 만큼씩 나눠 줘.', ['C_SETUP'], changes='REUSED_VERBATIM')
page('C_J_DO_AND_RESULT', 'narration', '', '밧줄, 널빤지, 씨앗. 정한 차례대로 짐을 건넸다.\n마지막 씨앗 자루가 작은 손수레에 실려 밭으로 내려갔다.', ['C_J01', 'C_J02', 'C_BASE01'],
     '먼저 정한 묶음·순서에 따른 실제 인계와 끝에 남은 운반 결과를 한 화면에 보여 준다. 선택 버튼의 계획 보고 대사를 추가로 되읽지 않는다. 큰 수레는 정차 중이다.')
page('C_P_FIRST', 'dialogue', 'PLAYER', '밧줄부터 보낼게요. 다음에 필요한 걸 말해 주세요.', ['C_P01'])
page('C_P_REPLY', 'dialogue', '주민', '밧줄 받았어요. 널빤지는 이쪽, 씨앗은 옆 분께 주세요.', ['C_P02'])
page('C_P_DO_AND_RESULT', 'narration', '', '받는 자리를 보며 다음 짐을 나눴다. 씨앗 자루를 실은 작은 손수레가 밭으로 내려갔다.', ['C_P03', 'C_BASE01'],
     '실제 첫 수령자의 응답에 맞춰 다음 묶음을 조정했다. 필수 물자가 누락되거나 한 방법만 더 배려하는 구도가 아니다. 큰 수레는 정차 중이다.')
page('C_BASE_ACK', 'dialogue', '가이오', '수레는 못 가도 짐은 갔네.', ['C_BASE02'],
     '원문 두 문장 중 직접 보이는 성과에 반응하는 앞 문장만 유지한다.', 'EXISTING_SENTENCE_REUSED')

page('D_SETUP', 'dialogue', '디모데', '안쪽으론 걸어갈 수 있어. 수레는 마른 데서 기다려야 해. 언제 열릴지는 아직 몰라.', ['D_SETUP'], changes='REUSED_VERBATIM')
page('D_J_FIRST', 'dialogue', 'PLAYER', '수레는 마른 데서 기다려 주세요. 걸어가는 분은 안쪽으로요. 다시 열릴 시간은 아직 몰라요.', ['D_J02'])
page('D_J_REPLY', 'dialogue', '마부', '수레는 여기, 사람은 안쪽. 뒤에도 전할게요.', ['D_J03'])
page('D_P_FIRST', 'dialogue', 'PLAYER', '수레는 여기서 잠깐만요. 걸어가는 분은 안쪽 길로 갈 수 있어요. 다시 열릴 시간은 아직 몰라요.', ['D_P01'], changes='REUSED_VERBATIM')
page('D_P_REPLY', 'dialogue', '마부', '뒤 수레도 같은 데서 기다리면 되죠?', ['D_P02'])
page('D_P_ADJUST', 'dialogue', 'PLAYER', '네. 마른 데에 이어 서고, 뒤에도 전해 주세요.', ['D_P03'])
page('D_BASE_SHOW', 'narration', '', '뒤 수레가 마른 자리에 멈췄다. 걷는 사람들은 젖은 가장자리를 피해 지나갔다.', ['D_BASE01'],
     '앞에서 전달 계획만 말한 것을 실제 뒤 수레의 정차로 확인한다. 새 통행 안전 판정·확정 재개 시각을 만들지 않는다.')
page('D_BASE_ACK', 'dialogue', '가이오', '뒤 수레도 멈췄네. 말들이 젖은 데로 안 들어와서 다행이야.', ['D_BASE02'], changes='REUSED_VERBATIM')

page('NAME_KNOWN', 'dialogue', '가이오', '고마워, [PLAYER_NAME]. 다음엔 내가 길부터 한 번 더 볼게.', ['NAME_K01'], changes='REUSED_VERBATIM')
page('NAME_ASK', 'dialogue', '가이오', '고마워. 이름을 못 물었네. 자네 이름이 뭐였지?', ['NAME_A01'],
     '이름을 모를 때만 사용한다. 이전 방문 자체를 처음 만남으로 덮어쓰지 않는다.')
page('NAME_PLAYER', 'dialogue', 'PLAYER', '[PLAYER_NAME]요.', ['NAME_A02'], changes='REUSED_VERBATIM')
page('NAME_REPLY', 'dialogue', '가이오', '[PLAYER_NAME]. 그래, 이제 기억할게.', ['NAME_A03'], changes='REUSED_VERBATIM')
page('FRIEND_EXIT', 'dialogue', '디모데', '가자. 더 서 있으면 우리도 길 막겠다.', ['END01'])
page('NAME_ECHO', 'narration', '', '가이오는 수레 곁에 남고, 우리는 안쪽 길로 돌아섰다.\n돌아가는 길에도 가이오가 부른 내 이름이 귀에 남았다.', ['END03', 'H01', 'O07'],
     '이름의 여운과 같은 마지막 나레이션 화면에서 현장 담당자인 가이오가 남는다는 것을 확인한다. 물길 전체 복구·NPC의 추가 작업 완료를 선언하지 않는다. 새 읽기 화면은 늘리지 않는다.')

responsibilities = copy.deepcopy(old['sourceResponsibilities'])
ability = copy.deepcopy(old['abilityChoices'])
ability['A_TIER1_V2']['prompt'] = '큰 가지도 빼낼까?'
ability['A_TIER2_V2']['prompt'] = '수문도 마저 손볼까?'
ability['B_TIER1_V2']['prompt'] = '밑부분을 더 받칠까?'
for choice in ability.values():
    choice['localEditorialIdOnly'] = True
    choice['sourceGateIdReferenceOnly'] = choice.pop('sourceGateId', None)
    choice['thresholdStatus'] = 'EXISTING_REVIEW_REFERENCE_NORMAL_GROWTH_REACHABILITY_UNVERIFIED'
    choice['newRewardDeltaOnUse'] = {'xp': 0, 'gold': 0, 'trust': 0, 'cards': 0}
    for option in choice['options']:
        option.pop('onActualCompletion', None)
        option.pop('onCompletion', None)
        option.pop('finalReactionId', None)

ability['A_TIER1_V2'].update({'attachAfterPageIds': ['A_J_DO', 'A_P_DO'], 'onUseActualPages': ['A_FIRST_AND_REVEAL'], 'onSkipTerminal': 'BASE'})
ability['A_TIER2_V2'].update({'attachAfterPageIds': ['A_FIRST_AND_REVEAL'], 'showOnlyAfterActualPerformance': 'REMOVE_HEAVY_BRANCH_WITH_EXISTING_LEVER_AND_SUPPORT', 'onUseActualPages': ['A_DEEP_SHOW'], 'onSkipTerminal': 'BASIC', 'onUseTerminal': 'DEEP', 'extraNextToOpenChoice': False})
ability['B_TIER1_V2'].update({'attachAfterPageIds': ['B_J_DO', 'B_P_DO'], 'onUseActualPages': ['B_BASIC_SHOW'], 'onSkipTerminal': 'BASE', 'onUseTerminal': 'BASIC'})

role_structures = {
    'A': {'jobReference': 'ARTISAN', 'setup': ['A_SETUP'], 'methods': {'J': ['A_J_DO'], 'P': ['A_P_DO']}, 'abilityStages': ['A_TIER1_V2', 'A_TIER2_V2'], 'terminal': {'BASE': ['A_BASE_SHOW', 'A_BASE_ACK'], 'BASIC': ['A_FIRST_AND_REVEAL', 'A_BASIC_ACK'], 'DEEP': ['A_FIRST_AND_REVEAL', 'A_DEEP_SHOW', 'A_DEEP_ACK']}},
    'B': {'jobReference': 'GUARDIAN', 'setup': ['B_SETUP'], 'methods': {'J': ['B_J_DO'], 'P': ['B_P_DO']}, 'abilityStages': ['B_TIER1_V2'], 'terminal': {'BASE': ['B_BASE_SHOW', 'B_BASE_ACK'], 'BASIC': ['B_BASIC_SHOW', 'B_BASIC_ACK']}},
    'C': {'jobReference': 'TRADER', 'setup': ['C_SETUP'], 'methods': {'J': ['C_J_DO_AND_RESULT'], 'P': ['C_P_FIRST', 'C_P_REPLY', 'C_P_DO_AND_RESULT']}, 'abilityStages': [], 'terminal': {'BASE': ['C_BASE_ACK']}},
    'D': {'jobReference': 'MESSENGER', 'setup': ['D_SETUP'], 'methods': {'J': ['D_J_FIRST', 'D_J_REPLY'], 'P': ['D_P_FIRST', 'D_P_REPLY', 'D_P_ADJUST']}, 'abilityStages': [], 'terminal': {'BASE': ['D_BASE_SHOW', 'D_BASE_ACK']}},
}

callbacks = {'scope': 'LATER_RELEVANT_LIFE_MEETING_NOT_IMMEDIATE_C01_EPILOGUE', 'sourceVersion': old['version'], 'newWriting': False, 'nameKnownNow': None, 'nameUnknownNow': [], 'variants': {}}
for gid, g in old_groups.items():
    if gid == 'LIFE_PREFIX_KNOWN_NOW':
        callbacks['nameKnownNow'] = [dict(f) for f in g['fragments']]
    elif gid.startswith('CB_C01_'):
        callbacks['variants'][gid] = [dict(f) for f in g['fragments']]
callbacks['conditions'] = copy.deepcopy(c01_framework['lifeReturn'])


def old_source_route(role, depth, pole, name):
    prefix = {'A': {'BASE': 'A10_BASE', 'BASIC': 'A16_BASIC', 'DEEP': 'A28_DEEP'}, 'B': {'BASE': 'B10_BASE', 'BASIC': 'B16PLUS_BASIC'}, 'C': {'BASE': 'C_BASE'}, 'D': {'BASE': 'D_BASE'}}[role][depth]
    return next(r for r in old_routes if r['id'] == f'SEQ2_{prefix}_{pole}_{name}')


def source_atomic_pages(route):
    # Same rule for both versions: each speech fragment stands alone; adjacent
    # narration inside one old display group may share the same central page.
    result = []
    for gid in route['groups']:
        previous_mode = None
        for fragment in old_groups[gid]['fragments']:
            if not fragment.get('text'):
                continue
            if fragment.get('mode') == 'narration' and previous_mode == 'narration':
                result[-1]['text'] += '\n' + fragment['text']
            else:
                result.append({'mode': fragment['mode'], 'speaker': fragment.get('speaker', ''), 'text': fragment['text'], 'groupId': gid})
            previous_mode = fragment.get('mode')
    return result


routes = []
comparisons = []
for role, role_data in role_structures.items():
    for depth, terminal in role_data['terminal'].items():
        for pole in ('J', 'P'):
            for name in ('KNOWN', 'ASK'):
                local_id = f'{role}_{depth}_{pole}_{name}'
                page_ids = opening + role_data['setup'] + role_data['methods'][pole] + terminal
                page_ids += ['NAME_KNOWN'] if name == 'KNOWN' else ['NAME_ASK', 'NAME_PLAYER', 'NAME_REPLY']
                page_ids += ['FRIEND_EXIT', 'NAME_ECHO']
                choice_events = [
                    {'choice': 'RESPONSIBILITY', 'afterPage': 'O06', 'selected': role},
                    {'choice': f'{role}_METHOD_JP', 'afterPage': role_data['setup'][-1], 'selected': pole},
                ]
                if role == 'A':
                    choice_events.append({'choice': 'A_TIER1_V2', 'afterPage': role_data['methods'][pole][-1], 'selected': 'SKIP' if depth == 'BASE' else 'USE'})
                    if depth != 'BASE':
                        choice_events.append({'choice': 'A_TIER2_V2', 'afterPage': 'A_FIRST_AND_REVEAL', 'selected': 'USE' if depth == 'DEEP' else 'SKIP'})
                elif role == 'B':
                    choice_events.append({'choice': 'B_TIER1_V2', 'afterPage': role_data['methods'][pole][-1], 'selected': 'USE' if depth == 'BASIC' else 'SKIP'})
                old_route = old_source_route(role, depth, pole, name)
                old_atomic = source_atomic_pages(old_route)
                new_texts = [pages[pid]['text'] for pid in page_ids]
                # Display text only; labels, author notes, speaker names and button
                # options are excluded identically in both versions.
                before_chars = sum(len(p['text']) for p in old_atomic)
                after_chars = sum(len(text) for text in new_texts)
                result = {
                    'localId': local_id,
                    'responsibility': role,
                    'method': pole,
                    'nameBefore': name,
                    'actualCompletedDepth': depth,
                    'pageIds': page_ids,
                    'choices': choice_events,
                    'speechNarrationPageCount': len(page_ids),
                    'choiceInputCount': len(choice_events),
                    'editorialReadAdvanceCountIfChoiceReplacesNext': len(page_ids) - len(choice_events),
                    'runtimeClickCountStatus': 'NOT_MEASURED_NOT_IMPLEMENTED',
                    'visibleTextCodePoints': after_chars,
                    'callbackReference': f'CB_C01_{role}_{depth}',
                    'newRewardDelta': {'xp': 0, 'gold': 0, 'trust': 0, 'cards': 0},
                }
                routes.append(result)
                comparisons.append({
                    'route': local_id,
                    'oldSourceRoute': old_route['id'],
                    'sameConditions': {'role': role, 'method': pole, 'nameBefore': name, 'completedDepth': depth},
                    'oldDocumentGroupsNotComparableToPages': old_route['readingGroupCount'],
                    'oldNormalizedDisplayPages': len(old_atomic),
                    'newAtomicDisplayPages': len(page_ids),
                    'displayPageDelta': len(page_ids) - len(old_atomic),
                    'oldVisibleTextCodePoints': before_chars,
                    'newVisibleTextCodePoints': after_chars,
                    'visibleTextDelta': after_chars - before_chars,
                    'choiceCountUnchanged': len(choice_events),
                    'interpretation': '구본과 신본 모두 한 화자 한 대사 규칙으로 센 정적 표시 단위다. 실제 클릭·재생 시간·유니티 플레이 검증은 아니다.',
                })

inventory = []
for route in routes:
    role, depth = route['responsibility'], route['actualCompletedDepth']
    profiles = {'A': {'BASE': [10, 16, 28], 'BASIC': [16, 28], 'DEEP': [28]}, 'B': {'BASE': [10, 16], 'BASIC': [16]}, 'C': {'BASE': [None]}, 'D': {'BASE': [None]}}[role][depth]
    for value in profiles:
        inventory.append({'route': route['localId'], 'profileStat': '재주' if role == 'A' else '체력' if role == 'B' else None, 'profileValue': value, 'actualChoiceDepth': depth, 'normalGrowthReachability': 'UNVERIFIED_FIXTURE_ONLY'})


def simulate_editorial_path(route, stat_value, original_safety=True):
    """Declarative contract check only; this does not call Unity or runtime."""
    state = {'depth': 'BASE', 'removedHeavyBranch': False, 'alignedPins': False, 'extraFooting': False}
    trace = []
    selected = {c['choice']: c['selected'] for c in route['choices']}
    role = route['responsibility']
    if role == 'A':
        stage1_enabled = stat_value >= 16 and original_safety
        use1 = selected['A_TIER1_V2'] == 'USE'
        trace.append({'stage': 1, 'useEnabled': stage1_enabled, 'selected': selected['A_TIER1_V2'], 'validInput': not use1 or stage1_enabled})
        if use1 and stage1_enabled:
            state.update({'depth': 'BASIC', 'removedHeavyBranch': True})
            assert 'A_FIRST_AND_REVEAL' in route['pageIds']
            stage2_enabled = stat_value >= 28 and original_safety and state['removedHeavyBranch']
            use2 = selected['A_TIER2_V2'] == 'USE'
            trace.append({'stage': 2, 'shownOnlyAfterFirstActualCompletion': state['removedHeavyBranch'], 'useEnabled': stage2_enabled, 'selected': selected['A_TIER2_V2'], 'validInput': not use2 or stage2_enabled})
            if use2 and stage2_enabled:
                state.update({'depth': 'DEEP', 'alignedPins': True})
        else:
            assert 'A_TIER2_V2' not in selected or not original_safety
    elif role == 'B':
        enabled = stat_value >= 16 and original_safety
        use = selected['B_TIER1_V2'] == 'USE'
        trace.append({'stage': 1, 'useEnabled': enabled, 'selected': selected['B_TIER1_V2'], 'validInput': not use or enabled})
        if use and enabled:
            state.update({'depth': 'BASIC', 'extraFooting': True})
    return {'state': state, 'trace': trace, 'valid': all(t['validInput'] for t in trace), 'expectedDepthMatches': state['depth'] == route['actualCompletedDepth']}


route_map = {r['localId']: r for r in routes}
for fixture in inventory:
    fixture['declarativeTrace'] = simulate_editorial_path(route_map[fixture['route']], fixture['profileValue'])
guard_fixtures = [
    {'case': 'A28_FIRST_USE_WITHOUT_ORIGINAL_SAFETY', 'route': 'A_DEEP_J_KNOWN', 'stat': 28, 'originalSafety': False, 'expected': 'USE_DISABLED_BASE_PRESERVED_NO_SECOND_STAGE'},
    {'case': 'B16_USE_WITHOUT_ORIGINAL_SAFETY', 'route': 'B_BASIC_P_ASK', 'stat': 16, 'originalSafety': False, 'expected': 'USE_DISABLED_BASE_PRESERVED'},
]
for fixture in guard_fixtures:
    fixture['declarativeTrace'] = simulate_editorial_path(route_map[fixture['route']], fixture['stat'], False)
    fixture['result'] = 'PASS' if not fixture['declarativeTrace']['valid'] and fixture['declarativeTrace']['state']['depth'] == 'BASE' else 'FAIL'

new_manuscript = {
    'schemaVersion': 1,
    'version': 'C01_REPRESENTATIVE_MANUSCRIPT_V3_20261018',
    'status': 'REVIEW_NOT_OWNER_TEXT_APPROVED_NOT_IMPLEMENTED',
    'eventIdentity': c01_framework['sourceIdentity'],
    'localEditorialIdsOnly': True,
    'runtimeImportable': False,
    'authorityBoundary': '2026-10-18 진행 지시는 원고 집필 착수다. 이번 새 문구 전체·수치·런타임 ID·최종 승인으로 확대하지 않는다.',
    'designIntent': '지금 넘친 길과 멈춘 수레를 먼저 보여 주고, 고른 한 몫의 실제 성과와 이름을 연결한다. 반복 설명을 덜어도 직접 능력 사용과 기본 성공은 보존한다.',
    'sources': [{'path': str(p), 'sha256Before': before[str(p)]} for p in SOURCE_PATHS],
    'presentationContract': {
        'narration': '현재 배경 + 중앙 나레이션만. NPC 이미지·대사창·다른 대사 모두 숨김. 한 페이지 안의 여러 나레이션 문장은 허용.',
        'speech': '한 화면에 한 사람 한 대사. 같은 사람의 다음 발화도 별도 페이지. NPC 이미지는 해당 NPC 발화 때만.',
        'choice': '직전 발화/나레이션의 표시가 완료되면 같은 상태 위에서 선택창을 연다. 선택창을 열기 위한 별도 다음 입력을 요구하지 않음.',
        'staticArtOnly': True,
        'evidenceDiagramStatus': '물목·발판·정차 수레·짐의 관계를 돕는 정지 개념도 후보. 그림이 아직 없어도 본문으로 기본 문제를 파악하도록 썼으며 새 자료창 구현은 이 원고 범위가 아님.',
    },
    'commonSafetyAndAgencyNotSpoken': [
        '가이오는 말과 큰 수레를 제자리에 안정시키고 기존 도구·짐 사용을 허락한다.',
        '우리야는 약한 가장자리 접근을 막고, 드보라는 안쪽 주민을 살핀다. 디모데는 안쪽 발판과 물 흐름을 확인한다.',
        '선택하지 않은 일은 플레이어 공적으로 합산하지 않는다. 공통 큰 수레 정차는 유지한다.',
        '실제 수행 중 원래 안전·권한 조건을 잃으면 추가 동작을 완료했다고 기록하지 않는다. 이미 해낸 기본 작업은 보존한다.',
    ],
    'pages': list(pages.values()),
    'openingPageIds': opening,
    'responsibilityPrompt': '어디에 손을 보탤까?',
    'responsibilityChoices': responsibilities,
    'roleStructures': role_structures,
    'abilityChoices': ability,
    'completionStateContract': {
        'A_BASE': '잔가지 정리로 기본 물 흐름 회복 + 남은 굵은 가지 표시. 큰 가지·핀 정렬은 미수행.',
        'A_BASIC': '기본 흐름 + 지렛대로 굵은 가지 실제 제거. 핀·가이드 걸림만 확인, 정렬·완전 개폐 미수행.',
        'A_DEEP': 'A_BASIC 실제 완료 뒤 기존 핀·가이드 정렬 + 같은 수문 한 번 개폐 확인.',
        'B_BASE': '같은 안전 구간의 받침·표시 설치, 주민 안쪽 통행.',
        'B_BASIC': 'B_BASE 이후 기존 들돌을 같은 밑부분에 추가 받침. 새 길 개통·큰 수레 운행 허가 아님.',
        'C_BASE': '용도에 맞춘 짐 묶음이 실제 인계되고 씨앗 자루가 작은 손수레로 밭에 향함. 최종 목적지 도착 확인 아님.',
        'D_BASE': '수레 대기·안쪽 보행·미확정 재개 시각이 실제 전달되고 뒤 수레도 마른 자리에 정차.',
    },
    'classificationContract': {
        'responsibilityRoles': ['ARTISAN', 'GUARDIAN', 'TRADER', 'MESSENGER'],
        'methodAxis': 'JP',
        'legacyBoundary': '구 본편 장인 S/N·전령 T/F 증거와 새 J/P 관찰은 버전 분리. 구 저장을 새 축으로 다시 해석하지 않는다.',
        'commit': '책임과 방법은 선택 의도 + 해당 첫 실제 수행이 확인될 때만 연결. 동일 선택을 능력 입력 횟수만큼 중복 집계하지 않음.',
        'psychologicalValidity': 'NOT_ESTABLISHED_BY_MANUSCRIPT_STATIC_REVIEW',
    },
    'ending': {'known': ['NAME_KNOWN'], 'unknown': ['NAME_ASK', 'NAME_PLAYER', 'NAME_REPLY'], 'common': ['FRIEND_EXIT', 'NAME_ECHO']},
    'callbacks': callbacks,
    'routes': routes,
    'profileInventory': inventory,
    'guardFixturesNotRuntimeExecution': guard_fixtures,
    'rewardDelta': {'xp': 0, 'gold': 0, 'trust': 0, 'cards': 0},
    'rewardBoundary': '이번 원고에 신규 지급을 더하지 않았다. 정식판 전체 영구 무보상 정책이나 이미 승인된 본편 지급의 삭제를 의미하지 않음.',
    'unresolved': [
        '재주16/28·체력16은 현행 검토 요구치이며 정상 육성으로 해당 시점에 도달 가능하다는 증거가 아니다.',
        '실제 가이오 후속 생활 일정 연결·편집 문구 적용·표시 속도·재미·플레이 승인은 별도.',
        '친구 농담을 사건 상태 제시 뒤에 배치한 새 호흡은 검토 후보다. 현재 Unity나 사용자 편집 원문은 보존했다.',
    ],
}

changes = {
    'status': 'EDITORIAL_COMPARISON_NOT_PLAYTEST',
    'beforeVersion': old['version'],
    'afterVersion': new_manuscript['version'],
    'scope': '본문과 표시 단위 개정. 책임4·방법8·능력3단계·이름2상태·후속14변형 유지.',
    'changes': [
        {'area': '도입', 'before': '비 그친 길 묘사와 돌 틈에 가지가 걸린 사건을 나누고 가이오 요청을 두 발화로 제시.', 'after': '첫 나레이션에서 물이 넘치고 수레가 멈춘 현재 상태를 한 번에 보인다. 기존 친구 농담을 남기고 가이오 요청을 한 발화로 묶음.', 'tradeoff': '사건 발생을 기다리는 순서에서 이미 벌어진 상태를 보는 순서로 바뀐다. 새 사건·원인 추가 없음.'},
        {'area': 'A 기본 물길', 'before': '여기서 손은 닿아 뒤 기본 수행을 요약.', 'after': '잔가지부터라는 범위를 발화에 드러내고 실제 흐름 변화를 보여 준다.', 'preserved': '굵은 가지 제거·핀 정렬은 아직 약속·완료하지 않음.'},
        {'area': 'A 순차 능력', 'before': '두 능력 선택 질문이 동일하고 1차 성과/기존 걸림 문장 표시 방식이 혼재.', 'after': '큰 가지도 빼낼까? → 실제 제거와 걸림 확인 → 수문도 마저 손볼까? 직접 선택.', 'preserved': '[재주16]/[재주28] 버튼 원문·요구치·잠금노출·SKIP/실제 수행 조건 유지.'},
        {'area': 'B 기본/추가', 'before': '방법과 기본 결과에서 표시·통행이 반복.', 'after': '방법은 설치, 기본 결과는 흙이 머무는 상태로 나눔.', 'preserved': '[체력16] 1회·같은 밑부분 추가 받침. 없는 2차 능력 신설 안 함.'},
        {'area': 'C 주행동', 'before': 'J 선택 계획을 말하고 수행한 뒤 결과를 별도 나레이션으로 반복.', 'after': 'J의 계획 낭독을 빼고 고른 차례의 인계와 작은 손수레 출발을 한 나레이션에 연결. P는 수령자의 응답을 실제로 받고 다음 짐을 조정.', 'preserved': '두 방법 같은 물자·필요 충족·미확인 최종 도착은 확정하지 않음.'},
        {'area': 'D 전달', 'before': '같은 대기 안내가 긴 문장으로 거듭 반복.', 'after': '실제 수신 대화는 남기되 짧게 쓰고 결과는 뒤 수레 정차로 확인.', 'preserved': 'J는 미리 정한 안내·자리, P는 새 도착을 보고 자리 조정. 재개 시각 미확정은 두 방법 모두 알림.'},
        {'area': '마무리', 'before': '각 역할 결과 뒤 공통 물소리·수레 상태를 되짚고 친구의 동의 한마디를 더함.', 'after': '역할 결과에서 바로 이름 인지로 넘어가고 친구 퇴장 한 발화 뒤 이름의 여운을 남긴다. 마지막 나레이션의 같은 화면에 가이오가 수레 곁에 남는 사실을 붙여, 다른 일을 선택했을 때 현장 전체를 버리고 떠난다는 인상을 막는다.', 'removedSourceBeatIds': ['H01의 전체 물소리 감소 재설명', 'END02'], 'preserved': '이름 아는 상태는 재소개 없음. 모르는 상태는 플레이어가 직접 이름을 말함. 현장 담당자가 남고 전체 물길 복구·NPC 추가 작업 완료는 선언하지 않음.'},
        {'area': '후속 생활', 'before': '실제 완료 깊이7종 × 확인/미확인14변형.', 'after': '본문 그대로 보존. 새 원고의 성과 경계에 맞는 분기만 연결.', 'preserved': '현장 목격과 후속 확인을 구별하고 실제 수신되지 않은 성과를 단정하지 않음.'},
    ],
    'metricContract': {
        'characterCount': '표시 본문 Python len 기준 유니코드 코드포인트. 화자 라벨·버튼·작성 메모·문서 장식 제외. 원문 자체 공백·문장부호 포함. 이름은 양쪽 모두 [PLAYER_NAME] 토큰 그대로.',
        'pageCount': '구본도 동일 규칙으로 재계산: 대사는 발화별 한 페이지, 구본 같은 묶음의 연속 나레이션은 한 페이지. 구본 문서의12~14묶음 숫자와 새 실제 표시 단위를 직접 비교하지 않음.',
        'choiceCount': '책임1 + 방법1 + 해당 능력 단계(0~2), 양쪽 동일. 본문 표시 수와 선택 입력 수를 구별.',
        'notClaimed': '실제 클릭 수·플레이 시간·애니메이션·정상 육성·분류 타당성·재미 검증 아님. 목표 감축률을 먼저 정하지 않음.',
    },
    'sameConditionComparisons': comparisons,
    'retainedExactResponsibilityLabels': True,
    'retainedExactMethodLabels': True,
    'retainedExactAbilityOptionTexts': True,
    'callbackTextsReusedVerbatim': True,
}


def label(p):
    return '연출' if p['mode'] == 'narration' else ('나' if p['speaker'] == 'PLAYER' else p['speaker'])


def render_pages(ids, include_local=False):
    return '\n\n'.join((f'[{pid}] ' if include_local else '') + label(pages[pid]) + ' | ' + pages[pid]['text'] for pid in ids)


def render_choice(title, options):
    return '\n'.join(['선택 | ' + title] + [f'{i}. {o}' for i, o in enumerate(options, 1)])


full = [
    'C01 물이 넘친 날 — 대표 원고 개정 v3 / 2026-10-18 / 검토본',
    '이 파일은 공통과 모든 갈래를 열람하는 전문이다. 실제 한 경로는 별도 연속읽기 파일에 수록했다. 새 문구는 검토 후보이며 현재 Unity·사용자 편집 원문을 덮어쓰지 않았다. 문서 안의 페이지 이름은 임시 집필 참조이며 신규 영구 ID가 아니다.',
    '표시 규칙: 연출은 현재 배경과 중앙 텍스트만. 대사는 한 화면 한 사람 한 대사. 나레이션과 대사·캐릭터를 겹치지 않는다. 이 문서의 작성 메모는 게임에 표시하지 않는다.',
    '1. 공통 도입', render_pages(opening),
    render_choice('어디에 손을 보탤까?', [r['button'] for r in responsibilities]),
]
for role, structure in role_structures.items():
    resp = next(r for r in responsibilities if r['id'] == role)
    full += [f'2-{role}. {resp["button"]}', render_pages(structure['setup']), render_choice(resp['methodPrompt'], [m['button'] for m in resp['methods']])]
    for pole in ('J', 'P'):
        full += [f'방법 {pole} 선택 뒤 — 이 표시는 집필 참조이며 성향 문자를 게임에 노출하는 지시가 아니다.', render_pages(structure['methods'][pole])]
    if role == 'A':
        c1, c2 = ability['A_TIER1_V2'], ability['A_TIER2_V2']
        full += ['위 기본 수행 완료 뒤 1차 직접 능력 선택', render_choice(c1['prompt'], [o['text'] for o in c1['options']]),
                 '1차에서 마무리 — BASE', render_pages(structure['terminal']['BASE']),
                 '1차 [재주16] 실제 사용 뒤 — 성과를 먼저 보임', render_pages(['A_FIRST_AND_REVEAL']),
                 '위 나레이션 완료 뒤 별도 다음 입력 없이 2차 직접 능력 선택', render_choice(c2['prompt'], [o['text'] for o in c2['options']]),
                 '2차에서 마무리 — BASIC', render_pages(['A_BASIC_ACK']),
                 '2차 [재주28] 실제 사용 뒤 — DEEP', render_pages(['A_DEEP_SHOW', 'A_DEEP_ACK']),
                 '작성 메모: 재주16 미달이면 1차 사용만 잠금, 마무리는 가능. 1차 실제 제거 뒤에만 2차가 보이며 재주28 미달이면 2차 사용만 잠금이다. 1차 미사용은 BASE, 1차 사용·2차 미사용은 BASIC이다. BASE에서 가지가 빠지거나 BASIC에서 핀 정렬이 완료됐다고 기록하지 않는다.']
    elif role == 'B':
        c = ability['B_TIER1_V2']
        full += ['위 기본 수행 완료 뒤 직접 능력 선택', render_choice(c['prompt'], [o['text'] for o in c['options']]), '마무리 — BASE', render_pages(structure['terminal']['BASE']), '[체력16] 실제 사용 뒤 — BASIC', render_pages(structure['terminal']['BASIC']), '작성 메모: 체력16 미달이면 사용만 잠금이다. 기본 받침 성과는 남는다. 이 역할에 없는 2차 능력 선택을 추가하지 않았다.']
    else:
        full += ['방법 수행 뒤 결과', render_pages(structure['terminal']['BASE']), '작성 메모: 기존 근거가 없는 능력 선택을 새로 붙이지 않았다.']
full += ['3. 공통 마무리', '가이오가 이름을 이미 아는 경우', render_pages(['NAME_KNOWN']), '가이오가 이름을 아직 모르는 경우', render_pages(['NAME_ASK', 'NAME_PLAYER', 'NAME_REPLY']), '이름 상태 이후 합류', render_pages(['FRIEND_EXIT', 'NAME_ECHO']), '4. 이후 관련 생활 만남 — 실제 성과에 맞는 한 갈래만', '이하 대사는 최신 원고 그대로다. C01 직후 즉시 모두 재생하는 후일담이 아니다. 이름 인지·실제 수행·가이오의 확인 조건은 JSON callbacks에 별도로 보존했다.']
for name, fragments in [('현재 이름을 아는 경우', callbacks['nameKnownNow'])] + list(callbacks['variants'].items()):
    full.append(name)
    full.append('\n\n'.join(('연출' if f.get('mode') == 'narration' else f.get('speaker', '')) + ' | ' + f.get('text', '') for f in fragments))
full += ['5. 검토 경계', '재주16/28·체력16 정상 육성 도달은 미검증이다. 보상 신규 지급은 XP0·Gold0·Trust0·카드0이며 영구 무보상 정책을 정한 것이 아니다. 책임4/방법8/능력3단계와 이름2상태를 보존했다. 구 S/N·T/F와 새 J/P 증거를 혼용하지 않는다. 정상 본문28경로와 능력 보유/미사용을 달리한44정적 사례를 검사한다. 실제 플레이·재미·정상 육성·분류 타당성·사용자 문구 승인은 별도다.']
write_atomic('C01_v3_공통_전체분기_전문.txt', '\n\n'.join(full) + '\n')

route_text = ['C01 원고 v3 — 정상 본문 28경로 연속읽기', '각 구분선 뒤는 한 경로의 처음부터 끝까지다. 능력 보유값을 달리해도 같은 본문인 사례는44프로필 목록으로 따로 관리한다. 아래는 정적 원고 읽기이며 실제 Unity 재생이 아니다. 선택은 직전 페이지 문구가 끝나면 그 상태에서 열린다.']
for route in routes:
    route_text += ['=' * 68, f'{route["localId"]} / {route["speechNarrationPageCount"]} 표시 페이지 / {route["choiceInputCount"]} 선택 입력 / {route["visibleTextCodePoints"]} 본문 코드포인트']
    choice_by_after = {c['afterPage']: c for c in route['choices']}
    for idx, pid in enumerate(route['pageIds'], 1):
        p = pages[pid]
        route_text.append(f'{idx:02d}. {label(p)} | {p["text"]}')
        if pid in choice_by_after:
            c = choice_by_after[pid]
            if c['choice'] == 'RESPONSIBILITY':
                chosen = next(r['button'] for r in responsibilities if r['id'] == c['selected'])
                options = [r['button'] for r in responsibilities]
                prompt = '어디에 손을 보탤까?'
            elif c['choice'].endswith('_METHOD_JP'):
                resp = next(r for r in responsibilities if r['id'] == route['responsibility'])
                chosen = next(m['button'] for m in resp['methods'] if m['side'] == c['selected'])
                options = [m['button'] for m in resp['methods']]
                prompt = resp['methodPrompt']
            else:
                ac = ability[c['choice']]
                chosen = next(o['text'] for o in ac['options'] if o['id'] == c['selected'])
                options = [o['text'] for o in ac['options']]
                prompt = ac['prompt']
            route_text.append(render_choice(prompt, options) + '\n이번 경로의 직접 선택 → ' + chosen)
write_atomic('C01_v3_정상28경로_연속읽기.txt', '\n\n'.join(route_text) + '\n')

checks = []


def check(name, passed, detail):
    checks.append({'check': name, 'pass': bool(passed), 'detail': detail})


check('28_unique_story_routes', len(routes) == 28 and len({r['localId'] for r in routes}) == 28, 'A12/B8/C4/D4. 역할·실제 완료 깊이·J/P·이름 상태 조합.')
check('44_unique_stat_fixture_cases', len(inventory) == 44 and len({(x['route'], x['profileValue']) for x in inventory}) == 44, 'A24/B12/C4/D4. 정적 보유값 사례이며 정상 육성 도달 증거 아님.')
check('44_declarative_choice_state_traces', all(x['declarativeTrace']['valid'] and x['declarativeTrace']['expectedDepthMatches'] for x in inventory), '선택·요구치·직접 수행·성과 깊이 연결을44정적 사례에 대입. Unity 코드 실행 아님.')
check('safety_guards_reject_unearned_use', all(x['result'] == 'PASS' for x in guard_fixtures), '원래 안전 전제 없는 A28/B16 USE를 허용하지 않고 BASE 성과만 보존. 추가 성과 선취득 없음.')
check('all_route_pages_exist_once', all(all(pid in pages for pid in r['pageIds']) and len(r['pageIds']) == len(set(r['pageIds'])) for r in routes), '한 정상 경로에서 같은 표시 페이지 중복 없음.')
check('one_speaker_one_utterance', all((p['mode'] == 'narration' and p['speaker'] == '' and p['display']['portrait'] == 'NONE' and not p['display']['dialogueBox']) or (p['mode'] == 'dialogue' and p['speaker'] and p['display']['otherTextAndPortraits'] == 'HIDE') for p in pages.values()), '페이지별 모드·화자·초상·창 숨김 계약 확인. 실제 표시 구현은 검사하지 않음.')
check('four_responsibility_labels_preserved', responsibilities == old['sourceResponsibilities'], '책임4·방법8 버튼과 축 참조 그대로.')
check('three_ability_options_verbatim', all([o['text'] for o in ability[k]['options']] == [o['text'] for o in old['abilityChoices'][k]['options']] for k in ability), '재주16/재주28/체력16, 마무리 대안 전문 보존.')
check('existing_thresholds_and_locked_visibility', all(ability[k]['displayWhenLocked'] and ability[k]['options'][0]['requiredValue'] == old['abilityChoices'][k]['options'][0]['requiredValue'] for k in ability), '기존 요구치 유지. 잠금 항목은 보이나 사용 불가, 마무리는 가능.')
check('base_no_branch_removal_or_pin_alignment', all('A_FIRST_AND_REVEAL' not in r['pageIds'] and 'A_DEEP_SHOW' not in r['pageIds'] and sum(c['choice'] == 'A_TIER2_V2' for c in r['choices']) == 0 for r in routes if r['responsibility'] == 'A' and r['actualCompletedDepth'] == 'BASE'), '1차 미사용은 BASE. 2차 선택/가지 제거/핀 정렬 없음.')
check('basic_keeps_first_actual_result', all('A_FIRST_AND_REVEAL' in r['pageIds'] and 'A_BASIC_ACK' in r['pageIds'] and 'A_DEEP_SHOW' not in r['pageIds'] for r in routes if r['responsibility'] == 'A' and r['actualCompletedDepth'] == 'BASIC'), '1차 사용·2차 미사용은 BASIC 성과 보존.')
check('deep_after_first_actual_result_once', all(r['pageIds'].index('A_FIRST_AND_REVEAL') < r['pageIds'].index('A_DEEP_SHOW') and r['pageIds'].count('A_FIRST_AND_REVEAL') == 1 and r['pageIds'].count('A_DEEP_SHOW') == 1 for r in routes if r['actualCompletedDepth'] == 'DEEP'), '심화는 가지 제거 실제 완료 뒤 기존 수문 동작 확인만.')
check('no_new_ability_stages_on_c_d', all(not role_structures[role]['abilityStages'] for role in ('C', 'D')) and len(role_structures['B']['abilityStages']) == 1, 'C/D 능력 신설 없음, B에 없는 2차 없음.')
check('name_state_no_reintroduction', all(('NAME_ASK' not in r['pageIds'] and 'NAME_KNOWN' in r['pageIds']) if r['nameBefore'] == 'KNOWN' else ('NAME_PLAYER' in r['pageIds'] and 'NAME_REPLY' in r['pageIds'] and 'NAME_KNOWN' not in r['pageIds']) for r in routes), '이미 아는 이름 재소개 없음. 모르는 경우 직접 이름 교환.')
check('friend_joke_and_exit_kept', all(x in opening for x in ('O02', 'O03', 'O04', 'O05')) and all('FRIEND_EXIT' in r['pageIds'] for r in routes), '농담과 친구 퇴장 보존. 사용자 원문 변경은 새 검토 후보로 표시.')
check('onsite_handler_remains_without_extra_page', pages['NAME_ECHO']['mode'] == 'narration' and pages['NAME_ECHO']['text'].startswith('가이오는 수레 곁에 남고, 우리는 안쪽 길로 돌아섰다.') and all(r['pageIds'][-1] == 'NAME_ECHO' for r in routes), '현장 담당자가 남는 사실을 기존 마지막 나레이션 같은 화면에 확인. 전체 물길 복구·NPC 추가 작업 완료 선언 없음.')
check('one_terminal_gaius_outcome_reaction', all(sum(pid.endswith('_ACK') for pid in r['pageIds']) == 1 for r in routes), '이름 인지 반응은 별개. 능력 단계마다 중간 칭찬을 쌓지 않음.')
check('callbacks_14_variants_verbatim', len(callbacks['variants']) == 14 and all(callbacks['variants'][gid] == old_groups[gid]['fragments'] for gid in callbacks['variants']), '현장 목격·후속 확인 구별한14개 전문 원문 보존.')
check('comparisons_same_28_conditions', len(comparisons) == 28 and all(c['oldNormalizedDisplayPages'] > 0 and c['newAtomicDisplayPages'] > 0 for c in comparisons), '동일 역할/방법/실제깊이/이름 조건, 동일 표시 분리 기준. 감축 목표 없이 결과만 계산.')
check('new_rewards_and_runtime_ids_none', new_manuscript['rewardDelta'] == {'xp': 0, 'gold': 0, 'trust': 0, 'cards': 0} and new_manuscript['localEditorialIdsOnly'] and not new_manuscript['runtimeImportable'], '신규 보상0·신규 영구 ID 등록0·Unity 적용0.')
check('all_input_sources_preserved', all(sha(p) == before[str(p)] for p in SOURCE_PATHS), '원본5파일 SHA256 대조. 부모/타 agent 파일·Unity·저장파일에 쓰지 않음.')

qa = {'status': 'STATIC_EDITORIAL_CHECKS_PASS' if all(c['pass'] for c in checks) else 'FAILED', 'scope': 'MANUSCRIPT_DATA_ONLY_NO_UNITY_PLAYTEST', 'checks': checks, 'checksPassed': sum(c['pass'] for c in checks), 'checksTotal': len(checks), 'normalStoryRoutes': 28, 'statFixtureCases': 44, 'psychologicalValidity': 'UNVERIFIED', 'normalGrowthReachability': 'UNVERIFIED', 'funAndOwnerTextApproval': 'AWAITING_REVIEW'}
changes['summaryMetrics'] = {'oldNormalizedPageRange': [min(c['oldNormalizedDisplayPages'] for c in comparisons), max(c['oldNormalizedDisplayPages'] for c in comparisons)], 'newPageRange': [min(c['newAtomicDisplayPages'] for c in comparisons), max(c['newAtomicDisplayPages'] for c in comparisons)], 'oldVisibleTextRange': [min(c['oldVisibleTextCodePoints'] for c in comparisons), max(c['oldVisibleTextCodePoints'] for c in comparisons)], 'newVisibleTextRange': [min(c['newVisibleTextCodePoints'] for c in comparisons), max(c['newVisibleTextCodePoints'] for c in comparisons)], 'noFixedReductionTarget': True}
writej('C01_representative_manuscript_v3_REVIEW.json', new_manuscript)
writej('C01_v3_변경표_동일조건비교.json', changes)
writej('C01_v3_정적원고검사.json', qa)
writej('C01_v3_source_preservation_receipt.json', {'before': before, 'after': {str(p): sha(p) for p in SOURCE_PATHS}, 'allPreserved': all(sha(p) == before[str(p)] for p in SOURCE_PATHS)})
writej('C01_v3_review_package.json', {'status': 'REVIEW_MANUSCRIPT_ONLY', 'eventId': 'C01', 'manuscriptJson': str(OUT/'C01_representative_manuscript_v3_REVIEW.json'), 'fullText': str(OUT/'C01_v3_공통_전체분기_전문.txt'), 'continuousRoutes': str(OUT/'C01_v3_정상28경로_연속읽기.txt'), 'changes': str(OUT/'C01_v3_변경표_동일조건비교.json'), 'qa': str(OUT/'C01_v3_정적원고검사.json'), 'routeCount': 28, 'profileCases': 44, 'staticChecksPassed': qa['checksPassed'], 'staticChecksTotal': qa['checksTotal'], 'metrics': changes['summaryMetrics'], 'newRuntimeStableIds': 0, 'newRewards': 0, 'unityModified': False, 'ownerApproval': False})
saved_artifacts = verify_all_saved()
writej('C01_v3_disk_write_verification.json', {'status': 'ALL_FINAL_DISK_BYTES_AND_JSON_OBJECTS_MATCH_INTENDED_VALUES', 'method': 'unique temporary file + flush + fsync + os.replace; temporary readback; each target immediate readback; all targets readback after final generation', 'previousFailureObserved': 'Before repair the main manuscript contained changes JSON and the preservation receipt contained review-package JSON. Distinct inode values ruled out hardlinks; the underlying cause was not established.', 'cause': 'UNDETERMINED_NOT_CLAIMED_NETWORK_FILESYSTEM_CAUSE', 'artifactReceipts': saved_artifacts, 'schemaChecks': {'mainVersion': 'C01_REPRESENTATIVE_MANUSCRIPT_V3_20261018', 'mainRoutes': 28, 'mainProfiles': 44, 'sourceReceiptBeforeAfterEqual': True}, 'verificationBoundary': 'This checks disk persistence and manuscript structure only, not Unity execution or owner text approval.'})
verify_all_saved()
print(json.dumps({'qa': qa['status'], 'checks': f"{qa['checksPassed']}/{qa['checksTotal']}", 'routes': len(routes), 'profiles': len(inventory), 'metrics': changes['summaryMetrics'], 'output': str(OUT)}, ensure_ascii=False))
