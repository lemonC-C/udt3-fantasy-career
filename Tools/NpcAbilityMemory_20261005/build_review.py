from pathlib import Path
import json, hashlib, re

ROOT = Path(__file__).resolve().parents[2]
OUT = Path(__file__).resolve().parent
CAT = ROOT/'Assets/_UDT3/Resources/ManuscriptReview/NpcCatalog.json'
ACT = ROOT/'Assets/_UDT3/Data/System/ActivityPlanCatalog.asset'
GAIUS = ROOT/'Tools/GaiusApprovedSources/Gaius_Trust_Optional_Personal_Events_2_v1_0_LOCKED.txt'
scenes = json.loads(CAT.read_text(encoding='utf-8-sig'))['scenes']
by_label = {s['sourceLabel']: s for s in scenes}
activities = {}
for chunk in ACT.read_text(encoding='utf-8-sig').split('  - activityId:')[1:]:
    def field(pattern):
        m = re.search(pattern, chunk)
        return m.group(1).strip().strip('"') if m else None
    aid = field(r'\s+value: ([^\n]+)')
    activities[aid] = {'title':field(r'displayName: ([^\n]+)'), 'stat':field(r'primaryStatId:\s+value: ([^\n]+)')}

# All numerical distributions below are review proposals, never production data.
# Order: execution, insight, connection. Source labels are manuscript labels, not new runtime IDs.
npcs = [
('IDRO-EV1','남은 일의 정리와 담당 범위를 실행하고 이드로에게 돌아와 보고한 뒤','현장 정리·주변 협력·당일 범위 축소 세 경로를 구별', [2,2,1], [2,2,1], '실제 정리와 남길 일의 구분이 함께 중심. 이 분배는 당일 범위를 나눈 3번 경로의 검토 예시다.'),
('PHOEBE-EV1','관찰한 변화를 뵈뵈에게 전달하고 뵈뵈가 그 위치를 확인한 뒤','잎·가장자리 식물·쏟아진 씨앗 중 실제로 본 것만 보존', [0,2,2], [0,3,2], '변화의 관찰과 담당자에게 정확히 전하는 행동. 통찰을 초점으로 둔 후보.'),
('BEN-EV1','선택한 안내판 조정과 양방향 확인을 마친 뒤','추가 안내·위치 이동·방향 조정의 실제 작업 주체 구별', [1,2,1], [1,3,1], '주인공이 직접 읽히는 상태를 확인한다. 경비가 한 설치를 주인공 공적으로 바꾸지 않는다.'),
('BARUCH-EV1','담당자 확인을 거쳐 원문을 보존한 새 색인에 두 이름을 연결한 뒤','원문 작성자·현재 담당자·공통 위치 대조의 출처 보존', [0,2,2], [0,3,2], '자료 대조와 사람을 통한 확인이 모두 핵심. 원문 개작 기억이 아니다.'),
('JOANNA-EV1','실제 보관 또는 반납 인계와 통로 확인, 남은 일 표시를 마친 뒤','접기·선반 배치·정규 반납을 다른 완료 증거로 기록', [2,2,1], [2,2,1], '공간을 바꾸는 실행과 후속 작업을 고려한 배치 판단. 접기 경로 검토 예시.'),
('LYDIA-EV1','문의에 물건을 연결하고 거래·잔여 물건·반환 대금 정리가 끝난 뒤','세 경로의 거래량 차이는 원고 사실이며 플레이어 Gold 보상은 아님', [1,2,2], [1,2,2], '쓰임의 차이를 이해하고 실제 수요자와 연결. 강매·전량 판매를 성공 조건으로 삼지 않는다.'),
('MARTHA-EV1','손님의 의사를 확인해 선택한 안내를 실행하고 객실 안내가 끝난 뒤','안내문·입구 맞이·조용한 자리 중 실행한 경로만 기록', [0,1,2], [0,1,4], '손님이 원하는 안내와 자기 시간을 존중하는 상호작용 중심. 안내문 경로 검토 예시.'),
('HURAM-EV1','사용자의 실제 불편을 후람에게 전달하고 수리 범위가 정해진 뒤','시점·용도·수리 이력 질문 구별; 수리 완료를 주인공에게 귀속 금지', [0,2,2], [0,3,2], '사용 정보의 구분과 전달. 후람에게 배운 매듭이라는 테스트 카드와 동일시하지 않는다.'),
('TABITHA-EV1','주인이 선택한 수선 후 직접 들어보고 사용 상태를 확인한 뒤','장식의 최종 위치와 동의 범위를 실제 경로대로 보존', [0,1,2], [0,1,4], '주인의 쓰임과 선택을 돕는다. 장식의 가족사나 감정을 추가하지 않는다.'),
('TITUS-EV1','참여자의 이해 확인과 연습 마무리 후 도구를 내려놓은 뒤','시범·바닥 그림·이해한 순서 전달을 구별', [0,2,2], [0,2,3], '막히는 지점을 알아내고 당사자와 설명을 맞춘다. 연결을 초점으로 둔 후보.'),
('ETHAN-EV1','실제 현장 확인 후 귀환하여 관찰·전언·미확인을 구별해 인계한 뒤','기본 안전 안내는 관계로 잠그지 않으며 수락만으로 완료 금지', [0,2,2], [0,3,2], '흔적의 해석 한계를 지키고 다음 담당자에게 전한다. 단순 흔적 읽기 수업과 구별.'),
('RHODA-EV1','당사자가 허용한 이용 범위를 확인하고 가사 수정 또는 비공개 처리를 마친 뒤','초안 수정·소리만 활용·공개하지 않기 모두 유효한 완결', [0,1,2], [0,1,4], '공유할 수 있는 범위를 당사자와 정하는 경험. 비공개 선택을 카드 미지급으로 벌주지 않는다.'),
]
cards=[]
for label,end,route_note,grades,points,why in npcs:
    s=by_label[label]
    cards.append(dict(family='NPC',subject=s['npc'],titleCandidate=s['title'],cardStableId=None,
        status='REVIEW_NOT_LOCKED',sourceLabel=label,sourcePath=str(CAT.relative_to(ROOT)),
        sourceRows=s['rows'],completionCandidate=end,routeReview=route_note,
        evidenceGradeCandidate=grades,imprintCandidate=points,imprintRationale=why,
        runtimeRoutes=None,eligibilityThresholds=None))
