# v23 바룩 재방문 검수 결과

최종 격리 Unity batch 감사는 **12그룹·1,307단언 PASS, 실패0**이다. `BaruchRevisitV23Audit.cs.txt` SHA는 `c00619d4ee916e002d301a22583d54002946c27d8132c9e1861ad2cec1692d0a`이며, `baruch_revisit_api_final.json` SHA는 `cc1ede81eb6f9d3543295891d83d300cf8ee27432a82e9541475df69ff7a9ca5`다.

검사는 전용 clone과 `UDT3_AutomatedAudit/BaruchRevisitV2320261021` QA 제품에서 수행했다. 원본 Editor·사용자 저장은 접근하지 않았다. 실제 화면·타이핑·Repaint·포인터 영수증을 주입하지 않았고 GUI 검수0이다.

| 실행 | 결과 |
|---|---|
| compile01 / PID76872 | CS0619 `GetInstanceID` obsolete-as-error 1종·로그3회, exit1·감사0건. 원문 보존. |
| compile02 / PID30136 | `HashSet<TextAsset>` 수정 뒤 exit0. 이후 explicit-test 선점 방지 gate를 동기화했다. |
| api01 / PID22372 | 최종 gate 포함 생산4파일과 감사 도구를 실제 재컴파일·실행, exit0·12그룹 PASS. |

확인한 항목은 다음과 같다.

- 승인 A1과 기존 생산 원고17개의 바이트를 보존했다. flags-off 실제 host가 A1만 추가해 자동 선택하고, 명시적 상황/자동시험에서는 생산 A1이 기존 시험 선택을 선점하지 않았다.
- 단순 방문·알고 있다는 태그가 아니라 실제 첫 대화 완료가 있어야 했다. 실제 활동 영수증·현재 소유자·Stage0·반달 내 방문순번·부재·과거 facts를 검사했다.
- 기존 선택3개와 각 분기 원문을 유지했다. 모든 대사 cursor/선택/완료 저장·재개, 친밀4 한 번, 미ACK 보류·ACK뒤 계속, 같은 소유자 중복 완료 거절을 검사했다.
- 실제 QA 저장 실패를 의도적으로 발생시켜 이전 파일 보존·입력 차단·같은 상태 재시도·중복 지급0을 확인했다.
- 기존 explicit provenance source0/필드 누락의 의미를 보존했다. 새 production source1·잘못된 조합/다른 장면·등록하지 않은 숫자 거절을 확인했다. routine JSON의 모든 raw 토큰 타입·중복 키를 방어한다고 주장하지 않는다.
- genuine A042 원문은 확정 전 초안이었다. 새 QA에서 그대로 읽어 **정상 ConfirmPlan→owner 방문→도메인 대사/선택 완료→친밀10→14·ACK→근무+2→h3 종료16**을 확인했다. 표시 가드를 통과시키는 주입은 하지 않았다.
- 과거 A043 실제12/기대16, A049 실제18/기대22 원문·실패 판정은 그대로 보존했다. 소급 친밀 지급0. 수정본에서 h5까지 이어22가 되는 새 실행과 새 자연24활동 완주는 미검수다.
- 구 genuine Save20/21/22 사본6개 및 기존 일반 재방문 계약도 대표 검사했다. 전체 v22/v21 검사를 재실행한 것은 아니다.

`api01/`과 `api_01_provenance.json`에 QA 보고서·단계별 전체 저장 원문 및 원문↔N 사본 SHA를 보존했다. `unity_log_classification.json`은 첫 CS0619, 최종 의도된 QA 저장 실패1건, 예상 밖 최종 관련 오류0을 구분한다. 전체 작업 이력 오류0이라는 주장은 하지 않는다.

마감 결과는 `final_verification.json`을 따른다. clone 설정29개 원문 바이트 복원, 소유 Unity0, 임시 v23 C#3개와 meta3개는 `installed_tools/`에 보존 후 clone에서 제거했다. 생산3,020개 중 승인 C#4개만 변경했고 나머지3,016개·원고·씬·이미지·설정은 동일하다. clone의 기존 감사 어댑터2개 차이는 종전 범위 그대로다.
