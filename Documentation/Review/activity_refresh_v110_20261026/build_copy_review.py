from pathlib import Path
import copy
import hashlib
import json
import yaml

ROOT = Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3')
OUT = Path(__file__).resolve().parent

def unity_yaml(path):
    raw = path.read_text(encoding='utf-8-sig')
    return yaml.safe_load('\n'.join(raw.splitlines()[3:]))['MonoBehaviour']

catalog_path = ROOT / 'Data/System/ActivityPlanCatalog.asset'
catalog = unity_yaml(catalog_path)
curriculum = json.loads((ROOT / 'Resources/Growth/ProgressionCurriculumV17.json').read_text(encoding='utf-8-sig'))
growth = {r['activityId']: r for r in curriculum['rows']}
npcs = {n['npcId']: n for n in unity_yaml(ROOT / 'Data/System/NpcPresentationMedia.asset')['entries']}
places = {'NPC_CHIEF':'마을 광장', 'NPC_COACHMAN':'마구간', 'NPC_HERBALIST':'약방',
          'NPC_BLACKSMITH':'대장간', 'NPC_TAILOR':'가죽 공방', 'NPC_STOREKEEPER':'공동창고',
          'NPC_MERCHANT':'시장', 'NPC_INNKEEPER':'여관', 'NPC_SCRIBE':'도서관',
          'NPC_GUARD':'경비초소', 'NPC_INSTRUCTOR':'훈련장', 'NPC_HUNTER':'오두막', 'NPC_MUSICIAN':'광장 무대'}
stat_names = {'STAT_STAMINA':'체력','STAT_AGILITY':'기민','STAT_CRAFT':'재주','STAT_KNOWLEDGE':'지식',
              'STAT_OBSERVATION':'관찰','STAT_INTUITION':'예측','STAT_EMPATHY':'공감','STAT_LEADERSHIP':'리더십','STAT_CREATIVITY':'창의'}

