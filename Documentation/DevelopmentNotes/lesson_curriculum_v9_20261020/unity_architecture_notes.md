# Unity 구조 학습 감사 · 2026-10-20

실제 프로젝트는 `D:/unity/project/UDT3/UDT3`이고 기획·계산 작업장은 `N:/개인/0게임개발/UDT3`이다. 이 문서는 현재 소스와 직렬화 에셋을 읽은 결과다. Unity, Editor 메뉴, 배치 테스트를 실행하지 않았고 생산 파일·사용자 저장·Git 상태를 변경하지 않았다. 주 경로와 주요 시스템을 우선 확인했으며 모든 분기의 새 실행 검증은 아니다. 상세 근거와 메서드 진입점은 같은 폴더 `unity_architecture_audit.json`에 있다.

## 실제 진입과 상태 소유권

`ProjectSettings/EditorBuildSettings.asset:8`의 빌드 첫 씬은 `Assets/_UDT3/Scenes/GameFlow/00_Boot.unity`다. 메인 5개와 표시 9개, 총 14개가 활성 등록됐다. `Assets/Scenes/Bootstrap.unity`는 현 목록에 없다. `enabled:0`으로 등록된 항목이 있는 것은 아니다. Editor에서는 `CurrentScenePlayPolicy`에 따라 열어 둔 GameFlow 씬에서 Play할 수 있으므로 빌드 시작 경로와 구분한다.

```mermaid
flowchart TD
  Boot[00_Boot] --> Title[01_Title]
  Title --> Character[02_CharacterCreation]
  Character --> Prologue[03_Prologue]
  Prologue --> Life[04_InGame]
  Title -->|이어하기| Life
  Life --> Owner[HalfMonthPlanPlayTest · 공유 RunState]
  Owner --> Plan[HalfMonthXpProgression / PlanXpSettlement]
  Owner --> Core[LifeCorePlayTest / CoreEventRunner]
  Owner --> Combat[DemoCombatFlow / MemoryCombatSession]
  Life --> Host[InGameSceneHost · 9개 표시 씬 Additive]
  Host --> Canvas[Home / Visit / Results / Core / Combat 등]
```

`FlowSceneController.ScenePath:13`, `Start:122`, `Navigate:187`, `LoadFlowScene:222`가 메인 씬 Single 이동을 맡는다. `InGameSceneHost.Prepare:17`은 04_InGame을 상태 소유자로 유지하고 9개 화면을 Additive 등록한다. 표시 씬은 별도 RunState를 만들지 않는다. 탐방/의뢰 씬 파일이 있다는 사실만으로 해당 생활 기능이 완성됐다고 볼 수 없다.

`FlowSession.Get:55`는 이름·생일·새 게임 플래그·BGM 등을 넘기는 지속 세션이다. 실제 생활 상태는 `Debug/HalfMonthPlanPlayTest`에 있다. **Debug/PlayTest라는 폴더·클래스 이름이 현재 제품 연결 여부를 뜻하지 않는다.** 현 씬이 이 코드를 실제 주 호스트로 쓴다.

## 현 씬의 실제 설정

| 항목 | 현재 직렬화 값 | 근거 |
|---|---|---|
| 생활 카탈로그 | ActivityPlanCatalog.asset | 04_InGame.unity:6979 |
| 저장 사용 | true | 04_InGame.unity:6981 |
| 자동 저장 이름 | game_flow_prototype_slot0.json | 04_InGame.unity:6982 |
| 시작 금화 | **0G** | 04_InGame.unity:6983 |
| 자원 정책 | LifeResources_Prototype.asset | 04_InGame.unity:6987 |
| 코어 목록/일정 | Full18 / Full18 | 04_InGame.unity:7007 |

`HalfMonthPlanPlayTest.cs:21`의 클래스 기본 시작 금화는 60이지만 주 씬은 0으로 덮어쓴다. 달력은 1225년 3월부터 5년, 반월 4활동으로 120반월·480기회다. Full18 데이터 연결과 5년 신규 게임 완주는 별개다. `LifeSceneView.OpenLife:19`는 `DemoCombatFlow`를 붙이며, C01 복귀 후 첫 전투를 거쳐 7턴이면 데모 종료 화면으로 가는 연결이 남아 있다(`DemoCombatFlow.CreateBattle:126`, `FinishBattle:144`).

