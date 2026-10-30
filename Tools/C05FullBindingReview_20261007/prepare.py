from pathlib import Path
import json,hashlib
P=Path(__file__).parent
rows=[]
def add(kind,id,purpose):rows.append({'kind':kind,'candidate':id,'purpose':purpose,'status':'CANDIDATE_NOT_OWNER_ADOPTED'})
add('ResponsibilityChoiceSet','SET_C05_RESP','기존 네 책임·승인 수호자 Option 통합; 표시 정책 별도')
for name in ['OPEN','RESP','COMMON_RESULT','REVEAL','COMPLETE']:add('Node','N_C05_'+name,'공통 '+name)
jobs=[('MESSENGER','TF',['BASE']),('TRADER','EI',['BASE','BASIC','DEEP']),('PROPHET','SN',['BASE','BASIC']),('LEADER','TF',['BASE'])]
routes=[]
for job,axis,depths in jobs:
    add('ResponsibilityChoice','CHO_C05_RESP_'+job,job+' 책임; UI A~D 순서에 의존하지 않음')
    add('StyleChoiceSet','SET_C05_'+job+'_STYLE_'+axis,job+' '+axis)
    add('Operation','OP_C05_'+job+'_ADD_JOB','ADD_JOB_SELECTION / JOB_'+job)
    for stage in ['ENTER','ANCHOR','STYLE']:add('Node','N_C05_'+job+'_'+stage,job+' '+stage)
    for side in axis:
        add('StyleChoice','CHO_C05_'+job+'_STYLE_'+side,job+' 방식 '+side)
        add('Operation','OP_C05_'+job+'_STYLE_'+side,'ADD_STYLE_OBSERVATION / AXIS_'+axis+' / STYLE_'+side)
        add('Node','N_C05_'+job+'_EXECUTE_'+side,job+' 실행 '+side)
        for depth in depths:routes.append({'job':'JOB_'+job,'methodSide':'STYLE_'+side,'depth':depth,'resultCandidate':'RES_C05_'+job+'_'+depth,'resultNodeCandidate':'N_C05_'+job+'_RESULT_'+depth,'commonNextCandidate':'N_C05_COMMON_RESULT'})
    for depth in depths:
        add('Node','N_C05_'+job+'_RESULT_'+depth,job+' 실제 '+depth+' 결과')
        add('ResultState','RES_C05_'+job+'_'+depth,job+' '+depth+'; 두 방식 동등 결과')
    for depth in depths[1:]:
        for suffix in ['GATE','ACTION']:add('Node','N_C05_'+job+'_'+depth+'_'+suffix,job+' '+depth+' '+suffix)
        add('StatGate','GATE_C05_'+job+'_'+depth,job+' '+depth+' 추가 행동')