# Every proposal retains the existing activity and selector structure. These are
# review artifacts only; no runtime assets are written by this script.
train = {
 'ACT_TRAIN_SELF_STAMINA_BASIC': (
  '맨몸 동작을 반복하며 호흡과 자세를 맞춘다.',
  [
   ['천천히 몸을 움직이며 자세가 흐트러지는 지점을 확인했다.'],
   ['숨을 고르고 동작을 나누어 정해 둔 횟수만큼 반복했다.', '자세가 무너지면 잠시 멈춘 뒤 처음 자세부터 다시 맞췄다.'],
   ['호흡에 맞춰 몸을 움직이며 동작마다 들어가는 힘을 조절했다.', '동작 사이에 중심을 바로잡고 끝까지 같은 자세를 유지해 봤다.'],
   ['힘을 줄 때와 풀 때를 나누어 불필요한 움직임을 줄여 봤다.', '힘든 동작 뒤에도 호흡을 고른 뒤 다음 동작으로 이어 갔다.']
  ]),
 'ACT_TRAIN_SELF_KNOWLEDGE_BASIC': (
  '책을 읽고 핵심과 궁금한 점을 자신의 말로 정리한다.',
  [
   ['이해한 내용과 모르는 내용을 나누어 짧게 적었다.'],
   ['이어지는 문장에서 같은 개념을 찾아 한데 묶어 적었다.', '문장을 자신의 말로 줄여 쓰며 뜻이 불분명한 곳을 표시했다.'],
   ['여러 항목을 비교하며 공통되는 설명과 예외를 나누었다.', '정리한 내용 옆에 근거가 되는 문장을 찾아 덧붙였다.'],
   ['책의 설명을 다른 상황에 적용할 수 있을지 질문을 적어 봤다.', '글의 주장과 근거를 나누고 빠진 설명이 없는지 다시 읽었다.']
  ]),
 'ACT_TRAIN_SELF_AGILITY_BASIC': (
  '선을 따라 걷고 낮은 장애물을 넘으며 발놀림과 균형을 익힌다.',
  [
   ['속도를 늦추고 발을 디딜 위치와 몸의 중심부터 확인했다.'],
   ['낮은 장애물을 넘은 뒤 다음 발을 놓을 자리를 살폈다.', '발이 꼬이는 구간에서는 보폭을 바꾸어 다시 걸어 봤다.'],
   ['발밑과 앞쪽을 번갈아 보며 다음 걸음을 준비했다.', '방향을 바꿀 때 크게 멈추지 않고 중심을 옮겨 봤다.'],
   ['속도를 바꾸어 가며 발과 중심이 함께 움직이도록 연습했다.', '좁은 구간에서는 보폭을 줄이고 필요한 걸음만 이어 갔다.']
  ]),
 'ACT_TRAIN_SELF_CRAFT_BASIC': (
  '끈을 묶고 도구를 다루며 손끝의 힘과 움직임을 조절한다.',
  [
   ['끈을 넘기는 순서를 천천히 따라 하며 매듭 하나를 묶었다.'],
   ['매듭을 당겨 풀리는 부분을 찾고 힘을 나누어 다시 묶었다.', '도구를 너무 세게 쥐지 않고 손끝으로 움직여 봤다.'],
   ['같은 매듭을 여러 번 묶고 모양과 크기를 나란히 비교했다.', '손에 걸리는 느낌을 살피며 순서가 틀어진 부분을 풀어냈다.'],
   ['매듭이 완성되기 전에 어긋난 부분을 찾아 바로잡았다.', '손을 멈추어 확인하는 구간을 정하고 작은 오차를 줄여 봤다.']
  ]),
 'ACT_TRAIN_SELF_OBSERVATION_BASIC': (
  '사물과 풍경을 살피고 눈에 보인 사실과 추측을 나누어 적는다.',
  [
   ['보이는 것과 달라진 것, 아직 모르는 것을 나누어 적었다.'],
   ['같은 곳을 한 번 더 살펴 빠뜨렸던 작은 차이를 표시했다.', '직접 본 내용과 짐작한 내용을 서로 다른 줄에 적었다.'],
   ['관찰하는 순서를 바꾸어 한쪽만 살피지 않도록 했다.', '달라진 곳의 위치와 시간을 함께 적어 두 기록을 비교했다.'],
   ['달라진 부분뿐 아니라 그대로 남은 부분도 기록에 넣었다.', '기록만 다시 읽고 무엇을 더 확인해야 할지 짚어 봤다.']
  ]),
 'ACT_TRAIN_SELF_EMPATHY_BASIC': (
  '나눈 대화를 떠올리며 상대의 말과 자신의 해석을 구분한다.',
  [
   ['내가 하려던 말은 잠시 접고 상대의 말과 표정을 떠올렸다.'],
   ['같은 말도 상황이 달라지면 어떻게 들릴지 적어 봤다.', '대화를 되짚으며 묻지 못하고 지나친 질문을 하나 골랐다.'],
   ['상대가 한 말과 내가 붙인 뜻을 나누어 다시 읽었다.', '무엇을 도울지 정하기 전에 상대가 바란 것이 무엇인지 살폈다.'],
   ['서로 다른 두 입장을 나란히 적고 각각의 사정을 짚어 봤다.', '감정을 단정하지 않고 다음에 직접 물어볼 내용을 정리했다.']
  ]),
 'ACT_TRAIN_SELF_CREATIVITY_BASIC': (
  '짧은 이야기나 작은 도안을 만들고 다른 표현으로 고쳐 본다.',
  [
   ['짧은 이야기나 작은 도안 하나를 골라 끝까지 만들어 봤다.'],
   ['처음 떠오른 모양을 바꾸어 두 가지 도안을 나란히 놓았다.', '이야기의 시작과 끝 사이에 어떤 장면이 필요한지 적어 봤다.'],
   ['서로 다른 두 소재를 한 장면 안에 넣어 이야기를 엮었다.', '쓰임과 분위기를 정한 뒤 어울리는 장식만 골라 넣었다.'],
   ['익숙한 표현 하나를 바꾸고 전체 흐름에 어울리는지 살폈다.', '덜어내도 뜻이 통하는 부분을 찾아 이야기와 도안을 다듬었다.']
  ])
}