## 생활·수업을 바꿀 때 따라야 하는 경로

`HalfMonthPlanPlayTest.ChooseActivity:239 → ConfirmPlan:296 → HalfMonthXpProgression.TryConfirmPlan:97 → PlanXpSettlement.TryCreate:84 → TryApplySlot:170`이 중심이다. 확정 계획은 XP·자원·친숙도 입력과 영수증을 동결한다. `HalfMonthPlanPlayTest.ApplySlotXp:488`에서 적용하고 결과 확인 후 다음 슬롯/반월/코어로 간다. 저장은 `SaveLifeProgress:177`, 복원은 `InitializeSafely:128`과 `PlanXpSettlement.TryRestore:273`이 검증한다.

현 41카드는 일8/개인수련7/집휴식1/방문13/배우기12다. 탐방·의뢰·친구휴식은 Mode가 있지만 카드가 없다. 현재 일 primary10, 수련4+2+2, 배우기 primary20이며 배우기 비용은 60G/행동력24/피로+6이다. 배우기 12개 중 체력 강사의 체력 수업만 무조건 가능하고 나머지 11개는 Stage2 이상과 유효 Trust를 요구한다. `ActivityAccessEvaluator.IsAvailable:9`, `HasValidTrustEvidence:39`가 판정한다. 현재 수업 별 등급/수강 횟수 선수 조건은 없다. 일/수련/배우기에 통솔 공급 카드도 없다.

`StatGrowthCalculator.NextXp:16`은 현재 `8+(value-10)/2`이며 10→100에 총2700XP다. v8의 총1305XP·수련16·일14·수업40·친구8·탐방24는 **기획·Python 검산안**이다. 생산 Unity에 적용됐다는 뜻이 아니다. 수업 개편은 카드/접근 조건/수강 증거/확정 정산/저장 복원을 함께 설계해야 한다. 이미 확정·지급된 XP를 새 공식으로 다시 지급하면 안 된다.

## 코어·대화의 효과 경계

`LifeCorePlayTest.CreateVisit:179`가 생활의 동일 RunState와 소유 저장 콜백을 `CoreEventRunner`에 준다. `WriteOwnedCheckpoint:313`은 동일 참조를 검증한다. `LifeCoreVisit.CanReturn:27`은 계획·날짜·플레이어가 그대로이며 사건 COMPLETE와 기억 확정까지 되어야 복귀를 허용한다.

C01 신규 진입은 `C01ContentVersionResolver.ForNewEntry:11`의 sequential v3, 기존 저장은 `ForSavedState:17`이 기존 영수증/노드에 맞춘다. 현재 수행 검증은 AXIS_JP/METHOD_J·P 중심이며 최신 FirstCanon 분기별 JP/SN/JP/TF 계약과 다르다. 최신 원고 반영은 문구 교체만으로 끝나지 않고 책임/성향/수행 영수증과 저장 호환성을 같이 봐야 한다.

`ResultOperationResolver`의 실제 구현은 AddJobSelection/AddStyleObservation/SetMemoryTag/SetNpcMemoryTag 네 종류다. Trust/보상 이름이 상수에 있다는 사실만으로 지급이 구현된 것은 아니다. `RoutineDialogueSession.TryComplete:137`은 실제 종료 선택과 출처를 검증해 상호작용·친숙도·완료 태그를 1회 반영한다. Trust/Stage/직업/성향을 자동 승급하지 않는다. 현재 Stage 쓰기는 `NPCRelationState.SetStageForDebug:183`만 확인됐고 정상 생활 자동 승급 공급은 확인되지 않았다.

`DialogueSequenceManuscript.Find:14`는 키와 원문이 맞을 때 표시 원고를 덮는다. `DialogueGraphPlayback`은 리허설이다. 일상 대화 자동 선택은 확정된 문맥을 입력으로 쓰며 미열람/오래된 기록/stableID 순이다. 표시 계층이 새 세계 사실이나 보상을 만들지는 않는다.

## 저장·기억·전투