add('ResultState','RES_C05_COMPLETE','공통 완료')
assert len(rows)==78
guardian=json.loads((P.parent/'C05ResonanceStaging_20261007/adoption.json').read_text(encoding='utf-8'))
for side in ['J','P']:routes.append({'job':'JOB_GUARDIAN','methodSide':'STYLE_'+side,'depth':'BASE','resultCandidate':'RES_C05_GUARDIAN_BONUS_BASE','resultNodeCandidate':'N_C05_GUARDIAN_BONUS_RESULT','commonNextCandidate':'N_C05_COMMON_RESULT','guardianRejoinId':'N_C05_GUARDIAN_BONUS_REJOIN'})
packet={'status':'CANON_HANDOFF_GAP__OWNER_ID_ADOPTION_PENDING','date':'2026-10-07','newCandidates':rows,'alreadyAdoptedGuardianIds':guardian['candidates'],'knownExistingCommonRevealId':'REVEAL_C05_CURRENT_ERASURE_CONFIRMED','statRequirements':[{'job':'JOB_TRADER','depth':'BASIC','stat':'직감','threshold':30},{'job':'JOB_TRADER','depth':'DEEP','stat':'직감','threshold':42},{'job':'JOB_PROPHET','depth':'BASIC','stat':'관찰','threshold':30}],'routeTargets':routes,'expectedDefaultPaths':14,'expectedBonusVisiblePaths':16,'expectedDefaultResultStates':7,'expectedBonusResultStates':8,'commonFlow':['N_C05_OPEN','N_C05_RESP','branch-specific approved execution/result','N_C05_COMMON_RESULT','N_C05_REVEAL','N_C05_COMPLETE'],'contentRewritten':False,'liveImportAccepted':False,'saveVersion':16,'remainingBindings':['기본 78 ID Owner 채택','C05 exact 장소 ID','전체 도입/공통 합류/완료·능력 추가 행동의 승인 표시 전문 매핑','공통 EventMemory/Reveal 완료 payload의 실제 기록 계약','F 수치·노출 ledger·snapshot/구저장 계약']}
(P/'binding-candidates.json').write_text(json.dumps(packet,ensure_ascii=False,indent=2),encoding='utf-8')
lines=['# C05 전체 연결표 — Canon Handoff Gap / ID REVIEW','', '2026-10-07 · W5.5 · 큰 단계5/13 약38%. 신규 ID78개는 모두 후보이며 아직 승인·등록·Unity Import하지 않는다. 이전 수호자27개만 채택돼 있다. 기존 네 책임/방법/능력/결과 원문은 변경하지 않는다.','', '## 1. 연결 대상','', '| 책임 | 방법 | 능력 추가 | 결과 수 | 경로 수 |','|---|---|---|---|---|','| 전령 | T/F | 없음 | 1 | 2 |','| 상인 | E/I | 직감30 BASIC, 42 DEEP | 3 | 6 |','| 예언자 | S/N | 관찰30 BASIC | 2 | 4 |','| 지도자 | T/F | 없음 | 1 | 2 |','| 승인 수호자 Bonus | J/P | 없음 | 1 | 2 |','', '기본14경로/7결과, Bonus 표시 검사16경로/8결과가 목표다. 경로 수는 실제 Unity PASS 수가 아니다. 책임을 A~D로 임의 배정하지 않고 Job 의미가 드러나는 후보 문자열을 제안한다. 상위 네 책임과 수호자 Bonus 표시 정책은 서로 구분한다.','', '## 2. 공통 흐름','', 'OPEN → RESP → 실제 책임 ENTER(JobEvidence1회) → ANCHOR → STYLE → 실제 방식 EXECUTE(StyleObservation1회) → 해당 능력 추가 경로 또는 BASE → 실제 RESULT → COMMON_RESULT → REVEAL → COMPLETE. 수호자는 승인된 REJOIN을 거쳐 COMMON_RESULT에 연결한다.','', 'REVEAL_C05_CURRENT_ERASURE_CONFIRMED는 기존 명시 문자열을 재사용한다. Branch의 Basic/Deep에서 Reveal을 지급하지 않는다. 새 WorldFlag·MemoryTag·Trust·Gold·카드를 자동 추가하지 않는다. 기존 Core 완료 payload/Memory 구조와 맞는 기록 연결을 적용 전에 별도 검증해야 한다.','', '## 3. 신규 ID 후보78개 — 미승인','', '| 종류 | 후보 | 역할 |','|---|---|---|']
lines += ['| '+r['kind']+' | `'+r['candidate']+'` | '+r['purpose']+' |' for r in rows]
lines += ['', '## 4. 바로 적용할 수 없는 이유','', '현재 Runtime Assets에는 C05 전체 정의가 없다. 위 후보를 승인 없이 등록하면 기존 Stable ID 규칙을 위반한다. exact 장소 연결과 전체 표시 전문은 원본을 추가 대조해야 한다. 이번 신규 후보 검토표는 임의 대사나 원문 순서 기반 A~D 이름 변경을 포함하지 않는다.','', '## 5. 다음 작업과 완료 기준','', '이 ID 목록을 채택하면 장소/표시 전문/완료 payload 근거를 먼저 회수하고 checked pack을 만든다. Compile·기본14경로·Bonus2경로·중단재개·미선택0회·선택1회·공통Reveal1회·완료복귀·C01/C02회귀를 통과한 뒤 실제 Catalog에 반영한다. 미통과 항목은 완료로 표시하지 않는다.','', 'CURRENT Final4: https://app.notion.com/p/3ef5072731a781bb98abd83a8f836976','CURRENT Style: https://app.notion.com/p/3ef5072731a7814caf97f51dc8bf4457','CURRENT Wiring: https://app.notion.com/p/3f05072731a781919480d055c80a0b58','승인 수호자 전문: https://app.notion.com/p/3f15072731a781f4b6cffeca36a64b51']
(P/'OWNER-REVIEW.md').write_text('\n'.join(lines),encoding='utf-8')
assets=P.parents[1]/'Assets'
before={str(f.relative_to(assets)).replace('\\','/'):hashlib.sha256(f.read_bytes()).hexdigest() for f in assets.rglob('*') if f.is_file()}
(P/'production-before.json').write_text(json.dumps(before,indent=2),encoding='utf-8')
print(json.dumps({'pendingIds':len(rows),'pathTargets':len(routes),'liveImportAccepted':False}))
