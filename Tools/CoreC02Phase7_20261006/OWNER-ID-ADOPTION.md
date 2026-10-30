# Owner ID1 채택 — C02 상인 수행 SCENE

채택일: 2026-10-06. **OwnerApprovedCurrent / exact 신규 영구 Node1개**.

직전 [검토표](https://app.notion.com/p/3f05072731a78151af3cdccf757f189e)는 `N_C02_C_CLASSIFY` 1개와 두 승인 E/I 선택 → 실제 분류 수행 SCENE → 기존 Result의 연결 의미만 제시했다. 이번 Owner 답변은 **“좋아 걔속해서 진행하자”**이며, 그 질문과 직전 최종 보고의 범위에 맞춰 이1개 채택으로 접수했다. 확인되지 않은 precise timestamp·채팅 message ID는 기록하지 않는다.

## 승인된 exact 문자열과 의미

| 필드 | 채택 범위 |
| --- | --- |
| ID / kind | N_C02_C_CLASSIFY / Node |
| Event / 책임 | EV_CORE_C02 / C 상인 |
| Type | SCENE |
| 진입 | 기존 CHO_C02_C_STYLE_E/I |
| 다음 | 기존 N_C02_C_RESULT |
| 표시 | SourceNode fallback·실제 선택 조건·승인 수행 원문 |
| 추가 효과 | Operation/Cue/보상/Memory/선택/대사 추가0 |

이 Node로 Style 확정 자동 저장이 수행 시작에 머물고, 그 다음 기존 Result에 들어가 Active ResultNode를 기록한다. 일반 Result 진입 자체를 새 자동 Disk checkpoint로 바꾸지 않는다. SourceNode/Variant용 추가 영구 문자열은 만들지 않는다.

## 권위와 검증의 분리

새 W3 전용 `canon-source-ledger.json`은 기존 W2 대장을 바꾸지 않고 복사하여 승인 Node1개만 추가한다. 현재 validator가 이해하는 status는 `ApprovedExisting`이고 별도 provenance가 `OwnerApprovedCurrent`다. 이는 새 게임 Enum이나 저장 구조가 아니다.

Owner 채택은 이 문자열/Node 의미와 이어서 요청한 구현을 허가한다. Runtime12경로6결과·실제 저장/재개·전체 graph·과거 저장 이행 검증이 이미 통과했다는 뜻은 아니다. 새 대사·Branch Memory4개·자동Trust·보상·카드·전체 Registry v6 Lock은 채택하지 않는다. Production Catalog와 Owner Save는 유지하고 SaveVersion14를 유지한다.

이전 미승인 후보 검토표·원고 전문·준비 검수는 이전 기록으로 보존한다. 현재는 W3 네 번째 단계 진행 중, 완료3/13 약23%이며 W3 runtime 수용 후에만 완료율을 변경한다.

## 승인 접수 원문

질문:
[상인 E/I 수행 연결표](https://app.notion.com/p/3f05072731a78151af3cdccf757f189e)의 신규 영구 Node ID `N_C02_C_CLASSIFY` 1개를 채택할까요? 두 승인 선택 → 분류 수행 SCENE → 기존 Result로 연결하며 승인 대사·선택·보상은 추가하지 않습니다. 기존 승인 Node에는 이 수행 경계가 없고, 처음 주신 ‘미확정 Stable ID는 Owner 승인 전 등록 금지’ 지시에 따라 이 ID 채택만 확인합니다.

선택지: ID1개 채택 승인 / 후보 보류.

Owner 답변:
> 좋아 걔속해서 진행하자

원본 검토 SHA-256: `a64e388b94e03175a7695363ff2562185f28e0d802fee9d045623f758bbabf74`.
기존 W2 source ledger SHA-256: `169a518fee4b2f67085069e3bbc8a6036351e632e8766b89126ab3d143737c42`.

세부 구조와 접수 scope는 `adoption1.json`에 보존한다.

