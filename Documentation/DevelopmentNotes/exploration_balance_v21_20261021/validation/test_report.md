# v21 실행 검수 기록

실제 Unity API 감사는 **10/10그룹, 350,152단언, 실패0**로 끝났다. 독립 기대 경로100개와 중간 저장·재개 경로100개가 모두 일치했다. 실제 화면과 포인터 검수는 검수 환경에서 Play 시작이 되지 않아 **미검수**다. 이 기록은 자연 육성·39의뢰·14지역·데모 출시 완료 보고서가 아니다.

## 실행 결과와 범위

- 최종 감사 원문 사본: `validation/exploration_balance_api_final.json`.
- 실제 독립 경로100/100, 재개 경로100/100, 쌍 비교27,969회.
- 저장 복사15,406회 중 바이트 동일15,195회, 별도 Unity double probe로 입증한 시간 표현 정규화211회.
- 20회 이상 조우 경로16개, 최대25회. 이는 명시한 능력·seed 조건에서 실제 엔진으로 검사한 결과이며 자연 육성 증거가 아니다.
- 각100경로는 본래 메모리 분기와 이동·야영·조우·전투 입력·완료 경계에서 저장하고 다시 읽은 분기를 같은 입력으로 끝까지 실행했다. 최종 상태200개 원문은 보고서의 `uninterruptedFinalStateJson`/`resumedFinalStateJson`에 있다.
- 새 확률·지역별 위협, 두 번째 전투에서 카드 사용/결정 원장 초기화, 도주·재개, 구schema2 네 지역 벡터, genuine20/21/22 저장6개, 잘못된 상태 거절, 실제 owner의 물품1개/재고 일치/중복 지급 방지, 부분XP 정산을 검사했다.
- 이전 v18의 전체34그룹·adapter4를 이번 v21에서 다시 실행했다고 집계하지 않는다.

## 실제 반영 계약

정상 새 Begin은 탐방schema3을 사용한다. 기존schema2 진행 중 탐방은 원래 조우확률·최대1회·드롭3/2·위협4를 유지한다. 바깥 SaveVersion23은 바꾸지 않았다.

새 이동 시도 확률은 `dt/(4+dt)`다. 평균 이동4시간 사이의 조우에 전투1시간·휴식6시간을 포함해 총 게임시간 기준 약24시간당4회를 목표로 한 시험값이다. 매24시간 정확히4회 보장이나 초급자의 완주 보장이 아니다. 별도 독립 무피해72시간 모형20,000seed의 결과는 `balance_model_measurement_001.json`을 따른다. 이를 실제 초급자 플레이 측정으로 바꾸지 않는다.

현재 연결된 네 지역의 새 위협은 W1=4, S1=4, S2=이동4/도착5, E2=이동3/도착4다. 39의뢰·14지역 계획 자료와 현재 실제 등록5의뢰·4지역의 범위를 구분한다.

## 최초 실패와 시간 표현 진단

첫 batch는 신규 감사 도구의 `escapedTwin` 미할당 컴파일 오류로 끝났다. 감사0건이며 생산 결함이 아니다. 원문·로그·종료1을 보존한 뒤 도구만 보정했다.

그다음 실제 실행은9/10그룹·60,202단언이었다.85번째 관측행(seed17/72시간/모든 능력10/W1/escape_first)을 기록한 뒤 저장 JSON의 엄격 바이트 비교에서 실패했다. 초기 ‘다음86번째’라는 추정은 진단에 따라 정정했다. `api_first_runtime_report.json`, `api_diagnostic_report.json`과 `roundtrip_diagnostics/ce5f9af4/rt01.*`에 실패 원문을 보존했다.

독립 전체 JSON 비교에서 `explorationProgress.elapsedHours`만3.6500000000000004→3.65로1ULP 달랐다. RNG·전투 정의·결정·좌표·정수·재고·영수증·성장 프로필은 정확히 같았다. 별도 `JsonUtility` double probe도 같은 비트 변화를 재현했다. 근거는 `roundtrip_semantic_diff_001.json`이다.

최종 감사는 단순 허용오차로 실패를 지우지 않았다. 유일한 탐방 시간 토큰을 제외한 **전체 JSON 바이트가 동일**하고, 시간이 유한하며 차이가1e-9 이하이고, 매 복사의 독립 double probe가 동일한 복원 비트를 재현하는 경우만 기록된 정규화를 허용했다. 여기에100경로 각각의 실제 중간 저장 후 최종 진행·난수·수행 결과 일치를 추가했다. 과거 바이트 비교 FAIL 자료는 그대로 남겼다. 게임 코드는 이 진단 때문에 바꾸지 않았다.

## GUI 검수 한계

GUI fixture는 Current·9능력10·seed3·첫 W1탐방+휴식3칸·가이드 완료tag다. 정상 계획 확정/새 Begin API로schema3 출발을 준비했다. 자연 새 게임/실제 육성으로 쓰지 않는다. 게임 진행 중 능력·RNG·보상·시간을 주입하지 않았다.

첫 InGame 직접 진입은 FlowSession 이어하기 없이 생활host가 초기화되지 않았다. 같은 QA 원문으로 Boot/Title 진입을 시도했으나 컴파일 뒤 Play 시작 예약이 유실되어 entering-play/playingfalse/frame0이 유지됐다. 편집모드에서 실제 Play를 시작하는 clone 전용 IPC의 마지막 대표 시도도 프레임 대기timeout이었다. owned foreground를 얻지 못한 요청은 입력 전에 차단됐다.

입력 guard를 우회하거나 원본 Editor를 포커스하지 않았다. 실제 드롭 팝업·전투 포인터·기절·결과 확인·남은3칸 건너뛰기·다음 반달 화면은 이번 v21에서 **미검수**다. 현재 탐방 기절 구현은 결과 확인 후 잔여 계획을 건너뛰고 다음 반달Home으로 가는 경계다. C01의 마르다 회복 대사·친밀 회복까지 공통 완료했다고 확대하지 않는다.

GUI 소유 프로세스103212/59612/92120은 정상exit0로 닫혔다. 도구 요청과 환경 한계는 `validation/native_ui/novice`, `gui_environment_limit.json`, `gui_fixture/`에 보존했다. 추가 환경 수정/플레이는 하지 않았다.

## 원본 보존과 마감 자료

- `baseline/preservation_manifest.json`: 생산3020파일 SHA, v20 최종과 차이0인 출발 상태, clone설정29개 원문·SHA, 최신 인계3문서.
- `source_sync_manifest_final.json`: 생산 승인4파일 변경과 나머지 보존, clone 동기화. 기존 clone 감사 adapter2개의 차이는 생산 변경이 아니다.
- `settings_restoration.json`: 검수 종료 후29개 설정을 baseline 원문 바이트로 복원한 결과.
- `process_preservation_final.json`: 소유 clone 프로세스0, 원본 Editor·사용자 저장 미조작.
- `api_final_execution_exit.json`: 최종 실제 batch46600의 종료0. `api_report_provenance.json`: QA 원문과 N 사본의 동일 SHA.
- `unity_log_scan_final.json`: 실행별 로그의 제한된 패턴 검사. 초기 도구 컴파일 오류·보존된 바이트 단언 실패는 최종 생산 오류와 구분한다.

최종 집계는 이번 최종 실행의10그룹·350,152단언이다. 이전 실패 실행의 단언을 더하지 않는다. 원본 Unity나 사용자 저장은 읽거나 수정하지 않았다. 별도 QA 회사/제품과 소유 clone만 사용했다.
