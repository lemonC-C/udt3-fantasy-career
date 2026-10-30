# 성장 프로필 v17 실제 Unity 검증

최종 결과: **기능 감사 통과, 제한된 실제 메뉴 화면 검수 완료.** Unity 6000.6.0f1의 별도 복제 프로젝트에서 실행했다. 원본 Unity Editor와 사용자 저장에는 접근하지 않았다.

## 실행과 집계

- 최종 실행 PID: `86000`, 실제 종료 코드: **0**.
- 최종 로그: `validation/logs/unity-profile-ui-fix-final.log`.
- `progression-profile-audit.json`: **34개 집계 항목, 3,262개 assertion, 실패 0**.
- 34개에는 기존 가이오·탐방 감사 18개, 공통 기반 감사 1개 그룹, 기존 탐방 전투 adapter 4개 시나리오를 묶은 1개 그룹이 포함된다. 이를 38개 플레이 시나리오로 더하지 않는다.
- adapter의 상세 결과 `adapter-audit.json`: **4개 시나리오, 11,833개 assertion**. 이 수치는 주 보고서 3,262와 별도 집계다.
- 최초 실행과 UI 수정 전 실행은 별도로 보존했다. 최종 시작 영수증은 PID86000/최종 로그로 정리했으며, 캡처하지 않은 시작 시각은 `null`이다. 이전 PID39040 시작 영수증은 `first_run/execution_start_before_ui_fix.json`에 있다.

## 기능 검사 범위

실제 코드와 실제 활동 에셋을 사용해 다음을 확인했다.

1. Legacy2700/Current1305 성장 곡선의 전체 정수 단계·전후 경계, 기본 API의 Legacy 유지, 실제 Player의 프로필별 성장 계산.
2. Legacy30/잔여17 보존, 신규 회차만 Current를 선택할 수 있는 계약, 진행 후 변경 거절. 직업 선택·스타일 관찰·역사 기록·카운트만 존재하는 상태·해금 목록·누락/중복/알 수 없는 스타일 등 독립 진행 이력 13종에서 전환을 거절하고 원상태를 유지했다.
3. 실제 활동42개 중27개 프로필 매핑: 신규 수련16·일14·기본 수업40. Legacy 보상은 실제 에셋 그대로 유지했다. Current 가이오40을 중복 지급하지 않고, 디도는 Legacy 체력20 / Current 체력28·기민6·관찰6으로 나뉜다.
4. 상한에 닿은 축만 Discard하고 같은 활동의 다른 축 XP는 보존했다. Legacy의 과거 RequireDecision 확정 스냅샷, Legacy의 새 Discard, Current Discard 재개를 각각 검사했다.
5. 부분 탐방 정산과 다음 일하기의 이미 확정된 임금, 수업 학비·XP, 저장 후 재개와 중복 정산 방지.
6. 디도0별·방문 무관 접근, 가이오★1 제한. 실제 배우기 진입 시60G 지급, 안내 읽음, 계획 선택, 실행 완료가 서로 다른 상태임을 검사했다. 사용한60G를 재진입·재개 때 다시 지급하지 않았다.
7. Save22 프로필 필드 누락·중복·미등록 ID·다른 hash, 버전만20/21로 낮춘 위장 저장, malformed JSON, Legacy30/17을 Current로 바꾼 위장 상태, Current100/잔여1을 거절했다.
8. 실제 과거 QA에서 생성한 genuine Save20/21 원문을 사용했다. 신규 Save22의 version 숫자만 바꾼 자료를 정상 이관 fixture로 쓰지 않았다. Save21 읽기에서 원문을 바꾸지 않고, 저장 전 LegacySnapshots에 원문 바이트를 보관했다. 백업 실패·다른 회차/프로필·손상된 기존 파일 덮어쓰기 거절도 확인했다.

## 실제 화면 검수

별도 product의 초기 fixture를 만들고 실제 `04_InGame` 및 분리된 Home 화면을 실행했다. 메뉴 이동은 `EventSystem.RaycastAll + ExecuteEvents`의 실제 포인터 down/up/click을 사용했다. 초기 조건은 Gold200·완료된 가이드 태그를 명시한 검수 fixture이며, 새 게임을 처음부터 자연스럽게 육성한 기록은 아니다.

최종 근거 PNG 6장은 `validation/native_ui/<current 또는 legacy>/screenshots/`에 복사했으며, 같은 이름의 JSON 영수증에 화면의 실제 텍스트·폰트·위치·입력 기록이 있다.

