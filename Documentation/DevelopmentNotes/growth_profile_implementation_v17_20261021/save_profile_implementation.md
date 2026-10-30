# v17 · Save22 성장 프로필 저장 연결

작성 기준: 2026-10-21. **실제 코드 구현 완료, 이 문서 작성 시점의 Unity 컴파일·실행 검증은 별도 담당이 진행할 예정이다.** 원본 Editor와 사용자 저장을 읽거나 조작하지 않았다. 기존 소스3개는 수정 전에 `backups/save_policy_agent/`에 보존했다.

## 변경 범위

- `State/RunState.cs`: 현재 파일형식22. 최상위 `progressionProfileId`, `progressionDefinitionHash` 저장. `ProgressionProfileId`, `ProgressionDefinitionHash`, `ProgressionProfile`, `ValidateProgressionProfile()` 공개. factory는 공유 Player의 등록된 프로필을 복사하며 기본 Player가Legacy이므로 debug 기본은 그대로다.
- `RunState.TryInitializeProgressionProfile(profile)`: 생활/달력/기억/이벤트/교류/재고/성장 등의 이력이 없는0반달·9능력10/잔여0의 미저장 회차에서만 허용한다. 직렬화·역직렬화 이후에는 비직렬화 잠금으로 재선택할 수 없다. 실제 production이 먼저Current Player를 생성하면 별도 호출은 필요 없다.
- `Runtime/ProgressionSaveEnvelope.cs`와meta 신규: 실제 원문 JSON을 구조적으로 검사한다. 중복/인코딩된 최상위 필드명·잘못된 형식도 거절한다. ID/해시를 바인딩한 뒤 프로필별canonical9능력과 잔여XP 정상형을 검사한다.
- `Runtime/RunStateJsonSerializer.cs`: 역직렬화 직후, 카드/전투/의뢰/탐방 등의 다른 envelope 검증 전에 프로필을 Player에 바인딩한다. 직렬화는 검증된Save22만 출력한다.
- `Runtime/RunStateFileStore.cs`: 직렬화 후보를 분리 객체로 검증하고tmp를 flush·재읽기한 뒤 검증한다. 기존 원문이 유효하고 동일RunId/동일프로필이어야 일반 checkpoint로 교체한다. 진짜21→22는 원래 바이트의 immutable LegacySnapshots 사본·SHA를 검증한 뒤 원자교체한다.

## 이전 형식과 실패 처리

1. source version3~21에서 **두 새 필드가 모두 실제로 없는 경우만** Legacy 프로필을 바인딩한다. 원래형식의나머지 의미 검증이 통과하면 기존 이관 절차를 통해22가 된다. 단순히22의saveVersion만21로 바꾼 JSON은 새 필드가 남아 있으므로 거절한다.
2.22의 필드 누락/빈값/null/미등록ID/해시 불일치, profile은Current인데Legacy 잔여XP를 복사해 정상형을 벗어난 경우는 거절한다. Legacy 현재값·잔여·보상·의뢰·탐방은 재환산하지 않는다.
3. 기존 파일의load가 실패하면 일반 checkpoint로 새 초기 상태를 덮어쓰지 않는다. 같은Save22여도 다른RunId나 다른프로필이면 교체하지 않는다. 실제 새게임은 기존 흐름이 옛 파일을previous로 보관한 뒤 새 파일을 만드는 계약을 따른다.
4. 구버전 원문 보관은 UTF8/UTF16 BOM을 인식해 검증하되 사본은 정확 원본 바이트를 유지한다. 사본 생성·flush·해시 검증에 실패하면 원본교체를 하지 않는다.
5. 행동이 이미 메모리에 반영된 다음 저장 실패를 재시도하는 기존호스트의 차단/동일스냅샷 정책은 유지한다. 이 저장기는 XP·친밀·카드·소비를 재지급하지 않는다.

기존 Save21 도입 envelope들은 이미 `>=21`로 새 기능을 판정하므로 Save22 때문에 별도 완화하지 않았다. 미래프로필 누락을Legacy로 기본 대체하지 않는다. Legacy 프로필은기존2,700곡선이며, 새계획Discard와과거frozen정책보존은 Runtime정산 담당의별도 구현이다.

## 검증 분담

작성자는 소스/API 정적 대조를 마쳤다. 다음은 별도 격리 Unity에서 genuine21→22·원문사본 일치·22재개·가짜구버전·누락/미등록/해시·잘못된잔여·같은형식의프로필전환거절·backup실패·frozen정책3조합을 실제 실행하는 단계다. 이 문서를 단독으로 Unity PASS나 사용자 저장 이관 완료 증거로 사용하지 않는다.
