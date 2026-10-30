from pathlib import Path
import json, hashlib, copy

P=Path(__file__).parent
root=P.parents[1]
old=json.loads((P.parent/'C05ResonanceContentReview_20261007/content-review.json').read_text(encoding='utf-8'))
content=copy.deepcopy(old['drafts'])
content.pop('status')
digest=lambda x:hashlib.sha256(json.dumps(x,ensure_ascii=False,sort_keys=True).encode()).hexdigest()
lock={'date':'2026-10-07','status':'OWNER_CONTENT_LOCK','approvalQuote':'좋아 승인할게 다음단계로','scope':'직전 C05 수호자 국소 원고의 책임·Trigger·두 방식·실행·결과·합류·연출 설명','source':'../C05ResonanceContentReview_20261007/content-review.json','contentSha256':digest(content),'content':content,'exclusions':['Style 축과 side 연결','신규 Stable ID 등록','F 수치·whitelist','Production 활성화'],'runtimeActivated':False}
(P/'content-lock.json').write_text(json.dumps(lock,ensure_ascii=False,indent=2),encoding='utf-8')
rows=[]
def add(kind,identifier,purpose): rows.append({'kind':kind,'candidate':identifier,'purpose':purpose,'status':'CANDIDATE_NOT_REGISTERED'})
add('ResponsibilityChoice','CHO_C05_RESP_GUARDIAN_BONUS','승인된 수호자 책임 선택')
for suffix,purpose in [('ENTER','실제 책임 확정·JobEvidence'),('ANCHOR','안전 분리 상태·Method 진입'),('STYLE','두 방식 선택'),('EXECUTE_J','구역 기준 방식 실행'),('EXECUTE_P','이동 접점 방식 실행'),('RESULT','동등 기본 보호 결과'),('REJOIN','기존 공통 결과로 합류')]:
    add('Node','N_C05_GUARDIAN_BONUS_'+suffix,purpose)
