# C01/C02 Canon 연결 준비 — 출처 회수·checked staging / 2026-10-06

작성 상태: **CURRENT 실행 근거 / 검증 도구 PASS · 현행 Data BLOCKED · target 준비 BLOCKED**. 기존 설계를 다시 시작한 것이 아니라 W1 미검증 참조의 근거를 회수하고 최신 정본 연결표와 Editor 검증 장치를 준비했다. 아직 Core Asset·공통 Runtime·Save 구조를 바꾸거나 Production Import를 수행하지 않았다.

## 1. 완료한 범위

- W1 미검증95개 exact ID/219참조를 LOCKED 원문·승인 기록·첨부 채팅과 대조했다.
- 86개 ID/195참조의 기존 승인 근거를 회수했다. 대장 미등록13개는 모두 C01 LOCKED Sample에 exact 문자열이 있었다.
- 이전1,251개 대장은 그대로 보존하고 파생 대장1,325개를 별도 파일에 만들었다. 새 게임 ID를 생성한 것이 아니다. 기존 문자열74개를 추가 기록하고 관찰 상태12개는 회수한 과거 승인으로 분류했다.
- 최신 C01/C02 책임8개·Method16개·Basic3개·Deep2개의 원문과 exact 연결 상태를 셀별로 구분했다. 원문·예외·후보·저장 시대를 함께 보존했다.
- 외부 준비 manifest를 검사하는 generic Editor checker와 격리 audit를 추가했다. 기존 Builder·SaveAssets·Catalog/Bootstrap 연결을 호출하지 않는다.
- 실제 target graph는 아직 미확정이라 빈 그래프로 남기고 blocker를 명시했다. 옛 current graph를 새 정본 graph로 복제해 통과시키지 않았다.

## 2. 최종 검증 결과

기준 실행은 `Tools/CoreCanonStaging_20261006/audit-01`이다.

| 항목 | 실제 결과 |
| --- | --- |
| Unity / 격리 실행 | 6000.6.0f1 / batchmode·nographics·quit |
| 프로세스 종료 / 컴파일 오류 / 경고 | 0 / 0 / 0 |
| 기존 Registry 자체 검사 | 85 PASS |
| 새 staging 자체 검사 | 200 PASS |
| 현행 Core Catalog | C01 + C02, scope 보존 |
| current 참조 | 667, 데이터는 동일 |
| 기존 W1 ERROR / GAP | 33 / 206 참조 |
| 이번 출처 회수 후 ERROR / GAP | 20 / 24 참조 |
| 남은 출처 미회수 ID | 9개 |
| 실제 target 준비의 ERROR / GAP | 50 / 122 위치 진단 |
| target stagingAccepted / liveImportAccepted | false / false |
| 직접 준비 입력 SHA 검사 | 21파일 실행 전후 일치 |
| 보호 source manifest | 1,021파일 실행 전후 일치 |
| Owner 저장 fingerprint | 실행 전후 UNCHANGED |
| SaveVersion | 14 유지 |
| 회수 원문·본문·캐시·최종 선택 TXT SHA | 25검사 PASS |
| 기존 W1 출처 검증 | 14검사 PASS, 과거 자료 보존 |

**숫자가 줄어든 이유는 출처 대장의 보완이다.** 실제 C01/C02 데이터를 수정해 문제를 고친 것이 아니다. ERROR20은 폐기 참조·C02 빈 Style graph·책임/축 의미 차이가 그대로 남았다는 뜻이다. GAP24는 미회수9개 ID의 여러 위치 참조다. 50/122는 의도적으로 불완전한 target 준비를 차단한 위치별 진단이며 새로운 개별 Canon 공백172개가 생긴 것이 아니다.

검증기 자체 PASS는 실제 target 콘텐츠 수용·Runtime receipt exactly-once·Save 호환·Core 완주 PASS가 아니다. synthetic 기술 Fixture만 완전한 그래프를 가진다. actual manifest의 독립 승인 binding oracle는 빈 상태이므로 미완성 자료가 승인됐다고 읽지 않는다.

## 3. Source Gap을 닫으며 유지한 경계

C01 과거 A=장인 J/P·B=수호자 S/N의 정확 문자열 승인은 회수했다. 최신 장인 S/N·수호자 J/P의 실행 연결이 승인된 것으로 바꾸지 않았다. 최신 TXT의 표시 순번1/2로 A/B Stable 슬롯을 교환하지 않는다.

C02 v2 LOCKED에서는 A~D 슬롯과 Choice를 유지하고 contentVersion2로 새 의미를 구분하며 과거 기록 소급 해석을 금지한다. 지도자·전령의 새 Job Operations는 이미 승인돼 있었다. 로컬 v1(B수호자/D발명가/Style빈 상태), 이전 v2(B지도자EI/C상인JP), 최신 Phase7(B지도자TF/C상인EI)을 구분했다.