work = {
 'ACT_WORK_HERBALIST_DRY_HERBS': (
  '잎과 줄기를 나누어 펼치고 겹친 곳을 살피며 건조대를 정리한다.',
  ['잎과 줄기가 겹치지 않게 펼쳤다. 건조 상태 확인은 뵈뵈에게 맡겼다.']),
 'ACT_WORK_TAILOR_MENDING_ASSIST': (
  '옷과 자루의 해진 자리를 살피고 기본 바느질을 돕는다.',
  ['천이 당기는 곳을 먼저 풀고 해진 자리에 새 실을 걸었다.', '안쪽 찢어진 방향을 맞춘 뒤 벌어진 부분을 다시 꿰맸다.']),
 'ACT_WORK_STOREKEEPER_DELIVERY_SORT': (
  '목적지와 출고 순서를 확인해 물자를 묶고 놓을 자리를 나눈다.',
  ['먼저 나갈 물자를 확인해 통로 가까운 자리부터 채웠다.', '목적지가 같은 묶음을 모으고 출고 순서대로 줄을 맞췄다.']),
 'ACT_WORK_MERCHANT_STALL_ASSIST': (
  '물건을 용도별로 정리하고 손님이 찾는 물건을 꺼내 판매를 돕는다.',
  ['손님이 자주 찾는 물건을 앞에 두고 가판 사이 통로를 비웠다.', '손님이 찾는 용도를 듣고 알맞은 물건을 꺼내 건넸다.']),
 'ACT_WORK_INNKEEPER_ROOM_TABLE_PREP': (
  '손님이 쓸 침구와 물을 준비하고 객실과 식탁 주변을 정돈한다.',
  ['짐을 내려둘 곳과 식탁 사이를 비우고 자리를 정돈했다.', '늦게 온 손님이 바로 쉴 수 있도록 물과 침구를 준비했다.']),
 'ACT_WORK_MUSICIAN_PERFORMANCE_PREP': (
  '연주 순서에 맞춰 악보와 의자를 정리하고 공연 준비를 돕는다.',
  ['연주할 순서대로 악보를 놓고 다음 곡에 쓸 자리를 표시했다.', '앞줄 시야가 가리지 않도록 악기와 의자의 위치를 맞췄다.']),
 'ACT_WORK_SCRIBE_DOCUMENT_COPY': (
  '문서를 날짜와 종류별로 나누고 원문을 확인하며 옮겨 적는다.',
  ['날짜가 섞인 문서를 다시 모아 순서대로 묶었다.', '흐린 글자는 임의로 채우지 않고 원문을 대조할 곳으로 표시했다.']),
 'ACT_WORK_BLACKSMITH_COLD_HORSESHOE_SORT': (
  '차갑게 식은 말굽의 닳은 자리를 살펴 분류한다. 재사용 판단과 장착은 후람에게 맡긴다.',
  ['닳은 자리를 표시한 차가운 말굽을 모아 후람에게 넘겼다.'])
}

