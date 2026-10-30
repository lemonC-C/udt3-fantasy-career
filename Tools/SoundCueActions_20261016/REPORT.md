# 효과음 동작 제어 — 2026-10-16

구현 및 격리 Unity6000.6.0f1 실제 Play 검증 완료. W7 HOLD, W0–W6완료7/13≈54% 유지. SaveVersion20 유지.

## 변경

SoundCue.action을 추가했다. 0=Legacy(기존 동작), 1=Keep, 2=Play, 3=Stop이다. 저장된 필드가 없는 기존 원고와 기존 코드에서 만든 SoundCue는 Legacy로 기존 동작을 유지한다. 원고 파일 자동 migration/재저장은 하지 않았다.

Keep는 현재 재생을 건드리지 않고 아직 시작하지 않은 예약만 취소한다. Play는 실제 새 파일 재생 시 기존 교차 페이드를 사용하며 같은 파일도 처음부터 시작한다. Stop은 시각 전환 완료·문장 지연 후 해당 cue의 fadeOutSeconds를 우선하여 모든 현재 voice와 기존 tail을 종료한다. 0초 Stop은 즉시 정리한다. StopWithFade는 이미 줄어드는 voice의 현재 gain에서 출발하여 볼륨이 튀지 않게 한다.

Inspector에 기존방식/유지/시작·교체/정지를 표시하고 동작에 필요한 항목만 노출한다. 신규 예약/원고 스냅샷에 action을 포함하고 미지정 Play 파일/미지원 action을 검증한다. 누적 문장 순서 이동은 기존처럼 cue 전체를 이동한다. 기존 대사·분기·이미지·BGM·소리 파일/음량/지연/페이드·원고 순서는 보존한다.

## 범위

프롤로그와 공통 연출 원고의 페이지/추가 문장 안에서 동작한다. Keep는 반복 재생이 아니며 파일 끝에서는 종료한다. 별도 원본 대사에 연결된 서로 다른 연출 원고 사이까지 voice를 영구 유지하지 않는다. 원고 종료·화면 비활성화는 기존 정리 규칙을 따른다. Keep에도 미실행 재생/정지 예약 취소 규칙을 적용한다.

## 검증

PASS | Checks:8425 | SoundKeepAcrossReadingsPages | SoundPlayReplace | SoundStopFade | SoundStopZero | PendingCancel | ActionSnapshot | CrossfadeOverlap | NoBlackInCrossfade | ReturnToBlackMode | ActualSceneEntry | BackgroundTransitions | SameBackground | ForcedBlack | Overrides | InputGuard | AccumulatedReading | HostRegression | Crossfade3Voices | Delay | Cleanup | Validation

신규 동작 검증: 추가 문장 및 다음 페이지 Keep에서 같은 AudioSource와 재생 시간 연속성, 명시 Play 교체의 실제 두 source 교차 볼륨, 명시 Stop의 0.2초 종료 및 이미 fading 중인 tail 포함, 0초 Stop 즉시 종료, 지연 Play 취소 후 Keep, Stop 뒤 Play 재개, action 스냅샷 보존, 완료 콜백1회, Play 파일 누락/미지원 action 거부 PASS.

기존 배경 교차/검정/같은배경/누적 문장/시간 override/입력 차단/host UI/SFX 3voice/음량/지연/비활성화 정리/실제 프롤로그 씬 입장 회귀 PASS. 검사 수에는 반복 프레임별 보호 조건이 포함된다. 로그에 C# 오류/런타임 예외 없음. 실제 파일 조합 청감이나 전체 데모 재완주를 이번 검사에서 새로 수행한 것은 아니다.

본편4소스+현재Owner원고5파일 SHA256이 격리 검증본과 같다. 원고 파일은 작업 전후 바이트 동일이며 실제Owner세이브를 사용하지 않았다. 코드·검사 로그·변경 전 파일·해시는 같은 폴더 before, SoundCueActionAudit.cs.txt, unity-audit.log, INTEGRITY.json에 보존한다.

Owner 사용법과 최종 확인은 OWNER-GUIDE.md를 따른다. 시작→유지→정지를 세 문장/페이지에 설정하고 듣는다.