| 항목 | Current | Legacy |
|---|---|---|
| 9능력 초기 잔여 XP | `101_current_nextxp_1280.png`: 0/6 XP | `201_legacy_nextxp_1280.png`: 0/8 XP |
| 맨몸 수련 | `301_current_training16_fixed_1280.png`: 8/4/4 | `302_legacy_training8_fixed_1280.png`: 4/2/2 |
| 디도 입문 수업 | `304_current_dido40_fixed_1280.png`: 28/6/6·60G | `303_legacy_dido20_fixed_1280.png`: 체력20·60G |

검수 중 Current와 Legacy 모두에서 자원/XP 토큰의 마지막 글자가 다음 줄로 감겨 행이 겹치는 기존 표시 문제를 발견했다. root가 공통 토큰만 한 줄 표시와 소폭의 폭 여유로 수정했다. 카드 배치·폰트·에셋은 유지했다. 수정 후 수련과 디도 화면을 다시 렌더링해 직접 확인했으며, 최종 이미지에서 행 겹침이나 글자 잘림은 보이지 않았다. Current·Legacy 수련의 `ActivityCardTextFits=true`이고 각35개 자원/XP 토큰의 `preferredHeightFits`는35/35다.

**모든 geometry 판정이 true라는 뜻은 아니다.** Current의 `체력 +8 XP`, `재주 +8 XP`, `체력 +4 XP`는 `textGeometryFits=false`다. 직접 추가 기록한 `305_training_local_rect_diagnostic.json`에서 다음과 같이 같은 Canvas 단위로 비교된다.

- 실제 rectTransform.rect: 폭 약126.857, 높이34.286, xMin 약-63.429.
- 실제 preferredWidth124.5, preferredHeight30.
- 실제 글리프 bounds: x=-66, y=-13.5, 폭112.5, 높이27.
- 직접 측정한 Canvas scaleFactor=0.6666667. 글리프 왼쪽이 rect보다 약2.571 Canvas단위(1.714px) 돌출해 검사 허용오차2를 조금 넘는다. Overflow이며 RectMask가 없고, 최종 픽셀에서는 잘림을 관찰하지 않았다.

수정 전4장과 전환 중 캡처103은 역사 증거로 보존했다. 최종 표시 PASS 근거로 사용하지 않는다. 자세한 구분과 원본 경로·SHA256은 `native_ui_review.json`에 있다. 최종 API·수련·디도 검수에 사용한 전용 Editor들은 모두 정상 종료 코드0으로 종료했다.

## 원본 보존과 동기화

`post_ui_source_manifest.json`에서 최종 프로덕션 C# 및 성장 정의236개 파일의 원본/clone SHA256이 정확히 일치함을 확인했다. 전체 동기화 대상도 대조했다. 예외는 clone의 기존 Editor 감사 `TrustQuestAudit.cs`에 대한 명시적인4곳의 버전 기대/악성 fixture 수정과 LF→CRLF 변환뿐이며, 프로덕션 원본은 바꾸지 않았다. 정당한 Save20/21 fixture는 그대로다. 시각 검수 helper는 clone 전용이다.

clone을 완전히 종료한 뒤 ProjectSettings를 동기화 당시 바이트로 복원했다. 원본에는 설정을 쓰지 않았다.

`ProjectSettings.asset` 복원 전 기준/복원 후 SHA256:
`ae3ad1e1bf9f8abf11fb616485cc3aeb127e5b52bd99716421429e08121eedc9`

상세 근거: `clone_settings_restored.json`, `post_ui_source_manifest.json`, `final_execution_exit.json`, `current_visual_fixed_exit.json`, `legacy_visual_fixed_exit.json`, `current_dido_fixed_exit.json`, `legacy_dido_fixed_exit.json`.

## 검증 한계

이번 검증은 성장·정산·저장·가이드 경계 API와1280×720의 최소 메뉴 화면을 다룬다. 자연 육성 첫해/5년 재계산, C01 첫 전투의 카드0장/1장 및 이야기상 패배 여부, 온보딩 전체 직접 진행, 전체 해상도, 연속 모션·오디오·출시 빌드를 통과했다고 주장하지 않는다. 특히 빠른 성장 프로필을 채택한 이후 C01 전투와 첫해 도달 목표는 별도 재계산·플레이 검수가 필요하다.