gtext=GAIUS.read_text(encoding='utf-8-sig')
gscene=gtext.split('01. 신뢰 사건 01 —')[1].split('02. 신뢰 사건 02 —')[0]
cards.append(dict(family='NPC',subject='가이오',titleCandidate='말을 데려가기 전에',cardStableId=None,
    status='REVIEW_NOT_LOCKED',sourceLabel='신뢰 사건 01',sourcePath=str(GAIUS.relative_to(ROOT)),
    completionCandidate='허용된 현장 관찰을 마치고 수레장으로 귀환해 운행 판단에 반영한 뒤',
    routeReview='젖은 범위·주민 증언·바퀴 폭 세 경로 구별. 접근 불가 대체 종료는 완료 처리 미정으로 제외.',
    evidenceGradeCandidate=[0,2,2],imprintCandidate=[0,3,2],imprintRationale='관찰과 가이오의 판단에 정보를 보태는 공동 경험. 후속 경비 보고까지 끝났다고 기록하지 않는다.',
    runtimeRoutes=None,eligibilityThresholds=None))

ability_rows=[
('체력','STAT_STAMINA','맨몸 기초 단련','짐을 나눠 끝까지','기른 지구력을 사용해 허용된 운반을 끝내고 맡은 짐을 인계하는 실제 장면',[2,1,0],[4,1,0]),
('지식','STAT_KNOWLEDGE','기록 대조 배우기','배운 것의 쓰임','학습한 원리를 실제 자료에 대조하고 맞는 근거와 예외를 확인하는 장면',[0,2,1],[0,4,1]),
('기민','STAT_AGILITY','발놀림·균형 연습','중심을 되찾은 걸음','배운 중심 이동을 실제 허용된 동선에서 사용해 맡은 이동을 마치는 장면',[2,1,0],[4,1,0]),
('재주','STAT_CRAFT','매듭·손기술 연습','손에 익은 매듭','연습한 손기술로 실제 생활 도구의 연결을 만들고 담당자와 사용 상태를 확인하는 장면',[2,1,0],[4,1,0]),
('관찰','STAT_OBSERVATION','흔적 읽기 배우기','보인 만큼 남기기','실제 현장의 달라진 흔적을 발견하고 관찰 범위와 모르는 부분을 나누어 전달하는 장면',[0,2,1],[0,4,1]),
('공감','STAT_EMPATHY','손님 응대·운영 배우기','먼저 물어본 마음','상대가 원하는 도움을 직접 확인하고 동의한 범위의 도움을 실행하는 장면',[1,1,2],[1,1,3]),
('통솔','STAT_LEADERSHIP',None,'함께 마친 몫','참여자와 역할·종료 범위를 맞추고 실제 공동작업과 인계가 끝나는 장면',[1,1,2],[1,1,3]),
('창의','STAT_CREATIVITY','짧은 이야기·도안 만들기','새 모양의 쓸모','만든 표현이나 도안을 실제 용도에 적용하고 사용자의 반응을 받아 마무리하는 장면',[2,1,1],[3,1,1]),
('직감','STAT_INTUITION','가격·교역 판단 배우기','모르는 채로 정한 순서','부족한 정보의 한계를 밝히고 우선순위를 정해 실행한 뒤 결과를 확인하는 장면',[1,2,1],[1,3,1]),
]
for stat,sid,activity,title,experience,grades,points in ability_rows:
    matches=[(aid,a) for aid,a in activities.items() if a['title']==activity] if activity else []
    assert not activity or len(matches)==1, activity
    if matches: assert matches[0][1]['stat']==sid
    cards.append(dict(family='Ability',subject=stat,statId=sid,titleCandidate=title,cardStableId=None,
        status='REVIEW_NOT_LOCKED',sourcePath=str(ACT.relative_to(ROOT)),
        existingActivityId=matches[0][0] if matches else None,existingActivityTitle=activity,
        experienceBriefCandidate=experience,completionCandidate='승인된 실제 장면의 행동·결과·인계 완료 경계가 필요함; 현재 장면 미선정',
        evidenceGradeCandidate=grades,imprintCandidate=points,
        imprintRationale='능력에서 축을 자동 변환하지 않고 위 후보 경험의 행위 비중을 임시 배분했다. 경로별 재검토 필요.',
        sourceSceneLabel=None,runtimeRoutes=None,eligibilityThresholds=None))

