from pathlib import Path
import json, re, hashlib
P=Path(__file__).parent
rows=[]
def add(kind, value, meaning):
    rows.append(dict(kind=kind,candidate=value,purpose=meaning,status='CANDIDATE_NOT_OWNER_ADOPTED'))
add('ResponsibilityChoiceSet','SET_C03_RESP','승인된 4책임 연결')
for stage in ['OPEN','RESP','COMMON_RESULT','REVEAL','COMPLETE']:
    add('Node','N_C03_'+stage,'공통 '+stage)
jobs=[('BARD','음유시인','SN','CREATIVITY'),('MESSENGER','전령','SN','KNOWLEDGE'),('LEADER','지도자','EI',None),('ALCHEMIST','연금술사','EI',None)]
routes=[]
for job,label,axis,stat in jobs:
    add('ResponsibilityChoice','CHO_C03_RESP_'+job,label+' 책임')
    add('StyleChoiceSet','SET_C03_'+job+'_STYLE_'+axis,label+' 방법 '+axis)
    add('Operation','OP_C03_'+job+'_ADD_JOB','ADD_JOB_SELECTION / JOB_'+job+' 정확히1회')
    for stage in ['ENTER','ANCHOR','STYLE']:
        add('Node','N_C03_'+job+'_'+stage,label+' '+stage)
    for side in axis:
        add('StyleChoice','CHO_C03_'+job+'_STYLE_'+side,label+' STYLE_'+side)
        add('Operation','OP_C03_'+job+'_STYLE_'+side,'ADD_STYLE_OBSERVATION / AXIS_'+axis+' / STYLE_'+side+' 정확히1회')
        add('Node','N_C03_'+job+'_EXECUTE_'+side,label+' 방법 실행 '+side)
        for depth in ['BASE','BASIC'] if stat else ['BASE']:
            routes.append(dict(job='JOB_'+job,method='STYLE_'+side,depth=depth,result='RES_C03_'+job+'_'+depth))
    for depth in ['BASE','BASIC'] if stat else ['BASE']:
        add('Node','N_C03_'+job+'_RESULT_'+depth,label+' 실제 '+depth+' 결과')
        add('ResultState','RES_C03_'+job+'_'+depth,label+' '+depth+' 결과 식별')
    if stat:
        add('StatGate','GATE_C03_'+job+'_BASIC',stat+'16 / 선택 또는 보류')
        add('Node','N_C03_'+job+'_BASIC_GATE',label+' Basic 조건 선택')
        add('Node','N_C03_'+job+'_BASIC_ACTION',label+' Basic 실행')
add('StoryReveal','REVEAL_C03_PATH_GLYPH','길 한 글자 공통 공개; v6 REVIEW 후보 재사용 제안, 미채택')
ids=[x['candidate'] for x in rows]
assert len(ids)==len(set(ids)) and len(routes)==12
registry=json.loads((P/'registry-current.json').read_text(encoding='utf-8'))['text']
collision=[x for x in ids if re.search(r'(?<![A-Z0-9_])'+re.escape(x)+r'(?![A-Z0-9_])',registry)]
assert not collision,collision
(P/'candidate-ids.json').write_text(json.dumps(dict(status='OWNER_REVIEW_ONLY_NOT_RUNTIME',candidates=rows,pathTargets=routes),ensure_ascii=False,indent=2),encoding='utf-8')
report=['# C03 빠진 노래 — Runtime 연결 Owner 검토','',f'W5/W5.5 → W6 준비 · 전체5/13=38.46% · C05 6/7=85.71% 유지. 신규 ID {len(rows)}개는 전부 미승인 후보이며 실행 데이터에 등록하지 않았다.','',
'## 승인 내용과 구현 범위','',
'| 책임 | 방법 | Basic | 결과/경로 목표 |','|---|---|---|---|','| 음유시인 | S/N | 창의16 | 2결과/4경로 |','| 전령 | S/N | 지식16 | 2결과/4경로 |','| 지도자 | E/I | 없음 | 1결과/2경로 |','| 연금술사 | E/I | 없음 | 1결과/2경로 |','',
'합계6결과·12경로는 목표이며 아직 Unity PASS가 아니다. Deep 없음. Job은 선택한 책임만1회, Style은 확정 방법만1회. 능력 추가는 Job/Style을 늘리지 않는다.','',
'OPEN(공통 준비) → RESP → ENTER(Job1회) → ANCHOR(실제 Trigger) → STYLE → EXECUTE(Style1회) → 능력 Gate 또는 BASE → 실제 RESULT → COMMON_RESULT → REVEAL → COMPLETE.','',
'## 정본 보호','',
'선택 전에 멜로디/빠진 절/서로 다른 기억/오늘 합주/새 연습 악보 번짐이 모두 드러나야 한다. 연금술사 방법은 번짐 재현과 안전한 시험 재료·도구 준비 뒤에만 표시한다. 옛 악보에는 시험 잉크를 적용하지 않는다. 옛 절을 복원하거나 원문 정답을 얻는 연출 금지. 길 한 글자만 모든 책임 공통으로 공개한다.','',
'Reward NONE. 자동 Gold/Trust/XP/카드 없음. RHODA-CB4는 실제 C03완료·로다 참여·옛 절 미복원에 연결하며 기존 승인 문안만 사용한다. Callback 회수로 보상을 재지급하지 않는다.','',
'## Canon Handoff Gap','',
'CURRENT Registry에서 이벤트 EV_CORE_C03은 확인했으나 아래 연결 ID는 확인되지 않았다. REVEAL_C03_PATH_GLYPH는 Registry v6 REVIEW에 제안된 이름이며 LOCK된 것으로 취급하지 않는다. 채택을 기다린다.','',
'장소 Stable ID와 공통 도입/공개/마무리 전문은 full script와 기존 장소 Registry를 추가 대조해야 한다. 이번 후보표는 미확인 장소를 임의 생성하지 않는다. Wiring Memory 6개는 CANDIDATE이며 실제 저장 필요/승인 전 등록하지 않는다. 원문 보존 자료는 아래 첨부 JSON을 따른다.','',
'## 신규 ID 후보 — 승인 전','', '| 종류 | 후보 | 목적 |','|---|---|---|']
report+=['| '+x['kind']+' | `'+x['candidate']+'` | '+x['purpose']+' |' for x in rows]
report+=['','## 완료 기준과 다음 작업','','채택 후 공통 원고·장소 확인 → 후보 pack → 정적 연결/원문 대조 → Unity12경로·Job/Style1회·Reveal1회·Save/Resume → 별도 Owner 플레이 → C04연결 후 순서대로 본편 Calendar 적용. 새 문자열은 채택 전 import하지 않는다. 기존 SaveVersion16과 live Catalog는 유지한다.','', '## 현재 확인한 출처 전문','','responsibility-y1.json / style-y1.json / methods-y1b.json / wiring-c03.json / registry-current.json / registry-v6-review.json. CURRENT 승인 제목·상위 잠금이 적용되며 보존된 과거 REVIEW 푸터만으로 현행 원고를 미승인이라고 오판하지 않는다.']
(P/'OWNER-REVIEW.md').write_text('\n'.join(report),encoding='utf-8')
(P/'validation.json').write_text(json.dumps(dict(status='PREPARATION_PASS_NOT_UNITY_IMPLEMENTATION',candidateCount=len(rows),uniqueIds=True,currentRegistryCollisions=collision,resultTargets=6,pathTargets=12,liveImport=False,saveVersion=16),indent=2),encoding='utf-8')
print(json.dumps(dict(candidateCount=len(rows),paths=len(routes),collisionCount=len(collision))))