add('StyleChoiceSet','SET_C05_GUARDIAN_BONUS_STYLE_JP','두 방식 묶음; J/P 채택 조건부')
for side in ['J','P']: add('StyleChoice','CHO_C05_GUARDIAN_BONUS_STYLE_'+side,'방식 '+side+'; 축 승인 조건부')
add('ResultState','RES_C05_GUARDIAN_BONUS_BASE','양 방식 공통 BASE; 기존 완료 기록 계약 연결 필요')
add('Operation','OP_C05_GUARDIAN_BONUS_ADD_JOB','ADD_JOB_SELECTION / JOB_GUARDIAN / 책임 Choice')
for side in ['J','P']: add('Operation','OP_C05_GUARDIAN_BONUS_STYLE_'+side,'ADD_STYLE_OBSERVATION / STYLE_'+side+' / 해당 Method Choice')
texts={'OPEN':content['opening'],'RESP':content['responsibility'],'CONFIRM':content['confirm'],'METHOD_CONTEXT':content['methodContext'],'BUTTON_J':content['methods'][0]['button'],'BUTTON_P':content['methods'][1]['button'],'ACTION_J':content['methods'][0]['immediateAction'],'ACTION_P':content['methods'][1]['immediateAction'],'EXECUTE_J':content['methods'][0]['narration'],'EXECUTE_P':content['methods'][1]['narration'],'RESULT':content['result'],'REJOIN':content['rejoin']}
for suffix in texts: add('DisplayTextKey','TXT_C05_GUARDIAN_BONUS_'+suffix,'승인 원문 '+suffix+'; 텍스트 데이터/표시 연결은 후속 구현')
operations=[{'operationId':'OP_C05_GUARDIAN_BONUS_ADD_JOB','type':'ADD_JOB_SELECTION','key':'JOB_GUARDIAN','value':'','sourceEventId':'EV_CORE_C05','sourceChoiceId':'CHO_C05_RESP_GUARDIAN_BONUS','atNode':'N_C05_GUARDIAN_BONUS_ENTER'}]
for side in ['J','P']: operations.append({'operationId':'OP_C05_GUARDIAN_BONUS_STYLE_'+side,'type':'ADD_STYLE_OBSERVATION','key':'AXIS_JP','value':'STYLE_'+side,'sourceEventId':'EV_CORE_C05','sourceChoiceId':'CHO_C05_GUARDIAN_BONUS_STYLE_'+side,'atNode':'N_C05_GUARDIAN_BONUS_EXECUTE_'+side})
# Exact payload convention is inspected separately; candidate fields must remain review-only.
packet={'status':'OWNER_BINDING_REVIEW_NOT_RUNTIME','contentSha256':digest(content),'approvedContent':'content-lock.json','axisProposal':{'axis':'AXIS_JP','left':'STYLE_J','right':'STYLE_P','approved':False,'reason':'사전 분리 기준 구조화 / 기본 분리를 유지하며 실제 이동 접점에 맞춰 운영 조정'},'branchAliasProposal':'GUARDIAN_BONUS','branchAliasApproved':False,'candidates':rows,'operations':operations,'texts':{'TXT_C05_GUARDIAN_BONUS_'+k:v for k,v in texts.items()},'unboundExistingCommonNode':None,'unboundExistingResponsibilitySet':None,'runtimeReady':False,'saveVersion':16,'remainingGates':['J/P·신규 ID 채택','기존 C05 전체 공통 Graph·Responsibility Set binding','공통 Result/Reveal/History binding 및 중복 방지','generic text 표시 계약','F 수치·whitelist·실제 노출 ledger·entry snapshot·구저장 migration','C05 전체 import·5선택·재개 회귀']}
(P/'binding-review.json').write_text(json.dumps(packet,ensure_ascii=False,indent=2),encoding='utf-8')
assets=root/'Assets'
before={str(f.relative_to(assets)).replace('\\','/'):hashlib.sha256(f.read_bytes()).hexdigest() for f in assets.rglob('*') if f.is_file()}
(P/'production-before.json').write_text(json.dumps(before,indent=2),encoding='utf-8')
lines=['# C05 수호자 Bonus 연결 계약 v0.1 — CONTENT LOCK / AXIS·ID REVIEW','', '2026-10-07 · W5.5 · 큰 단계 5/13 약 38%. 문서 작업 완료율이나 출시 준비율이 아니다.','', '## 1. 승인 범위','', 'Owner 승인: “좋아 승인할게 다음단계로”. 직전 원고의 책임·Trigger·두 실행·동등 결과·합류 및 국소 연출 설명을 CONTENT LOCK으로 기록한다. 원문은 한 글자도 변경하지 않는다. 기존 REVIEW 자료는 보존한다. J/P 가설·신규 ID·수치·Production 활성화는 이 승인에 포함하지 않는다.','', '## 2. Style 연결 제안 — 아직 미승인','', '첫 방식 → J / STYLE_J: 구역·동선을 먼저 나누고 구분을 유지한다. 둘째 방식 → P / STYLE_P: 기본 분리는 이미 확보하고 실제 이동 접점에 맞춰 운영한다. AXIS_JP·STYLE_J·STYLE_P 자체는 기존 ID이며, C05 수호자에 대한 연결만 새 제안이다.','', '두 방식 모두 기본 안전·정확한 출고·책임 완료가 같다. 계획 유무·성실함·도덕성·성공률 비교로 해석하지 않는다. UI에는 J/P나 MBTI 정답을 표시하지 않는다. 축을 채택하지 않으면 아래 J/P 포함 후보도 다시 검토한다.','', '## 3. 신규 후보 27개 — 등록하지 않음','', '| 종류 | 후보 | 용도 |','|---|---|---|']
lines += ['| '+r['kind']+' | `'+r['candidate']+'` | '+r['purpose']+' |' for r in rows]
lines += ['', 'GUARDIAN_BONUS는 Branch 문자열 별칭 후보이며 Stable ID 27개에 포함하지 않는다. 기존 A~D를 재사용하거나 E 위치를 영구 권위값으로 삼지 않는다. 표시 순서와 무관하게 Choice Stable ID를 저장해야 한다.','', '## 4. 최소 Operation 연결','', '| Operation 후보 | Type | Key | Source Choice | 적용 지점 |','|---|---|---|---|---|']
lines += ['| `'+o['operationId']+'` | `'+o['type']+'` | `'+o['key']+'` | `'+o['sourceChoiceId']+'` | `'+o['atNode']+'` |' for o in operations]
lines += ['', '책임 확정에서 JobEvidence 1회, 실제로 고른 방식에서 StyleObservation 1회만 기록한다. 목록 표시·미선택·다른 방식·재개·Callback은 지급하지 않는다. 기존 operationId 중복 및 동일 Event의 Primary 중복 Guard를 유지한다. Style의 실제 직렬화 payload는 기존 Resolver 계약과 일치시키며 승인 전 실행하지 않는다.','', 'Reward NONE / 추가 Gold·Trust·카드·Stat Gate 0. 별도 수호자 Memory/History Operation을 지금 만들지 않는다. 전체 C05 공통 완료 기록에 실제 책임/방식/결과를 연결하는 Gate를 남긴다. SET_EVENT_RESULT·WRITE_HISTORY_LOG라는 타입명 존재만으로 Resolver가 지원한다고 가정하지 않는다.','', '## 5. Graph 계약','', '기존 C05 책임 선택 Set(미연결) → ENTER(JobEvidence) → ANCHOR → STYLE → EXECUTE_J 또는 EXECUTE_P(해당 StyleObservation) → RESULT(같은 BASE) → REJOIN → 기존 C05 공통 결과/Reveal/완료(미연결).','', '기존 공통 합류 노드와 Responsibility Set의 실제 Stable binding은 확인되지 않았다. 임의로 새 공통 ID를 등록하지 않는다. RESULT 상태 연결 및 TXT 키를 읽는 generic renderer는 실제 데이터 계약 구현·검증이 필요하며 이 문서는 동작하는 Unity pack이 아니다. OPEN은 기존 도입과의 통합용 원문이며 모든 플레이어에게 별도 장면을 강제하는 계약이 아니다.','', '## 6. 읽은 근거와 Canon Gap','', 'CURRENT Registry 11-3-2와 실제 Registry 검증 결과에서 EV_CORE_C05, JOB_GUARDIAN, AXIS_JP, STYLE_J/P 및 기존 Operation type을 대조한다. Registry에 있는 FLAG_STORY_C05_ERASURE_CONFIRMED와 Wiring의 REVEAL_C05_CURRENT_ERASURE_CONFIRMED는 서로 동일하다고 가정하지 않는다. 공통 Reveal/Flag 중복 기록은 금지하며 실제 binding 확정이 필요하다.','', 'Assets와 Tools의 C05 Node/Choice/Operation/Set 검색에서 기존 연결 ID를 찾지 못했다. 검색 부재는 전체 Notion에 모든 C05 ID가 없다는 증명이 아니다. CURRENT Registry 확인 범위에서 수호자 Bonus 후보의 선등록 근거가 없으므로 전부 승인 대기로 둔다.','', '현재 Assets의 C05 Runtime asset이 없으므로 새 분기 하나만 붙여 바로 플레이할 수 없다. 다음 구현 단위는 승인 후 C05 전체 기존 네 책임과 공통 흐름의 mapping/import 계약을 먼저 확보하고, generic 5번째 선택 표시·확정/재개를 한 기능씩 적용하는 것이다. F 전역 자동 활성화는 별도 Gate다.','', '## 7. 승인된 원문 전문','']
def write_content(key,value):
    lines.extend(['### '+key,''])
    if isinstance(value,list):
        for x in value: lines.extend([str(x),''])
    else: lines.extend([str(value),''])
for key in ['opening','responsibility','confirm','methodContext','trigger']:write_content(key,content[key])
for n,m in enumerate(content['methods'],1):
    lines.extend(['### 방식 '+str(n),''])
    for k,v in m.items():write_content(k,v)
for key in ['result','rejoin']:write_content(key,content[key])
lines += ['## 8. 다음 검수','', 'ID collision·참조 완결성·원문 무변경·Production 보존 검수는 문서 범위다. Unity 단계에서 A~D 회귀, Bonus 표시/미표시, 미선택 0회, 실제 선택 1회, 두 방식 동등 결과, 책임/방식 직후 재개, 완료 후 재개, 구저장·snapshot 고정을 따로 검증한다.','', 'CURRENT 근거: https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910 , https://app.notion.com/p/3e45072731a78110a2d1c1742c36e1b9 , https://app.notion.com/p/3f15072731a7813d90b0ebcb7993fc37 .']
(P/'OWNER-REVIEW.md').write_text('\n'.join(lines),encoding='utf-8')
print(json.dumps({'candidateIds':len(rows),'operationCandidates':len(operations),'contentSha256':digest(content)}))