header='''# NPC 13 · 능력 9 기억 카드 준비안 — 2026-10-05

**REVIEW / 승인 전 후보. Core 카드 HOLD. 본 문서로 카드 지급·새 대사·영구 ID를 확정하지 않는다.**

## 확인한 범위와 결론

NPC 13장의 소재는 승인된 공동 경험 원고에서 선정했다. 원고의 제목을 카드 제목 후보로 재사용했으며 대사를 고치지 않았다. 능력 9장은 현재 활동과 능력 체계에 연결할 경험 설계 후보다. 활동 카탈로그의 존재는 기억 장면 구현이나 카드 획득 승인을 뜻하지 않는다.

NPC 원고의 내부 REVIEW 표기는 이후 2026-09-30 CONTENT LOCK과 구분한다. 원고 승인과 별개로 이번 카드 선정·완료 경계·3축·획득 조건은 모두 새 REVIEW다. 출처 라벨은 원고용 식별자이며 Runtime Stable ID로 승격하지 않았다.

정본: Notion 전투13-9, 관계17-3, 능력03, 13NPC 승인 원문 허브. 로컬 대조: ManuscriptReview/NpcCatalog.json, GaiusApprovedSources, ActivityPlanCatalog.asset. 원문 행과 출처 페이지·줄은 candidates.json과 SOURCE-SCENES.md에 보존했다.

## 적용할 확정 규칙

- NPC: Familiarity와 Trust 및 실제 함께한 장면이 필요하다. 첫 방문·방문 횟수·대사 열람만으로 지급하지 않는다.
- Ability: 성장한 능력을 실제 장면에서 의미 있게 사용해야 한다. 능력 수치 도달·훈련 횟수·책 구매만으로 지급하지 않는다.
- 카드당 회차 1회, 장면당 신규 최대 1장. 실제 완료된 적격 기억은 추가 드롭 확률 없이 획득한다.
- 실행·통찰·연결 합계 5. 실제 경로에 미리 작성하고 최초 획득값을 보존한다. 능력·직업·MBTI를 축으로 자동 환산하지 않는다.
- 거절·중단·원고 미리보기는 정상 완료 증거가 아니다. 원고가 허용한 비공개·부분 범위 선택을 임의로 실패 처리하지 않는다.

## 수치를 읽는 방법

아래 숫자는 실행 / 통찰 / 연결 순서다. 근거 등급 2=중심, 1=보조, 0=없음이며 정본의 5점 분배 형태를 따랐다. NPC별 값은 대표 경험의 검토 예시다. 한 카드의 모든 선택에 같은 값을 적용하라는 명세가 아니다. 실제 세 경로를 각각 대조해 Route별 값을 확정해야 한다. 능력 카드 제목·경험은 신규 제안이며 승인 대사가 아니다.

'''
parts=[header,'## NPC 13장\n']
for c in cards:
    if c['family']=='Ability' and '## 능력 9장\n' not in parts: parts.append('## 능력 9장\n')
    parts.append(f"### {c['subject']} — 《{c['titleCandidate']}》\n")
    if c['family']=='NPC':
        parts.append(f"- 원고 근거: {c['sourceLabel']} / {c['sourcePath']}\n- 획득 완료 경계 후보: {c['completionCandidate']}.\n- 경로 검수: {c['routeReview']}.\n- 관계: Stage 2 원고 조건을 존중. 정확한 Familiarity·Trust 수치와 첫 신뢰 경로는 별도 인계 필요.\n")
    else:
        surface=c['existingActivityTitle'] or '현 ActivityPlanCatalog에 통솔 주능력 활동 없음. 이드로 공동작업 원고를 검토할 수 있으나 실제 적용 장면 미선정'
        parts.append(f"- 기존 성장 접점: {surface}.\n- 실제 경험 후보: {c['experienceBriefCandidate']}.\n- 현재 상태: 해당 기억 장면·최종 대사·완료 증거·성장 조건 미확정. 기존 활동 정산에 바로 지급 연결 금지.\n")
    parts.append(f"- 근거 등급 후보: {' / '.join(map(str,c['evidenceGradeCandidate']))}. 5점 후보: **{' / '.join(map(str,c['imprintCandidate']))}**.\n- 해석: {c['imprintRationale']}\n- 카드 Stable ID / Runtime Route / 임계값: 미등록·미확정.\n")

