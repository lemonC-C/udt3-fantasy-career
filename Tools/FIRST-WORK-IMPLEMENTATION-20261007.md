# 첫 방문 → 기본 업무 → 첫 품삯 구현

사용자가 일하기 해금 설계를 승인한 뒤 적용했다. 기존 생활 IMGUI와 계획/자원/XP/Save16 경로를 재사용한다.

## 적용 내용

- 업무: 후람의 `말굽 고치기 보조`. 분리된 차가운 금속의 마모 관찰·정리만 맡는다. 말의 몸, 장착, 생체 처치, 날 연마, 열 공정은 포함하지 않는다.
- 출처: Tools/NpcDialogueSourceRelease_20261003/인물별/09_후람_승인원문.txt의 HURAM-T1, 장면별_연결표.csv의 RESTORED_APPROVED_SOURCE. 문서 안 REVIEW 표제는 복원 원문의 일부이며 연결표의 승인 판정과 구분한다. 결과 두 문장은 승인 원문을 그대로 사용한다. 별도 시작 대화 실행기는 추가하지 않았다.
- Runtime 활동 ID: ACT_WORK_BLACKSMITH_COLD_HORSESHOE_SORT. 원문 HURAM-T1은 결과 선택의 출처 키다. 활동 ID와 혼용하지 않는다.
- PriorSuccessfulVisit 요구 종류를 추가했다. 기존 RoutineDialogue.Completed에서 정확한 방문 Activity ID·NPC 소유자·이전 반달의 완료 기록을 읽는다. 실제 첫 방문 대화를 끝까지 진행한 기록이 근거다. 선택·예약·부재·다른 NPC·첫 촌장 온보딩은 해금 근거가 아니다.
- 같은 반달은 계속 잠긴다. 다음 반달부터 해당 카드가 열리고 WORK 상위 버튼도 활성화된다. 기존 확정 계획 편집 규칙을 변경하지 않는다.
- 시작0G, 기본 상태의 첫 품삯14G, 재주XP10, 기력23, 피로+8. 품삯은 기존 ResourcePolicy의 NPC·연차·능력 효율 정책을 사용한다. 반복 업무에 별도 감쇠를 추가하지 않았다.
- Familiarity는 카드의 familiarityGain=2 테스트 설정을 실제 관계 상태에 기록한다. 2를 새로운 전역 LOCK값으로 주장하지 않는다. Trust·Stage·Job·Style·아이템을 자동 지급하지 않는다. 결과 화면의 익숙함 표시와 관계 기록을 함께 적용한다.
- 성공한 슬롯 정산에만 관계 변화를 적용하며 기존 XP/자원 영수증과 같은 저장 체크포인트에서 기록한다. 복원/결과 화면 재표시는 지급 경로가 아니다.
- 후람 업무 결과 화면도 기존 NPC 미디어 카탈로그의 후람 BGM/배경 소유자를 사용한다. 미디어 파일을 새로 생성하거나 배정하지 않았다.
- 새 회차 필드나 저장 버전은 추가하지 않았다. 기존 저장의 실제 방문 완료 기록은 사용할 수 있으며, 미상 과거 방문을 소급 생성하지 않는다.

## Unity에서 직접 테스트

1. Assets/_UDT3/Scenes/GameFlow/00_Boot.unity를 열고 Play한다.
2. 새 게임 → 이름·생일 → 프롤로그 테스트 화면의 생활 시작 → 첫 촌장 대화를 완료한다.
3. 첫 반달: 후람 방문 + 무료 수련/집휴식으로 4칸을 채우고 확정한다. 후람의 일반 첫 방문 대화를 끝까지 진행한다.
4. 남은 활동을 마치고 다음 반달로 이동한다. 일하기 → 말굽 고치기 보조를 선택한다.
5. 업무 완료 후 Gold·재주 성장·기력·피로·익숙함을 확인한다. 타이틀로 돌아가 이어하기로 동일 상태를 확인한다.

편집: Assets/_UDT3/Data/System/ActivityPlanCatalog.asset의 새 카드에서 설명·결과·XP·Familiarity 테스트 값을 확인한다. 품삯/기력/피로는 LifeResources_Prototype.asset의 WORK/NPC_BLACKSMITH 및 해당 활동 binding을 확인한다. 테스트 전 편집하고 Play에서 검증한다.

## 검증 결과

- FirstWorkPlayAudit: 격리 Unity 실제 Play 3경우 PASS. 정상 방문 후 다음 반달 해금, 부재/다른 NPC 미해금, 첫14G/반복28G, XP10×2, 기력77/54, 피로8/16, Familiarity2/4, Trust/Stage/Job 미지급, 각 지급 뒤 디스크 복원, 중복 호출 거절 확인.
- first-work-validation.json의 checks는 프레임별 잠금 검사도 포함한 실행 횟수이며 독립 시나리오 수가 아니다.
- ChiefOnboardingPlayAudit 회귀: 실제 Play 9경로·644검사 PASS. 촌장 이후에도 일반 방문 전 WORK 잠금 유지.
- first-work-result.png에서 실제14G·기력77·피로8·재주10→11·익숙함+2 표시를 직접 확인했다.
- 검사 로그: first-work-play.log / chief-after-work.log. 전용 검증기는 disposable QA 프로젝트에서만 실행 가능하며 사용자의 본편 저장을 대상으로 실행하지 않는다.

## 남은 범위

다른 NPC의 업무 카드, 후람 숙련 업무, 자연 관계 Stage 승급 및 전체 경제 밸런스는 이번 구현에 포함하지 않는다. 원래 프롤로그는 여전히 테스트 완료 화면이며 본편 프롤로그 전문 구현을 의미하지 않는다. 현재 결과 화면의 이미지는 기존 테스트 대체 이미지이며 신규 Sprite 미디어를 제작한 것이 아니다.
