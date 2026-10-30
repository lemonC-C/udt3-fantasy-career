Here is the result of "fetch" for the Page with URL https://app.notion.com/p/3ee5072731a7817a96d2c0524755a0f6 as of 2026-10-04T00:16:58.706Z:
<page url="https://app.notion.com/p/3ee5072731a7817a96d2c0524755a0f6">
<ancestor-path>
<parent-page url="https://app.notion.com/p/3ee5072731a7811c8271d93320167e6f" title="17-0. CURRENT NPC 생활대화 제작 정본·전문·검증 — 2026-10-04"/>
<ancestor-2-page url="https://app.notion.com/p/3d65072731a781939725f5613aca0d99" title="17. EventOwner · NPC 캐릭터 바이블 · 반응 대사 시스템"/>
<ancestor-3-page url="https://app.notion.com/p/3d65072731a78183b0c1ec8d93b48f2a" title="우당탕 원정대 : 내 판타지 직업은? — 게임 기획서·SSOT"/>
</ancestor-path>
<properties>
{"title":"07. CURRENT 평시 방문 기본 정책 LOCK · 사건 연결 잔여 Gap"}
</properties>
<iconMetadata>null</iconMetadata>
<content>
## Owner 승인 — 평시 방문 기본 정책
Owner가 “좋아. 진행하자.”로 직전 제안인 ‘평소에는 지정 방문지에서 만날 수 있고, 확정된 사건이 있을 때만 부재·업무 상태가 달라진다’를 승인했다. 임의 휴무일·무작위 부재는 추가하지 않는다. 이번 승인은 평시 만남 가능 여부에 한하며 사건별 날짜·복귀·장시간 업무 비용·4일 묶음 내 만남 시점·가이오 보조 원고 승인까지 확대하지 않는다.
코드 반영·회귀 검증을 완료했다. <mention-page url="https://app.notion.com/p/3ef5072731a7811091d2d07d85794d7f"/>: Unity5실행·123화면 PASS, Save12 유지. 실제 출석 사실과 평시 허용 정책은 구분하고, 저장된 부재는 평시 허용보다 우선한다. 날씨·소품·업무 장면의 실제 적합성은 별도다.
이하 문서는 승인 전 검수 이력이다. ‘아직 승인 전’ 표기는 당시 상태이며 평시 정책1항은 이번 승인으로 해소되었다.
상태: 검수 완료 / Canon Handoff Gap. 구현 완료 보고가 아니다. Runtime·대사·Stable ID·SaveVersion12는 변경하지 않았다.
## Owner 플레이 확인
Owner: “좋아. 확인했어. 잘 되. 다음단계로 넘어가자.” 승인 업무 도입의 플레이 정상 확인으로 기록한다. 첨부 로그가 없으므로12명 전수 플레이나 재시작 전수 검증으로 확대하지 않는다. 이전 자동 검증9실행·123화면 결과는 그대로 보존한다.
## 이번에 대조한 정본
- 17-10 Location Bible22항: 모든 NPC의 하루 위치 스케줄은 아직 LOCK하지 않는다. <mention-page url="https://app.notion.com/p/3d85072731a78158baa9cc536105d968"/>
- 17-9 Simulation Master0항: 전역 일일 스케줄이나480슬롯별 NPC 위치표는 만들지 않는다. 같은 시점의 NPC는 한 장소·한 국면에만 존재한다. <mention-page url="https://app.notion.com/p/3d85072731a781efb011d4e26f3961e7"/>
- 17-9-1 Simulation PASS5항: 마부·요안나·마르다·로다1주 부재는 사회 기능 검증 사례다. 실제 시작 날짜·사건 ID·복귀 조건을 주는 실행표가 아니다. <mention-page url="https://app.notion.com/p/3d85072731a7814da2dcf3bd8a8768c4"/>
- 03-3 Dialogue Layer Matrix: 상태에 맞는 대사만 후보로 만들고 의미 중복과 실제 시간·관계·업무·상황을 검사한다. <mention-page url="https://app.notion.com/p/3d65072731a7819f88c1ed2614bb17b0"/>
- 06 승인 업무 도입 구현 보고와 원문 전문: 짧고 공개된 업무가 곧 끝나 실제 대화 가능할 때만 사용. 사적 상담·위험·긴급·긴 작업은 기다림 대사로 바꾸지 않는다. <mention-page url="https://app.notion.com/p/3ee5072731a78154b094daebb00017a9"/>
Notion에서 NPC 스케줄 / 방문 상태 / World-first / 부재 / Availability를 검색하고 위 원문을 읽었다. 검색 결과만으로 전체 워크스페이스에 다른 표가 절대로 없다고 단정하지 않는다. 이번에 확인한 CURRENT 정본에서는 실제 실행용 방문 상태표를 확보하지 못했다.
## 현재 코드에서 확인한 경계
<table header-row="true">
<tr>
<td>파일</td>
<td>현재 동작</td>
<td>실제 게임 연결에 남은 것</td>
</tr>
<tr>
<td>Runtime/RoutineVisitFacts.cs</td>
<td>날짜·슬롯·방문 영수증·대화 이력·Stage 조회. 저장된 부재는 false, 나머지 출석은 Unknown. 긴급 업무·날씨도 Unknown</td>
<td>확정된 실제 출석·업무 사실 공급</td>
</tr>
<tr>
<td>Runtime/VisitOutcomeRecorder.cs</td>
<td>확인된 부재와 기존 영수증을 같은 저장 경계에 기록</td>
<td>어떤 사건이 언제 부재를 만드는지</td>
</tr>
<tr>
<td>Runtime/VisitPreludeSession.cs</td>
<td>출석·짧은 공개 업무 종료·안전/비공개 제한 없음 확인 시 도입 시작</td>
<td>실제 사건의 상태와 도입 사용 가능 장면</td>
</tr>
<tr>
<td>Debug/RoutineAutomaticTestProfile.cs</td>
<td>명시적 테스트 상황을 반달 순환으로 확인</td>
<td>이 순환은 실제 날씨·작업 세계 생성기가 아님</td>
</tr>
<tr>
<td>Debug/HalfMonthPlanPlayTest.VisitPrelude.cs</td>
<td>전용 씬 첫 방문 활동에 테스트 입력 주입</td>
<td>이 설정을 실제 평시 정책으로 승격하지 않음</td>
</tr>
</table>
## 이미 확정된 것
헛걸음도 일반 방문과 같은 활동1칸·동결 비용을 소비한다. 실제 만남·대화 완료·관계 효과는 만들지 않는다. 업무 도입은 별도 보상을 주거나 대화 기회를 소비하지 않는다. 부재·도입·대화 결과는 재실행으로 바뀌지 않는다. 승인 원문이 있어도 그 장면의 날씨·소품·업무가 현재 실제로 성립하는지는 별도 확인해야 한다.
## Canon Handoff Gap
1. 사건이 없는 평시에 지정 방문지에서 만날 수 있다고 간주해도 되는가. 기존 테스트의 true 입력은 이 정책의 승인 근거가 아니다.
2. 최초 연결할 실제 사건의 기존 Stable ID, 대상 NPC, 적용 위치, 시작 조건, 종료/복귀 조건.
3. 부재가 아니라 장시간·긴급·사적 업무로 만날 수 없는 경우의 처리와 비용. 이번 검수에서 부재 비용 승인을 모든 상황에 자동 확대하지 않는다.
4. 업무 도입을 허용하는 실제 상황과 본 대화 조합. 반복 금지를 같은 방문 내 재생 방지 외에 어느 범위까지 적용할지. 도입 매 반달 자동 반복은 실제 정책으로 승인된 것이 아니다.
5. 방문 카드의4일 묶음 중 실제 만남 시점을 어떻게 사건 상태와 대조할지. 첫날/마지막날/묶음 전체 중 임의 선택 금지.
## 최소 정책 검토안 — 아직 승인 전
**평시는 지정 방문지에서 기본적으로 만날 수 있고, 확정된 사건 조건이 있을 때만 부재·업무 상태를 바꾼다.** 무작위 부재, 매일 위치표, NPC별 임의 휴무일은 추가하지 않는다. 이 정책은 만남의 기본 가능 여부만 정하며, 모든 승인 대사의 날씨·소품·업무가 참이라는 뜻은 아니다. 장면 적합성 검사는 별도로 유지한다.
이 안의 장점은 전역 일일 스케줄을 만들지 않는 정본을 유지하고, Core 원고 수정과 독립적으로 방문 상태 연결부를 준비할 수 있다는 점이다. 다만 평시 만남 기본값은 새 제품 정책이므로 Owner 확인 전 적용하지 않는다. 승인되어도 특정 사건의 부재 날짜나 업무 발생 확률까지 승인된 것으로 해석하지 않는다.
## 다음 최소 구현 단위
평시 기본 정책이 확정되면 공통 방문 상태 판정에 연결한다. 실제 사건은 위 필수 값이 갖춰진1건부터 연결하며, 저장된 방문 결과를 먼저 복원하고 신규 방문에서만 상태를 평가한다. 미확정 상황을 true로 만들거나 서로 충돌하는 사건 중 임의 우선순위를 만들지 않는다.
수용 기준: 평시 정상 방문 / 확인된 부재 / 확인된 짧은 공개 업무 / 미확인·충돌 입력 / 중간 저장·복원 / 비용 중복 없음 / 대화 기회 보존 / C01 및 기존 생활 회귀. 현재는 기획 검수와 문서화만 수행했으므로 새로운 Unity 테스트 통과 수치를 추가하지 않는다.
</content>
</page>