parts.append('''## 겹치는 경험과 밸런스 점검

NPC와 능력은 다른 카드 Family이지 각각 별도 보상을 보장하는 두 슬롯이 아니다. 에단의 현장과 관찰 카드, 디도의 훈련과 체력·기민 카드, 다비다의 수선과 재주·창의 카드를 같은 장면에 연결하면 충돌한다. 현재 후보에서는 NPC 사건 13개를 능력 카드 획득 장면으로 중복 등록하지 않는다. 능력 경험은 별도의 기존 장면을 선정한 뒤 연결한다. 같은 장면을 반드시 공유해야 한다면 정본의 Signature > Qualified > Ambient 및 미확정 동률 규칙을 먼저 인계해야 한다. NPC 무조건 우선이라는 새 정책은 정하지 않았다.

NPC 원고는 관찰·의사 확인·인계가 많아 통찰/연결 쪽 후보가 많다. 이는 검수 결과이며 실행 수치를 억지로 넣어 균형을 맞추지 않는다. 능력 카드도 능력 이름으로 4점을 자동 배정하지 않는다. 실제 시나리오와 8장 편성으로 검증해야 한다.

13개 NPC 후보를 전부 Stage 2 사건으로 잡았으므로 이 목록만으로 Y3 이전 목표 10장·안전선 8장을 보장할 수 없다. 미확정 친밀도/첫 신뢰 경로를 우회해 자동 지급하지 않는다. 능력 9장의 실제 경험 시기, 다른 승인 Family의 공급과 함께 최소 플레이 경로를 계산해야 한다. 22장 후보 준비는 한 회차 22장 지급 보장이 아니다.

## 구현 전 Canon Handoff Gap

1. 카드별 최종 제목·설명·영구 ID, Route별 ID·Imprint·완료 증거.
2. NPC 사건의 시간·활동 슬롯·비용·기력·피로·XP·발생 시점, 관계 임계와 Stage 2 진입 전 첫 Trust 경로. 원고 내용 승인만으로 경제 수치를 채우지 않는다.
3. 능력 9장의 기존 실제 장면 선정, 성장·행동 조건. 현 훈련 결과의 24 이상 문구 조건이나 Core의 16/28을 카드 임계로 전용하지 않는다.
4. NPC 부재/중도 종료/접근 불가 대체 종료/저장 재개 시 완료 처리. 가이오 접근 불가 종료는 정상 관찰 완료와 별도다.
5. 장면당 최대 1장 충돌 해결, 지급 저장·알림 재개·중복 방지, 편성8장과 첫 조우 이전 공급 검증.

## 다음 작업 순서

1. NPC 첫 연결 대상으로 가이오 《말을 데려가기 전에》를 우선 검토한다. 이유는 승인된 초대→현장→귀환 원문과 기존 가이오 연결 기반이 있기 때문이다. 기존 전투 예시 카드 이름을 그대로 본편 정본으로 올리지 않는다.
2. 가이오의 정상3경로·접근 불가 종료를 나눠 실행 조건/시간/비용/완료 증거/카드 내용을 한 묶음으로 준비한다. 미정 값은 구체 후보로 제시하고 정본 승인과 분리한다.
3. 실제 원고 장면 완료→카드1회→디스크 저장→재실행→중복 없음까지 한 기능으로 검증한다. 이때 저장 구조가 바뀌면 SaveVersion과 migration을 함께 변경한다.
4. 같은 계약으로 NPC 나머지12명을 확장하고, 능력9장은 실제 기존 장면 매핑을 먼저 확정해 순차 연결한다. 서로 다른 작업을 한 번에 Runtime에 넣지 않는다.
5. 초반 공급·8장 편성·생활 복귀 검증 후 Owner 통합 플레이 테스트. Core 설계 수정과 독립해서 진행한다.

## 이번에 완료한 것과 하지 않은 것

22장 후보와 출처 연결, 원고 전문 추출, 분배 형식·출처 참조 검증을 완료했다. 본편 지급·원고 장면 구현·디스크 저장 연결은 아직 아니다. Assets/Packages/ProjectSettings/Owner Save를 수정하지 않았다. 신규 Unity Play PASS를 주장하지 않는다.
''')
review='\n'.join(parts)
(OUT/'OWNER-REVIEW.md').write_text(review,encoding='utf-8')
(OUT/'candidates.json').write_text(json.dumps({'reviewOnly':True,'runtimeImportAllowed':False,'coreHold':True,'axisOrder':['실행','통찰','연결'],'cards':cards},ensure_ascii=False,indent=2),encoding='utf-8')
source_parts=['# 카드 후보 근거 원고 전문 — 원문 보존\n\n카드 제안은 OWNER-REVIEW.md, 아래는 기존 원고다. 원문 내부 과거 REVIEW 표기와 상위 CONTENT LOCK을 구별한다. 새 카드 내용 승인이 아니다.\n']
for c in cards:
    if c['family']!='NPC': continue
    source_parts.append(f"## {c['subject']} / {c['sourceLabel']} / {c['titleCandidate']}\n\n출처: {c['sourcePath']}\n")
    if 'sourceRows' in c:
        source_parts.append('\n'.join(r['text'] for r in c['sourceRows']))
    else: source_parts.append('01. 신뢰 사건 01 —'+gscene)