learn = {
 'ACT_LEARN_HERBALIST_IDENTIFY_HERBS': (
  '약재의 색과 향, 건조 상태를 비교하며 구분하고 보관하는 기준을 배운다.',
  '약재를 살피는 기본 순서를 다시 확인했다.',
  ['비슷한 약재를 색과 향, 건조 상태 순서로 살펴 차이를 적었다.', '보관 조건이 다른 약재를 나누고 같은 선반에 두기 어려운 이유를 짚었다.']),
 'ACT_LEARN_BLACKSMITH_FORGE_RING': (
  '후람의 지도를 받으며 금속을 달구고 고리 모양을 잡는 순서를 익힌다.',
  '도구를 다루는 자세와 작업 순서를 다시 짚었다.',
  ['후람이 짚어 준 달군 정도와 각도에 맞춰 고리 모양을 잡아 봤다.', '고리가 틀어진 부분을 살피고 어디부터 고칠지 후람과 확인했다.']),
 'ACT_LEARN_TAILOR_MAKE_TRAVEL_BAG': (
  '들고 다닐 짐과 움직임을 생각하며 가방의 모양과 보강할 곳을 정한다.',
  '가방을 만들 때 살필 기준을 다시 확인했다.',
  ['가방에 넣을 짐을 정하고 천과 끈이 놓일 자리를 그려 봤다.', '무게가 걸리는 부분을 찾아 보강할 곳과 방법을 다비다와 짚었다.']),
 'ACT_LEARN_GUARD_PATROL_ROUTE': (
  '주변을 살피며 걷는 연습을 하고 사각지대와 돌아올 길을 함께 확인한다.',
  '순찰 중 확인할 지점과 순서를 다시 짚었다.',
  ['주변을 살피며 경로를 따라 걷고 사각지대와 돌아올 길을 확인했다.', '표식이 가려진 곳에서는 주변을 확인하며 다음 지점까지 걸어 봤다.']),
 'ACT_LEARN_STOREKEEPER_LOGISTICS': (
  '장부의 수량과 출고 시각을 대조하며 물자를 둘 자리와 나갈 순서를 정한다.',
  '출고 목록을 읽는 기본 순서를 다시 확인했다.',
  ['출고 시각과 목적지, 보관 조건을 비교해 물자를 둘 자리를 정했다.', '같은 물자라도 필요한 때가 다르면 놓을 위치가 달라짐을 확인했다.']),
 'ACT_LEARN_COACHMAN_CART_ROUTE': (
  '말과 수레, 길 상태를 살피며 짐을 싣고 이동할 때의 판단을 배운다.',
  '출발 전에 살필 항목을 다시 확인했다.',
  ['말의 반응과 짐 무게, 바퀴와 노면을 차례로 살피는 연습을 했다.', '두 길의 거리와 흔들림을 비교하며 수레가 지날 길을 가이오와 골랐다.']),
 'ACT_LEARN_MERCHANT_TRADE_JUDGMENT': (
  '가격과 손님이 찾는 이유를 비교하고 같은 필요를 채울 물건을 골라 본다.',
  '물건과 가격을 비교하는 기준을 다시 짚었다.',
  ['원가와 판매가를 살피고 손님이 그 물건을 찾는 이유를 함께 비교했다.', '품절된 물건 대신 같은 용도로 쓸 수 있는 다른 물건을 골라 봤다.']),
 'ACT_LEARN_INSTRUCTOR_STAMINA_BASIC': (
  '디도의 지도를 받으며 자세와 호흡을 맞추고 자신에게 맞는 반복량을 익힌다.',
  '준비 자세와 호흡을 다시 맞췄다.',
  ['디도와 자세가 흐트러지는 지점을 살피며 반복 횟수를 정해 봤다.', '쉬는 시간을 두고 다음 동작에서도 자세를 유지할 수 있는지 살폈다.']),
 'ACT_LEARN_HUNTER_READ_TRACKS': (
  '발자국과 주변 흔적을 함께 살피며 확인한 사실과 가능한 해석을 나눈다.',
  '흔적을 비교할 때 살필 항목을 다시 짚었다.',
  ['서로 맞지 않는 흔적을 골라 내고 남은 단서로 가능한 방향을 짚었다.', '발자국의 방향과 간격을 주변 흔적과 함께 비교해 봤다.']),
 'ACT_LEARN_INNKEEPER_GUEST_OPERATIONS': (
  '손님의 상태와 이동하는 길을 살피며 필요한 물건과 쉴 자리를 준비한다.',
  '손님을 맞이하는 기본 준비를 다시 확인했다.',
  ['손님이 머물 자리를 살피고 물과 짐자리, 이동할 통로를 준비했다.', '손님이 쉬는 데 방해되는 물건을 치우고 머물 자리를 마르다와 정했다.']),
 'ACT_LEARN_MUSICIAN_COMPOSE_PERFORMANCE': (
  '곡과 이야기의 순서를 엮고 악기 교체와 쉬는 구간까지 공연을 구성한다.',
  '곡과 곡을 잇는 기본 순서를 다시 짚었다.',
  ['앞뒤 곡의 분위기를 비교하며 이어질 순서를 로다와 맞춰 봤다.', '악기 교체와 쉬는 구간을 넣어 공연이 이어지는 흐름을 짜 봤다.']),
 'ACT_LEARN_SCRIBE_COMPARE_RECORDS': (
  '여러 기록의 작성 시기와 출처를 대조하고 확인되지 않은 부분을 표시한다.',
  '기록의 출처와 시기를 살피는 순서를 다시 확인했다.',
  ['내용이 다른 두 기록의 작성자와 시기, 원출처를 나란히 비교했다.', '읽기 어려운 글자는 추측해 채우지 않고 다시 확인할 부분으로 남겼다.'])
}

