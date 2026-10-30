# C01·데모 전투 사본 관측 도구

`verify_core_combat_snapshots.py`는 이미 만들어진 v20 status와 같은 이름의 `.save.json` 사본만 읽는다. Unity/Editor/UI/IPC에 접속하지 않고 원래 persistentDataPath는 문자열 검증만 하며 열지 않는다. 새 보고서는 v20 안에만 만들고 기존 파일은 덮어쓰지 않는다.

다음 출처가 모두 일치한 사본만 요약한다: 선택한 정확한 company/product/project, status 원본 디스크 SHA256과 사본 바이트 SHA256, raw·disk·사용자가 지정한 runId, Current 프로필 id/hash. 사용 가능한 live status의 runId도 다르면 거절한다. 원래 저장 경로의 QA namespace 검사는 메타데이터에 한한다.

PowerShell 사용 예시는 다음과 같다. 입력 파일은 실제 캡처 이름으로 바꾼다. 새로운 경계 사본이 생기면 도구만 다시 실행하면 되며 Editor 재컴파일은 필요 없다.

```powershell
python verify_core_combat_snapshots.py `
  --product DemoRouteV20_visit_normal `
  --run-id b1bdb7975cb641598890288892d84a89 `
  --input validation/native_ui/visit/050_A_c01_entry.json validation/native_ui/visit/051_A_c01_responsibility_boundary.json `
  --output validation/core_combat_observation_NEW.json
```

재개 전/후를 비교하려면 `--pair 이전status.json 이후status.json`을 추가한다. 두 파일 모두 동일한 namespace/runId/SHA 검사를 거쳐야 한다. 일반 진행 전후는 DIFFERENT가 정상일 수 있다. 도구는 사용자가 지정한 두 상태의 차이만 보고하며 ‘실제 재시작이 있었다’거나 ‘차이는 게임 버그다’라고 판정하지 않는다.

보고서는 현재 Core 노드·책임/방법·실제 수행 태그·깊이·이벤트 기억, 카드 보유/장착, 플레이어 능력치와 잔여XP·Gold·생활 영수증, 전투 phase/정의/입력 원장, 마르다 관계·회복 영수증을 담는다. 현재 여유/기세·턴·카드 사용 여부는 저장 정의와 실제 결정 원장에서 독립적으로 계산하여 `DERIVED_FROM_SAVED_DEFINITION_AND_DECISIONS`로 구분한다. Unity의 전체 의미 검증을 대신하지 않는다.

실제 필드가 없거나 파생 재생을 계산할 수 없으면 `NOT_OBSERVED`다. 전투 생성 전의 `hasCombatProgress=false`는 `OBSERVED_ABSENT`이고, 기본값 payload의 phase0을 실행 중 Battle로 오인하지 않는다. 미확정 강화 예약은 저장 필드가 아니므로 보존을 추정하지 않는다.

읽기 자체 시험에는 이미 존재하는049/050/051 사본3개만 사용했다. 세 사본은 출처 검사를 통과했고 현재 노드가 `N_C01_OPEN_00`→`N_C01_V3_OPEN_WATER`→`N_C01_V3_OPEN_NEEDS`, 깊이 NONE·이벤트 기억0·활성 전투 없음으로 관측되었다. 이 세 사본에는 전투 원장이 없으므로 이 시험은 전투 재생 계산·7턴 엔딩·마르다 회복의 PASS가 아니다. 실제 전투 사본이 들어오면 그 부분을 새로 확인해야 한다.

최초 읽기 결과는 `validation/core_combat_offline_049_051.json`, 최종 도구 재확인 결과는 `validation/core_combat_reader_smoke_049_051_final.json`이다. 이 문서와 도구 작성 과정에서 실제 저장 경로를 열거나 UI 명령을 보내지 않았다.
