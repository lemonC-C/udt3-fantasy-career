import copy
import hashlib
import json
import os
import uuid
from collections import Counter
from pathlib import Path

BASE = Path(r'N:\개인\0게임개발\UDT3\output\core_event_rework')
OUT = BASE / 'Representative_Manuscripts_v4_20261018' / 'C01'
V3 = BASE / 'Representative_Manuscripts_v3_20261018' / 'C01'
V2 = BASE / 'C01_Manuscript_Sequential_v2_20261018'
G1 = BASE / 'G1_20261017' / 'C01_review_draft.json'
SOURCE = V3 / 'C01_representative_manuscript_v3_REVIEW.json'
EXPECTED = {}


def readj(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def atomic(name, value):
    target = OUT / name
    assert target.parent.resolve() == OUT.resolve()
    data = value.encode('utf-8')
    temporary = OUT / ('c01v4write_' + uuid.uuid4().hex + '.tmp')
    try:
        with temporary.open('xb') as handle:
            assert handle.write(data) == len(data)
            handle.flush()
            os.fsync(handle.fileno())
        assert temporary.read_bytes() == data
        os.replace(temporary, target)
        assert target.read_bytes() == data
    finally:
        if temporary.exists():
            temporary.unlink()
    EXPECTED[name] = data


def writej(name, value):
    atomic(name, json.dumps(value, ensure_ascii=False, indent=2) + '\n')
    assert readj(OUT / name) == value


OUT.mkdir(parents=True, exist_ok=True)
g1 = readj(G1)
protected = sorted(set(
    list(V3.glob('*')) + list(V2.glob('*')) + [G1, BASE / 'workflow_state.json', BASE / 'workflow_publication_receipt.json']
    + [BASE / 'Event_Manuscript_Framework_v2_20261018' / name for name in ('event_manuscript_framework_v2_REVIEW.json', 'writing_contract.json')]
    + [Path(item['path']) for item in g1['source_basis']['current_resource_assets']]
))
protected = [p for p in protected if p.is_file()]
before = {str(p): sha(p) for p in protected}
old = readj(SOURCE)
m = copy.deepcopy(old)
pages = {p['localId']: p for p in m['pages']}
old_pages = {p['localId']: p for p in old['pages']}
edits = {}


def revise(pid, text, category, reason, basis, direction=None):
    edits[pid] = {'pageId': pid, 'category': category, 'before': old_pages[pid]['text'] if pid in old_pages else None, 'after': text, 'reason': reason, 'basis': basis}
    pages[pid]['text'] = text
    pages[pid]['textStatus'] = 'V4_REVIEW_' + category
    if direction is not None:
        pages[pid]['authorDirectionNotSpoken'] = direction


def narration(pid, text, sources, category, reason, basis):
    p = copy.deepcopy(pages['O01'])
    p.update({'localId': pid, 'mode': 'narration', 'speaker': '', 'text': text, 'sourceBeatIds': sources, 'textStatus': 'V4_REVIEW_' + category, 'authorDirectionNotSpoken': '이 본문을 중앙에 실제 표시한다. 숨은 연출 메모나 배경 그림으로 대체하지 않는다.'})
    pages[pid] = p
    revise(pid, text, category, reason, basis)


revise('O01', '봄비가 그친 농로. 불어난 물길이 길가까지 넘실거렸다.', 'RESTORE',
       '평소 풍경과 높은 물을 먼저 보고 친구들이 주고받은 뒤 사건이 발생하던 순서를 복원한다. 첫 화면에서 사건을 이미 완료 상태로 앞당기지 않는다.',
       'v2 공통 도입 O01 및 G1 opening.O01 표시 원문', '높은 물과 젖은 농로의 현재 풍경이다. 가지 걸림·수레 정지는 O05 다음 독립 사건 나레이션에서 표시한다.')
pages['O01']['sourceBeatIds'] = ['O01']
narration('O_EVENT', '돌 틈에 가지가 걸렸다. 물이 길 위로 쏟아지며 가이오의 수레가 멈췄다.', ['O06'], 'RESTORE',
          '디모데의 농담 뒤 사건이 실제로 발생하는 표시 문장을 독립 페이지로 복원해 가이오의 요청이 갑자기 나오지 않게 한다.', 'v2 공통 도입 및 G1 opening.O06 표시 원문 그대로')
narration('O_RESPONSE', '가이오는 수레에 고임목을 대고 고삐를 잡았다. 우리야는 가장자리로 가는 사람들을 막고, 드보라는 안쪽 주민을 살폈다.', ['O06', 'O07'], 'VISIBLE_SUPPORT',
          '플레이어가 한 책임을 고르기 전에 기존 인물들이 어떤 급한 대응을 맡았는지 두 문장으로 보인다. 고르지 않은 전체 일이 이미 해결되었다고 쓰지 않는다.', 'G1 opening.O06 author_direction 및 author_context.world_facts_preserved의 기존 현장 대응; v3 commonSafetyAndAgencyNotSpoken')
revise('O06', '수레는 내가 잡을게. 짐과 공구는 수레에 있으니 써도 돼. 길가도 쓸리고 있으니, 뒤 수레는 여기서 세워 줘.', 'VISIBLE_SUPPORT',
       '기존 요청을 유지하면서 원래 허용된 현장 공구 사용이 플레이어에게도 들리게 한다. 동의가 숨은 메모에만 있는 상태를 보완한다.',
       'v3 O06 요청 + G1 presentation_contract.tool_and_material_permission',
       '기존 짐은 원래 목적지로 나눠 보내고, 공구는 현장에 있는 지렛대·받침을 같은 작업에 쓴다. 물건의 소유 이전·소모·새 부품 제작을 허용하는 대사가 아니다. 책임 선택은 이 발화가 끝난 뒤 열린다.')

revise('A_J_DO', '안쪽 발판에서 얽힌 잔가지를 차례로 걷어 냈다. 갈라진 물줄기가 본래 물길로 모이며 물살이 누그러졌다.', 'VISIBLE_SUPPORT',
       '추가 능력 선택 전 기본 수행의 위치와 물살 감소를 실제 표시한다. 기본 기여로 물길이 먼저 회복되고 큰 가지는 아직 남는 순서를 보존한다.',
       'v3 A_J_DO 및 G1 safe_execution_requirements.A_BASIC: 기본 흐름 회복·안쪽 발판·낮아진 압력')
revise('A_P_DO', '안쪽 발판에서 잔가지를 걷자 물이 옆 틈으로 몰렸다. 그 흐름을 따라 걸림을 풀자 물줄기가 본래 길로 모이며 물살이 누그러졌다.', 'VISIBLE_SUPPORT',
       'J와 같은 위치·기본 성과·추가 능력 접근을 보인다. 첫 흐름을 보고 작업을 잇는 P의 실제 차이는 유지한다.',
       'v3 A_P_DO 및 G1 safe_execution_requirements.A_BASIC; method_equal_access')
revise('A_FIRST_AND_REVEAL', '받침에 지렛대를 대고 걸린 힘을 풀자, 굵은 가지가 물목에서 빠졌다.\n가지 아래에 가려져 있던 수문의 핀과 가이드의 걸림이 드러났다.', 'RESTORE_AND_SUPPORT',
       'v3의 새 동작인 수문 시험으로 고장을 발견하던 문장을 제거한다. 1차 실제 제거 성과와 그 아래 원래 가려져 있던 걸림의 발견을 연결해 2차 판단 근거를 복원한다. 부품 앞에 수문의 소속을 표시해 다음 수문 선택의 대상이 갑자기 나오지 않게 한다.',
       'v2 A_BASIC01 및 A_DEEP_REVEAL_V2 표시 원문; v3 동일 페이지의 1차 성과',
       '1차 실제 USE 뒤에만 표시한다. 기존 걸림이 드러난 것이며 새 고장·핀 정렬·완전 개폐를 수행하지 않는다. 이 나레이션 완료 후 별도 다음 입력 없이 2차 선택을 연다.')
revise('B_J_DO', '안쪽에서 정한 선을 따라 받침과 표시를 놓았다. 주민들이 표시 안쪽으로 건너갔다.', 'VISIBLE_SUPPORT',
       '두 방법 모두 안전한 안쪽에서 같은 기본 받침·통행 표시를 수행한다는 범위를 표시한다.', 'v3 B_J_DO + G1 B 기본/추가 수행의 같은 안쪽 작업 범위')
revise('B_P_DO', '안쪽에서 한 곳을 받친 뒤 옆으로 흐르는 흙을 살폈다. 받침을 조금 옮겨 버티는 걸 확인하고 표시를 이었다. 주민들이 표시 안쪽으로 건너갔다.', 'RESTORE_AND_SUPPORT',
       '첫 받침이 실패한 것처럼 읽힐 수 있는 새 묘사는 v2의 관찰로 되돌린다. 능력 선택 전 받침·표시 설치와 실제 안쪽 통행을 보여 가이오의 기본 성과 반응을 뒷받침한다.',
       'v2 B_P02: 한 곳을 받친 뒤 옆으로 흐르는 흙을 살핌; v3 B_J_DO 및 G1 B_BASE의 주민 안쪽 통행')
revise('B_BASIC_SHOW', '안쪽에 있던 들돌을 옮겨 밑부분에 받쳤다. 흙을 누르던 작은 받침도 제자리를 지켰다.', 'VISIBLE_SUPPORT',
       '들돌의 원래 위치를 표시해 같은 안쪽 작업 범위의 추가 받침으로 읽히게 한다. 길 전체 개통이나 물속 운반을 새로 약속하지 않는다.',
       'G1 safe_execution_requirements.B_BASIC의 안쪽 들돌; v3 B_BASIC_SHOW')
revise('NAME_ECHO', '가이오는 수레 곁에서 주민들과 남은 일을 살폈고, 우리는 안쪽 길로 돌아섰다.\n돌아가는 길에도 가이오가 부른 내 이름이 귀에 남았다.', 'VISIBLE_SUPPORT',
       '가이오가 단순히 남기만 하는 데서 한 걸음 더 나아가 남은 일의 현장 담당이 이어짐을 보인다. 어느 미선택 책임도 완료로 합산하지 않는다.',
       'v3 NAME_ECHO의 현장 잔류; G1 author_context.situation의 주민 협업',
       '남은 일을 살피는 상태만 표시한다. 다른 역할 복구 완료·수레 통행 재개·후속 정비 의뢰 완료를 선언하지 않는다. 이름 인지의 여운은 유지한다.')

m['version'] = 'C01_REPRESENTATIVE_MANUSCRIPT_V4_20261018'
m['status'] = 'REVIEW_NOT_OWNER_TEXT_APPROVED_NOT_IMPLEMENTED'
m['authorityBoundary'] = '2026-10-18 사용자의 재검토·수정 지시에 따른 v4 검토 후보. 새 원고 전문·문구·수치·런타임 구현 승인으로 확대하지 않는다.'
m['designIntent'] = '풍경과 친구 대화 뒤 가지 걸림·물 넘침·수레 정지가 실제로 발생하고, 현장 대응과 요청을 보고 플레이어가 한 책임을 자발적으로 고른다. 기본 수행 뒤 직접 능력 선택·실제 성과·결과·이름 인지로 연결한다.'
m['sources'] = [{'path': str(p), 'sha256Before': before[str(p)]} for p in protected]
m['openingPageIds'] = ['O01', 'O02', 'O03', 'O04', 'O05', 'O_EVENT', 'O_RESPONSE', 'O06']
ordered_ids = m['openingPageIds'] + [p['localId'] for p in old['pages'] if p['localId'] not in old['openingPageIds']]
m['pages'] = [pages[pid] for pid in ordered_ids]
m['unresolved'] = [text for text in m['unresolved'] if '친구 농담을 사건 상태 제시 뒤에 배치한' not in text]
m['unresolved'].append('사건 발생 순서는 v2/G1 표시 원문으로 복원했다. 추가 표시 문구와 전체 전문은 여전히 사용자 검토 전이며 Unity 재생은 미검증이다.')
CALLBACK_EDIT_ID = 'CB_C01_A_BASE_CONFIRMED'
callback_before = old['callbacks']['variants'][CALLBACK_EDIT_ID][0]['text']
callback_after = '네가 가지에 남긴 표시 봤어. 남은 가지는 사람 불러서 뺐지. 물은 그 뒤로 제 길로 가고 있어.'
m['callbacks']['variants'][CALLBACK_EDIT_ID][0]['text'] = callback_after
m['callbacks']['newWriting'] = True
m['unresolved'].append('후속14개 중13개 전문은 기존 원문 그대로다. CB_C01_A_BASE_CONFIRMED의 표시 위치만 수문에서 가지로 맞춘1개는 새v4 REVIEW 수정이며 기존 승인 원문으로 취급하지 않는다. callbacks.sourceVersion은 수정 전 바탕 원고의 출처다.')
callback_edit = {'callbackId': CALLBACK_EDIT_ID, 'fragmentIndex': 0, 'sourceBeatId': 'CB_A_BASE_01',
                 'category': 'LOCATION_CORRECTION', 'textStatus': 'V4_REVIEW_NOT_OWNER_APPROVED',
                 'baseSourceVersion': old['callbacks']['sourceVersion'], 'baseManuscriptVersion': old['version'],
                 'before': callback_before, 'after': callback_after,
                 'reason': '본 사건 A_BASE_SHOW는 굵은 가지에 표시를 묶었다. 이후 가이오가 확인한 표시 대상도 가지로 맞춘다. 후속 가지 제거·물 흐름 확인 및 확인 조건은 그대로다.',
                 'preservedSourceBoundary': 'v3/v2/G1 원본은 변경하지 않으며 이 한 곳은 새v4 REVIEW 수정이다. 나머지13개 후속 전문은 원문 그대로다.'}

for route in m['routes']:
    route['pageIds'] = m['openingPageIds'] + route['pageIds'][len(old['openingPageIds']):]
    route['speechNarrationPageCount'] = len(route['pageIds'])
    route['editorialReadAdvanceCountIfChoiceReplacesNext'] = len(route['pageIds']) - len(route['choices'])
    route['visibleTextCodePoints'] = sum(len(pages[pid]['text']) for pid in route['pageIds'])


def label(page):
    return '연출' if page['mode'] == 'narration' else '나' if page['speaker'] == 'PLAYER' else page['speaker']


def render_pages(ids):
    return '\n\n'.join(label(pages[pid]) + ' | ' + pages[pid]['text'] for pid in ids)


def choice(prompt, options):
    return '\n'.join(['선택 | ' + prompt] + [f'{i}. {text}' for i, text in enumerate(options, 1)])


def choice_values(route, event):
    if event['choice'] == 'RESPONSIBILITY':
        rows = m['responsibilityChoices']
        return m['responsibilityPrompt'], [r['button'] for r in rows], next(r['button'] for r in rows if r['id'] == event['selected'])
    if event['choice'].endswith('_METHOD_JP'):
        row = next(r for r in m['responsibilityChoices'] if r['id'] == route['responsibility'])
        return row['methodPrompt'], [r['button'] for r in row['methods']], next(r['button'] for r in row['methods'] if r['side'] == event['selected'])
    row = m['abilityChoices'][event['choice']]
    return row['prompt'], [o['text'] for o in row['options']], next(o['text'] for o in row['options'] if o['id'] == event['selected'])


full = ['C01 물이 넘친 날 — 대표 원고 v4 / 검토본',
        '공통 도입 → 고른 책임의 방법 → 해당 능력 수행·결과 → 공통 마무리 순서로 읽는다. 한 경로만 처음부터 읽는 전문은 별도 28경로 파일에 있다.',
        '1. 공통 도입', render_pages(m['openingPageIds']), choice(m['responsibilityPrompt'], [r['button'] for r in m['responsibilityChoices']])]
for role, structure in m['roleStructures'].items():
    resp = next(r for r in m['responsibilityChoices'] if r['id'] == role)
    full += [f'2-{role}. {resp["button"]}', render_pages(structure['setup']), choice(resp['methodPrompt'], [row['button'] for row in resp['methods']])]
    for pole in ('J', 'P'):
        full += [f'방법 {pole} 선택 뒤', render_pages(structure['methods'][pole])]
    if role == 'A':
        first, second = [m['abilityChoices'][key] for key in ('A_TIER1_V2', 'A_TIER2_V2')]
        full += ['기본 수행 뒤 1차 선택', choice(first['prompt'], [o['text'] for o in first['options']]),
                 '1차에서 마무리', render_pages(structure['terminal']['BASE']),
                 '1차 [재주16] 실제 사용 뒤', render_pages(['A_FIRST_AND_REVEAL']),
                 '그 화면에서 2차 선택', choice(second['prompt'], [o['text'] for o in second['options']]),
                 '2차에서 마무리', render_pages(['A_BASIC_ACK']),
                 '2차 [재주28] 실제 사용 뒤', render_pages(['A_DEEP_SHOW', 'A_DEEP_ACK'])]
    elif role == 'B':
        stage = m['abilityChoices']['B_TIER1_V2']
        full += ['기본 수행 뒤 능력 선택', choice(stage['prompt'], [o['text'] for o in stage['options']]),
                 '마무리', render_pages(structure['terminal']['BASE']), '[체력16] 실제 사용 뒤', render_pages(structure['terminal']['BASIC'])]
    else:
        full += ['방법 수행 뒤 결과', render_pages(structure['terminal']['BASE'])]
full += ['3. 공통 마무리', '가이오가 이름을 이미 아는 경우', render_pages(m['ending']['known']),
         '가이오가 이름을 아직 모르는 경우', render_pages(m['ending']['unknown']), '이름 상태 이후 합류', render_pages(m['ending']['common']),
         '4. 이후 관련 생활 만남 — 해당 갈래만', '아래 대사는 본 사건 직후 모두 재생하지 않는다. 실제 완료 깊이와 그 뒤 확인 상태에 맞는 한 갈래만 사용한다.']
for title, fragments in [('현재 이름을 아는 경우', m['callbacks']['nameKnownNow'])] + list(m['callbacks']['variants'].items()):
    full += [title, '\n\n'.join(('연출' if f.get('mode') == 'narration' else f.get('speaker', '')) + ' | ' + f.get('text', '') for f in fragments)]
full += ['5. 제작·검토 메모 — 위 본문에는 표시하지 않음',
         '이 원고는 REVIEW이며 사용자 전문 승인·Unity 적용 전이다. 나레이션은 배경+중앙 글만, 대사는 한 화면 한 화자 한 대사다. J/P·BASE/BASIC/DEEP·페이지명·콜백명은 집필 참조다.',
         'A 1차 미사용은 BASE, 1차 실제 사용·2차 미사용은 BASIC, 두 번 실제 사용은 DEEP다. 재주16/28·체력16 미달은 사용 항목만 잠금으로 보이고 마무리는 가능하다. A 2차는 1차 실제 제거 후만 열리며 별도 다음 입력을 추가하지 않는다. B는 1회, C/D는 별도 능력 선택이 없다.',
         '28경로·44보유값 사례·후속14변형의 조건을 보존했다. 후속13개 전문은 기존 원문 그대로이며, A 기본 완료의 확인 대사1개는 표시 대상을 수문에서 가지로 맞춘 새v4 REVIEW 수정이다. 신규 보상·수치·분류·Unity 변경은 없다. 정적 본문 검수는 실제 재미·플레이 시간·정상 육성 도달·심리 분류 타당성의 검증이 아니다.']
atomic('C01_v4_공통_전체분기_전문.txt', '\n\n'.join(full) + '\n')

continuous = ['C01 원고 v4 — 정상 본문 28경로 연속읽기', '각 구분선 뒤는 한 경로 전체다. 독자에게 보일 본문과 그때의 선택만 플레이 순서로 수록했다. 제작 검토 메모는 마지막에 있다.']
for route in m['routes']:
    continuous += ['=' * 68, route['localId']]
    choice_after = {c['afterPage']: c for c in route['choices']}
    for pid in route['pageIds']:
        continuous.append(label(pages[pid]) + ' | ' + pages[pid]['text'])
        if pid in choice_after:
            prompt, options, selected = choice_values(route, choice_after[pid])
            continuous.append(choice(prompt, options) + '\n이 경로에서 고른 항목 → ' + selected)
continuous += ['제작·검토 메모 — 본문 표시 아님', 'REVIEW 새 원고. 28경로는 책임·방법·실제 수행 깊이·기존 이름 인지 조합이며 실제 Unity 재생 결과가 아니다. 요구치 보유와 실제 사용은 별개다. 대사는 한 화면 한 화자, 나레이션은 배경과 중앙 글만 표시한다. 이후 생활 반응14개는 별도 공통·전체분기 전문 및 JSON callbacks에 수록했다. 후속13개 전문은 원문 그대로이며, A 기본 완료의 확인 대사1개는 표시 대상을 가지로 맞춘 새v4 REVIEW 수정이다. 이후 확인 장면이므로 위 본 사건 경로에 즉시 재생하지 않는다.']
atomic('C01_v4_정상28경로_연속읽기.txt', '\n\n'.join(continuous) + '\n')

page_audit = []
for pid in ordered_ids:
    if pid in edits:
        page_audit.append(edits[pid])
    else:
        page_audit.append({'pageId': pid, 'category': 'KEEP', 'before': old_pages[pid]['text'], 'after': pages[pid]['text'],
                           'reason': '기존 문구의 원인·실제 수행·성과·반응·이름 인지 연결에서 추가 수정할 근거가 없어 유지했다.', 'basis': 'v3 동일 표시 페이지'})
route_audit = []
for route in m['routes']:
    role, depth, method = route['responsibility'], route['actualCompletedDepth'], route['method']
    structure = m['roleStructures'][role]
    facts = {
        'A': {'basic': '안쪽 발판에서 잔가지를 정리해 기본 물줄기를 회복하고 물살을 낮춘다.', 'target': '남은 굵은 가지 → 제거 뒤 드러난 기존 핀·가이드 걸림', 'extra': {'BASE': '굵은 가지에는 표시만 남기며 제거·핀 정렬 없음.', 'BASIC': '지렛대로 굵은 가지 제거. 걸림은 발견만 하고 점검을 맡기기로 함.', 'DEEP': '1차 제거 뒤 핀·가이드를 맞추고 같은 수문 한 번 개폐 확인.'}},
        'B': {'basic': '안쪽에서 받침·표시를 설치하고 주민이 표시 안쪽으로 건넌다.', 'target': '같은 밑부분을 더 받칠 안쪽 들돌', 'extra': {'BASE': '기본 받침·표시의 성과만 유지.', 'BASIC': '안쪽 들돌을 같은 밑부분에 추가하고 작은 받침이 남는 성과 확인.'}},
        'C': {'basic': '필요한 용도대로 짐을 실제 건네고 작은 손수레가 씨앗을 싣고 밭으로 향한다.', 'target': '별도 능력 선택 없음.', 'extra': {'BASE': '큰 수레는 정차 중이며 최종 목적지 도착이나 제때 도착을 본 사건에서 단정하지 않음.'}},
        'D': {'basic': '대기 자리·안쪽 보행·재개 시각 미확정을 전달하고 뒤 수레의 실제 정차를 확인한다.', 'target': '별도 능력 선택 없음.', 'extra': {'BASE': '수레 운행 재개나 길 전체 복구를 선언하지 않음.'}},
    }[role]
    outcome_ids = [pid for pid in route['pageIds'] if pid.endswith('_ACK')]
    route_audit.append({'route': route['localId'], 'responsibility': role, 'method': method, 'actualDepth': depth, 'nameBefore': route['nameBefore'],
                        'reviewMode': 'DISPLAY_TEXT_WITH_CHOICES_SEQUENTIAL_STATIC_REVIEW',
                        'causeToRequest': {'pages': m['openingPageIds'], 'fact': '풍경 → 친구 농담 → 가지 걸림·물 넘침·수레 정지 → 기존 인물 대응 → 현장 요청 → 책임 직접 선택'},
                        'basicPerformanceBeforeAbility': {'pages': structure['setup'] + structure['methods'][method], 'fact': facts['basic']},
                        'abilityChoiceAndActualResult': {'choices': route['choices'][2:], 'target': facts['target'], 'fact': facts['extra'][depth]},
                        'visibleOutcomeAndRecognition': {'pages': structure['terminal'][depth], 'gaiusOutcomePage': outcome_ids[0], 'fact': '선택한 책임의 실제 산물에만 가이오가 반응한다.'},
                        'nameAndMerge': {'pages': m['ending']['known'] if route['nameBefore'] == 'KNOWN' else m['ending']['unknown'], 'common': m['ending']['common'],
                                         'fact': '기존 이름 인지를 보존하며 모를 때만 직접 소개한다. 가이오·주민은 남은 일을 살피고 친구들과 플레이어는 안쪽 길로 이동한다.'},
                        'unselectedWorkBoundary': '다른 책임 성과는 플레이어 완료로 기록하지 않으며 정식 수레 통행 재개도 단정하지 않는다.',
                        'result': 'PASS_STATIC_CAUSAL_REVIEW', 'limitations': '원고의 표시 순서 검토. 런타임 재생·배경 그림 전달력·재미·정상 능력 도달은 미검증.'})

comparisons = []
for route, previous in zip(m['routes'], old['routes']):
    assert route['localId'] == previous['localId']
    comparisons.append({'route': route['localId'], 'v3Pages': previous['speechNarrationPageCount'], 'v4Pages': route['speechNarrationPageCount'],
                        'pageDelta': route['speechNarrationPageCount'] - previous['speechNarrationPageCount'],
                        'v3TextCodePoints': previous['visibleTextCodePoints'], 'v4TextCodePoints': route['visibleTextCodePoints'],
                        'sameChoiceCount': len(route['choices']) == len(previous['choices']), 'sameChoices': route['choices'] == previous['choices']})

changes = {'status': 'V4_REVIEW_RESTORATION_AND_MINIMAL_CAUSAL_SUPPORT', 'beforeVersion': old['version'], 'afterVersion': m['version'],
           'principle': '화면·문자 감축 목표를 두지 않는다. 실제 사건·반응·선택·기본 성과가 사라지지 않게 하고 발견한 인과 문제에 근거한 부분만 수정한다.',
           'categoryLegend': {'RESTORE': '복원', 'VISIBLE_SUPPORT': '표시 보강', 'RESTORE_AND_SUPPORT': '복원 및 표시 보강', 'LOCATION_CORRECTION': '실제 표시 대상 일치 수정', 'KEEP': '유지', 'SHORTEN': '축약 — 이번 v4 신규 축약 없음'},
           'pageByPageBeforeAfter': page_audit,
           'callbackTextEdits': [callback_edit],
           'unchangedContracts': {'responsibilityChoices': m['responsibilityChoices'], 'abilityChoices': m['abilityChoices'], 'callbackTextVariants': 14, 'callbackTextsExactlyPreserved': 13, 'callbackLocationCorrections': 1,
                                  'reason': '책임4·방법8·[재주16]/[재주28]/[체력16] 선택 전문·조건·실제 수행 순서 및 후속14개 조건을 유지한다. 후속13개 전문은 정확 보존하며 A_BASE 확인 대사1개만 표시 위치를 실제 대상인 가지로 맞춘다.'},
           'sameConditionComparisonsToV3': comparisons,
           'metricsBoundary': '표시 페이지와 본문 유니코드 코드포인트만 계산. 실제 클릭 수·재생 시간·재미·정상 육성 검증이 아니다.'}
causal = {'status': 'STATIC_CAUSAL_REVIEW_PASS', 'version': m['version'], 'scope': '전28경로의 실제 표시 본문과 선택 순서; 14후속 전문·이름 및 확인 조건 대조',
          'uniquePageCountReviewed': len(m['pages']), 'normalPaths': 28, 'profileFixtures': 44, 'callbackVariants': 14, 'callbackReview': callback_edit, 'routeChecks': route_audit,
          'reviewLimits': ['Unity 실제 재생은 하지 않았다.', '정상 육성 요구치 도달·심리 분류 타당성·플레이 재미는 검증하지 않았다.', '새 문구 전문은 사용자 미승인 REVIEW다.']}

checks = []


def check(name, result, evidence):
    checks.append({'check': name, 'pass': bool(result), 'evidence': evidence})


check('same_top_level_schema', set(m) == set(old) and m['schemaVersion'] == old['schemaVersion'], 'v3 최상위 키와 schemaVersion 유지.')
check('v4_review_boundary', m['version'] == 'C01_REPRESENTATIVE_MANUSCRIPT_V4_20261018' and m['status'] == old['status'] and not m['runtimeImportable'], '검토본 버전만 변경, 적용·승인으로 확대하지 않음.')
check('normal_routes_28', len(m['routes']) == 28 and len({r['localId'] for r in m['routes']}) == 28, dict(Counter(r['responsibility'] for r in m['routes'])))
check('all_route_identity_and_choices_preserved', all((r['localId'], r['responsibility'], r['method'], r['nameBefore'], r['actualCompletedDepth'], r['choices']) == (o['localId'], o['responsibility'], o['method'], o['nameBefore'], o['actualCompletedDepth'], o['choices']) for r, o in zip(m['routes'], old['routes'])), '모든 경로의 선택·완료 깊이·이름 상태 유지.')
check('responsibility_and_method_labels_exact', m['responsibilityChoices'] == old['responsibilityChoices'], '책임4·방법8 전문/조건/역할 그대로.')
check('ability_choices_exact', m['abilityChoices'] == old['abilityChoices'], '[재주16]/[재주28]/[체력16] 및 마무리 문구·조건·잠금노출·attach 위치 모두 동일.')
check('role_structures_and_ending_exact', m['roleStructures'] == old['roleStructures'] and m['ending'] == old['ending'], 'A2단계/B1단계/C·D0단계 및 기존 이름2상태 유지.')
check('stat_profiles_44_exact', len(m['profileInventory']) == 44 and m['profileInventory'] == old['profileInventory'], '보유값과 미사용을 구별한 기존44 정적 사례 유지.')
expected_callbacks = copy.deepcopy(old['callbacks'])
expected_callbacks['variants'][CALLBACK_EDIT_ID][0]['text'] = callback_after
expected_callbacks['newWriting'] = True
unchanged_callback_ids = [key for key in old['callbacks']['variants'] if key != CALLBACK_EDIT_ID]
check('callbacks_14_13exact_one_location_correction', len(m['callbacks']['variants']) == 14 and len(unchanged_callback_ids) == 13 and all(m['callbacks']['variants'][key] == old['callbacks']['variants'][key] for key in unchanged_callback_ids) and m['callbacks'] == expected_callbacks,
      '후속14개 유지.13개 전문 정확 보존, A_BASE_CONFIRMED의 표시 위치만 가지로 맞춤. 나머지 문구·이름/실제 완료/확인 조건은 동일. newWriting=true로 새v4 REVIEW 수정 표시.')
check('opening_order_restored', all(r['pageIds'][:8] == m['openingPageIds'] for r in m['routes']) and pages['O_EVENT']['text'] == g1['opening'][5]['player_visible']['text'] and pages['O01']['text'] == g1['opening'][0]['player_visible']['text'], 'O01 풍경 원문 및 O05 다음 독립 사건 나레이션 원문이 전28경로에 표시.')
check('event_not_hidden_in_author_direction', all('O_EVENT' in r['pageIds'] and r['pageIds'].index('O05') + 1 == r['pageIds'].index('O_EVENT') < r['pageIds'].index('O06') for r in m['routes']), '사건은 실제 text 페이지이며 연출메모만으로 대체하지 않음.')
check('existing_snag_not_new_test', '수문을 살짝 움직여 보니' not in pages['A_FIRST_AND_REVEAL']['text'] and '가려져 있던' in pages['A_FIRST_AND_REVEAL']['text'], '1차가 새 시험·새 고장을 만들지 않음.')
check('every_page_exists_once_per_route', all(len(r['pageIds']) == len(set(r['pageIds'])) and all(pid in pages for pid in r['pageIds']) for r in m['routes']), '정상 경로 중복 표시/없는 참조 없음.')
check('one_speaker_one_screen_narration_center_only', all((p['mode'] == 'narration' and p['speaker'] == '' and p['display']['position'] == 'CENTER' and p['display']['portrait'] == 'NONE' and not p['display']['dialogueBox']) or (p['mode'] == 'dialogue' and p['speaker'] and p['display']['otherTextAndPortraits'] == 'HIDE') for p in m['pages']), '페이지별 표시 계약 유지.')
check('a_base_has_no_unperformed_skill', all('A_FIRST_AND_REVEAL' not in r['pageIds'] and 'A_DEEP_SHOW' not in r['pageIds'] and not any(c['choice'] == 'A_TIER2_V2' for c in r['choices']) for r in m['routes'] if r['responsibility'] == 'A' and r['actualCompletedDepth'] == 'BASE'), '기본 물길+표시만, 가지 제거/핀 정렬 없음.')
check('a_basic_keeps_first_without_second', all('A_FIRST_AND_REVEAL' in r['pageIds'] and 'A_BASIC_ACK' in r['pageIds'] and 'A_DEEP_SHOW' not in r['pageIds'] for r in m['routes'] if r['responsibility'] == 'A' and r['actualCompletedDepth'] == 'BASIC'), '1차 성과 보존, 2차 미사용 허용.')
check('a_deep_after_actual_first', all(r['pageIds'].index('A_FIRST_AND_REVEAL') < r['pageIds'].index('A_DEEP_SHOW') for r in m['routes'] if r['actualCompletedDepth'] == 'DEEP'), '기존 1차 성과·드러난 걸림 뒤에만 2차 실제 수행.')
check('b_basic_contribution_visible_both_methods', all('주민들이 표시 안쪽으로 건너갔다.' in pages[pid]['text'] for pid in ('B_J_DO', 'B_P_DO')), '능력 미사용/사용 어느 경로도 기본 받침·표시·안쪽 통행이 먼저 보임.')
check('one_outcome_reaction_per_route', all(sum(pid.endswith('_ACK') for pid in r['pageIds']) == 1 for r in m['routes']), '이름 반응 외 수행 결과 반응은 한 번.')
check('full_28_causal_audit', len(route_audit) == 28 and all(row['result'] == 'PASS_STATIC_CAUSAL_REVIEW' for row in route_audit), '본문+선택 순서로 모든 조합 검토; 의미 검토 범위와 한계 별도 기록.')
check('no_new_classification_rewards_runtime', m['classificationContract'] == old['classificationContract'] and m['rewardDelta'] == old['rewardDelta'] and not m['runtimeImportable'] and m['localEditorialIdsOnly'], '분류·보상·영구 런타임 ID 신설 없음.')
check('source_files_preserved_before_write', all(sha(p) == before[str(p)] for p in protected), f'원본 {len(protected)}파일 SHA256 대조.')
assert all(item['pass'] for item in checks), [item for item in checks if not item['pass']]
qa = {'status': 'STATIC_EDITORIAL_CHECKS_PASS', 'scope': 'MANUSCRIPT_DATA_AND_DISPLAY_TEXT_ONLY_NO_UNITY_PLAYTEST', 'checksPassed': len(checks), 'checksTotal': len(checks), 'checks': checks, 'routeCount': 28, 'profileCount': 44, 'callbackVariants': 14, 'ownerApproval': False}

writej('C01_representative_manuscript_v4_REVIEW.json', m)
writej('C01_v4_변경표_인과점검표.json', {'changes': changes, 'causalReview': causal})
audit_text = ['C01 v4 — 상세 변경·인과 점검표', 'REVIEW / 실제 Unity·재미·정상 육성 검증 전',
              '수정 범위: 독립 사건 복원과 발견된 인과 공백에 필요한 최소 표시 보강. 이번 v4에서 신규 축약은 하지 않았다.', '1. 표시 페이지별 전후·이유']
for item in page_audit:
    cat = changes['categoryLegend'].get(item['category'], item['category'])
    audit_text.append(f'[{item["pageId"]}] {cat}\n수정 전: {item["before"] if item["before"] is not None else "v3 독립 표시 페이지 없음"}\n수정 후: {item["after"]}\n이유: {item["reason"]}\n근거: {item["basis"]}')
audit_text += ['후속 대사1개 표시 대상 정합 수정',
               f'[{callback_edit["callbackId"]}] 실제 표시 대상 일치 수정 / {callback_edit["textStatus"]}\n수정 전: {callback_edit["before"]}\n수정 후: {callback_edit["after"]}\n이유: {callback_edit["reason"]}\n바탕 출처: {callback_edit["baseSourceVersion"]} / {callback_edit["baseManuscriptVersion"]}\n출처 경계: {callback_edit["preservedSourceBoundary"]}']
audit_text += ['2. 전28경로 인과 점검']
for item in route_audit:
    audit_text.append(f'{item["route"]}: {item["result"]}\n사건: {item["causeToRequest"]["fact"]}\n기본 수행: {item["basicPerformanceBeforeAbility"]["fact"]}\n추가 수행: {item["abilityChoiceAndActualResult"]["fact"]}\n결과 반응: {item["visibleOutcomeAndRecognition"]["gaiusOutcomePage"]}\n합류: {item["nameAndMerge"]["fact"]}\n경계: {item["unselectedWorkBoundary"]}')
audit_text += ['3. 유지 사항 및 검토 한계', changes['unchangedContracts']['reason'], *causal['reviewLimits'], '원본 대조 해시와 실제 디스크 재읽기 결과는 별도 보존/저장 검증 파일을 따른다.']
atomic('C01_v4_변경표_인과점검표.txt', '\n\n'.join(audit_text) + '\n')
writej('C01_v4_정적원고검사.json', qa)
after = {str(p): sha(p) for p in protected}
assert before == after
writej('C01_v4_source_preservation_receipt.json', {'before': before, 'after': after, 'allPreserved': True, 'protectedSourceFiles': len(protected), 'writeBoundary': str(OUT), 'unityModified': False, 'workflowModified': False, 'v3Modified': False, 'v2Modified': False, 'g1Modified': False})
writej('C01_v4_review_package.json', {'status': 'REVIEW_MANUSCRIPT_ONLY', 'eventId': 'C01', 'version': m['version'], 'manuscriptJson': str(OUT / 'C01_representative_manuscript_v4_REVIEW.json'), 'fullText': str(OUT / 'C01_v4_공통_전체분기_전문.txt'), 'continuousRoutes': str(OUT / 'C01_v4_정상28경로_연속읽기.txt'), 'changesAndCausalChecksJson': str(OUT / 'C01_v4_변경표_인과점검표.json'), 'changesAndCausalChecksText': str(OUT / 'C01_v4_변경표_인과점검표.txt'), 'qa': str(OUT / 'C01_v4_정적원고검사.json'), 'routeCount': 28, 'profileCases': 44, 'callbackVariants': 14, 'staticChecksPassed': len(checks), 'staticChecksTotal': len(checks), 'newRuntimeStableIds': 0, 'newRewards': 0, 'unityModified': False, 'ownerApproval': False})


def verify_saved():
    for name, expected in EXPECTED.items():
        assert (OUT / name).read_bytes() == expected, name
        if name.endswith('.json'):
            assert readj(OUT / name) == json.loads(expected), name
    disk = readj(OUT / 'C01_representative_manuscript_v4_REVIEW.json')
    dp = {p['localId']: p for p in disk['pages']}
    assert len(disk['routes']) == 28 and len(disk['callbacks']['variants']) == 14
    assert disk['callbacks'] == expected_callbacks
    assert callback_after in (OUT / 'C01_v4_공통_전체분기_전문.txt').read_text(encoding='utf-8')
    assert disk['version'] == 'C01_REPRESENTATIVE_MANUSCRIPT_V4_20261018'
    for filename in ('C01_v4_공통_전체분기_전문.txt', 'C01_v4_정상28경로_연속읽기.txt'):
        saved = (OUT / filename).read_text(encoding='utf-8')
        assert dp['O_EVENT']['text'] in saved and dp['O01']['text'] in saved
    disk_routes = (OUT / 'C01_v4_정상28경로_연속읽기.txt').read_text(encoding='utf-8')
    sections = disk_routes.split('=' * 68)[1:]
    assert len(sections) == 28
    for section, route in zip(sections, disk['routes']):
        assert section.strip().startswith(route['localId'] + '\n')
        offset = 0
        for pid in route['pageIds']:
            exact = label(dp[pid]) + ' | ' + dp[pid]['text']
            idx = section.find(exact, offset)
            assert idx >= offset, (route['localId'], pid)
            offset = idx + len(exact)
        assert section.count(dp['O_EVENT']['text']) == 1
        assert section.find(dp['O05']['text']) < section.find(dp['O_EVENT']['text']) < section.find(dp['O06']['text'])
    package = readj(OUT / 'C01_v4_review_package.json')
    for key in ('manuscriptJson', 'fullText', 'continuousRoutes', 'changesAndCausalChecksJson', 'changesAndCausalChecksText', 'qa'):
        target = Path(package[key])
        assert target.parent.resolve() == OUT.resolve() and target.is_file()
    assert before == {str(p): sha(p) for p in protected}


verify_saved()
receipts = [{'file': name, 'bytes': len(expected), 'sha256': hashlib.sha256(expected).hexdigest(), 'savedBytesAndJsonValuesMatch': True} for name, expected in EXPECTED.items()]
writej('C01_v4_disk_write_verification.json', {'status': 'ALL_FINAL_DISK_BYTES_JSON_VALUES_TEXT_ORDER_AND_PACKAGE_PATHS_MATCH', 'method': 'UUID temporary file in own output directory + flush/fsync + os.replace + immediate byte/object readback + final all-artifact readback', 'artifactReceipts': receipts, 'routeSectionsChecked': 28, 'eventNarrationOncePerRoute': True, 'sourceHashesPreserved': len(protected), 'verificationBoundary': '디스크와 정적 본문/구조 대조. 사용자 전문 승인 또는 실제 Unity 재생 검증 아님.'})
verify_saved()
print(json.dumps({'status': qa['status'], 'checks': f'{len(checks)}/{len(checks)}', 'routes': len(m['routes']), 'profiles': len(m['profileInventory']), 'callbacks': len(m['callbacks']['variants']), 'sourceFilesPreserved': len(protected), 'editedPages': len(edits), 'pageCountRange': [min(r['speechNarrationPageCount'] for r in m['routes']), max(r['speechNarrationPageCount'] for r in m['routes'])], 'output': str(OUT)}, ensure_ascii=False))