activities = []
for card in catalog['cards']:
    activity_id = card['activityId']['value']
    mode = card['modeId']['value']
    if mode not in ('TRAIN_SELF', 'WORK', 'LEARN'):
        continue
    current_result = copy.deepcopy(card['resultDefinition'])
    proposed_result = copy.deepcopy(current_result)
    if mode == 'TRAIN_SELF':
        description, bands = train[activity_id]
        assert len(bands) == len(proposed_result['bands'])
        for b, lines in zip(proposed_result['bands'], bands):
            assert len(b['texts']) == len(lines)
            b['texts'] = lines
    elif mode == 'WORK':
        description, lines = work[activity_id]
        assert len(proposed_result['bands']) == 1
        assert len(proposed_result['bands'][0]['texts']) == len(lines)
        proposed_result['bands'][0]['texts'] = lines
    else:
        description, repeat, lines = learn[activity_id]
        assert len(proposed_result['bands']) == 1
        assert len(proposed_result['bands'][0]['texts']) == len(lines)
        proposed_result['bands'][0]['texts'] = lines
        proposed_result['repeatText'] = repeat
    owner = card.get('ownerNpcId', {}).get('value', '')
    npc = npcs.get(owner, {})
    grants = [{**g, 'statLabel': stat_names[g['statId']]} for g in growth[activity_id]['current']]
    original_grants = [{**g, 'statLabel': stat_names[g['statId']]} for g in growth[activity_id]['legacy']]
    issues = []
    if mode == 'TRAIN_SELF':
        issues.append('Practice 승급은 기존 능력치로도 일어나므로 이전 수련을 전제하는 비교 표현을 줄임')
    if mode == 'LEARN':
        issues.append('12개 수업 공통 영어 Task와 근거 없는 다음 단계 표현 제거')
        issues.append('반복 접두문과 결과를 합친 실제 출력 길이를 466x48 영역에서 검사 필요')
    if activity_id in ('ACT_WORK_HERBALIST_DRY_HERBS', 'ACT_WORK_BLACKSMITH_COLD_HORSESHOE_SORT'):
        issues.append('직접 NPC 대사형 결과를 행동 나레이션으로 통일하되 담당자의 최종 확인 범위 유지')
    if activity_id == 'ACT_LEARN_GUARD_PATROL_ROUTE':
        issues.append('주능력 기민을 드러내도록 경로 계획뿐 아니라 살피며 걷는 행동을 추가')
    if activity_id == 'ACT_LEARN_COACHMAN_CART_ROUTE':
        issues.append('현재 설명과 결과는 판단 중심이나 주능력은 기민임. 문구만으로 능력구성 전부 설명하기 어려워 추후 활동설계 검토 대상')
    activities.append({
        'activityId': activity_id, 'modeId': mode, 'displayName': card['displayName'],
        'ownerNpc': {'npcId': owner, 'name': npc.get('characterName', ''), 'job': npc.get('displayName', '')},
        'location': places.get(owner, '개인수련 공통 계절 배경'),
        'currentXpGrants': grants, 'legacyXpGrants': original_grants,
        'current': {'description': card.get('description', ''), 'resultDefinition': current_result},
        'proposed': {'description': description, 'resultDefinition': proposed_result},
        'reviewNotes': issues,
        'selectorChanged': False,
        'npcDialogueFilesChanged': False,
    })

def count_texts(field):
    n = 0
    for row in activities:
        data = row[field]
        n += 1
        n += sum(len(b['texts']) for b in data['resultDefinition']['bands'])
        if data['resultDefinition'].get('repeatText'):
            n += 1
    return n

assert len(activities) == 27
assert count_texts('current') == count_texts('proposed') == 126
assert len(set(r['proposed']['resultDefinition'].get('repeatText') for r in activities if r['modeId']=='LEARN')) == 12
for row in activities:
    old = copy.deepcopy(row['current']['resultDefinition'])
    new = copy.deepcopy(row['proposed']['resultDefinition'])
    for d in (old, new):
        d.pop('repeatText', None)
        for band in d['bands']:
            band.pop('texts')
    assert old == new

