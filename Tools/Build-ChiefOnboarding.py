import json, re, hashlib
from pathlib import Path

root = Path(__file__).resolve().parent.parent
source = root / 'Tools/NpcDialogueSourceRelease_20261003/인물별/01_이드로_승인원문.txt'
text = source.read_text(encoding='utf-8-sig')
section = text.split('IDRO-ONBOARD | 게임 시작 필수 첫 방문', 1)[1].split('원문 시작', 1)[1].split('원문 끝', 1)[0]

def lines(raw):
    result = []
    for value in raw.strip().splitlines():
        value = value.strip()
        if not value or value in ('화자 내용', '잠시 뒤,'):
            continue
        if re.match(r'^(연출|이드로|나|안내)\s*(\||“)', value):
            result.append(value)
        elif result and not re.match(r'^(선택|두 번째|이후|[123]\.|[123]$|“|③)', value):
            result[-1] += '\n' + value
    return result

nodes = []
def node(key, raw='', next='', options=None, targets=None):
    nodes.append(dict(id=key, lines=lines(raw), next=next, options=options or [], targets=targets or []))

opening = section.split('첫 번째 선택', 1)[0]
first = ['저도 다섯 해 뒤에는 원정대에 가고 싶어요.', '저는 아직 제가 뭘 잘하는지도 모르겠어요.', '소망의 땅을 못 찾았는데도 왜 이름을 새겨줘요?']
second = ['우선 마을 사람들부터 만나보고 싶어요.', '잘 모르겠어요. 그냥 이것저것 직접 해보고 싶어요.', '제가 모르는 걸 누군가에게 배워보고 싶어요.']
node('OPEN', opening, 'FIRST')
node('FIRST', options=first, targets=['REPLY1', 'REPLY2', 'REPLY3'])
reply = []
for i in range(1, 4):
    start = section.index('\n선택 ' + str(i) + '\n')
    end = section.index('\n선택 ' + str(i + 1) + '\n') if i < 3 else section.index('\n온보딩 공통 마무리\n')
    reply.append(section[start:end])
    split = '두 번째 선택' if i < 3 else '이후 두 번째 선택'
    before, after = reply[-1].split(split, 1)
    node('REPLY' + str(i), before, 'SECOND' + str(i))
    node('SECOND' + str(i), options=second, targets=['R' + str(i) + str(j) for j in range(1, 4)])
    if i == 1:
        parts = re.split(r'\n[123]\n', after)[1:]
    elif i == 2:
        parts = re.split(r'\n“(?:사람들부터 만나보고 싶어요\.|이것저것 직접 해보고 싶어요\.|누군가에게 배워보고 싶어요\.)”\n', after)[1:]
    else:
        parts = re.split(r'\n③ → [①②③]\n', after)[1:]
    assert len(parts) == 3, (i, len(parts))
    for j, part in enumerate(parts, 1):
        node('R' + str(i) + str(j), part, 'CLOSE')
node('CLOSE', section.split('온보딩 공통 마무리', 1)[1])
assert len(nodes) == 18
assert all(n['lines'] or n['options'] for n in nodes)
target = root / 'Assets/_UDT3/Resources/FlowOnboarding/ChiefOnboarding.json'
target.parent.mkdir(parents=True, exist_ok=True)
data = dict(sourceUrl='https://app.notion.com/p/3ee5072731a78132bffdf63d7e93a192', sourceLabel='IDRO-ONBOARD',
            sourceSha256=hashlib.sha256(source.read_bytes()).hexdigest(), sourceText=section, nodes=nodes)
target.write_text(json.dumps(data, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
print('Chief onboarding: 18 nodes, 9 routes, approved source preserved.')
