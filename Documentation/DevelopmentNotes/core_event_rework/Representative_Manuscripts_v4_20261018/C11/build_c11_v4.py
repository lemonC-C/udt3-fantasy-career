from __future__ import annotations

import copy
import hashlib
import itertools
import json
import os
from pathlib import Path
import uuid


BASE = Path(__file__).resolve().parents[2]
SRC = BASE / 'Representative_Manuscripts_v3_20261018' / 'C11'
OUT = Path(__file__).resolve().parent
READ_SOURCES = sorted(p for p in SRC.iterdir() if p.is_file())
READ_SOURCES += [BASE / 'G1_20261017' / name for name in ('game_blueprint.json', 'story_cast_blueprint.json')]


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def read_json(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


before_hashes = {str(p): sha(p) for p in READ_SOURCES}
original = read_json(SRC / 'C11_review_draft.json')
for row in original['sourceEvidence']:
    p = Path(row['path'])
    if str(p) not in before_hashes:
        READ_SOURCES.append(p)
        before_hashes[str(p)] = sha(p)


def atomic_bytes(name, payload):
    destination = OUT / name
    temp = OUT / (destination.name + '.' + uuid.uuid4().hex + '.tmp')
    try:
        with temp.open('xb') as handle:
            handle.write(payload)
            handle.flush()
            os.fsync(handle.fileno())
        os.replace(temp, destination)
        reread = destination.read_bytes()
        assert reread == payload, name
        reread.decode('utf-8-sig')
        if destination.suffix == '.json':
            json.loads(reread.decode('utf-8-sig'))
    finally:
        if temp.exists():
            temp.unlink()


def write_json(name, value):
    atomic_bytes(name, (json.dumps(value, ensure_ascii=False, indent=2) + '\n').encode('utf-8'))


def write_text(name, value):
    atomic_bytes(name, (value.rstrip() + '\n').encode('utf-8'))


def n(text):
    return {'type': 'NARRATION', 'speaker': None, 'text': text, 'presentation': original['opening'][0]['presentation']}


def s(speaker, text):
    return {'type': 'SPEECH', 'speaker': speaker, 'text': text, 'presentation': original['opening'][1]['presentation']}


draft = copy.deepcopy(original)
# Retain the JSON schema and observation-version contract. v4 is the manuscript
# package revision; it is not a new runtime/diagnostic schema version.
draft['focus'] = '기록을 함께 보게 된 계기부터 확인 산물·다음 질문까지 실제 표시문으로 잇는 원고 재검토. 새 능력·핵심 진실 독점 없음.'
draft['authorityBoundary'] = original['authorityBoundary'] + ' v4는 사건 연결과 표시문을 다시 검토한 원고판이며 자료 A~E의 문면·숫자·의미와 진단 버전은 바꾸지 않는다.'
draft['opening'] = [
    n('바룩의 연락을 받고 도서관에 오자, 여름에 벼랑 야영지에서 회수한 기록이 펼쳐져 있다.\n요안나는 식량표를 함께 보러 왔고, 가이오는 옛 운송 보관철에서 같은 원정의 보고철과 접수철을 찾아왔다.'),
    s('바룩', '돌아온 본대는 다섯이라는데, 식량표에는 여섯 몫이 있어. 같은 때의 같은 사람들 기록인지, 네가 같이 맞춰줬으면 해.'),
    s('요안나', '식량 항목은 내가 같이 볼게. 본대 몫과 예비를 먼저 나누자. 네가 어디부터 맡을지 정해줘.'),
    s('가이오', '출발·귀환 보고랑 현장에서 문서를 받은 순서는 이쪽에 있어. 명부와 식량표도 모두 펼쳐놨으니, 필요한 쪽부터 보면 돼.'),
]

roles = draft['roles']
roles['TRADER']['methodStart'] = {
    'J': [
        n('당신이 식량의 행방을 맡겠다고 하자, 요안나가 야영 꾸러미의 원장과 인계표를 건넨다.\n당신은 출고, 인계, 반납 칸부터 만든다.'),
        s('요안나', '본대와 예비는 원장에서도 따로 적었어. 이 순서대로 인계표와 반납표를 놓아볼게.'),
        n('당신은 첫날과 둘째 날 인계표를 각각의 명부 옆에 놓는다.\n받는 집단, 날짜, 1인 하루분이라는 단위를 차례로 맞춘다.'),
    ],
    'P': [
        n('당신이 식량의 행방을 맡겠다고 하자, 요안나가 원장을 당신 쪽으로 돌려준다.\n당신은 둘째 날의 여섯 몫에 표시하고, 그 옆의 본대 인계표부터 편다.'),
        s('요안나', '여긴 본대 인계표야. 예비는 원장의 다른 칸에 있어. 그쪽 반납 기록도 꺼낼게.'),
        n('당신은 예비 반납표를 확인한 뒤, 인계표에서 출고표로 거슬러 선을 잇는다.\n마지막으로 명부를 옆에 놓고 같은 이틀, 같은 단위인지 맞춘다.'),
    ],
}
roles['PROPHET']['methodStart'] = {
    'J': [
        n('당신이 기록의 차이를 맡자, 바룩이 비교판을 내어준다.\n당신은 명부의 대상과 기간, 식량표의 단위, 접수철의 순서를 자료별로 적는다.'),
        s('바룩', '좋아. 각 기록을 다 본 다음, 같은 칸끼리 겹쳐보자.'),
        n('당신은 확인을 마친 자료를 비교판에 모은다.\n같은 원정 인장과 야영 표식, 첫 배분기라는 머리글이 나란히 놓인다.'),
    ],
    'P': [
        n('당신이 기록의 차이를 맡자, 바룩이 비교판을 내어준다.\n당신은 다섯 줄 옆의 여섯 몫에서 시작해 원정 인장과 야영지, 배분기간을 확인한다.'),
        s('바룩', '같은 묶음은 맞네. 그럼 이제 정정표가 언제 들어왔는지 접수철로 옮겨보자.'),
        n('당신은 접수 순서를 확인하다 예비 항목으로 돌아가 반납표를 편다.\n한 자료에서 생긴 물음이 다음 대조선으로 이어진다.'),
    ],
}
roles['MESSENGER']['methodStart'] = {
    'J': [
        n('당신이 출처를 잇겠다고 하자, 가이오가 두 철을 가까이 펼친다.\n당신은 바룩의 명부, 요안나의 인계표, 가이오의 운행철 순으로 확인할 칸을 적는다.'),
        s('가이오', '이건 돌아온 날에 기억을 더듬어 쓴 표가 아니야. 현장에서 접수한 원지를 나중에 운송철로 넘긴 거지.'),
        n('당신은 세 사람과 각 기록의 표식과 날짜를 차례로 맞춘다.\n현장에서 문서를 받은 순서와, 나중에 마을로 옮긴 날을 다른 칸에 적는다.'),
    ],
    'P': [
        n('당신이 출처를 잇겠다고 하자, 가이오가 두 철을 가까이 펼친다.\n정정표를 누가 먼저 받았는지 물었지만 바룩의 꾸러미에 수신 확인이 없어, 접수철을 다음으로 편다.'),
        s('가이오', '여기엔 현장 접수 순서가 있어. 다만 식량을 건넨 곳마다 새 명부를 받았다는 표는 없네.'),
        n('당신은 빠진 수신 확인을 남겨둔 채 요안나의 인계표로 선을 잇는다.\n자료를 마을로 옮긴 날이 실제 인계일과 다른지도 이어서 확인한다.'),
    ],
}

draft['commonDiscovery'] = [
    {
        'type': 'EVIDENCE_VIEW', 'speaker': None, 'title': original['commonDiscovery'][0]['title'],
        'lines': [
            'A·B / 같은 원정 인장·벼랑 야영·첫 배분기. 첫날 본대 명부 6줄 → 둘째 날 첫 지급 전 정정 명부 5줄. 여섯째 이름은 판독 불가, 제외 이유 공란.',
            'C / 1몫은 1인 하루분 1봉. 본대용 12몫 + 별도 예비 2몫 = 총 14몫. 본대에 첫날 6몫, 둘째 날 6몫 인계.',
            'C / 예비 2몫은 사용 없이 전량 반납. 본대 반납·외부 지급·기록된 손실·본대 잔량은 각 0몫.',
            'E / 식량 원장과 따로 보관된 현장 접수 순서: 정정 명부 5줄 대조(둘째 날 첫 지급 전) → 본대 6몫 인계표 → 셋째 날 5인 출발 보고. 모든 전달처의 정정 수신표는 없음.',
            'D / 셋째 날 출발 5인. 다섯째 날 귀환 5인·미귀환 1인 처리. 실제 이탈일과 사망일은 빈칸.',
            'E / 현장 접수 원지는 셋째 날 운송철에 묶여 다섯째 날 마을로 이관됨. 문서를 옮긴 날과 현장에서 기록한 순서는 다름.',
        ],
        'presentation': original['commonDiscovery'][0]['presentation'],
    },
    s('바룩', '아직 저 빈 줄만 보고 그 사람의 행방을 단정할 수는 없겠네. 식량을 건넨 쪽 설명도 들어야겠어.'),
]

roles['TRADER']['output'] = n('당신의 대조표에는 본대 몫과 예비가 서로 다른 선으로 이어진다.\n둘째 날 명부와 인계표가 맞지 않는 칸에 밑줄이 그어진다.')
roles['PROPHET']['output'] = n('당신은 비교판 한쪽에 확인한 차이를, 다른 쪽에 아직 모르는 이유를 적는다.\n마감선 아래 다음 장의 작은 〃 표시는 풀이하지 않은 채 따로 둔다.')
roles['MESSENGER']['output'] = n('당신의 연결표가 야영 꾸러미와 별도 운행철을 잇는다.\n현장에서 정정표를 확인한 칸까지는 선을 긋고, 식량 전달처들의 수신 확인은 빈칸으로 남긴다.')

roles['TRADER']['ability'][0]['execution'] = [
    n('당신은 요안나가 펼친 예비 봉투의 출고표·야영 수령표·봉인 반납표를 한 줄로 놓는다.\n같은 운행 묶음을 오간 두 몫이 세 표에서 모두 이어진다.'),
    s('나', '예비 두 몫은 같은 단위로 나가고 돌아올 때까지 수가 맞아요. 본대 쪽 한 몫은 따로 설명해야겠어요.'),
    n('출고부터 반납까지 맞아떨어진 예비 봉투의 기록이 대조표에 붙는다.\n본대 쪽 한 몫의 행방은 여전히 빈칸이다.'),
]
roles['PROPHET']['ability'][0]['execution'] = [
    n('당신은 원장에 붙은 장부 관습 대조편을 펼친다.\n그 설명을 따라 〃를 바로 앞 수량행의 여섯과 잇는다.'),
    s('나', '이 표시는 앞에 적힌 여섯을 다시 가리켜요. 이것만 보고 여섯 몫을 새로 건넸다고 셀 수는 없어요.'),
    n('기호 옆에 앞 수량 여섯을 가리킨다는 풀이가 붙는다.\n그 줄이 어느 배분기의 기록인지는 마감선을 더 살펴야 한다.'),
]
roles['PROPHET']['ability'][1]['execution'] = [
    n('당신은 풀이한 줄과 마감선, 다음 장의 머리글을 맞대어 본다.\n원장에 붙은 마감 관습 대조편도 같은 경계를 가리킨다.'),
    s('나', '이 여섯은 앞의 이틀에 더할 몫이 아니에요. 마감선 너머 다음 배분기가 앞 수량을 참조한 거예요.'),
    n('당신은 두 기간을 선으로 나누고, 다음 배분기의 실제 인계표가 필요하다고 적는다.\n둘째 날의 한 몫 차이는 그대로 남는다.'),
]

draft['closing'] = [
    s('요안나', '여섯 몫을 건넸다는 건 인계 기록이야. 여섯 사람이 먹었다는 뜻은 아니고. 식량 담당자가 새 명부를 늦게 받았을 수도 있어.'),
    s('가이오', '일행과 먼저 갈라진 사람의 몫을 누가 대신 받았을 수도 있지. 돌아오지 않았다고 처리한 날이, 그 사람이 떠난 날은 아니니까.'),
    s('나', '그럼 새 명부가 어느 전달처까지 갔는지, 그날 식량을 누가 건네받았는지부터 물어볼게요.'),
    n('당신은 완성한 표를 함께 확인한 사람에게 건네고, 보관할 사본을 남긴다.\n맨 아래에는 다음에 확인할 전달처와 실제 식량 수령자 두 항목이 적혀 있다.'),
]
role_handoffs = {
    'TRADER': n('요안나가 완성된 대조표를 함께 읽고, 보관할 사본을 받아든다.\n맨 아래에는 다음에 확인할 전달처와 실제 식량 수령자 두 항목이 적혀 있다.'),
    'PROPHET': n('바룩이 완성된 비교판을 함께 읽고, 그 내용을 옮긴 사본을 야영 기록 맨 앞에 끼운다.\n맨 아래에는 다음에 확인할 전달처와 실제 식량 수령자 두 항목이 적혀 있다.'),
    'MESSENGER': n('가이오가 완성된 연결표를 함께 읽고, 운송철을 더 확인할 때 쓸 사본을 받아든다.\n맨 아래에는 다음에 확인할 전달처와 실제 식량 수령자 두 항목이 적혀 있다.'),
}

choice_templates = {}
for route in original['routes']:
    for page in route['pages']:
        if page['type'] == 'CHOICE':
            key = (route['selectedRole'], page['title'])
            choice_templates.setdefault(key, copy.deepcopy(page))


def ch(role, title):
    return copy.deepcopy(choice_templates[(role, title)])


draft['routes'] = []
for old_route in original['routes']:
    route = copy.deepcopy(old_route)
    role_key, method, outcome = route['selectedRole'], route['selectedMethod'], route['abilityOutcome']
    role = roles[role_key]
    pages = copy.deepcopy(draft['opening'])
    pages.append(ch(role_key, '어떤 확인을 맡을까?'))
    pages.append(ch(role_key, '어떤 순서로 확인할까?'))
    pages += copy.deepcopy(role['methodStart'][method])
    pages += copy.deepcopy(draft['commonDiscovery'])
    pages.append(copy.deepcopy(role['output']))
    if role['ability']:
        pages.append(ch(role_key, '기본 대조가 끝났다. 더 확인할까?'))
        if outcome in ('BASIC', 'DEEP'):
            pages += copy.deepcopy(role['ability'][0]['execution'])
            if role_key == 'PROPHET':
                pages.append(ch(role_key, '풀이한 줄의 기간도 확인할까?'))
                if outcome == 'DEEP':
                    pages += copy.deepcopy(role['ability'][1]['execution'])
    pages += copy.deepcopy(draft['closing'][:-1])
    pages.append(copy.deepcopy(role_handoffs[role_key]))
    route['pages'] = pages
    route['pageCount'] = len(pages)
    route['readingPages'] = sum(page['type'] != 'CHOICE' for page in pages)
    draft['routes'].append(route)


def render_page(page):
    if page['type'] == 'CHOICE':
        rows = ['[선택 질문] ' + page['title']]
        for option in page['options']:
            rows.append('  [' + option['value'] + '] ' + option['text'])
            if option.get('requires') is not None:
                rows.append('    요구 조건: ' + option['requires'])
        return '\n'.join(rows)
    if page['type'] == 'EVIDENCE_VIEW':
        return '[자료보기] ' + page['title'] + '\n' + '\n'.join(page['lines'])
    if page['type'] == 'NARRATION':
        return '[나레이션]\n' + page['text']
    return '[' + page['speaker'] + ']\n' + page['text']


def render_pages(pages):
    return '\n\n'.join(render_page(page) for page in pages)


header = [
    'C11 한 사람 몫의 식량 — 인과·반응·선택 연결 재수정 v4 REVIEW',
    '2026-10-18 / Y3 가을 / 원고 검토 후보 / Unity 미적용 / 새 원고·자료는 사용자 채택 전',
    'v4는 원고판이다. JSON 스키마·JP 관찰 버전·능력 문턱을 바꾸지 않는다.',
    '자료 A~E의 문면·숫자·상대일은 v3와 완전히 같다. 이 자료 자체도 새 저술 REVIEW이며 기존 canon 발굴본이 아니다.',
    '정상 육성 도달·실제 플레이 재미·Unity 표시 검증은 하지 않았다.',
    '표시 규칙: 나레이션은 단독 화면, 대사는 한 화면 한 화자. 자료보기는 별도 화면.',
    '역할명·J/P·경로라벨은 편집자용이며 실제 화면에 분류명으로 띄우지 않는다.',
]
full = ['\n\n'.join(header), '원자료 A~E 전문 — 자료창에서 열람 가능한 원문 / 모든 경로 동일']
for artifact in draft['evidence']['artifacts']:
    full += [f"자료 {artifact['label']} · {artifact['name']}", artifact['fullText'], '출처 후보: ' + artifact['proposedOrigin'], '이 자료만으로 말할 수 없는 것: ' + ' / '.join(artifact['doesNotProve'])]
full += ['전문 읽는 순서: 공통 도입 → 책임 선택 → 선택한 역할의 방법 질문 → 해당 방법 한 갈래 → 공통 발견 → 해당 역할 기본 결과 → 있는 경우 직접 능력 선택 → 공통 마무리 세 대사 → 해당 역할 마지막 나레이션. 아래 방법 전부를 연속 실행하는 것이 아니다. 실제 순서는 12경로 연속읽기에 모두 수록.', '공통 도입', render_pages(draft['opening']), render_page(ch('TRADER', '어떤 확인을 맡을까?'))]
for role_key, role in roles.items():
    full += [f"방법 선택과 수행 · {role['label']} / 책임: {role['responsibility']}", render_page(ch(role_key, '어떤 순서로 확인할까?'))]
    for method in ('J', 'P'):
        full += [f"{role_key}/{method} 선택 뒤 표시 전문", render_pages(role['methodStart'][method])]
full += ['모든 방법 수행 뒤 공통 발견 — 이 지점에서 아래 자료창과 반응을 1회 표시', render_pages(draft['commonDiscovery'])]
for role_key, role in roles.items():
    full += [f"역할별 기본 결과 · {role['label']}", render_page(role['output'])]
for role_key in ('TRADER', 'PROPHET'):
    role = roles[role_key]
    full += [f"기본 결과 뒤 추가 확인 · {role['label']}", render_page(ch(role_key, '기본 대조가 끝났다. 더 확인할까?')), 'USE를 직접 선택한 경로의 표시 전문', render_pages(role['ability'][0]['execution'])]
    if role_key == 'PROPHET':
        full += ['앞 단계 USE 뒤에만 표시', render_page(ch(role_key, '풀이한 줄의 기간도 확인할까?')), 'DEEP USE를 직접 선택한 경로의 표시 전문', render_pages(role['ability'][1]['execution'])]
    full += ['SKIP 또는 요구치 미달이면 해당 능력 수행을 표시하지 않고 공통 마무리로 진행. 잠긴 USE 버튼은 원문을 유지하며 실행 불가.']
full += ['전령은 추가 능력 선택 없음. 기본 출처 연결표로 공통 마무리 진행.', '공통 마무리 대사', render_pages(draft['closing'][:-1])]
for role_key, page in role_handoffs.items():
    full += [f"마지막 나레이션 · {role_key} 선택 경로", render_page(page)]
full += ['조건부 생활 후속 대사 — C11 현재 장면 뒤 자동 발화 아님']
for role_key, callback in draft['callbacks'].items():
    full += [role_key + ' / 조건: ' + callback['requires']]
    for key in ('baseLine', 'basicLine', 'deepLine'):
        if key in callback:
            full += [key + ' / [' + callback['who'] + '] ' + callback[key]]
full_text = '\n\n'.join(full)

continuous = ['\n\n'.join(header), '12경로 연속읽기 — 각 경로에서 표시되는 모든 질문·버튼·요구 조건 포함. 선택 기록은 검토용이며 플레이어에게 분류명을 표시하는 문구가 아니다.']
for route in draft['routes']:
    continuous += [f"===== {route['routeLabel']} =====", '검토용 선택 기록: ' + json.dumps(route['selectionRecord'], ensure_ascii=False), render_pages(route['pages'])]
continuous_text = '\n\n'.join(continuous)


change_rows = []


def add_change(location, old, new, reason):
    change_rows.append({'location': location, 'before': old, 'after': new, 'reason': reason, 'classification': 'REVIEW_DISPLAY_TEXT_REVISION_NOT_CANON_RECOVERY'})


add_change('/opening', original['opening'], draft['opening'], '두 꾸러미만 갑자기 놓인 도입을 교체. 바룩의 연락·발견한 차이·함께 조사할 이유, 요안나와 가이오의 자료 담당·동석 근거, 전 자료 접근 가능 상태를 4화면에 명시. 기존 3화면 대비 +1.')
for role_key in roles:
    for method in ('J', 'P'):
        add_change(f'/roles/{role_key}/methodStart/{method}', original['roles'][role_key]['methodStart'][method], roles[role_key]['methodStart'][method], '기존 3화면을 교체하여 책임 선택을 받은 NPC의 자료 인계와 실제 검사 순서를 연결. J는 정한 순서, P는 드러난 빈칸을 따라 다음 확인으로 이동. 화면 추가 없음.')
add_change('/commonDiscovery', original['commonDiscovery'], draft['commonDiscovery'], '같은 핵심을 유지하며 자료창의 수치·순서에 A~E 출처를 붙임. 바룩은 숫자를 복창하지 않고 조사의 한계와 다음 설명의 필요에 반응.')
for role_key in roles:
    add_change(f'/roles/{role_key}/output', original['roles'][role_key]['output'], roles[role_key]['output'], '추상적인 검토 어휘를 표의 선·밑줄·빈칸으로 보여 기본 결과 이해를 보강. 능력 미사용에서도 성립.')
for role_key, stages in (('TRADER', (0,)), ('PROPHET', (0, 1))):
    for stage in stages:
        add_change(f'/roles/{role_key}/ability/{stage}/execution', original['roles'][role_key]['ability'][stage]['execution'], roles[role_key]['ability'][stage]['execution'], '기존 자료 C의 비교표·장부 관습 대조편을 실제 펼치는 행동으로 단서 출처를 명시하고 추가 산물의 의미를 쉬운 말로 교체. 버튼·요구치·조건·산물 종류는 보존.')
add_change('/closing', original['closing'], {'sharedSpeech': draft['closing'][:-1], 'lastNarrationByRole': role_handoffs}, '지연 수신과 분리 가능성을 이해하기 쉬운 말로 유지. 기존 마지막 나레이션을 선택한 역할의 실제 수신자·사본 인계로 바꾸어 callback 지식 조건을 장면에서 충족. 화면 추가 없음.')
add_change('full_text_renderer/CHOICE', 'v3 전문 TXT의 방법·능력 항목은 버튼은 있지만 routes에 있는 선택 질문 일부 누락', 'v4 전문·12경로 TXT 모두 JSON routes의 CHOICE title/options/requires를 동일 함수로 출력', '질문이 없는 버튼 목록 때문에 선택 직전 상황을 검토할 수 없던 누락 수정. 질문과 버튼 원문은 v3 routes와 동일.')

preserved_fields = ('schemaVersion', 'responsibilityChoice', 'routingRules', 'newNumericRewards', 'callbacks', 'implementation')
checks = []


def ck(name, passed, evidence):
    checks.append({'name': name, 'passed': bool(passed), 'evidence': evidence})
    assert passed, name


ck('JSON 루트 구조 보존', list(draft) == list(original), list(draft))
for field in preserved_fields:
    ck(field + ' 보존', draft[field] == original[field], 'v3와 값 동일')
ck('자료 내용 완전 보존', draft['evidence'] == original['evidence'], 'A~E·numericModel·상대순서·대안가설·한계 포함 동일')
ck('12경로 및 라벨·순서 보존', [r['routeLabel'] for r in draft['routes']] == [r['routeLabel'] for r in original['routes']], [r['routeLabel'] for r in draft['routes']])
ck('도입 최대4화면', len(draft['opening']) == 4, '3→4. 나머지 수행·발견·결과·마무리 화면수는 보존')
ck('상인 예측40 보존', all(roles['TRADER']['ability'][0][f] == original['roles']['TRADER']['ability'][0][f] for f in ('stat', 'sourceRequiredValue', 'candidateRequiredValue', 'useText', 'skipText', 'unavailableText')), '40 / 원문 버튼 보존')
ck('예언자 지식40→54 보존', [(a['stat'], a['candidateRequiredValue'], a.get('requires')) for a in roles['PROPHET']['ability']] == [('지식', 40, None), ('지식', 54, 'BASIC USE')], '40 직접사용 뒤 54만 도달')
ck('전령 능력 추가 없음', roles['MESSENGER']['ability'] == [], '새 단계·새 능력 없음')
for role_key in roles:
    ck(role_key + ' 방법·기본산물·추가산물·콜백 계약 보존', all(roles[role_key][f] == original['roles'][role_key][f] for f in ('responsibility', 'method', 'baseOutput', 'callback')) and [a['extraOutput'] for a in roles[role_key]['ability']] == [a['extraOutput'] for a in original['roles'][role_key]['ability']], '동일한 책임·운영선택·결과·후속조건')

route_reviews = []
for old_route, route in zip(original['routes'], draft['routes']):
    old_choices = [p for p in old_route['pages'] if p['type'] == 'CHOICE']
    choices = [p for p in route['pages'] if p['type'] == 'CHOICE']
    ck(route['routeLabel'] + ' 질문·버튼·요구조건 보존', choices == old_choices, [p['title'] for p in choices])
    ck(route['routeLabel'] + ' 선택·프로필·성과 보존', all(route[f] == old_route[f] for f in ('minimumReviewProfile', 'selectionRecord', 'actualOutput', 'additionalOutput', 'commonTruth')), route['selectionRecord'])
    ck(route['routeLabel'] + ' 화면 증가 +1만', route['pageCount'] == old_route['pageCount'] + 1, {'before': old_route['pageCount'], 'after': route['pageCount']})
    pages = route['pages']
    role_key = route['selectedRole']
    first_choice = next(i for i, p in enumerate(pages) if p['type'] == 'CHOICE')
    common_index = next(i for i, p in enumerate(pages) if p['type'] == 'EVIDENCE_VIEW')
    output_index = common_index + len(draft['commonDiscovery'])
    ck(route['routeLabel'] + ' 공통핵심 동등 공개', pages[common_index:output_index] == draft['commonDiscovery'], '능력선택 전에 모든 경로에서 같은 A~E 요약과 반응')
    ck(route['routeLabel'] + ' 실제 표시물 단일화자 계약', all((p.get('speaker') is None if p['type'] != 'SPEECH' else isinstance(p.get('speaker'), str) and bool(p['speaker'])) for p in pages), '나레이션·선택·자료보기는 speaker=null. 대사는 단일 화자 문자열')
    ck(route['routeLabel'] + ' TXT 실제 표시문 일치', all(render_page(p) in continuous_text for p in pages) and all(render_page(p) in full_text for p in pages), '모든 페이지를 공통 renderer로 생성. CHOICE 질문·모든 버튼·요구조건 포함')
    if role_key == 'PROPHET' and route['abilityOutcome'] == 'SKIP':
        ck(route['routeLabel'] + ' SKIP 심화 차단', not any(p.get('title') == '풀이한 줄의 기간도 확인할까?' for p in pages), '기본 직접사용 없으면 심화 질문 없음')
    route_reviews.append({
        'routeLabel': route['routeLabel'],
        'status': 'STATIC_TEXT_CAUSAL_REVIEW_COMPLETE_NOT_PLAYTESTED',
        'oneBasedPagePositions': {'자료발견과참석근거': [1, 2, 3, 4], '책임질문': first_choice + 1, '방법질문': first_choice + 2, '선택한책임수락과첫수행': first_choice + 3, '전경로공통발견': common_index + 1, '역할기본산물': output_index + 1, '후속질문': len(pages) - 1, '역할별실제사본인계': len(pages)},
        'abilityChoiceTitles': [p['title'] for p in choices if p['title'] not in ('어떤 확인을 맡을까?', '어떤 순서로 확인할까?')],
        'additionalOutput': route['additionalOutput'],
        'editorialFinding': '조사 이유→책임·방법→실제 대조→출처가 보이는 공통 발견→기본산물→선택한 능력 산물→다음 질문→확인한 NPC에게 사본 인계가 해당 경로 표시문만으로 이어짐. 화면순서와 명시된 내용의 정적 검토이며 독자 이해·재미의 실증은 아님.',
    })

num = draft['evidence']['numericModel']
ck('수량 보존', num['day1MainHandover'] + num['day2MainHandover'] == num['initialMain'] and num['initialMain'] + num['reserveInitial'] == num['totalInitial'] and num['reserveReturned'] == num['reserveInitial'], '6+6=12 / 12+2=14 / 예비2 전량반납')
ck('정정 선행·비단정 보존', draft['evidence']['relativeOrder']['required'] == 'T_B < T_C < T_D < T_E' and num['referenceSymbolValue'] == 6 and num['referenceRowActualPaymentProven'] is False and draft['evidence']['withheldConclusions'] == original['evidence']['withheldConclusions'], '정정5행이 둘째날6몫보다 먼저 존재. 〃 앞6참조이나 신규지급합산불가. 실제이탈일·사망일·범인 미확정.')

write_json('C11_review_draft.json', draft)
atomic_bytes('C11_minimum_evidence_REVIEW.json', (SRC / 'C11_minimum_evidence_REVIEW.json').read_bytes())
atomic_bytes('callback_conditions.json', (SRC / 'callback_conditions.json').read_bytes())
atomic_bytes('illustration_requirements.json', (SRC / 'illustration_requirements.json').read_bytes())
write_text('C11_최소자료_원고전문_v4_REVIEW.txt', full_text)
write_text('C11_연속읽기_12경로_v4_REVIEW.txt', continuous_text)

# Validate the saved artifacts, not only in-memory construction.
saved = read_json(OUT / 'C11_review_draft.json')
ck('저장본 JSON 실제 재읽기', saved == draft, 'UTF-8 JSON parse 후 전체 값 일치')
ck('A~E JSON 바이트 단위 정확 복제', (OUT / 'C11_minimum_evidence_REVIEW.json').read_bytes() == (SRC / 'C11_minimum_evidence_REVIEW.json').read_bytes(), sha(OUT / 'C11_minimum_evidence_REVIEW.json'))
ck('전문 TXT 실제 재읽기', (OUT / 'C11_최소자료_원고전문_v4_REVIEW.txt').read_text(encoding='utf-8') == full_text.rstrip() + '\n', 'UTF-8 전체 내용 일치')
ck('12경로 TXT 실제 재읽기', (OUT / 'C11_연속읽기_12경로_v4_REVIEW.txt').read_text(encoding='utf-8') == continuous_text.rstrip() + '\n', 'UTF-8 전체 내용 일치')
after_hashes = {str(p): sha(p) for p in READ_SOURCES}
ck('v3·G1·참조 원본 해시 보존', after_hashes == before_hashes, f'{len(before_hashes)}개 읽은 원본 SHA-256 전후 동일')

causal_review = {
    'status': 'V4_REVIEW_STATIC_MANUSCRIPT_CAUSALITY_CHECK_NOT_RUNTIME_OR_PLAYER_TEST',
    'event': 'C11', 'date': '2026-10-18', 'allStaticChecksPassed': all(c['passed'] for c in checks),
    'scope': ['v3 C11 전체 JSON·TXT 및 제작/검수 부속파일', 'G1 game_blueprint /events/10', 'G1 story_cast_blueprint /eventIndex/9~11 · /c11MinimumEvidenceSet · actorKnowledgeContract·clueTimeline', '12경로의 표시문 전체와 CHOICE 질문·원문·요구조건'],
    'editorialDecisions': [
        {'link': '발견·조사이유·참석', 'findingBefore': '꾸러미가 갑자기 놓이고 왜 플레이어와 NPC가 함께 조사하는지 표시 부족', 'repair': '첫 나레이션에서 연락·회수·자료출처·동석을 밝히고 바룩의 부탁으로 책임선택의 목적을 연결. 도입 +1화면.'},
        {'link': '책임→방법→실제수행', 'findingBefore': '방법 질문은 JSON에 있으나 전문 TXT에서 빠지고 선택을 받은 자료 담당 반응이 약함', 'repair': '질문 exact 출력 및 기존 첫 수행문 교체. 역할을 맡으면 해당 NPC가 자료를 건네거나 펼치고 선택한 순서로 검사.'},
        {'link': '수행→공통발견', 'findingBefore': '요약판에 수치는 있으나 개별 근거 A~E와 별도 접수계통이 덜 보이고 바룩이 내용을 복창', 'repair': '자료창에 출처·합계·선후·미확정범위를 명시. 바룩은 전달자 설명이 필요하다는 반응만 남김.'},
        {'link': '기본산물→추가능력', 'findingBefore': '비교판·접수범위 같은 검토어휘가 산물의 모습을 가림', 'repair': '선·밑줄·빈칸으로 결과를 표시. 능력은 기존 비교행/기호풀이/기간경계표를 덧붙이며 핵심 발견은 선행.'},
        {'link': '결과→다음질문→후속인지', 'findingBefore': '보관 사본 실제 수신은 callback 메모에만 있고 마지막 나레이션은 꾸러미에 놓임만 표시', 'repair': '기존 마지막 나레이션을 역할별 NPC의 함께 읽기·사본 받기로 교체. 전 경로 실제 전달처·수령자 질문 유지.'},
    ],
    'routeReviews': route_reviews, 'checks': checks,
    'sourceHashes': [{'path': p, 'beforeSha256': h, 'afterSha256': after_hashes[p], 'unchanged': h == after_hashes[p]} for p, h in before_hashes.items()],
    'limitations': ['새 자료 A~E 자체는 여전히 저술 REVIEW. 기존 canon을 발굴했다는 뜻 아님.', '정적 연결·산술·보존 검수다. 독자 이해와 실제 재미는 플레이 검증 전이다.', '예측40·지식40/54의 정상 육성 도달과 밸런스는 미검증.', 'Unity 표시·잠금 입력·자료창 독립 입력 소비는 구현 및 런타임 검증하지 않음.', 'C10·C12의 실제 구현·저장 데이터 지식 게이트는 바꾸지 않았으며 후속 발화의 실행은 별도 조건 적용 필요.'],
    'writeMethod': 'JSON/TXT마다 정상 파일명 prefix+UUID.tmp에 UTF-8 기록, flush+fsync, os.replace 뒤 bytes 재읽기·UTF-8 decode·JSON parse 검증',
    'unityEdited': False, 'notionEdited': False, 'workflowEdited': False, 'newRewards': False, 'newAbilities': False,
}
write_json('causal_review.json', causal_review)
validation = {'status': 'STATIC_EDITORIAL_ARITHMETIC_PRESERVATION_CHECK_NOT_GAMEPLAY_VALIDATION', 'allPassed': all(c['passed'] for c in checks), 'checks': checks, 'routes': route_reviews, 'sourceHashesUnchanged': after_hashes == before_hashes, 'limitations': causal_review['limitations']}
write_json('evidence_validation.json', validation)
source_map = read_json(SRC / 'source_change_map.json')
source_map['revisionFrom'] = {'path': str(SRC / 'C11_review_draft.json'), 'sha256': before_hashes[str(SRC / 'C11_review_draft.json')], 'revision': 'v3→v4 / 실제표시 인과 연결 재검토'}
source_map['changeRows'] = change_rows
source_map['exactCopies'] = ['C11_minimum_evidence_REVIEW.json', 'callback_conditions.json', 'illustration_requirements.json']
source_map['unchangedSemantics'] = ['JSON schemaVersion=3', '기존 JP 관찰·저장 버전', '3책임/6방법/12경로', '모든 CHOICE 질문·버튼·요구조건', '예측40·지식40→54', 'A~E 자료·숫자·상대순서·유보결론', '기본·추가산물 종류와 callback조건', '새 보상·분류·Unity 변경 없음']
write_json('source_change_map.json', source_map)
write_json('before_after_change_table.json', {'status': 'REVIEW', 'sourceRevision': 'v3', 'targetRevision': 'v4', 'rows': change_rows})

review_lines = ['C11 v3→v4 전후 변경 및 인과 검수', '상태: REVIEW / 정적 원고 검수만 완료 / 실제 재미·정상 육성 미검증', '', f"정적 검사 {len(checks)}건 통과. 경로 12개. 각 경로 표시 화면 증가 +1(도입 3→4).", '자료 A~E JSON·callback조건·그림 요구사항은 v3 원본 바이트와 동일. JSON schemaVersion·JP 관찰 버전·숫자·문턱·선택 구조 보존.', '', '전후 변경표']
for index, row in enumerate(change_rows, 1):
    review_lines += [f"{index}. {row['location']}", '변경 이유: ' + row['reason'], '이전:', json.dumps(row['before'], ensure_ascii=False, indent=2) if not isinstance(row['before'], str) else row['before'], '이후:', json.dumps(row['after'], ensure_ascii=False, indent=2) if not isinstance(row['after'], str) else row['after'], '']
review_lines += ['12경로 인과 연결 검수']
for row in route_reviews:
    review_lines += [row['routeLabel'], json.dumps(row['oneBasedPagePositions'], ensure_ascii=False), row['editorialFinding']]
review_lines += ['', '남은 한계'] + causal_review['limitations']
write_text('C11_전후변경표_인과검수_v4_REVIEW.txt', '\n'.join(review_lines))

review_package = read_json(SRC / 'review_package.json')
review_package.update({
    'status': 'C11_MANUSCRIPT_CAUSAL_REVISION_V4_REVIEW',
    'primaryDraft': str(OUT / 'C11_review_draft.json'),
    'fullText': str(OUT / 'C11_최소자료_원고전문_v4_REVIEW.txt'),
    'continuous12Routes': str(OUT / 'C11_연속읽기_12경로_v4_REVIEW.txt'),
    'evidence': str(OUT / 'C11_minimum_evidence_REVIEW.json'),
    'validation': str(OUT / 'evidence_validation.json'),
    'causalReview': str(OUT / 'causal_review.json'),
    'beforeAfter': str(OUT / 'before_after_change_table.json'),
    'changeAndReviewText': str(OUT / 'C11_전후변경표_인과검수_v4_REVIEW.txt'),
    'normalGrowthVerified': False, 'gameplayFunVerified': False,
})
write_json('review_package.json', review_package)

manifest = {'status': 'V4_REVIEW_ATOMIC_WRITE_AND_REREAD_VERIFIED', 'manifestSelfExcluded': True, 'files': []}
for p in sorted(OUT.iterdir()):
    if p.is_file() and p.name != 'artifact_manifest.json' and not p.name.endswith('.tmp'):
        raw = p.read_bytes()
        if p.suffix in ('.json', '.txt'):
            raw.decode('utf-8-sig')
            if p.suffix == '.json':
                json.loads(raw.decode('utf-8-sig'))
        manifest['files'].append({'path': str(p), 'bytes': len(raw), 'sha256': hashlib.sha256(raw).hexdigest(), 'rereadVerified': True})
write_json('artifact_manifest.json', manifest)
assert all(sha(Path(path)) == value for path, value in before_hashes.items())
assert not list(OUT.glob('*.tmp'))
print(json.dumps({'status': 'SUCCESS', 'output': str(OUT), 'routes': len(draft['routes']), 'checks': len(checks), 'sourceFilesUnchanged': len(before_hashes), 'files': [p.name for p in sorted(OUT.iterdir()) if p.is_file()]}, ensure_ascii=False, indent=2))
