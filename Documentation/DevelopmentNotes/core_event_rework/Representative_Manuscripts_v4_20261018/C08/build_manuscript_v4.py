from pathlib import Path
from copy import deepcopy
import hashlib
import json
import os
import statistics
import uuid


BASE = Path(r'N:\개인\0게임개발\UDT3\output\core_event_rework')
OUT = Path(__file__).resolve().parent
EXPECTED_OUT = BASE / 'Representative_Manuscripts_v4_20261018' / 'C08'
assert OUT == EXPECTED_OUT.resolve(), 'The writer may write only to the C08 v4 directory.'
V3 = BASE / 'Representative_Manuscripts_v3_20261018' / 'C08'
V1 = BASE / 'C08_Manuscript_v1_20261018'
SRC = V3 / 'C08_review_draft_v3.json'
CANON = Path(r'N:\개인\0게임개발\UDT3\tmp\pdfs\coreevents_20261017\full_production_canon_20261005_extracted.txt')
CB4 = Path(r'D:\unity\project\UDT3\UDT3\Tools\NpcDialogueSourceRelease_20261003\인물별\05_바룩_승인원문.txt')
INPUTS = sorted(set(
    list(V3.glob('*.json')) + list(V3.glob('*.txt')) + [V3 / 'build_manuscript.py']
    + [V1 / n for n in [
        'C08_review_draft.json', 'C08_전체분기_원고검토_v1.txt',
        'C08_경로별_연속읽기_v1.txt', 'source_evidence.json',
        'source_conflicts_and_limits.json', 'independent_review.json']]
    + [BASE / 'G1_20261017' / 'game_blueprint.json',
       BASE / 'Event_Manuscript_Framework_v2_20261018' / 'writing_contract.json',
       CANON, CB4]
))


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def read_json(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


def atomic_text(name, text):
    destination = OUT / name
    assert destination.resolve().parent == OUT
    assert destination.suffix in {'.json', '.txt'}
    temporary = OUT / (destination.stem + '.' + uuid.uuid4().hex + '.tmp')
    try:
        with temporary.open('w', encoding='utf-8-sig', newline='\n') as stream:
            stream.write(text)
            stream.flush()
            os.fsync(stream.fileno())
        os.replace(temporary, destination)
    finally:
        if temporary.exists():
            temporary.unlink()
    assert destination.read_text(encoding='utf-8-sig') == text


def atomic_json(name, value):
    atomic_text(name, json.dumps(value, ensure_ascii=False, indent=2) + '\n')
    assert read_json(OUT / name) == value


before = {str(path): sha(path) for path in INPUTS}
old = read_json(SRC)
v1 = read_json(V1 / 'C08_review_draft.json')
g1 = read_json(BASE / 'G1_20261017' / 'game_blueprint.json')['events'][7]
assert g1['source'] == 'C08'
draft = deepcopy(old)
# v3's data format is retained; only the manuscript revision changes.
draft.update(manuscriptVersion='C08_REPRESENTATIVE_v4_20261018',
             previousVersion=str(SRC), date='2026-10-18',
             status='REVIEW_NOT_APPLIED')
draft['editorialScope']['purpose'] = '표시 원고만으로 발견의 원인·공동 읽기·선택할 이유·실제 수행·결과·후속 인지가 이어지는지 다시 읽고, 실제 누락만 복원한다. 고정 분량 목표는 두지 않는다.'
draft['props']['preserved'] = old['props']['preserved'].replace('현행 v1/v3', '현행 v1/v3/v4')

EDITS = {
    'OPEN_FIND': {
        'text': '겨울 기록실. 나는 바룩과 오래된 현장 야장을 다시 묶고 있었다. 접힌 야장 사이에서 봉투와 종이가 나왔다. 종이 아래쪽이 곧게 잘려 있어 손을 멈췄다.',
        'gap': 'v3은 두 사람이 하던 정리 작업과 발견 직후 손을 멈춘 반응을 지워, 봉투가 저절로 등장하는 수동적 도입이 됐다.',
        'repair': '정본 1887~1911의 공동 정리·발견·손 멈춤을 한 나레이션에 복원한다. 누가 넣거나 잘랐는지는 쓰지 않는다.',
        'basis': 'Full Production Canon C08 Story Function / COMMON OPENING, 1887~1911행',
    },
    'OPEN_SCOPE': {
        'text': '잡아당기지 말고 받침에 올려줘. 여기서 같이 읽어보자.',
        'gap': '약한 종이를 다루는 주의가 빠져, 뒤의 받침 작업이 필요한 상황을 줄였다.',
        'repair': 'v1의 잡아당기지 말라는 요청만 되살린다. 다른 경로도 동일하게 안전하게 읽는다.',
        'basis': 'v1 OPEN_SCOPE; 정본 COMMON OPENING 1917행',
    },
    'OPEN_UNKNOWN': {
        'text': '누구에게 한 말인지는 남은 글로는 모르겠네. 남은 말과 발견한 자리는 함께 남겨두자.',
        'gap': '수신 대상을 모른다는 말 다음에 바로 책임 메뉴로 넘어가, 모름을 인정하고도 지금 할 수 있는 일이 무엇인지 연결이 약했다.',
        'repair': '이미 읽은 말과 현재 목격한 발견 위치를 보존하자는 짧은 요청으로 선택 목적을 잇는다. 사과 대상·수신인을 새로 정하지 않는다.',
        'basis': 'G1 C08 남은 말 정리·네 산물 / 정본 현재 사건 상태·공통 마무리',
    },
    'B_30_RESPONSE': {
        'text': '손을 떼도 펼쳐져 있네.',
        'gap': '30 수행 결과는 확인해야 하지만, 이어지는 보존 틀 제안은 B_ABILITY_2와 같은 질문을 반복한다.',
        'repair': '30의 펼친 상태에 대한 반응은 남기고, 보존 틀 제안은 다음 선택 질문과 중복되어 제거한다. 읽기 화면과 다음 선택 질문은 그대로 유지한다.',
        'basis': '정본 C08 Deep Causal Trigger 4706~4714행 / v1 B_30_RESPONSE',
    },
    'D_SETUP': {
        'text': '이 야장과 함께 묶인 목록도 여기 있네. 자료를 받은 때는 확인해볼 수 있겠어.',
        'gap': '함께 들어온 목록이 무엇과 연결된 자료인지 표시 대사에서 분명하지 않았다.',
        'repair': '지금 발견을 살피던 자료 묶음의 목록으로 대상을 특정한다. 작성·절단 날짜를 확정하지 않는다.',
        'basis': 'v1 D_SETUP / 정본 C08 목록·보관 기록 소품',
    },
    'D_E_3': {
        'text': '나는 바룩과 항목을 맞춰 새 비교표의 ‘확인’ 칸에 수합 이력을 적었다. 작성·절단 시점은 ‘모름’으로 남겼다.',
        'gap': '뒤 화면에 비교표가 나오는데, 그 표를 새로 만드는 수행이 표시 원고에서 빠져 있었다.',
        'repair': 'E는 함께 맞추는 동안 새 비교표를 채웠다고 명시한다. 원본 목록에 쓰지 않는다.',
        'basis': 'v1 D_BASE_STATE / G1 PROPHET methodA',
    },
    'D_I_1': {
        'text': '편지와 목록을 살펴 새 비교표를 만들었다. 받은 이력은 ‘확인’에, 작성·절단 시점은 ‘모름’에 적었다.',
        'gap': 'I도 비교표의 출현이 뒤 화면에만 남아, 먼저 완성하는 산물이 무엇인지 약해졌다.',
        'repair': 'I는 먼저 새 비교표를 만들고 다음 두 대사에서 확인받는 순서를 분명히 한다.',
        'basis': 'v1 D_BASE_STATE / G1 PROPHET methodB',
    },
    'D_BASE_STATE': {
        'text': '같은 묶음에서 같은 항목이 적힌 목록 한 장을 더 꺼내 비교표 옆에 놓았다. 두 목록에는 서로 다른 작은 표기가 붙어 있었다.',
        'gap': '두 번째 목록이 어디서 나온 것인지 빠지고, 표기 차이만 갑자기 제시됐다.',
        'repair': '같은 자료 묶음에서 꺼내 놓는 실제 행동을 보강한다. 표기의 뜻은 사용 전에 밝히지 않는다.',
        'basis': '정본 C08 Basic Trigger 4734~4739행 / v1 D_BASE_STATE',
    },
    'D_USE_30': {
        'text': '기록실 표기 안내를 두 목록 옆에 놓고, 서로 다른 작은 표기를 하나씩 맞춰 읽었다. 뒤 목록의 표기는 앞 기록을 옮겼다는 뜻이었다. 새 비교표에 ‘앞 기록을 옮김’이라고 적고 두 목록을 선으로 이었다.',
        'gap': '안내와 맞췄다는 요약 직후 계통이 확정돼, 어떤 단서로 왜 그런 결론을 내리고 무엇을 기록했는지 연결이 얇았다.',
        'repair': '이미 근거가 있는 안내와 두 표기의 대조→표기의 뜻→새 표의 표시를 복원한다. 현물에 없는 정확 기호·날짜는 발명하지 않는다.',
        'basis': 'v1 D_USE_30 / 정본 C08 지식30 Basic Trigger·대조 행동·Visible Output 4734~4739행',
    },
}

ADDED = {
    'OPEN_READ_STATE': {
        'text': '바룩이 작업대 위로 받침종이를 밀어 넣었다. 나는 편지와 봉투를 그 위에 올리고, 들리는 종이를 손끝으로 받쳤다.',
        'gap': '받침에 올리라는 말 뒤 곧바로 문서 글자가 나타나 실제 공동 읽기 자세와 원본 위치가 화면에 없었다.',
        'repair': '기존 받침종이를 실제 쓰는 한 단위를 복원한다. B 미선택도 안전하게 읽고, A의 원본 작업대 위치도 현장에서 안다.',
        'basis': '정본 COMMON OPENING 1912·1917행 / C08 재주30 Basic Trigger 4700행',
        'facts': ['basic_common_reading_supported', 'original_on_baruch_worktable', 'raised_paper_supported_by_hand'],
    },
    'A_HANDOFF_MOVE': {
        'text': '원본은 바룩의 작업대에 두고 문밖 분류 자리로 갔다. 정리 도우미에게 사본을 내밀었다.',
        'gap': '사본 제작 뒤 이동·대상 제시 없이 인계 대화가 시작돼, 도우미가 누구에게 무엇을 받는지 공간 연결이 생략됐다.',
        'repair': '기존 문밖 분류 자리와 기존 도우미에게 실제 사본을 내미는 한 단위만 추가한다. 실제 수령·복귀 보고는 기존 대사로 유지한다.',
        'basis': 'v1 A_SETUP·A_HANDOFF_PLAYER·A_RESULT / 정본 당일 정리 도우미',
        'facts': ['copy_offered_to_current_helper', 'original_retained_on_worktable'],
    },
}

for key, entry in EDITS.items():
    draft['nodes'][key]['text'] = entry['text']
    draft['nodes'][key]['sourceStatus'] = 'NEW_REVIEW_V4'
for key, entry in ADDED.items():
    draft['nodes'][key] = {
        'localId': key, 'kind': 'narration', 'speaker': '',
        'text': entry['text'], 'sourceStatus': 'NEW_REVIEW_V4',
        'portrait': '', 'facts': entry['facts'],
    }

for route in draft['routes']:
    order = route['localScreenOrder']
    order.insert(order.index('READ_LETTER'), 'OPEN_READ_STATE')
    if route['branch'] == 'A':
        order.insert(order.index('A_HANDOFF_PLAYER'), 'A_HANDOFF_MOVE')
    route['readingScreens'] = sum(draft['nodes'][key]['kind'] != 'choice' for key in order)
    route['decisionScreens'] = sum(draft['nodes'][key]['kind'] == 'choice' for key in order)
    route['wordCharacters'] = sum(len(draft['nodes'][key].get('text', '')) for key in order)

draft['editorialAssessment'] = {
    'novelist': '실제로 야장을 묶다가 발견한 인과, 공동 읽기 자세, 모르는 대상을 인정한 뒤 남길 것을 고르는 이유를 보강했다. 편지 끝을 채우는 질문복창이나 가사 선해설은 되살리지 않았다. C 노래·반응은 v3 그대로다.',
    'gamePlanner': '네 책임과 여덟 E/I 수행, 세 직접 능력 선택 및 14경로 조건을 보존했다. A의 이동·실제 인계, B의 펼친 상태에서 틀로 이어지는 이유, D의 비교표 생성·두 번째 목록·표기 대조를 표시 원고에 연결했다.',
    'remainingRisks': [
        'A/B/D의 E/I 차이는 작업 중 교환과 완성 후 대조의 차이다. 실제 선택 이유·재미·심리 분류 타당성은 미검증이다.',
        '목록의 정확 표기 기호와 안내 문면은 원자료 현물이 확정돼 있지 않다. 표시 원고에는 대조 행위와 해석 근거를 쓰되, 실제 자료 그림이 검증됐다고 주장하지 않는다.',
        '재주30/42·지식30의 정상 육성 도달 및 실제 플레이는 미검증이다.',
        '공통 끝 바룩 문구는 v3의 출처 상태를 그대로 보존한 이전 REVIEW 재사용이다. 신규 연결문과 전체 v4는 사용자 미승인 REVIEW이다.',
        '작성자·사과 대상·절단 원인에 관한 작가용 설정 충돌은 그대로 보류한다. 공개 원고에서 어느 후보도 확정하지 않았다.',
    ],
}

node_changes = []
for key, entry in {**EDITS, **ADDED}.items():
    node_changes.append({
        'id': key, 'action': 'ADD' if key in ADDED else 'REVISE',
        'oldText': old['nodes'].get(key, {}).get('text'),
        'newText': draft['nodes'][key]['text'],
        'gap': entry['gap'], 'repair': entry['repair'], 'basis': entry['basis'],
        'status': 'NEW_REVIEW_V4_NOT_USER_APPROVED',
    })


def preserved_reason(key, node):
    if node['kind'] == 'choice':
        return '책임·방법·능력 직접 사용의 의미와 요구치·잠금 표시·SKIP 문구가 유지돼야 한다. 연결 복원은 선택 화면을 바꾸지 않고 처리했다.'
    if node.get('sourceStatus') in {'APPROVED_QUOTE_NEW_ASSEMBLY', 'PHASE6_PATCH01_EXACT'}:
        return '승인 정확 인용이며, 필요한 정보와 가창·피드백 순서가 이미 연결돼 있다. 글자·구두점·줄바꿈까지 그대로 유지한다.'
    if key.startswith('C_'):
        return '공통 편지 읽기→노래 선택→해당 방법의 실제 가사→바룩 반응→별도 종이의 표기가 이미 연결된다. 가사 선해설과 반복 요약을 다시 넣을 이유가 없다.'
    if key in {'A_HANDOFF_PLAYER', 'A_HANDOFF_HELPER', 'A_RESULT'}:
        return '새 이동 단위 다음 기존의 출처 설명·수령·목록 편입·복귀 보고가 자연스럽게 이어진다. 바룩의 직접 목격으로 바꿀 이유가 없다.'
    if key.startswith('A_'):
        return 'E는 작업 중 구절 교환, I는 완성 후 대조를 이미 실제 수행한다. 누락된 공간 전환만 별도 보강하므로 이 문장은 그대로 둔다.'
    if key.startswith('B_'):
        return '기본 지지의 정상 성과와 실제 30/42 수행·사용 결과가 이미 있다. 공통 읽기 상태와 30 반응을 보강했으므로 이 수행을 다시 설명할 필요가 없다.'
    if key.startswith('D_'):
        return '기록의 수합과 작성 시점을 구별하거나 미사용 보류·사용 결과를 확인하는 기존 내용이 유효하다. 새 비교표·표기 대조 연결만 보강한다.'
    if key == 'CLOSE_BARUCH':
        return '기존 REVIEW 재사용 문구와 출처 상태를 함께 보호한다. 별도 승인문으로 격상하지 않는다.'
    if key == 'CLOSE_TABLE':
        return '편지 곁에 봉투를 펼쳐 두는 마무리는 모든 선택 산물과 충돌하지 않는다. 미선택 산물을 만들어냈다고 주장하지 않는다.'
    return '선택과 실제 수행의 연결에 누락이 없어 본문을 바꿀 이유가 없다.'


unchanged = [{
    'id': key, 'kind': node['kind'], 'reason': preserved_reason(key, node),
    'textOrChoiceExact': draft['nodes'][key] == node,
} for key, node in old['nodes'].items() if key not in EDITS]

metrics = []
for route in draft['routes']:
    previous = next(r for r in old['routes'] if r['id'] == route['id'])
    metrics.append({
        'routeId': route['id'], 'choices': route['choices'],
        'minimumStats': route['minimumStats'],
        'beforeReadingScreens': previous['readingScreens'],
        'afterReadingScreens': route['readingScreens'],
        'beforeDecisionScreens': previous['decisionScreens'],
        'afterDecisionScreens': route['decisionScreens'],
        'beforeBodyCharacters': previous['wordCharacters'],
        'afterBodyCharacters': route['wordCharacters'],
        'deltaBodyCharacters': route['wordCharacters'] - previous['wordCharacters'],
    })

summary = {
    'routeCount': len(draft['routes']), 'responsibilityCount': 4,
    'methodCount': 8, 'directAbilityChoices': 3,
    'choiceNodes': sum(n['kind'] == 'choice' for n in draft['nodes'].values()),
    'choiceOptions': sum(len(n.get('options', [])) for n in draft['nodes'].values()),
    'revisedNodes': len(EDITS), 'addedNodes': len(ADDED), 'unchangedNodes': len(unchanged),
    'averageBeforeReadingScreens': round(statistics.mean(m['beforeReadingScreens'] for m in metrics), 2),
    'averageAfterReadingScreens': round(statistics.mean(m['afterReadingScreens'] for m in metrics), 2),
    'averageBeforeBodyCharacters': round(statistics.mean(m['beforeBodyCharacters'] for m in metrics), 2),
    'averageAfterBodyCharacters': round(statistics.mean(m['afterBodyCharacters'] for m in metrics), 2),
    'metricsPurpose': '누락 복원에 따른 변화 기록이다. 분량 증가·감소를 품질·재미·플레이 시간으로 판정하지 않는다.',
}

changes = {
    'status': 'REVIEW_NOT_APPLIED_NOT_USER_APPROVED', 'baseline': str(SRC),
    'reviewPrinciple': '현재 유효한 v3를 기준으로 실제 인과·인물 필요·정보 인지의 누락만 고친다. 모든 단계를 새 대사로 설명하지 않으며, 타당한 반복 축약은 유지한다.',
    'summary': summary, 'nodeChanges': node_changes,
    'unchangedNodeReview': unchanged,
    'keptCompression': [
        'OPEN_QUESTION은 복원하지 않음: 수신 대상을 모른다는 반응은 OPEN_UNKNOWN에 이미 있어 같은 질문을 되읽을 필요가 없다.',
        'A_I_3은 복원하지 않음: A_I_2의 실제 원본 대조 확인 발화가 동일 기능을 수행한다.',
        'B_I_2는 복원하지 않음: B_I_1의 받침 내밀기와 B_BASE_STATE의 함께 올려보기가 연결돼 있다.',
        'C_I 가사 선해설은 복원하지 않음: 실제 가사와 듣고 난 반응이 이미 있다.',
        '선택 버튼을 그대로 되읽는 나레이션과, 결과 뒤의 반복 성과 요약은 추가하지 않음.',
    ],
    'protected': ['편지·봉투 exact', 'Phase6 E/I 노래·바룩 피드백/반응 exact',
                  'CB4 exact와 후속 조건', '4책임·8 E/I방법·14경로 조건',
                  '[재주30]→실제 수행→[재주42] 및 [지식30] 문구·요구치·직접선택',
                  '미사용 경로의 정상 기본 성과', '수치 지급0·자동 카드 없음',
                  '바룩에게 실제 인계 위치 보고, 로다 신규 출석 없음',
                  '원고/데이터/편집 메모 구분·나레이션 단독·한 화자 한 대사'],
    'routeMetrics': metrics,
    'limits': draft['editorialAssessment']['remainingRisks'],
}

COMMON = ['OPEN_FIND', 'OPEN_SCOPE', 'OPEN_READ_STATE', 'READ_LETTER',
          'READ_ENVELOPE', 'OPEN_UNKNOWN', 'RESPONSIBILITY']
ENDING = ['CLOSE_BARUCH', 'CLOSE_TABLE']

route_causal = []
for route in draft['routes']:
    branch, method, depth = route['branch'], route['method'], route['depth']
    if branch == 'A':
        performance = ['A_E_3', 'A_E_2', 'A_E_1'] if method == 'E' else ['A_I_1', 'A_I_2']
        result = ['A_HANDOFF_MOVE', 'A_HANDOFF_PLAYER', 'A_HANDOFF_HELPER', 'A_RESULT']
        ability = []
        callback = 'A_BASE'
        after_knowledge = '바룩은 사본 제작을 함께 확인했고, 도우미의 실제 인계는 A_RESULT의 귀환 보고로 안다. 도우미는 실제 내민 사본과 출처 설명만 안다.'
    elif branch == 'B':
        performance = (['B_E_1', 'B_E_2'] if method == 'E' else ['B_I_1']) + ['B_BASE_STATE']
        ability = ['B_ABILITY_1'] + ([] if depth == 'BASE' else ['B_USE_30', 'B_30_RESPONSE', 'B_ABILITY_2']) + (['B_USE_42'] if depth == 'DEEP' else [])
        result = [{'BASE': 'B_RESULT_BASE', 'BASIC': 'B_RESULT_BASIC', 'DEEP': 'B_RESULT_DEEP'}[depth]]
        callback = 'B_' + depth
        after_knowledge = '바룩이 기본 받침을 함께 올려보고, 사용한 추가 작업과 해당 읽기 결과만 현장에서 안다. 생략한 30/42는 기억하지 않는다.'
    elif branch == 'C':
        performance = ['C_E_DRAFT', 'C_E_FEEDBACK', 'C_E_FINAL', 'C_E_RESPONSE'] if method == 'E' else ['C_I_PREPARE', 'C_I_FINAL', 'C_I_RESPONSE']
        ability = []
        result = ['C_RESULT']
        callback = 'C_' + method + '_BASE'
        after_knowledge = '바룩은 이 방법에서 실제 들은 가사와 반응만 안다. 다른 방법의 가사나 노래를 미참석 NPC가 들었다고 쓰지 않는다.'
    else:
        performance = ['D_E_1', 'D_E_2', 'D_E_3'] if method == 'E' else ['D_I_1', 'D_I_2', 'D_I_3']
        performance += ['D_BASE_STATE']
        ability = ['D_ABILITY'] + (['D_USE_30'] if depth == 'BASIC' else [])
        result = ['D_RESULT_BASIC' if depth == 'BASIC' else 'D_RESULT_BASE']
        callback = 'D_' + depth
        after_knowledge = '바룩과 받은 이력/모르는 작성·절단 시점을 나눴다. 지식30 사용 때만 안내·표기 대조와 계통 표시를 함께 알아 두 기록을 따로 세지 않는 후속으로 잇는다.'
    nodes = COMMON + [branch + '_SETUP', branch + '_METHOD'] + performance + ability + result + ENDING
    # Membership is checked independently; causal groups need not reproduce route ordering.
    route_causal.append({
        'routeId': route['id'], 'choices': route['choices'], 'minimumStats': route['minimumStats'],
        'discoveryAndReading': ['OPEN_FIND', 'OPEN_SCOPE', 'OPEN_READ_STATE'],
        'remainingAndMissing': ['READ_LETTER', 'READ_ENVELOPE', 'OPEN_UNKNOWN'],
        'choiceReason': 'OPEN_UNKNOWN의 남은 말·발견 위치 보존 요청과 RESPONSIBILITY의 구체 산물. B는 손받침 상태, D는 기존 묶음의 목록을 추가로 다룬다.',
        'methodPerformance': performance, 'abilityPerformance': ability,
        'resultAndResponse': result, 'closing': ENDING,
        'callbackKey': callback, 'callbackKnowledge': after_knowledge,
        'causalStageNodeCoverage': set(nodes) == set(route['localScreenOrder']),
        'storyReadResult': '표시 원고에서 발견→남은 말/빈칸→현재 할 일→선택 방법의 수행→해당 결과→보관→조건부 후속 인지가 연결됨. 정확 자료 기호·구현·실제 재미는 별도 미검증.',
    })

checks = []


def check(name, condition, evidence):
    checks.append({'name': name, 'passed': bool(condition), 'evidence': evidence})


check('v3 data schema retained', draft['schemaVersion'] == old['schemaVersion'], 'schemaVersion=' + str(draft['schemaVersion']) + '; manuscriptVersion v4')
check('14 same route IDs choices and minimumStats', len(draft['routes']) == 14 and
      {r['id']: (r['choices'], r['minimumStats']) for r in draft['routes']} ==
      {r['id']: (r['choices'], r['minimumStats']) for r in old['routes']}, 'A2/B6/C2/D4')
check('all eight choices and all options exact',
      {k: n for k, n in draft['nodes'].items() if n['kind'] == 'choice'} ==
      {k: n for k, n in old['nodes'].items() if n['kind'] == 'choice'}, '책임4/방법8/직접 능력 USE·SKIP6 = 옵션18')
check('canonical quotes exact', draft['canonicalQuotes'] == old['canonicalQuotes'] == v1['canonicalQuotes'], '편지·봉투·Phase6 8개 인용')
quote_nodes = {'letter': 'READ_LETTER', 'envelope': 'READ_ENVELOPE', 'eDraft': 'C_E_DRAFT',
               'eFinal': 'C_E_FINAL', 'iFinal': 'C_I_FINAL', 'eFeedback': 'C_E_FEEDBACK',
               'eResponse': 'C_E_RESPONSE', 'iResponse': 'C_I_RESPONSE'}
for quote, key in quote_nodes.items():
    check('protected quote ' + key, draft['nodes'][key] == old['nodes'][key] and
          draft['canonicalQuotes'][quote] in draft['nodes'][key]['text'], '본문/구두점/줄바꿈/출처 상태 동일')
check('callbacks exact and conditions retained', draft['callbacks'] == old['callbacks'], 'CB4 두 문장 + 실제 결과별8 후보')
check('CB4 matches released source', all(line in CB4.read_text(encoding='utf-8-sig') for line in draft['callbacks'][0]['lines']), str(CB4))
for key in ['methods', 'ability', 'disclosure', 'reward', 'followup', 'screenPolicy', 'retiredEditorialNodes']:
    check('policy retained ' + key, draft[key] == old[key], 'v3 동일')
check('protected common close status retained', draft['nodes']['CLOSE_BARUCH'] == old['nodes']['CLOSE_BARUCH'], old['nodes']['CLOSE_BARUCH']['sourceStatus'])
check('all unmodified nodes exact with reasons', all(x['textOrChoiceExact'] for x in unchanged), str(len(unchanged)) + '개 각각 보존 이유 기록')
check('all nodes used and local references valid', set(draft['nodes']) == {k for r in draft['routes'] for k in r['localScreenOrder']}, '편집 폐기 노드는 활성 원고에 없음')
check('no Roda or new expedition facts in edited text', all(term not in entry['text'] for entry in {**EDITS, **ADDED}.values() for term in ['로다', '하타', '배신', '절단자', '귀환']), '새 원정 사실/인물 출석/절단자 추가 없음; 편지 인용은 보호')
for route, causal in zip(draft['routes'], route_causal):
    order = route['localScreenOrder']
    check(route['id'] + ' unique valid screens', len(order) == len(set(order)) and all(k in draft['nodes'] for k in order), order)
    check(route['id'] + ' common discovery actual reading then choice', order[:len(COMMON)] == COMMON, COMMON)
    check(route['id'] + ' causal stages cover only chosen work', causal['causalStageNodeCoverage'], causal)
    check(route['id'] + ' narration isolated one speaker speech', all(
        n.get('speaker') == '' and n.get('portrait') == '' if n['kind'] == 'narration'
        else bool(n.get('speaker')) if n['kind'] == 'dialogue' else True
        for n in [draft['nodes'][k] for k in order]), '나레이션 화자/초상 없음; 각 대사 단일 화자')
    check(route['id'] + ' callback actually eligible', any(cb['id'] == route['laterCallbackKey'] for cb in draft['callbacks']), route['actorKnowledge'])
    if route['branch'] == 'A':
        keys = ['A_HANDOFF_MOVE', 'A_HANDOFF_PLAYER', 'A_HANDOFF_HELPER', 'A_RESULT']
        check(route['id'] + ' movement receipt report ordered', [order.index(k) for k in keys] == sorted(order.index(k) for k in keys), keys)
        keys = ['A_E_3', 'A_E_2', 'A_E_1'] if route['method'] == 'E' else ['A_I_1', 'A_I_2']
        check(route['id'] + ' E during I after preserved', [order.index(k) for k in keys] == sorted(order.index(k) for k in keys), keys)
    if route['branch'] == 'B':
        check(route['id'] + ' base before optional use', order.index('B_BASE_STATE') < order.index('B_ABILITY_1'), '기본 성공부터 보존')
        check(route['id'] + ' direct 30 then42 only',
              ('B_USE_42' not in order or order.index('B_USE_30') < order.index('B_30_RESPONSE') < order.index('B_ABILITY_2') < order.index('B_USE_42')) and
              (route['depth'] != 'BASE' or 'B_ABILITY_2' not in order), '미사용30→BASE/30만→BASIC/30과42→DEEP')
    if route['branch'] == 'C':
        check(route['id'] + ' song draft feedback final actually ordered',
              [order.index(k) for k in causal['methodPerformance']] == sorted(order.index(k) for k in causal['methodPerformance']) and
              all(not k.startswith('C_' + ('I' if route['method'] == 'E' else 'E') + '_') for k in order), '선택한 가사·현장 반응만')
    if route['branch'] == 'D':
        prep = 'D_E_3' if route['method'] == 'E' else 'D_I_1'
        check(route['id'] + ' sheet before second list and comparison', order.index(prep) < order.index('D_BASE_STATE') < order.index('D_ABILITY'), '새 비교표/같은 자료묶음/서로 다른 표기')
        check(route['id'] + ' unknown relation only resolved after direct use',
              ('D_USE_30' in order and 'D_RESULT_BASIC' in order) if route['depth'] == 'BASIC'
              else ('D_USE_30' not in order and 'D_RESULT_BASE' in order), '필수 편지 공개는 공통, 계통은 추가 정리')
check('sources unchanged before rendering', before == {str(p): sha(p) for p in INPUTS}, 'v3/v1/G1/정본/원계약/CB4 읽기 전후 SHA256')
assert all(c['passed'] for c in checks), [c for c in checks if not c['passed']]


def render_node(key, chosen=None):
    node = draft['nodes'][key]
    if node['kind'] == 'choice':
        lines = [f'[{key}] 선택 | {node["prompt"]}']
        for option in node['options']:
            lines.append('  ' + option['key'] + '. ' + option['text'] + (' ← 선택' if chosen == option['key'] else ''))
        return '\n'.join(lines)
    return f'[{key}] ' + ('나레이션' if node['kind'] == 'narration' else node['speaker']) + ' | ' + node['text'].replace('\n', '\n    ')


HEADER = ('C08 《전해지지 못한 편지》 대표 원고 재검토본 v4 / 2026-10-18\n'
          'REVIEW_NOT_APPLIED — 사용자 전문 미승인·Unity 미적용·새 보상 수치 미채택\n'
          '표시 단위마다 한 나레이션 또는 한 화자의 한 대사. 로컬 ID는 런타임 영구 ID가 아니다.\n')
PROVENANCE = ('출처 구분 | 편지·봉투·Phase6 가사/반응·CB4는 기존 승인 정확 인용을 보존했다. '
              '공통 끝 바룩 문구는 v3의 이전 REVIEW 재사용 상태를 유지했다. 신규 연결문과 v4 전문 전체는 사용자 미승인 REVIEW이다.')
GROUPS = {
    'A': [('선택 직후 공통', ['A_SETUP', 'A_METHOD']),
          ('방법 E — 작업 중 교환', ['A_E_3', 'A_E_2', 'A_E_1']),
          ('방법 I — 먼저 작성한 뒤 대조', ['A_I_1', 'A_I_2']),
          ('E/I 합류 — 이동·실제 수령·복귀 보고', ['A_HANDOFF_MOVE', 'A_HANDOFF_PLAYER', 'A_HANDOFF_HELPER', 'A_RESULT'])],
    'B': [('선택 직후 공통', ['B_SETUP', 'B_METHOD']),
          ('방법 E — 놓이는 동안 함께 확인', ['B_E_1', 'B_E_2']),
          ('방법 I — 먼저 맞춘 뒤 보여줌', ['B_I_1']),
          ('E/I 합류 — 기본 성과·직접 능력 1차', ['B_BASE_STATE', 'B_ABILITY_1']),
          ('1차 미사용 결과', ['B_RESULT_BASE']),
          ('1차 사용 수행·반응·직접 능력 2차', ['B_USE_30', 'B_30_RESPONSE', 'B_ABILITY_2']),
          ('2차 미사용 결과', ['B_RESULT_BASIC']),
          ('2차 사용 수행·결과', ['B_USE_42', 'B_RESULT_DEEP'])],
    'C': [('선택 직후 공통', ['C_SETUP', 'C_METHOD']),
          ('방법 E — 2행→피드백→4행→반응', ['C_E_DRAFT', 'C_E_FEEDBACK', 'C_E_FINAL', 'C_E_RESPONSE']),
          ('방법 I — 먼저 완성→4행→반응', ['C_I_PREPARE', 'C_I_FINAL', 'C_I_RESPONSE']),
          ('E/I 합류 — 오늘 노래의 별도 표기', ['C_RESULT'])],
    'D': [('선택 직후 공통', ['D_SETUP', 'D_METHOD']),
          ('방법 E — 항목마다 대조하며 표 작성', ['D_E_1', 'D_E_2', 'D_E_3']),
          ('방법 I — 표를 먼저 만든 뒤 확인', ['D_I_1', 'D_I_2', 'D_I_3']),
          ('E/I 합류 — 추가 목록·직접 능력 선택', ['D_BASE_STATE', 'D_ABILITY']),
          ('능력 미사용 결과', ['D_RESULT_BASE']),
          ('능력 사용 수행·결과', ['D_USE_30', 'D_RESULT_BASIC'])],
}
TITLES = {'A': '사본을 다음 확인자에게 전하기', 'B': '편지와 봉투를 받치기',
          'C': '오늘의 노래 만들기', 'D': '확인한 말과 모르는 부분 나누기'}

full = [HEADER, PROVENANCE, '1. 공통 도입'] + [render_node(k) for k in COMMON]
for branch, groups in GROUPS.items():
    full.append('2-' + branch + '. ' + TITLES[branch])
    for label, keys in groups:
        full.append('〈편집 구분: ' + label + '〉 — 표시 대사가 아님')
        full.extend(render_node(k) for k in keys)
    full.append('경로별 실제 순서 — 편집 메모')
    full.extend(r['id'] + ' : ' + ' → '.join(k for k in r['localScreenOrder'] if k not in COMMON + ENDING)
                for r in draft['routes'] if r['branch'] == branch)
full += ['3. 공통 마무리'] + [render_node(k) for k in ENDING]
full += ['4. 바룩 후속 방문 전문 — 표시 대사와 조건 데이터 구분']
for cb in draft['callbacks']:
    full += [cb['id'] + ' / ' + cb['status'], '〈조건 데이터〉 ' + cb['condition']]
    full.extend('바룩 | ' + line for line in cb['lines'])
full += ['5. 기록·보상·미선택 처리 — 표시 대사 아님']
full.extend(json.dumps(draft[k], ensure_ascii=False, indent=2) for k in ['reward', 'ability', 'followup'])
full += ['6. 자료 요구·출처 — 표시 대사 아님', draft['props']['preserved'],
         json.dumps(draft['evidencePresentationRequirements'], ensure_ascii=False, indent=2),
         '7. 내부 검토와 한계 — 표시 대사 아님',
         json.dumps(draft['editorialAssessment'], ensure_ascii=False, indent=2)]
full_text = '\n\n'.join(full) + '\n'

continuous = [HEADER, PROVENANCE,
              '각 경로는 실제 선택한 순서대로 공통 도입부터 마무리까지 전부 실었다. 다음 방문 조건을 만족했을 때의 후속 대사도 경로 뒤에 따로 싣는다. 후속 방문은 원 사건과 같은 날 자동 재생이 아니다.']
for route in draft['routes']:
    continuous += ['=' * 50, route['id'] + ' / 읽기 ' + str(route['readingScreens']) + ' / 선택 ' + str(route['decisionScreens']),
                   '〈조건 데이터〉 ' + json.dumps(route['minimumStats'], ensure_ascii=False)]
    continuous.extend(render_node(k, route['choices'].get(k)) for k in route['localScreenOrder'])
    continuous.append('〈이 경로 완료 후 바룩을 다시 방문한 경우만 — 새 사건 화면/위 조건 데이터 적용〉')
    for cbid in ['APPROVED_CB4', route['laterCallbackKey']]:
        cb = next(cb for cb in draft['callbacks'] if cb['id'] == cbid)
        continuous += ['〈조건 데이터〉 ' + cb['condition']]
        continuous.extend('바룩 | ' + line for line in cb['lines'])
continuous_text = '\n\n'.join(continuous) + '\n'

changes_text = [HEADER, '전후 변경표 — v3와 같은 선택 조건. 줄 수 감축은 목표가 아니다.', json.dumps(summary, ensure_ascii=False, indent=2)]
for entry in node_changes:
    changes_text += [entry['id'] + ' / ' + entry['action'],
                    '이전 | ' + (entry['oldText'] or '표시 단위 없음'),
                    '수정 | ' + entry['newText'],
                    '누락 | ' + entry['gap'], '연결 복원 | ' + entry['repair'],
                    '근거 | ' + entry['basis']]
changes_text += ['그대로 둔 화면별 검토']
changes_text.extend(e['id'] + ' | ' + e['reason'] for e in unchanged)
changes_text += ['유지한 축약'] + changes['keptCompression']
changes_text += ['남은 한계'] + changes['limits']

causal = {'status': 'STATIC_CAUSAL_MANUSCRIPT_REVIEW_NOT_PLAYTEST',
          'baseline': str(SRC), 'summary': summary,
          'sourceComparison': {'G1': g1, 'v1': str(V1), 'canon': str(CANON), 'cb4': str(CB4)},
          'routeReviews': route_causal, 'checks': checks,
          'allPassed': all(c['passed'] for c in checks),
          'limits': draft['editorialAssessment']['remainingRisks']}
causal_text = [HEADER, '표시 원고 인과 점검 — 14경로 전부. 자료 요구를 이미 구현된 그림으로 세지 않는다.',
               '검수 범위 | 발견을 낳은 현재 작업 / 인물 반응과 안전한 읽기 / 남은 말과 빈칸 / 선택 목적 / 방법의 실제 수행 / 능력의 상태 변화 / 결과·마무리 / 후속 인지',
               json.dumps(summary, ensure_ascii=False, indent=2)]
for route in route_causal:
    causal_text += [route['routeId'],
                   '발견·읽기 | ' + ' → '.join(route['discoveryAndReading']),
                   '남음·모름 | ' + ' → '.join(route['remainingAndMissing']),
                   '선택 이유 | ' + route['choiceReason'],
                   '방법 수행 | ' + ' → '.join(route['methodPerformance']),
                   '능력 수행 | ' + (' → '.join(route['abilityPerformance']) or '별도 능력 조건 없음'),
                   '결과·마무리 | ' + ' → '.join(route['resultAndResponse'] + route['closing']),
                   '후속 인지 | ' + route['callbackKey'] + ' / ' + route['callbackKnowledge'],
                   '표시 원고 읽기 | ' + route['storyReadResult']]
causal_text += ['자동 교차검사'] + [str(c['passed']) + ' | ' + c['name'] for c in checks]
causal_text += ['한계'] + causal['limits']

atomic_json('C08_review_draft_v4.json', draft)
atomic_text('C08_전체분기전문_v4_REVIEW.txt', full_text)
atomic_text('C08_14경로_연속읽기_v4_REVIEW.txt', continuous_text)
atomic_json('C08_전후변경표_v3_v4.json', changes)
atomic_text('C08_전후변경표_v3_v4.txt', '\n\n'.join(changes_text) + '\n')
atomic_json('C08_인과점검_v4.json', causal)
atomic_text('C08_인과점검_v4.txt', '\n\n'.join(causal_text) + '\n')

# Read the actual saved manuscript/text back, rather than verifying only memory objects.
saved = read_json(OUT / 'C08_review_draft_v4.json')
saved_full = (OUT / 'C08_전체분기전문_v4_REVIEW.txt').read_text(encoding='utf-8-sig')
saved_routes = (OUT / 'C08_14경로_연속읽기_v4_REVIEW.txt').read_text(encoding='utf-8-sig')
disk_checks = []


def disk_check(name, condition):
    disk_checks.append({'name': name, 'passed': bool(condition)})


disk_check('saved main JSON equals constructed manuscript', saved == draft)
disk_check('saved full TXT equals rendering', saved_full == full_text)
disk_check('saved routes TXT equals rendering', saved_routes == continuous_text)
for key in saved['nodes']:
    disk_check('full TXT node exactly once ' + key, saved_full.count('[' + key + ']') == 1)
for route in saved['routes']:
    begin = saved_routes.index('\n\n' + route['id'] + ' / ')
    tail = saved_routes.find('\n\n' + '=' * 50, begin)
    chunk = saved_routes[begin:tail if tail >= 0 else len(saved_routes)]
    positions = [chunk.index('[' + k + ']') for k in route['localScreenOrder']]
    disk_check(route['id'] + ' all saved screens in order once',
               positions == sorted(positions) and all(chunk.count('[' + k + ']') == 1 for k in route['localScreenOrder']))
    cb = next(cb for cb in saved['callbacks'] if cb['id'] == route['laterCallbackKey'])
    disk_check(route['id'] + ' only eligible callback lines', all(line in chunk for line in cb['lines']))
disk_check('source hashes same after writing and readback', before == {str(p): sha(p) for p in INPUTS})
assert all(c['passed'] for c in disk_checks), [c for c in disk_checks if not c['passed']]

qa = {'status': 'STATIC_MANUSCRIPT_REVIEW_NOT_PLAYTEST',
      'checkCount': len(checks) + len(disk_checks),
      'allPassed': all(c['passed'] for c in checks + disk_checks),
      'checks': checks, 'diskReadbackChecks': disk_checks,
      'manualReview': draft['editorialAssessment'],
      'limits': draft['editorialAssessment']['remainingRisks']}
atomic_json('C08_자체검수.json', qa)
atomic_json('source_preservation.json', {
    'status': 'SOURCE_INPUTS_UNCHANGED',
    'writeBoundary': str(OUT),
    'atomicWrite': '모든 JSON/TXT: 정상 파일명 prefix + UUID .tmp → flush/fsync → os.replace → 실제 디스크 재읽기',
    'before': before, 'after': {str(p): sha(p) for p in INPUTS},
})
package = {
    'status': 'REPRESENTATIVE_MANUSCRIPT_REVIEW_COMPLETE_NOT_APPLIED_NOT_USER_APPROVED',
    'core': 'C08', 'version': draft['manuscriptVersion'],
    'fullText': str(OUT / 'C08_전체분기전문_v4_REVIEW.txt'),
    'continuousRoutes': str(OUT / 'C08_14경로_연속읽기_v4_REVIEW.txt'),
    'draft': str(OUT / 'C08_review_draft_v4.json'),
    'changes': str(OUT / 'C08_전후변경표_v3_v4.json'),
    'changesText': str(OUT / 'C08_전후변경표_v3_v4.txt'),
    'causalReview': str(OUT / 'C08_인과점검_v4.json'),
    'causalReviewText': str(OUT / 'C08_인과점검_v4.txt'),
    'qa': str(OUT / 'C08_자체검수.json'),
    'summary': summary, 'qaPassed': qa['allPassed'],
    'unityChanged': False, 'workflowChanged': False, 'notionChangedByThisAgent': False,
    'mutationClaimScope': '이 C08 담당 작성자가 직접 변경한 범위. root의 후속 게시·진척 갱신 여부를 대신 주장하지 않는다.',
    'needsUserReview': ['남은 말과 모르는 부분에서 현재 할 일로 이어지는가',
                        'E/I 작업 교환 시점과 기본/추가 성과가 읽히는가',
                        '복원한 문장이 실제 이해에 필요하고 반복 설명이 되지 않았는가'],
}
atomic_json('review_package.json', package)
output_files = sorted(p for p in OUT.iterdir() if p.is_file() and p.name != 'final_artifact_manifest.json')
atomic_json('final_artifact_manifest.json', {
    'status': 'READBACK_VERIFIED_REVIEW_NOT_APPLIED',
    'files': [{'path': str(p), 'bytes': p.stat().st_size, 'sha256': sha(p)} for p in output_files],
    'sourceHashCount': len(INPUTS), 'sourceHashesPreserved': before == {str(p): sha(p) for p in INPUTS},
    'normalPrefixUuidAtomicWrites': True,
    'allPassed': qa['allPassed'],
})
print(json.dumps({'allPassed': qa['allPassed'], 'checks': qa['checkCount'],
                  'summary': summary, 'package': str(OUT / 'review_package.json')}, ensure_ascii=False))
