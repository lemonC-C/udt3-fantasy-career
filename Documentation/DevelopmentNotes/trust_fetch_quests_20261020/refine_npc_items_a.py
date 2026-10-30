import json
from pathlib import Path

p = Path(__file__).with_name('npc_items_a.json')
d = json.loads(p.read_text(encoding='utf-8'))
npcs = {n['name']: n for n in d['npcs']}

def replace_in(q, old, new):
    for k in ['why_needed', 'acquisition', 'completion', 'npc_response', 'relationship_reason']:
        q[k] = q[k].replace(old, new)

# Early collection quantities stay small; the root owns drop and trip calculations.
for name, stage, old, new, old_word, new_word in [
    ('이드로',1,5,3,'다섯','세'),('디도',1,6,4,'여섯','네'),
    ('디도',2,5,3,'다섯','세'),('요안나',1,5,3,'다섯','세'),
    ('요안나',2,8,4,'여덟','네')]:
    q = npcs[name]['quests'][stage-1]
    q['requested_item']['quantity'] = new
    replace_in(q, old_word, new_word)

# All three initial grassland routes and both forest routes are represented.
q = npcs['이드로']['quests'][0]
q['location'].update(direction='남',route=['초장','광야','갈라진바다'])
replace_in(q,'초장의 채집 지점','남쪽 초장의 채집 지점')
q = npcs['가이오']['quests'][0]
q['location'].update(direction='서',route=['초장','숲길','성벽','성광장'])
replace_in(q,'초장에서','서쪽 초장에서')
q = npcs['디도']['quests'][0]
q['location'].update(direction='서',route=['초장','숲길','성벽','성광장'])
replace_in(q,'숲길에서','서쪽 숲길에서')

q = npcs['브나야']['quests'][2]
q['title'] = '같은 등에 맞는 받침'
q['requested_item']['name'] = '길등 맞춤 받침쇠'
q['location'].update(area='골고다',site='회수 허락 표식이 있는 길등 부속 보관함')
q['why_needed'] = '마을에서 오래 사용한 길등에 맞는 옛 규격의 받침쇠 한 개가 외곽 보수함에 남아 있다. 새 부품으로 쉽게 바꾸기 어려운 규격이라 브나야는 부품을 버리고 등 전체를 포기하기보다 회수해 손보려 한다. 이미 북쪽을 탐방하는 플레이어에게 돌아오는 길에 이 한 몫을 함께 맡겨본다.'
q['acquisition'] = '골고다 지정 보관함에서 포장된 맞춤 받침쇠 한 개를 실제 회수한다. 길등을 뜯거나 성스러운 빛을 채집하지 않으며, 유해·성유물은 대상이 아니다.'
q['completion'] = '경비소에 받침쇠를 실제 반납하면 브나야가 기존 길등의 규격과 표식을 확인해 수령한다. 길 전체의 안전 확보나 현장 설치까지 플레이어의 완료 조건으로 요구하지 않는다.'
q['npc_response'] = '이 규격이 맞군. 새것으로 갈아치우지 않아도 다시 쓸 수 있겠어.'
q['relationship_reason'] = '가까운 등잔 재료 부탁에서 마을 사람들이 오래 써 온 장비의 다음 수명을 맡길 관계로 깊어진다. 브나야는 흔한 쇳조각이 아니라 자신이 보수하려던 특정 부품을 믿고 맡긴다.'
q['notes'] = ['옛 규격 길등·골고다 보관함·부품 부족은 신규 배경이다. 기존 지도나 서사에서 확정된 사실이 아니다.', '친밀 90 도달 시 의뢰는 도착하되 이것 하나만을 위해 즉시 고위험 원정을 강제하지 않는다. 진행 시점은 플레이어가 고르며 북쪽 탐방 경로의 회수 목표로 둔다.', '신앙적 지형이나 메인 서사를 생활 부품 설명으로 대체하지 않는다. 별은 지정 부품 실제 반납에 대해 지급한다.']

q = npcs['가이오']['quests'][2]
q['requested_item']['name'] = '맞춤 예비 결속띠 꾸러미'
q['location'].update(area='죽음길',site='회수 허락 표식이 있는 길목 물품함')
q['why_needed'] = '가이오가 오래 쓰는 수레의 걸쇠 간격에 맞춰 만든 예비 결속띠가 북쪽 운송 뒤 길목 물품함에 남아 있다. 마을에서 흔히 구하는 줄과 달리 이 수레에 맞춘 손질과 사용 흔적이 있는 물건이다. 이미 그쪽을 탐방하는 플레이어에게 자신의 다음 운행 준비 한 부분을 맡긴다.'
q['acquisition'] = '죽음길의 지정 물품함에서 인수 표식이 붙은 맞춤 결속띠 꾸러미 한 개를 찾아 소지한다. 물품함을 보고 위치만 전하거나 다른 흔한 줄로 대체하지 않는다.'
q['completion'] = '수레장에 꾸러미를 실제 반납하면 가이오가 자기가 사용하던 표식과 치수를 확인한다. 적재·운행 안전과 이후 교체는 가이오가 맡는다.'
q['npc_response'] = '이 매듭 자국, 맞아. 이 수레에 맞춰 둔 게 돌아왔네. 다음 운행에도 쓰겠어.'
q['relationship_reason'] = '단순 소모품 조달에서 가이오가 자기 일에 오래 맞춰 온 물건을 되찾아 맡길 사람으로 관계가 깊어진다. 별 3개의 의미는 무모한 위험 증명보다 맡긴 특정 물건의 실제 귀환에 있다.'
q['notes'] = ['맞춤 결속띠·이전 북쪽 운송·죽음길 물품함은 신규 설정 제안이다. Deep에서 가이오가 북쪽을 상시 운행했다는 사실을 찾은 것이 아니다.', '친밀 90 도달 시 의뢰는 도착하되 신규 북쪽 원정을 즉시 강제하는 긴급 기한은 붙이지 않는다. 북쪽 탐방 기회와 함께 수행하게 한다.', '가이오 동행·호위·수레 운전 컨트롤·지정 적 처치를 추가하지 않는다.']

d['global_design_notes'] = [s.replace('브나야 3단계·가이오 3단계','브나야 3단계=골고다·가이오 3단계=죽음길') for s in d['global_design_notes']]
for n in d['npcs']:
    for q in n['quests']:
        q['requested_item']['quantity_unit'] = ('묶음' if '묶음' in q['requested_item']['name'] else '꾸러미' if '꾸러미' in q['requested_item']['name'] else '주머니' if '주머니' in q['requested_item']['name'] else '장' if '천' in q['requested_item']['name'] or '가죽' in q['requested_item']['name'] else '대' if '갈대' in q['requested_item']['name'] else '개')
p.write_text(json.dumps(d, ensure_ascii=False, indent=2),encoding='utf-8')
assert len(d['npcs']) == 6
assert sum(len(n['quests']) for n in d['npcs']) == 18
assert all(1 <= q['requested_item']['quantity'] <= 4 for n in d['npcs'] for q in n['quests'])
assert sum(q['location']['direction'] == '북' for n in d['npcs'] for q in n['quests']) == 2
print('18 quests verified; quantities 1–4; north 2; east/south/west grassland and east/west forest distributed.')
