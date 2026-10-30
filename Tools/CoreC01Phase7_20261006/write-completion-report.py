from pathlib import Path
import hashlib, json
ROOT=Path("D:/unity/project/UDT3/UDT3")
D=ROOT/"Tools/CoreC01Phase7_20261006"
load=lambda p:json.loads(p.read_text(encoding="utf-8-sig"))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
r=load(D/"audit-01/core-c01-phase7-report.json")
s=load(D/"audit-01/runner-summary.json")
m=load(D/"candidate-manifest.json")
mapping=load(D/"narrative-mapping.json")
initial=[x for x in load(ROOT/"Tools/CoreSchemaLocation_20261006/audit-02/source-manifest-after.json") if x["path"].startswith(("Assets/","Packages/","ProjectSettings/"))]
before={x["path"]:x for x in initial}
current={}
for sub in ["Assets","Packages","ProjectSettings"]:
    for p in (ROOT/sub).rglob("*"):
        if p.is_file():
            rel=p.relative_to(ROOT).as_posix()
            current[rel]={"path":rel,"bytes":p.stat().st_size,"sha256":sha(p)}
changed=[k for k in before if k in current and before[k]["sha256"]!=current[k]["sha256"]]
removed=[k for k in before if k not in current]
added=[k for k in current if k not in before]
expected=["Assets/_UDT3/Scripts/UI/CoreEventMinimalUiController.cs"]
assert changed==expected,(changed,expected)
assert not removed,removed
assert all(k.startswith("Assets/_UDT3/Scripts/Editor/") for k in added),added
assert s["exitCode"]==0 and s["compileErrors"]==0 and s["compileWarnings"]==0
assert s["allMarkersPresent"] and s["ownerSave"]==s["productionSource"]=="UNCHANGED"
assert (r["routes"],r["results"],r["diskResumes"],r["automaticCheckpoints"],r["manualAuditSnapshots"])==(14,7,172,56,116)
assert (r["candidateReferenceErrors"],r["candidateReferenceGaps"])==(0,0)
assert sha(D/"c01-phase7-candidate.json")==m["candidateSha256"]
assert all(sha(Path(x["path"]) if Path(x["path"]).is_absolute() else ROOT/x["path"])==x["sha256"] for x in m["sources"])
sourceverify=D/"independent-source-verification.json"
assert sourceverify.is_file(),"Wait for independent original-source verification."
v=load(sourceverify)
assert v.get("status")=="PASS",v.get("status")
protected=load(D/"audit-01/source-manifest-before.json")
protection={"baseline":"Tools/CoreSchemaLocation_20261006/audit-02/source-manifest-after.json; Assets/Packages/ProjectSettings only","baselineScopeNote":"The current-turn pre-change snapshot includes initial drafts of new editor files; use the completed prior W1 audit as before-turn baseline.","changedExistingFiles":changed,"addedFiles":added,"removedFiles":removed,"auditProtectedFiles":len(protected),"auditSourceGuard":s["productionSource"],"ownerSave":s["ownerSave"],"liveAssetHashes":r["originalAssetHashes"]}
(D/"implementation-file-delta.json").write_text(json.dumps(protection,ensure_ascii=False,indent=2)+"\n",encoding="utf-8")
receipt={"status":"W2_C01_CANDIDATE_ACCEPTED / LIVE_PROMOTION_PENDING_W4","date":"2026-10-06","workflow":{"completed":["W0","W1","W2"],"currentCompletedStage":"W2","next":"W3","total":13,"ratio":3/13,"percent":100*3/13,"reportPercent":23,"scope":"latest canon transition stage count, not whole-game/shipping/time percentage"},"candidateSha256":m["candidateSha256"],"manifestSha256":sha(D/"candidate-manifest.json"),"runtimeReportSha256":sha(D/"audit-01/core-c01-phase7-report.json"),"independentSourceReportSha256":sha(sourceverify),"saveVersion":14,"productionImportAccepted":False,"remainingGates":["W3_C02","W4_SAVE_MEANING_MIGRATION_AND_LIVE_CATALOG","W5_GRAPHICAL_AND_LIFE_INTEGRATION_OWNER_PLAY"],"manifestPolicy":"Pre-acceptance manifest is preserved as executed input. This receipt closes candidate checks only; its original live blocker remains."}
(D/"CANDIDATE-ACCEPTANCE.json").write_text(json.dumps(receipt,ensure_ascii=False,indent=2)+"\n",encoding="utf-8")
main=f"""# W2 최신 C01 — 후보 구현·검수 완료 / Save14 / 2026-10-06

상태: **CURRENT 실행 결과. W2 새 회차 C01 후보 수용 PASS. Live Catalog 반영은 W4 대기.**
현재 완료 단계는 W2(13개 중 세 번째), 해당 단계 후보 검수100%. W0·W1·W2 완료, 3/13×100=23.08%, 보고에서는 약23%. 이는 최신 정본 전환 워크플로우의 단계 완료 비율이며 전체 게임 제작률·출시 준비율·남은 시간의23%라는 뜻이 아니다.

## 1. 이번에 구현한 것

승인된 C01 책임4개·Method8개·Stat3개·Result7개를 하나의 새 회차 후보로 연결했다. 공통 Runtime에 C01 전용 조건을 넣지 않았다. 기존31Node와 A/B/C/D의 직업 identity는 유지했다. 표시 순서만 최신 정본의 수호자→장인→상인→전령인 B/A/C/D로 바꾸었다.

| 기존 저장 Branch | 직업 | 이번 Method 축 | 능력 추가 |
| --- | --- | --- | --- |
| A | JOB_ARTISAN | AXIS_SN / STYLE_S·STYLE_N | 재주16 Basic → 실제 Basic 수행 후 재주28 Deep |
| B | JOB_GUARDIAN | AXIS_JP / STYLE_J·STYLE_P | 체력16 Basic, Deep 없음 |
| C | JOB_TRADER | AXIS_JP / STYLE_J·STYLE_P | 없음 |
| D | JOB_MESSENGER | AXIS_TF / STYLE_T·STYLE_F | 없음 |

원고179줄,27개 presentation block,18개 선택/대체 문구를 source-bound 데이터로 구성했다. Dialogue·Variant·speaker의 신규 영구 ID는 만들지 않았다. SourceNode fallback과 실제 Style Choice 조건 Variant를 사용했다. 기존 Name ASK/KNOWN과 가이오 callback 원문·조건을 보존했다. 승인 공통 마무리4줄은 Name 장면 끝에서 읽고 다음을 눌러 COMPLETE로 진입하도록 두었다. 완료 처리 뒤 읽히지 않는 closing을 배치하지 않았다.

## 2. Owner 승인29개 기록

직전 구체적인29개 ID 채택 질문에 대한 Owner 답변은 **“좋아. 진행하자.”**다. 그 질문에 제시한 C01 신규10·기존9·C02 REVIEW10의 문자열과 의미만 채택한 근거로 보존했다. 일반 권한 위임을 새로운 미제시 ID의 승인으로 확장하지 않는다.
승인 원문·질문·29개 exact 문자열·Operation 의미는 하위 전문과 로컬 `OWNER-ID-ADOPTION.md`, `adoption29.json`에 보존했다. 원고 자체는 기존 OWNER LOCK을 따르며 이번에 다시 설계하지 않았다.

후보 source ledger1344 entries: ApprovedExisting1312, REVIEW3, Tombstone15, Candidate12, Historical1, ObservedUnverified1. C02의 채택된10개는 아직 실행 데이터 완성/최신12경로 통과를 뜻하지 않는다. JOB_ALCHEMIST 및 다른 v6 REVIEW3개도 이 승인에 섞지 않았다. Registry v6 전체 LOCK이나 과거 저장 자동 치환은 선언하지 않는다.

## 3. 원문 우선순위와 Basic/Deep 경계

최종 통합 PDF의 명시적 우선순위를 적용했다. PartII Full Draft는 대사·연출의 보존 원문이며 PartI 및 PartIII/IV와 충돌할 때 하위 참고자료다. 물리9·12쪽에 이 우선순위가 있고 물리112쪽의 C01 재주 Remap은 다음 인과를 확정한다.

1. Method로 기본 물길은 회복한다. BASE만 선택해도 맡은 책임은 성공한다.
2. Basic Trigger에는 안내 턱·돌 사이 굵은 가지가 남는다. 재주16 선택을 실제 수행해야 안전 제거가 발생한다.
3. 그 가지가 제거된 뒤에만 아랫 안내 홈·핀의 숨은 걸림이 드러난다.
4. 재주28 Deep은 기존 부품·받침을 정리해 완전 개폐와 사용성을 개선한다. 새 장치나 Story Reveal을 만들지 않는다.
5. Method가 이미 같은 가지를 제거했다고 말하는 충돌5개 span은 재작성하지 않고 이전 원문 보관으로 옮겼다. 큰/굵은 가지가 서로 다른 물체라고 추측하지 않았다.

두 원문을 살리려고 성취를 중복하거나 임의 문장을 추가하지 않았다. source-excerpts에는 PartII 전체와 PartIII Remap, 선택 TXT, 이전 Notion 전문을 함께 보존했다. 적용179줄·제외5span·완전 원문·줄별 JSONpointer·페이지·SHA는 별도 전문에서 확인한다. 독립 원문 검수 PASS 후 후보 수용 receipt를 작성했다.

## 4. Unity 실행 검수 — audit-01

| 항목 | 실행 결과 |
| --- | --- |
| 최신 C01 Method/depth 경로 | 14/14 PASS |
| Result 종류 | 7/7 PASS |
| Candidate Runtime assertion | {r["assertions"]} |
| Disk Save/Resume | 172 PASS |
| Runtime 자동확정 checkpoint | 56 |
| 일반 Node에서 audit만 명시 저장한 snapshot | 116 |
| JobEvidence / StyleObservation / Completion | 회차당 각1, 중복 replay 불변 |
| Name 분기 | ASK/KNOWN2종 |
| source manifest/SHA·거부 fixture | 14검사 |
| 읽기 전용 참조 양성/음성 fixture | 4검사 |
| 후보 참조 ERROR/GAP | 0/0 |
| 장소 선언/Runtime조회 | 31Node /344조회 |
| Event 장소 fallback | LOC_OUTER_WATERWAY_CROSSING |
| 기존 장소 조회·검증 회귀 | 145 PASS |
| 기존 Registry/staging 자체 검사 | 85/200 PASS |
| 기존 C01/C02 회귀 | 7결과 /4책임 PASS |
| C# compile errors / warnings | 0/0 |
| Unity exit code | 0 |
| 보호 source 파일 | {len(protected)}개, 실행 전후 동일 |
| Owner Save | 지문 동일 |
| SaveVersion | 14 유지 |

172건 전체가 실서비스의 자동저장이라는 뜻이 아니다.56개의 실제 Runtime 자동확정 checkpoint와116개의 검수 전용 일반 Node snapshot을 구분해 기록했다. 각 로드·Resume에서 state 동일, Node Operation 자동 재적용 없음, 명시 replay 상태 불변을 검사했다. 글자 단위 커서 저장은 이번 구조에 포함되지 않는다.

Gold·Trust·자동 보상/카드 획득을 만들지 않았다. 기존 Memory2개와 Branch/NPC 기억 mirror를 보존했다. 별도 카드 컬렉션이 RunState에 통합됐다는 검증도 선언하지 않는다. 후속 old-save migration fixture와 NPC/생활 통합은 W4/W5 검수다.

## 5. 코드와 파일 범위

- C01Phase7CandidateBuilder: manifest·source 해시를 확인하고 메모리에만 후보 definition을 구성한다.
- CoreCandidateReferenceValidation: readonly SerializedObject로 typed Stable ID/승인 출처/Schema location을 검사한다.
- C01Phase7Audit: transient Catalog에서 최신14경로와 node save/resume를 검증하고 기존 회귀를 독립 실행한다.
- Run-CoreC01Phase7Audit.ps1: 고정 격리 경로·검수 product·source hash·Owner save fingerprint·Unity marker를 보호한다.
- 공유 CoreEventMinimalUiController의 Stat Gate 계속하기 문구를 presentation 데이터에서 찾도록 변경했다. 내용이 없으면 기존 “현재 상태로 계속”으로 fallback한다. C01 전용 분기는 없다.
- RunState/Save 구조·원본 C01/C02/Catalog Asset은 변경하지 않았다.

직전 W1 audit-02 완료 source manifest와 비교: 기존 파일 변경1개(UI 위 내용), 삭제0, 새 Editor 파일·meta {len(added)}개. 이번 pre-change snapshot은 새 Editor 초안 일부가 이미 생성된 시점의 사본이므로 턴 시작 기준선으로 혼용하지 않았다. Unity 실행 자체는 준비한 입력 {len(protected)}개를 바꾸지 않았다. 이전 구현의 A J/P·B S/N 저장을 새 관찰로 해석하거나 A/B 슬롯을 바꾸지 않았다.

## 6. 수용과 다음 단계

W2의 문서상 완료 기준인 새 회차14경로·7결과·원문·중복/재개를 닫았다. 후보 전용 수용 receipt는 CANDIDATE-ACCEPTANCE.json이다. 실행 당시 pending 문구가 있는 candidate-manifest.json은 당시 입력으로 보존하고 검수 receipt가 어느 항목을 닫았는지 분리해 기록했다.

**다음은 W3 최신 C02 완주.** 승인한10개 Style 문자열과 기존 원고를 사용한다. C02 C 상인 E/I의 Method action→Result 기록 경계는 아직 별도 Canon Handoff Gap이다. 먼저 승인 자료·공통 규칙으로 해결 가능한지 검수하고 끝까지 남는 새 영구 Node ID가 있으면 최소 후보와 근거를 제시한다. 이번29개 승인에 미제시 Node를 포함하지 않는다.

W3 C02 12경로·6결과 → W4 저장 의미 이행·live Catalog → W5 생활 통합/실제 UI Owner 플레이 → W6 C03~C18 연차별 확장. C19/C20은 W10. C01/C02까지만 제작하는 계획으로 줄이지 않는다.

지금 기존 플레이 화면이 새 후보를 표시한다고 안내하지 않는다. 실제 Catalog는 이전 C01/C02를 유지한다. Owner의 대표 플레이 확인은 W5에 묶어 요청하며 이번에는 수동 테스트를 추가로 요구하지 않는다.

## 7. 로컬 증거

- D:/unity/project/UDT3/UDT3/Tools/CoreC01Phase7_20261006/c01-phase7-candidate.json
- candidate SHA-256: {m["candidateSha256"]}
- D:/unity/project/UDT3/UDT3/Tools/CoreC01Phase7_20261006/CANDIDATE-ACCEPTANCE.json
- D:/unity/project/UDT3/UDT3/Tools/CoreC01Phase7_20261006/audit-01/core-c01-phase7-report.json
- D:/unity/project/UDT3/UDT3/Tools/CoreC01Phase7_20261006/audit-01/runner-summary.json
- D:/unity/project/UDT3/UDT3/Tools/CoreC01Phase7_20261006/independent-source-verification.json
- 상세 실행 로그: D:/unity/project/UDT3/UDT3/Tools/CoreC01Phase7_20261006/audit-01/c01-phase7.log
- source guard 및 Owner 지문은 audit-01의 before/after 파일에 보존했다.

## 8. 완료로 확장하지 않는 범위

실제 UI 글자 크기/레이아웃/터치·타이핑 커서 재개, 생활→새 Core→생활 복귀, old-history 이행, C02 최신 완주, C03~C20, 현행 Catalog 전체 ERROR0, Registry v6 전체 정본 수용, Build 및 모바일 기기 검수는 이번 PASS 범위 밖이다. 기존 current ERROR20/GAP24와 장소 GAP45는 Production Data가 이전인 상태의 별도 진단이며 새 후보0/0로 숨기지 않는다.
"""
(D/"W2-C01-COMPLETION.md").write_text(main,encoding="utf-8")
progress="""# 워크플로우 현재 진척 — W2 완료 / 3·13 / 약23%

| 단계 | 현재 상태 | 다음 수용 기준 |
| --- | --- | --- |
| W0 기준선/격리 접수 | 완료 | 보호 기준선 유지 |
| W1 Registry/Schema/출처 준비 | 완료100% | 현행 Catalog 전체 수용은 W4 |
| W2 최신 C01 후보/공통 대화 연결 | 완료100% | 14경로7결과/원문/중복/재개 PASS |
| W3 최신 C02 완주 | 다음, 아직 미완료 | 12경로6결과/Method 수행 경계/Visual Seed 비기록 |
| W4 저장 이행/Catalog | 미완료 | 기존 이력/시대 보존·재실행 동일·현행 참조ERROR0 |
| W5 생활↔새 Core 대표 플레이 | 미완료 | 실제 화면/입력/4활동/저장·복귀 |
| W6 C03~C18/세계Calendar | 미완료 | 연차별 확장, 전체242경로121결과 |
| W7 생활8모드/관계 공급 | 미완료 | 실제 완료/해금/부재/지식범위 |
| W8 기억 획득/Save/편성 | 미완료 | 한 장면1장/최초Imprint/실보유8장 |
| W9 본편 전투/정산 | 미완료 | 실제 카드7턴/생활자원 exactly-once |
| W10 C19/C20/엔딩/회고 | 미완료 | Reflection3/10+90엔딩/친구·Reveal |
| W11 5년/PC·모바일 통합 | 미완료 | 전 회차/기기/성능/SaveLoad |
| W12 폴리싱/출시 후보 | 미완료 | 연출/플랫폼별 최종검수 |

총13개 중W0·W1·W2 3개 완료:3/13×100=23.08%, 약23%. 현재 완료한 W2는 세 번째 단계이며 다음 W3는 네 번째 단계다. 단계의 작업량이 균등하지 않으므로 출시까지 시간23%나 전체 게임 제작23%로 해석하지 않는다. 생활·13NPC·전투·기억 선행 구현은 폐기하거나 이 숫자로 새로 계산하지 않는다.

W2 runtime 후보 수용과 W4 실서비스 Catalog 적용을 구분한다. 이번에 실제 기존 플레이가 새C01로 바뀌었다고 안내하지 않는다. W3를 닫은 뒤W4 이행, W5에서 Owner가 대표 플레이를 확인한다. W6에는 C03~C18 전체가 포함되며 첫두편만으로 개발을 마치지 않는다.
"""
(D/"WORKFLOW-PROGRESS.md").write_text(progress,encoding="utf-8")
print(json.dumps({"status":receipt["status"],"changed":changed,"added":added,"protected":len(protected),"sourceVerification":v.get("status"),"progress":receipt["workflow"]},ensure_ascii=False))