Method 실행 원고는 상위06-7의 명시 Owner LOCK을 확인했다. 하위 Y1A의 REVIEW 잔존 문구만 보고 전체 대사가 미승인이라고 결론 내리지 않았다. 승인 원고의 전문과 링크를 연결표에 보존했으며, 원문 승인과 exact Runtime binding 승인은 여전히 별개다.

## 4. 독립 코드 검토에서 보완한 것

1. **의미 자기 선언 차단:** source SHA+APPROVED 라벨만으로 통과하지 않는다. 별도 독립 승인 record binding SHA를 요구하고 승인 당시 record와 Event·Choice·Axis·Side·payload·locator가 달라지면 오류로 막는다. 원문 문장의 의미를 자동으로 해석하는 도구라고 주장하지 않는다.
2. **책임 전체 범위:** 표준 Core의 정확 책임4개와 서로 다른 승인 Branch4개를 검사한다. 일부2개만 남긴 그래프가 통과하지 않는다.
3. **정상 Completion:** BASE/NONE의 빈 StatVariant와 현행 RES_* ResultState를 variant에도 사용하는 정상 형태를 수용한다.
4. **Basic→Deep:** 같은 Stat의 실제 Basic action 경로 후에만 Deep로 갈 수 있다. Basic locked 경로·Action 생략·다른 Stat Deep를 차단한다.
5. **전역 보호:** 빈 graph·missing target·cycle·unreachable·잘못된 kind·미승인/REVIEW/Tombstone·증거 개수/payload/시점·중복 Style consumer를 검사한다.

표준 진단 Core의 정적 준비 검사이며 C19/C20 특수 형식의 수용 검사는 후속 범위다. positive 기술 Fixture 결과도 `DECLARED_PROOF_STRUCTURAL_PASS`로 한정하고 live Import=false를 유지한다.

## 5. 남은 Canon Handoff Gap

Owner 검토 전문은 `OWNER-HANDOFF-GAPS.md`와 이 문서 하위에 보존한다.

- C01 장인/수호자 최신 Style Set·Choice·Operation의 정확 ID와 Action 연결.
- 기존 C01 Choice/Operation8개 및 Basic Gate Node1개, 합9개의 정확 채택 근거. 실제 기존 문자열을 보존하고 새 ID 후보처럼 이름을 다시 만들지 않았다.
- C02 B T/F·C E/I의 REVIEW exact10개 및 새 Method Action의 정확 연결. 나머지 REVIEW3개(Alchemist/C20)는 이번 C01/C02 후보 채택 범위에 포함하지 않는다.
- 기존 Save14의 local C01 A/B·C02 v1 B/D 의미 호환과 기록/receipt 처리. 내용이 달라진 관찰을 새 관찰로 합성하거나 JOB_INVENTOR를 다른 Job으로 alias하지 않는다.

Optional C02 Branch Memory 후보4개는 제외해도 공통 completion 구현을 막지 않는다. 자동 카드·Trust·보상은 추가하지 않는다. 지워진 제작 흔적은 Visual Seed로 유지한다.

## 6. 파일·재현·다음 작은 구현

Editor 추가:

- `Assets/_UDT3/Scripts/Editor/CoreCanonStagingValidation.cs`
- `Assets/_UDT3/Scripts/Editor/CoreCanonStagingSelfTest.cs`
- `Assets/_UDT3/Scripts/Editor/CoreCanonPreparationAudit.cs`

기존 `StableIdRegistryProjectScan.Scan`은 실제 사용한 ledger/target 파일의 hash를 보고할 수 있도록 입력 경로 인자만 확장했다. 기존 W1 기본 호출과1,251개 원본 대장은 보존했다.

준비 입력·실행:

- `Tools/CoreCanonStaging_20261006/build-preparation.py`
- `source-recovery.json`, `exact-wiring-review.json`, 파생 `canon-source-ledger.json`, `staging-manifest.json`
- `SOURCE-INTEGRITY-VERIFICATION.json`, fresh source/cache와 검토 전문
- `Tools/Run-CoreCanonPreparationAudit.ps1`

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/Run-CoreCanonPreparationAudit.ps1 -EvidenceDirectory D:/unity/project/UDT3/UDT3/Tools/CoreCanonStaging_20261006/audit-02
```

위 audit-02는 다음 재검증을 위한 새 경로 예시다. 실제 완료 근거는 audit-01이며 이전 evidence를 덮어쓰지 않는다. Runner가 원본/격리 경로·회사/제품명·잠금·복사 일치·Owner 저장·source 전후를 검사한다.

다음 가장 작은 구현은 정확 최신 연결의 정본 공백을 닫은 뒤 **새 회차 C01 한 기능의 검증용 데이터 수용**이다. 이후14경로·결과7종·원문·동일 Operation 재적용·재개를 검증한다. 기존 저장 호환이 닫히기 전 live Catalog를 교체하지 않는다. 현재 화면 변화가 없으므로 Owner에게 추가 플레이를 요구하지 않는다.

원문 연결표·source 회수·검사 전체 위치·독립 검토·검증 계약은 하위 전문으로 보존한다. 이 보고는 그 전문과 최신 원고를 요약으로 대체하지 않는다.
