# 엔딩 단계 시계 수정 — 독립 소스 검토

2026-10-21. 생산 소스와 보존한 수정 전 원문만 읽었다. 생산/clone 편집, Editor 조작, UI 명령, 저장 파일 접근은 하지 않았다. 아래는 실행 PASS가 아닌 제어 흐름 검토다.

**판정: 원인과 수정 위치가 일치하며, 추가 차단 결함은 발견하지 못했다. 실제 시간·화면·저장 검수는 별도다.**

- 수정 전 SHA256: `9a772e2eb2e6b644fbfd74458274902910c1afe859ca348bb0dcd6327ea24c2a`
- 수정 후 SHA256: `4e4625180e03c502275a20ce713ed96c0bca25729b8c5b1e1ff134b1d870634c`
- 비교 대상: `before/ending_clock/DemoCombatFlow.cs.txt` ↔ `D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/UI/DemoCombatFlow.cs`
- 내용 차이: Update의 안내 자동 진행 뒤에 주석2줄과 단계/페이지 동기화 여부를 검사하는 return1줄만 추가됐다. 원고·시간 데이터·전투 규칙·저장 구조는 바뀌지 않았다.

## 원인

Update 시작 부분은 당시 phase에 맞춰 `lastPhase/lastPage/phaseStarted`를 동기화한다. 그 뒤 같은 프레임의 `released → ContinuePresentation`이 EndingNarration을 EndingThanks로 바꿀 수 있다. 기존 코드는 곧바로 Thanks의 elapsed를 이전 나레이션 phaseStarted로 계산했다. 나레이션을30초 읽었으면 Thanks도 이미30초 지난 것처럼 처리해5초 유지+1초 퇴장 조건을 즉시 충족했다. A의 오래 기다린 나레이션 뒤 즉시 Play 종료 관측과 논리적으로 일치한다. 이 문서가 해당 실제 입력을 재현한 것은 아니다.

추가 가드는 단계나 회복 페이지가 바뀌었으면 현재 Update를 끝낸다. 다음 Update의 기존 진입 블록이 새 phaseStarted를 설정하므로, Thanks 시계는 이전 나레이션 체류 시간과 분리된다. 한 프레임 늦게 진입을 확정하는 방식이며, 나레이션을 읽는 시간을 재거나 강제로 단축하지 않는다.

## 경계 검토

| 경계 | 수정 후 흐름 / 판정 |
|---|---|
| 나레이션 다음 입력 성공 | phase변경을 가드가 감지해 같은 프레임 Thanks 타이머를 실행하지 않는다. 다음 Update에 새 시계 시작. |
| 입력 거절·문자 공개 미완료·0.3초 입력대기 | phase/page/startedPhase가 바뀌지 않으므로 가드는 시간을 불필요하게 초기화하지 않는다. |
| phase변경 후 저장 실패 | 메모리에서 phase가 변해도 가드가 반환한다. 다음 Update는 기존 IsSaveBlocked에서 멈추며 Quit도 같은 saveBlocked 조건으로 금지된다. 저장 재시도가 성공한 뒤 새 phase에 진입하여 시계를 시작한다. 실패한 동작을 반복 적용하는 새 코드가 없다. |
| 전투 입장 문구 완료 | 기존 코드가 entryNarrationPending=false, startedPhase=false로 둔다. 가드가 이를 감지하고 다음 Update의 기존 진입/전투 생성·재연결 경로로 넘긴다. 새 중복 생성 호출은 없다. |
| 후퇴·기절 안내의 클릭 또는5초 자동 진행 | 다음 phase로 바뀌면 가드가 반환한다. AdvanceCalendar는 다음 Update의 기존 전용 분기가 처리한다. 클릭과 자동 진행으로 회복 대사를 같은 프레임 두 번 넘기지 않는다. |
| 회복 페이지 진행 | lastPage와 새 RecoveryPage 차이를 감지해 다음 Update에서 noticeReady/revealTime을 갱신한다. page만 바뀔 때 phaseStarted를 재설정하지 않는 기존 정책은 유지된다. 최종 페이지는 기존 친밀1회 기록→AdvanceCalendar로 간다. |
| Thanks에서 클릭 | ContinuePresentation은 Thanks를 수동으로 넘기는 분기가 없어 기존5초 유지 시간을 건너뛰지 않는다. |
| Thanks 자체의5초+1초 완료 | 추가 가드 이후의 기존 타이머가 실행된다. Completed 저장 실패 시 saveBlocked로 종료 금지, 저장 성공 시 기존 QuitRequested/종료가 유지된다. 새 코드가 보상·phase를 추가 변경하지 않는다. |

Draw의 시각 효과와 실제 BGM 퇴장 길이는 이 소스 검토만으로 검증했다고 주장하지 않는다. Update 가드는 새 phase의 시간 처리를 다음 프레임으로 미룬다. 실제 프레임 측정은 새 phase에 진입한 뒤 감사 문구의 유지 구간을 기준으로 해야 한다.

## 남은 실제 검수

1. 보존한 정상 B 회차에서 실제 DEEP 이후 전투/엔딩으로 진행한다. 능력·태그·원고·기세를 수정하지 않는다.
2. EndingNarration에서8초 이상 기다린 후 실제 다음 입력을 한다.
3. 감사 문구가 바로 사라지지 않고 새 시계로5초 유지되고, 그 뒤1초 퇴장한 후 Completed 저장·종료되는지 확인한다. 가능하면 frame/UTC/phase와 문구·fade 관측을 함께 남긴다.
4. 저장 실패·회복페이지·입장 문구를 실제 실행했다는 주장은 별도의 격리 검수 증거가 있을 때만 한다. 이 문서의 표는 해당 경계의 소스상 부작용 검토다.

등록된 다른 생산 파일이나 기존 기대값, QA 증거에는 변경을 가하지 않았다.