review = {
 'schemaVersion': 1,
 'status': 'review-only proposals; production untouched',
 'catalogPath': str(catalog_path),
 'catalogSha256': hashlib.sha256(catalog_path.read_bytes()).hexdigest(),
 'sources': [
  'Assets/_UDT3/Data/System/ActivityPlanCatalog.asset',
  'Assets/_UDT3/Resources/Growth/ProgressionCurriculumV17.json',
  'Assets/_UDT3/Data/System/NpcPresentationMedia.asset',
  'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.DemoFeedback.cs:99-105',
  'Assets/_UDT3/Scripts/Runtime/ActivityResultResolver.cs',
  'Assets/_UDT3/Scripts/UI/FlowScenePresentation.cs',
 ],
 'counts': {'TRAIN_SELF': 7, 'WORK': 8, 'LEARN': 12, 'activities': 27, 'textFields': 126},
 'uiConstraint': {'narrativeWidth':466, 'narrativeHeight':48, 'fontSize':12, 'minimumFontSize':11,
                  'requiresUnityCombinedRepeatTextAudit':True},
 'principles': [
  '활동 중에는 지금 하는 행동, 완료 후에는 관찰 가능한 행동 결과를 짧은 나레이션으로 표시',
  '성공 보너스·아이템·금액·친밀도는 문구에서 새로 약속하지 않고 기존 실제 정산값에 맡김',
  '친밀도 의뢰·코어 사건·적 행동 문구를 일반 활동 설명에 연결하지 않음',
  '배우기 반복 접두문은 같은 수업을 다시 했다는 사실까지만 묘사하고 다음 단계 해금을 주장하지 않음',
  '선택 규칙과 band별 문구 개수, 보상, 해금, NPC 대화 파일은 변경하지 않음',
 ],
 'activities': activities,
}
OUT.mkdir(parents=True, exist_ok=True)
(OUT/'copy_review.json').write_text(json.dumps(review, ensure_ascii=False, indent=2)+'\n', encoding='utf-8')

lines = [
 '활동 설명 원문 검토 및 개편 제안 — 생산 데이터 미변경',
 '',
 '범위: 개인수련 7개, 일하기 8개, 배우기 12개. 설명 27개 + 결과/반복문 99개 = 126개 문구.',
 '현재 XP는 ProgressionCurriculumV17.json의 current 기준을 별도로 기록했다. 카탈로그 숫자만 현재 보상으로 간주하지 않았다.',
 '',
 '주요 발견',
 '1. 배우기 12개의 반복문이 동일하며 영어 Task와 다음 단계 진행을 단정하는 문장이 남아 있다.',
 '2. 배우기 반복 결과는 접두문 + 줄바꿈 + 결과로 합쳐지므로 개별 문구가 아닌 실제 합친 문자열의 영역 검사가 필요하다.',
 '3. 약초 말리기와 말굽 보조 결과만 NPC 직접 대사다. 다른 활동처럼 짧은 행동 나레이션으로 통일하는 안을 제안했다.',
 '4. Practice의 band는 반복 횟수와 기존 능력치24 이상으로 승급하므로 첫 수행에도 early 문구가 나올 수 있다. 이전 수행을 단정하는 비교 표현을 줄였다.',
 '5. 순찰/수레 수업은 주능력 기민에 비해 현재 설명이 경로 판단에 치우친다. 순찰은 실제 걷는 행동으로 보강했다. 수레는 주능력 구성 자체를 추후 설계 점검할 여지가 있다.',
 '6. 개인수련 7개에는 별도 예측/리더십 수련이 없다. 누락으로 단정하거나 임의로 만들지 않았다.',
 '7. 현재 Description은 공유 필드다. 메뉴 소개와 수행 설명을 따로 바꾸려면 별도 데이터 필드가 필요하며 이번 제안은 공유 가능한 한 문장으로 썼다.',
 '',
 '개편 기준',
 '구체적인 행동과 눈으로 확인할 수 있는 마무리를 쓴다. 과장된 숙련/완벽한 성공을 단정하지 않는다.',
 '일하기는 보조 업무 범위를 유지하고, 배우기는 지도받고 비교/확인하는 과정으로 쓴다.',
 '일반 활동에 퀘스트 장소/적 행동/코어 사건을 새로 엮지 않는다. 지급하지 않는 보상을 문구에서 약속하지 않는다.',
 '기존 선택 규칙, band, 문구 개수와 확률은 그대로 보존했다. 보상·기력·피로·해금·대화 파일은 변경하지 않았다.',
 '',
 '활동별 소개 제안',
]
for row in activities:
    npc = row['ownerNpc']['name']
    context = row['location'] + (' / '+npc if npc else '')
    xp = ', '.join(g['statLabel']+' '+str(g['xp']) for g in row['currentXpGrants'])
    lines += [row['displayName']+' — '+context+' — XP '+xp,
              '  현재: '+row['current']['description'],
              '  제안: '+row['proposed']['description']]
lines += ['', '전체 현재/제안 결과문과 band 구조는 copy_review.json에 담았다.',
          '최종 반영 전 Unity 실제 폰트로 466x48 및 반복문+결과를 합친 문자열을 검사해야 한다.']
(OUT/'copy_findings.txt').write_text('\n'.join(lines)+'\n', encoding='utf-8')
print('Review artifacts saved: 27 activities / 126 current+proposed text fields; production unchanged.')
