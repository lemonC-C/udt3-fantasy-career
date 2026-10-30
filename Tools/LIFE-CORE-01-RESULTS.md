# LIFE-CORE-01 — 생활에서 기존 사건으로 진입·복귀 검증 결과

2026-09-19. Unity 6.6 / 6000.6.0f1. **PASS**.
Owner가 PLAN-02 날짜 진행을 확인한 뒤 요청한 다음 한 기능이다.
**XP 처리 완료 → 기존 C01 수동 진입 → 실제 사건 완료 → 같은 생활 계획 복귀**를 연결했다.

후속 Owner 플레이 확인 완료: 생활↔C01 복귀 정상. 재주28 Deep은 자동 검증 통과·직접 플레이 미확인으로 구분한다.
사용자 로그의 B 체력28→Basic 결과는 CURRENT의 B No Deep 규칙과 일치한다.

## 실제 동작

- 기존 **UDT3 > Play Tests > 반달 활동 계획 테스트 실행** 메뉴를 사용한다.
- 현재 계획의 XP 처리를 모두 마치면 **기존 사건 연결 테스트 (수동)**가 나타난다.
- Catalog가 사용하는 기존 C01 데이터와 Runner/UI를 재사용한다. 신규 대사나 콘텐츠 Stable ID는 추가하지 않았다.
- 생활에서 기른 동일한 PlayerState로 사건을 진행한다. 사건 중 생활 조작·날짜 이동·초기화를 막는다.
- 완료 노드·사건 완료 Flag·EventMemory가 모두 있어야 **생활로 돌아가기**를 허용한다.
- 복귀 시 같은 계획·날짜·성장·XP 처리 기록을 유지한다. 사건 기억·직업 근거·방식 기록도 이 Play에서 보존한다.
- 같은 사건을 반복 진입하거나 완료·복귀를 중복 처리하지 않는다. 다음 반달의 빈 계획으로 이어 육성할 수 있다.
- C01의 실제 날짜 배치는 아직 연결하지 않았다. 버튼은 수동 연결 테스트임을 화면에 표시한다.

## 검사 결과

| 검사 | 결과 |
| --- | --- |
| 빈 계획·확정만 완료·부분 XP·이전 계획으로 진입 | 거부, 생활 상태 불변 |
| 현재 계획4칸 XP 처리 후 진입 | 같은 Player 참조와 계획·날짜·영수증 유지 |
| 첫 수련 계획 → 사건 → 두 번째 수련 계획 | 체력13/잔여7로 진입·복귀, 다음 반달16/잔여10 |
| 성장과 기존 Gate 연결 | 수련 두 계획으로 체력16 도달 후 실제 C01 B Basic Gate 통과 |
| C01 메모리 실행 | 기존7 Result Route 실제 완료 |
| 책임·방식·완료 기록 | EventMemory/JobEvidence/Style 각각1회, C02 미완료 유지 |
| 완료 노드만 이동 또는 완료 Flag/Memory 누락 | 복귀 거부 |
| 사건 중 생활 조작 | 선택·편집·초기화·XP·다음 반달 차단 |
| 진입·복귀 반복, 복귀 대상 계획/날짜/Player 변경 | 거부 |
| 메모리 Runner boot/reset/다른 사건 handoff | 디스크 fallback 및 세션 교체 차단 |
| 기존 디스크 Save 존재 | 별도 Save fixture를 둔 상태에서도 메모리 세션 유지 |
| 실제 Plan/Core Play | 진입·대사 이동·책임/Style 선택·완료·복귀·재진입 초기화 PASS |
| 기존 성장·정산·달력 | 성장식, exactly once 슬롯 처리,120반달·480슬롯, 마지막 날짜 가드 PASS |
| 기존 디스크 Core 회귀 | C01 7 Route·C02 책임4 Branch·중복 방지·Save/Resume PASS |
| 독립 달력·Bootstrap | 달력 Play2회·Bootstrap Play1회, UI 중복 없음 PASS |

7개 경로는 메모리 실행 감사에서 확인했고, 화면 감사에서는 한 경로를 실제 Play/OnGUI와 함께 진행했다.
화면 감사는 공개 조작 API를 호출하며 Repaint와 상태를 확인한다. 모든 버튼을 마우스로 누르는 자동화라는 의미는 아니다.
Owner는 연결 흐름과 체감 조작만 플레이로 확인하면 된다.

## 증거와 첫 검사 수정

격리 제품 이름의 복제 프로젝트에서 검증했다. 성공 증거:

`D:/CodexData/temp/UDT3-Life-Core-01/attempt-02/`

- `foundation.log`: `LIFE CORE VISIT AUDIT PASS`, `C01MemoryRoutes:7/7`, `LIFE CORE FOUNDATION AUDIT PASS`와 기존 전체 감사 PASS.
- `plan-play.log`: `LIFE CORE PLAY VISIT PASS`, `LifeCoreVisit:PASS`, `CoreRunner/UI:HOSTED_MEMORY_ONLY`, `Errors:0`.
- `calendar-play.log`: `LIFE CALENDAR PLAY MODE AUDIT PASS`, `BOOTSTRAP CORE UI PLAY PASS`.
- 세 프로세스 Exit0. 성공 시도 로그의 C# 오류0·C# 경고0·감사 실패0·Exception0.
- `plan-screenshots/`: 계획·XP·달력·Core 진입·책임 선택·완료·생활 복귀의 실제1100×799 PNG13장.
- XP 완료/진입 버튼, Core 시작/책임/완료 화면, 생활 복귀 화면5장을 시각 확인했다. 글자·선택·복귀 버튼과 날짜/성장/기록 표시를 확인했다.

첫 `attempt-01`은 foundation PASS 뒤 화면 감사의 오브젝트 검색에서 실패해 다음 검사를 중단했다.
검사용 `FindObjectsByType`가 `HideFlags.DontSave`인 메모리 Core 오브젝트를 제외한 것이 원인이었다.
Unity의 해당 검색 API는 DontSave 오브젝트를 제외한다. [Unity 공식 문서](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Object.FindObjectsByType.html)
감사만 `Resources.FindObjectsOfTypeAll`과 현재 씬 필터로 수정했다. 기대 개수·명시적 UI binding·메모리 모드 검증은 유지했다.
`attempt-02`에서 foundation부터 세 검사를 모두 다시 실행해 통과했다. 첫 실패 로그도 보존했다.

## 제작 파일·Save 보존

`D:/CodexData/temp/UDT3-Life-Core-01/protection-check.json`:

- 기준 Assets/Packages/ProjectSettings290개 중 의도한 기존6개 변경, 신규 C#3개와 meta3개 추가. 현재296개, 삭제0.
- 기존 변경: Plan 테스트 씬·UI·화면 감사, CoreEventRunner, RunState 초기화 overload, Core 최소 UI.
- 신규: LifeCoreVisit, LifeCorePlayTest, LifeCoreVisitAudit.
- 실제 프로젝트와 검사 복제본의 Scripts202개(meta 포함) SHA-256 전부 일치.
- 기존 콘텐츠 데이터·Bootstrap·Packages·ProjectSettings는 기준과 동일. Notion은 읽기만 했다.
- 제작 Save 본문 SHA-256은 `296E8667020DEC86B6E0FCCCDC722CE4D2607E767EB472702718A2E1F8B00A8E`로 불변. tmp/bak은 계속 없음.

별도 문서와 실행 스크립트는 이번 범위·검증 방법에 맞게 갱신했다.
기존 Git 미추적/수정 파일이 다수 있어 HEAD diff 대신 작업 시작 시 파일별 해시와 비교했다.

## 남은 범위

이 연결은 **메모리 테스트**다. 기존 제작 Core의 디스크 동작을 그대로 유지하면서 이번 생활 Runner만 메모리 모드로 실행한다.
생활 계획·실행 위치·사건 복귀 위치의 디스크 저장과 중간 재개는 후속 작업이며 Play 종료 후 이번 테스트 상태는 사라진다.
RunState 저장 필드는 추가하지 않아 **SaveVersion3**을 유지한다.
비용·피로·기력·회복·자동 사건 일정·신규 분기/대사는 연결하지 않았다.
능력100 초과 XP는 미승인 정책으로 계속 사전 차단한다. 최종 달력 완료 상태에서는 수동 사건 진입도 차단한다.

재현:

```powershell
& 'D:/unity/project/UDT3/UDT3/Tools/Run-PlanPlayTestAudit.ps1' `
  -IncludeLifeCoreAudit `
  -IsolatedProject 'D:/CodexData/temp/UDT3-C02-03/Project' `
  -EvidenceDirectory '<기존 로그가 없는 새 절대 경로>'
```

Owner 플레이 순서: [PLAN-01-PLAYTEST.md](PLAN-01-PLAYTEST.md).
구현 계약: [LIFE-CORE-01-HANDOFF.md](LIFE-CORE-01-HANDOFF.md).
