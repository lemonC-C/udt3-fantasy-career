# 프롤로그 페이지별 배경 전환 — 2026-10-16

구현/격리 Unity Play 검증 완료. W7 HOLD, W0–W6 완료7/13≈54% 유지. SaveVersion20 유지.

## 결과

PASS | Checks:5368 | CrossfadeOverlap | NoBlackInCrossfade | ReturnToBlackMode | ActualSceneEntry | BackgroundTransitions | SameBackground | ForcedBlack | Overrides | InputGuard | AccumulatedReading | HostRegression | Crossfade3Voices | Delay | Cleanup | Validation

페이지별 BackgroundTransition(기존0=ThroughBlack, 신규1=Crossfade)과 공통/개별 TransitionTiming.backgroundCrossfade(기본0.7초)를 추가했다. Inspector는 다음 페이지에서 전환 방식을 고르는 구조다. 검정 경유는 기존 퇴장/대기/등장을 유지하고, 교차는 이전 이미지 위로 새 이미지를 올리며 검정 단계들을 생략한다. 두 방식 모두 dim 아웃→배경 전환→배경만 보기→dim 인→문구를 유지한다.

처음은 검정, 같은 배경/누적 문장은 유지한다. forceBackgroundTransition은 저장 필드명을 유지하고 두 방식에 맞는 Inspector 표시명으로 바꿨다. 페이지별 선택과 시간이 런타임 스냅샷에 포함된다. 공통 NPC/Core host와 마지막 전체 씬 퇴장은 변경하지 않았다.

## 검증과 보존

최종 로그 unity-audit-owner-content.log. 최종 코드3개와 현재 Owner 원고가 격리 검증본과 동일하다. 원고는 작업 직전 백업과 SHA256이 같으며 기존 Owner 공통 시간1초 설정, 대사/이미지/음향/페이지 순서를 그대로 유지한다. 실제 Owner 저장을 사용하지 않았다.

교차 중 서로 다른 두 Sprite 겹침/새 알파 보간/이전 레이어 불투명/검정 커튼0/입력차단/최종 이미지와 이전 참조 해제/다음 검정 경유 복귀 PASS. 이전 전환·누적 문장·공통 host·SFX 교차/지연/정리 및 실제 프롤로그 씬 입장 회귀도 PASS. 체크 수에는 반복 프레임별 조건 확인이 포함된다. 실제 모든 페이지의 연출 호흡을 수동 재편집한 것은 아니다.

첫 실행은 초기 파일 반영 도중 재컴파일이 끼어 첫 프레임 중간 알파 관찰이 실패했다. 파일 반영을 마친 깨끗한 재실행 PASS와 현재 Owner 원고를 복사한 최종 재실행 PASS를 확인했다. 초기 진단 기록은 RESULT-import-interruption.txt와 unity-audit.log에 남겼다. 이후 검수 소스/코드의 수정은 없었다.

사용법: OWNER-GUIDE.md. 변경 전 원본: before. 해시: INTEGRITY.json. 최종 검사 소스: PrologueBackgroundModeAudit.cs.txt. 장면별 전환 방식은 자동 지정하지 않았으며 기존 페이지는 검정 경유를 유지한다.
