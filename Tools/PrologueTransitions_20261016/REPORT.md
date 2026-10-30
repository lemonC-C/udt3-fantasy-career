# 프롤로그 상세 전환·SFX 교차 페이드 구현 보고 — 2026-10-16

상태: 구현 및 격리 Unity 6000.6.0f1 Play 자동 검증 완료. Owner 연출 호흡·실제 효과음 청감 확인 대기.
W7 확장 HOLD. W0–W6 완료 7/13≈54%는 완료 대단계 수이며 출시 완성률이 아니다. SaveVersion20 유지.

## 변경 범위

- PrologueManuscript: 상세 전환 사용 여부, 공통 여섯 시간, 유한/비음수 검증.
- PrologueScreenView.Page: 페이지별 시간 override, 같은 배경 강제 검정 전환.
- PrologueScreenView: 원고 설정 스냅샷, 검정 커튼, 순차 전환, 입력·타이핑 차단, 전환 완료 기준 음향 예약, 마지막 dim 종료. 같은 배경/누적 문장은 화면 유지.
- PrologueManuscriptEditor: 한국어 설정 항목, 페이지별 시간 편집, SFX 교차 시간, 동작 설명. 기존 저장/순서/복제/삭제 유지.
- NarrativeSoundPlayer: 실제 다음 cue 시작에 맞춘 교차, incoming cue의 별도 교차 시간, 빠른 세 번째 cue에서도 기존 tail 보존, 최대16voices, 비활성화 정리.
- ReturnDayContent.asset: 상세 전환 on과 공통 시작값8행만 추가. 원고·화자·페이지순서·배경·이미지·음향·기억 지급 참조와 나머지 파일 내용은 동일하다.

## 전환 책임과 호환

첫 페이지는 기존 씬 입장 완료까지 검정을 유지하고 원고의 검정 대기부터 시작한다. 장면 변경은 문구 숨김→dim 아웃→검정 퇴장→검정 대기→새 배경 인→배경 보기→dim 인→문구다. 페이지 진입 개별 설정에는 이전 배경 퇴장도 포함된다.
마지막 프롤로그 종료는 dim 아웃 후 기존 씬 전환 편집기에 전체 검정 퇴장을 맡긴다. 같은 전체 퇴장을 두 번 실행하지 않는다. 기존 부트·타이틀·캐릭터·인게임 씬 설정은 변경하지 않았다.
새 화면 전환은 프롤로그 전용이다. NPC/Core 공통 원고의 기존 host UI에는 적용하지 않는다. SFX 교차 설정은 공통 원고에도 노출한다. Save 구조/원고 분기/Stable ID/보상 변경 없음.

## 검증

PASS | Checks:2335 | ActualSceneEntry | BackgroundTransitions | SameBackground | ForcedBlack | Overrides | InputGuard | AccumulatedReading | HostRegression | Crossfade3Voices | Delay | Cleanup | Validation

격리 프로젝트 D:/CodexData/temp/UDT3-Prologue-20261014, company UDT3_PrologueAudit에서 실행했다. 실제 Owner 세이브를 읽거나 수정하지 않았다. 최종 로그 unity-audit-final-2.log에 C# 오류/런타임 예외 없음. 실제 프롤로그 씬의 기존 전환 편집기와 새 원고 커튼이 함께 완료되는지 확인했다.

검사 범위: 첫 검정 프레임/배경·dim 중간 알파 변화/70% 최종값/공통값 스냅샷/페이지별 시간 override/다른 배경 변경/같은 배경 유지/강제 재전환/누적 문장 유지/전환 중 Advance 차단/host Canvas 비활성 및 기존 TextComplete/SFX 실제 AudioSource 두 개 볼륨 교차/세 번째 tail 보존/master0/Stop(false) 정리/화면 전환 완료 이후 cue 지연/비활성화 pending cue 취소/0시간 전환/음수·NaN·Infinity 거부.
검사 횟수에는 프레임별 보호 조건 확인이 포함되어 있으며 독립 시나리오2335개라는 뜻은 아니다. 소리 볼륨 검증은 생성한 무음 클립으로 수행했으므로 실제 효과음 파일들의 청감 검증은 아니다. 모든 NPC/전체 데모 완주를 이번에 새로 수행했다는 의미도 아니다.

첫 검증은 기본 범위를 통과했다. 확장 검증 중 0초 nested coroutine이 같은 호출 스택에서 완료된다는 테스트 가정을 수정했다. Unity의 후속 프레임 재개를 허용하고, 시간 대기 없이 전환 완료와 예약 취소를 다시 통과했다. 해당 FAIL 기록은 RESULT-zero-frame-assumption.txt와 이전 로그에 보존했다.

## 보존 근거

before/에 변경 전4소스+Owner 원고를 보관했다. INTEGRITY.json은 최종4소스+원고가 격리 검증본과 SHA256 일치함을 기록한다. 새 설정8행을 제외한 원고 텍스트가 변경 전 파일과 동일함을 확인했다. 프롤로그 원고에서 텍스트/페이지/이미지/음향을 다시 생성하거나 정렬하지 않았다.
PrologueTransitionAudit.cs.txt에 최종 자동 검수 소스, 01-prologue-ready.png에 실제 씬 화면을 보존했다.

## Owner 확인

OWNER-GUIDE.md의 편집 경로와 세 가지 플레이 확인을 따른다. 마지막 씬 이동 시간은 기존 씬 전환 편집기에서, 프롤로그 내부 페이지 전환은 원고에서 조절한다.
