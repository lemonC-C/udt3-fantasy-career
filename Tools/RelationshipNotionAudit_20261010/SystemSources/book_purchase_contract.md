Here is the result of "fetch" for the Page with URL https://app.notion.com/p/3ef5072731a7817daf81e0901f48ba4e as of 2026-10-04T10:58:32.234Z:
<page url="https://app.notion.com/p/3ef5072731a7817daf81e0901f48ba4e">
<ancestor-path>
<parent-page url="https://app.notion.com/p/3ef5072731a78159966fe9aa69599c61" title="14. CURRENT 생활 통합·전투 정본 검수 — Save14·110화면·전문 2026-10-04"/>
<ancestor-2-page url="https://app.notion.com/p/3ee5072731a7811c8271d93320167e6f" title="17-0. CURRENT NPC 생활대화 제작 정본·전문·검증 — 2026-10-04"/>
<ancestor-3-page url="https://app.notion.com/p/3d65072731a781939725f5613aca0d99" title="17. EventOwner · NPC 캐릭터 바이블 · 반응 대사 시스템"/>
<ancestor-4-page url="https://app.notion.com/p/3d65072731a78183b0c1ec8d93b48f2a" title="우당탕 원정대 : 내 판타지 직업은? — 게임 기획서·SSOT"/>
</ancestor-path>
<properties>
{"title":"방문 중 책 구매 — 승인 문구 전문·Save14 거래 계약·검증 경계"}
</properties>
<iconMetadata>null</iconMetadata>
<content>
상태: 구매·수련 해금·배우기 연결의 실제 Unity Play와 최종11단위 생활/Core 통합 회귀 PASS. Save14. 최종 결과는 purchase-play-04 및 final-foundation-02 로그를 기준으로 한다.
## 현재 동작
시장 또는 도서관의 실제 방문 대화를 마치면 판매 조건이 맞을 때 책 구입 화면이 나온다. 구매하지 않고 대화를 마칠 수 있다. 시장은 관계 제한 없이 각32G, 도서관은 바룩 Stage1 이상일 때 각18G다. 책은 《기초 학문 입문서》와 《관찰 기록법》 두 권이다. 이미 보유한 책은 재구입되지 않으며 두 판매자가 같은 책을 중복 판매하지 않는다.
책 구입은 별도 Activity나 보상이 아니다. 방문 비용·시간은 기존 규칙을 유지하며, 구매에는 책값만 차감한다. 추가 경험치·기력·피로·친밀도·신뢰·대화 완료 태그를 만들지 않는다. 실제 대화 완료 태그는 기존 대화 세션이 정상 완료했을 때만 기록한다. 부재 중에는 구매가 불가능하다. 같은 반달3회차 이후의 추가 관계효과 제한은 책 판매를 금지하는 규칙으로 확대하지 않는다.
지식 책 소유는 읽고 요약하기, 관찰 책 소유는 관찰기록법 따라하기의 기존 잠금을 해제한다. 구매 전 선택한 이번 계획의 잠긴 수련을 소급 삽입하지 않으며 다음 계획 편집에서 고를 수 있다.
## 금액·저장 구조
기존 반달 정산은 모든 활동의 자원 변화값을 미리 확정한다. 중간에 플레이어 Gold만 차감하면 다음 활동 또는 재실행 때 저장 상태 불일치가 생긴다. 이를 해결하기 위해 활동 사이의 구매를 명시적으로 저장한다.
- `LifeXpSettlementState.purchaseSchemaVersion = 1`
- `purchases[]`: 어느 활동까지 정산했는지(`boundarySlotCount`), 실제 Item Stable ID, 판매 NPC Stable ID, 가격, 구매 전/후 금액.
- 이미 완료한 활동 영수증은 그대로 둔다.
- 구매가 성공하면 아직 실행하지 않은 자원 투영의 금액만 차감액만큼 다시 계산한다. XP·품삯계수·기력·피로 비용은 바꾸지 않는다.
- 남은 일정의 모든 시점에서 필요한 금액을 보존할 수 있을 때만 구매한다. 이후 수업 비용을 소비해 막다른 진행을 만들지 않는다.
- 구입한 책은 `PlayerState.InventoryIds`와 같은 저장 경계에서 반영한다.
- 저장 실패 시 진행과 추가 구매를 잠그고 같은 상태를 재저장한다. 이전 저장 파일은 보존하며 재시도가 비용을 다시 차감하지 않는다.
- 실제 직렬화 구조가 추가되므로 Save14를 사용한다. Save13 이하의 실제 구형 파일은 새 거래가 없었다는 빈 목록으로 이관한다. 책 구입을 소급해서 추측하지 않는다.
과거 반달을 넘긴 후 구매 영수증은 그 반달의 생활 정산과 함께 정리되고, 영구 책 소유는 InventoryIds에 남는다. 같은 책 재구입 방지는 이 실제 소유값을 기준으로 한다. 별도 Book Memory/Flag는 만들지 않았다.
## 근거
- CURRENT03-6: <mention-page url="https://app.notion.com/p/3d65072731a78184acb2cc5b072b7a6f"/>
- CURRENT03-8: <mention-page url="https://app.notion.com/p/3d85072731a7816398c5f6d8333ba53d"/>
- CURRENT03-7: <mention-page url="https://app.notion.com/p/3d65072731a7815db452e26b753858d7"/>
- 승인 원본: `C:/Users/미디어사역자/Downloads/FF/udt_activity_planning_v09.html`, BOOKS70\~72행, 방문 구매640\~681행.
- `BOOK_KNOWLEDGE_PRIMER`, `BOOK_OBSERVATION_METHOD`는 기존 Owner 승인 ID다. 새 서사/선택/Memory ID를 추가하지 않았다.
## 연결한 승인 문구 전문
시장 도입:
```plain text
가판 한쪽에 외지에서 들여온 입문서가 놓여 있다.
```
시장 구매 결과:
```plain text
시장상인이 외지에서 들여온 새 책 한 권을 건넸다.
이제 해당 개인수련이 활성화된다.
```
서기관 도입:
```plain text
서기관이 가까운 선반의 입문서를 가리킨다.
```
서기관 구매 결과:
```plain text
서기관이 기록실에서 쓰던 입문용 책을 정리해 내주었다.
이제 해당 개인수련이 활성화된다.
```
제목/책 이름/대화 마치기와 위 연출은 승인 v09 원문이다. 잔액부족·보유중·남은 일정 금액 보존은 시스템 안내로 표시하며 NPC가 새로 말한 대사처럼 보이게 하지 않는다.
## 주요 구현 파일
- `Assets/_UDT3/Scripts/Core/VisitPurchaseDefinition.cs`: 실제 판매자·책·조건·표시 원문 데이터.
- `Assets/_UDT3/Resources/VisitPurchases/Books.json`: 두 책·두 판매자 승인 콘텐츠.
- `Assets/_UDT3/Scripts/Runtime/VisitPurchaseService.cs`: 실제 방문 영수증/부재/관계·판매 조건 검사.
- `Assets/_UDT3/Scripts/Runtime/PlanXpSettlement.cs`: 일반 Item 거래 처리·앞 영수증 보존·뒤 계획 비용 보호·복원.
- `Assets/_UDT3/Scripts/State/LifePlanPurchaseState.cs`, `LifeProgressState.cs`: 거래 영수증.
- `Assets/_UDT3/Scripts/State/PlayerState.cs`: 고유 소유/금액 원자 변경.
- `Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.VisitPurchase.cs`: 방문 종료 경계의 구매 화면. 기존 공통창·폰트·버튼 효과 재사용.
- `Assets/_UDT3/Scripts/State/RunState.cs`: 부모 작업이 Save14 이관/검증을 통합.
## 최종 검증 결과·Owner 진입점
purchase-play-04 PASS: 가로2크기·실제 화면20장·재실행4회·저장 실패 재시도2회. 구매창 뒤 대화로 마우스/터치 입력이 새지 않으며 배우기 첫/마지막 페이지의 제목·설명·잠금조건·비용이 모두 보이는지 검사하고 화면을 확인했다. 시장240G→두 책176G→해금 수련2종과 교관 수업2회→56G, 다음 반달까지 검증했다.
final-foundation-02의11개 통합 검증도 PASS. 구매17디스크 복원·두 판매자·중복거절·Stage/부재·미래 수업료 보호·마지막 활동 구매·실제 Core 자원 변경·Save13 이관을 확인했다. 초벌15복원은 이전 결과다.
초기 구매창 생략은 Play 진입 때 직렬화된 빈 캐시가 데이터 로딩을 건너뛴 문제였다. 캐시를 비직렬화로 지정하고 실제 원본을 검증해 로딩하도록 수정했다. 실패 로그를 보존했고 수정 후 두 차례 Play 통과를 확인했다. 마지막 페이지 촬영은 실제 전환 후 두 Repaint를 기다리도록 보완했다.
Owner는 메뉴 진입 후 ‘활동 시작’ → 시장 대화 → 책 구입 → ‘대화 마치기’ → 휴식3칸 → 다음 반달에서 수련·수업을 확인한다. 기존 저장과 분리된 테스트다.
### 검증 방법
자동 foundation: `UDT3.EditorTools.VisitPurchaseAudit.Execute`. 두 판매자의 가격·소유중복·Stage0거절·부재·미실행방문·모르는 Item·다른 판매자의 중복·남은 수업비 보존·구매후다음활동·달력·Save13이관·변조저장 거절을 검사한다.
실제 Play: `UDT3.EditorTools.VisitPurchasePlayAudit.Execute`. 두 화면크기에서 구매 → 저장 실패/재시도 → 재시작 → 다른 책 → 다음 반달 → 배우기 카드 첫/마지막페이지 → 해금 수련2종 → 교관수업2회 → 재시작 → 다음 반달을 검사한다. 마우스·터치 이벤트가 구매화면 뒤 대사를 넘기지 않는지도 확인한다. 실제 모바일 기기 빌드 검증을 뜻하지 않는다.
Owner 메뉴: `UDT3 → Play Tests → 방문 책 구입·수련 해금 테스트 (별도 저장·240G)`. 씬 `VisitPurchasePlayTest.unity`, 저장 파일 `visit_purchase_slot0.json`. 처음 만든 별도 테스트 저장에만240G와 시장1칸+휴식3칸 계획을 넣는다. 기존 테스트 저장을 재설정하거나 생산 기본 시작60G를 바꾸지 않는다. 이미 두 책을 샀다면 다음 반달에 해금된 개인수련을 골라 확인할 수 있다.
자연 관계 상승의 Familiarity 문턱·첫 Trust 경로는 아직 정본 미정이며 이 구매 기능으로 채우지 않았다. 따라서 일반 Stage0 바룩 방문에서 할인책이 안 보이는 것이 정상이다. 디도 외 수업은 유효한 Stage2+신뢰 근거가 없는 상태에서 잠긴다.
</content>
</page>