현 `RunState.CurrentSaveVersion`은 20(`State/RunState.cs:11`)이다. 자동 저장 경로는 `Application.persistentDataPath/UDT3_DebugSave/game_flow_prototype_slot0.json`이며 수동 슬롯은 5개다. `RunStateFileStore.TrySave:37`은 검증 후 tmp→File.Replace를 사용하고, 버전 상승 전 원본은 `PreservePreviousSaveFormat:285`의 LegacySnapshots로 보존한다. 성공 후 .bak를 지우므로 영구 순환 백업은 아니다. `FlowSaveSlots.Restore:21`은 자동 슬롯을 쓰는 동작이고 새 게임도 기존 자동 저장을 .previous로 옮길 수 있어 이번 감사에서 호출하지 않았다.

전투 순수 계산은 `Runtime/MemoryCombatSession.cs`다. 원9스탯→3축은 `CombatStatConverter.TryCapture:20`, 각 축 `floor((세 스탯 합+15)/30)`, 최대 여유 M은 9스탯 평균 내림이다. `CombatRunSnapshotBuilder.TryCapture:39`가 스탯/기억 imprint/적 정의를 동결한다. 현재 OrdinaryCombatBlueprint는 하나의 composure를 P0와 V0=composure+k에 같이 쓴다. 탐방 기획의 현재 여유 P0와 최대 M 기반 V0=M+k를 분리하려면 명시적 생활 어댑터가 필요하다.

기억 보유와 등록은 별도다. `Runtime/RunMemoryCollection.TryToggle:45`는 최대8장 등록을 처리한다. 실제 Resources/MemoryCards의 귀환의 날은 222이며, 13NPC 친밀도100 5점 카드 자동 지급은 기획이다. 신규 지급은 중복 없는 보유 추가/saved imprint/등록 슬롯을 각각 처리해야 한다. 전투 저장 replay는 현재 규칙을 다시 적용하므로 전투 규칙 개편의 버전 호환도 별도로 검토해야 한다.

## 저작·검사 도구와 인계문서 신뢰 범위

게임 C#은 393개(Core32/Debug42/Editor177/Rework10/Runtime48/State25/UI59)다. 생활 호스트는 25개 partial·5802행, 전투 UI는 8개 partial이다. Editor 중 Audit 이름은 96개지만 `_UDT3` 안 asmdef와 `[Test]/[UnityTest]` 파일은 0이다. Test Framework 패키지 설치와 자동 회귀 테스트 존재는 다르다. 현재 검증 중심은 Editor 메뉴/배치/Tools 보고서다.

`DialogueBookEditor:10`, `DialogueManuscriptEditor:86`, `UdtTestWorkbench:69`가 주요 저작/검사 메뉴다. 원고 저장은 디스크 baseline/충돌 검사를 한다. `CoreProductionImport.BuildLatestAssetsAndPlayScene:39`는 후보를 재생성하고, `PromoteLatestCatalogAndSceneReferences:63`는 실제 참조를 바꾼다. 읽기 전용 메뉴가 아니다. 재생성은 일부 표시 설정만 보존하므로 최신 수작업 원고 전체 보존을 보장하지 않는다. 반면 C01SequentialContentBuilder의 ImportMissingAssetOnly는 기존 에셋을 거부하므로 모든 빌더가 덮어쓴다는 주장도 부정확하다.

`StableIdRegistryAudit:35`에는 Core2/semantic8/Save17 같은 구 기대값이 남아 있다. Tools/SYSTEM-FIRST-HANDOFF.md, LIFE-CORE-01-HANDOFF.md, W5W6Production_20261007/C18/CURRENT-RUNTIME-HANDOFF.md, WorkflowPlanning_20261006/notion-after/handoff.json은 유용한 역사 자료지만 Save3/11/14/16과 당시 기능 범위가 섞여 있다. CURRENT라는 이름이나 당시 PASS를 현재 Save20 전체의 새 실행 증거로 쓰지 않는다.

## 제작 보존 상태

읽기 전용 `git status --short`와 `git log -1`만 확인했다. HEAD는 `64fe24b`, 2026-09-14 초기 체크인이다. 기존 5개 tracked 수정과 SceneSwitcherPro/Bootstrap/Build Profiles/_Recovery/**Assets/_UDT3 전체/Tools 전체**의 untracked 상태가 있다. 이번 감사는 그대로 보존했다. 게임 본체가 아직 Git 이력에 들어 있지 않아 초기 체크인만으로 현재 제작물을 복구할 수 없는 상태다. 변경·정리·리셋을 먼저 하면 안 된다.