(OUT/'SOURCE-SCENES.md').write_text('\n\n'.join(source_parts),encoding='utf-8')

assert len(cards)==22
assert sum(c['family']=='NPC' for c in cards)==13
assert sum(c['family']=='Ability' for c in cards)==9
assert len({(c['family'],c['subject']) for c in cards})==22
allowed={(2,0,0):(5,0,0),(2,1,0):(4,1,0),(2,1,1):(3,1,1),(2,2,1):(2,2,1)}
import itertools
valid=set()
for grades,points in allowed.items():
    for perm in itertools.permutations(range(3)):
        valid.add((tuple(grades[i] for i in perm),tuple(points[i] for i in perm)))
for perm in itertools.permutations(range(3)):
    valid.add((tuple((2,2,0)[i] for i in perm),tuple((3,2,0)[i] for i in perm)))
for c in cards:
    assert c['cardStableId'] is None and c['runtimeRoutes'] is None
    assert all(isinstance(v,int) and v>=0 for v in c['imprintCandidate']) and sum(c['imprintCandidate'])==5
    assert (tuple(c['evidenceGradeCandidate']),tuple(c['imprintCandidate'])) in valid,c['subject']
    assert (ROOT/c['sourcePath']).is_file()
    if c.get('sourceLabel') and 'sourceRows' in c: assert c['sourceLabel'] in by_label
manifest={str(p.relative_to(ROOT)):hashlib.sha256(p.read_bytes()).hexdigest() for p in [CAT,ACT,GAIUS]}
(OUT/'validation.json').write_text(json.dumps({'status':'PASS_DOCUMENT_CHECK_ONLY','candidateCount':22,'npc':13,'ability':9,'unapprovedStableIdsRegistered':0,'allFivePointDistributionsValid':True,'sourceSha256':manifest,'unityPlayTest':'NOT_RUN_DOCUMENT_ONLY'},ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'status':'PASS','cards':22,'reviewCharacters':len(review),'sourceCharacters':len('\n\n'.join(source_parts))}))
