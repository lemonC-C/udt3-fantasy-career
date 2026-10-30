Here is the result of "fetch" for the Page with URL https://app.notion.com/p/3d65072731a7812191edc31da302a69a as of 2026-10-07T06:43:58.005Z:
<page url="https://app.notion.com/p/3d65072731a7812191edc31da302a69a" icon="🧭">
<ancestor-path>
<parent-page url="https://app.notion.com/p/3d65072731a78183b0c1ec8d93b48f2a" title="우당탕 원정대 : 내 판타지 직업은? — 게임 기획서·SSOT"/>
</ancestor-path>
<properties>
{"title":"13. 전체 설계 워크플로우 · 결정 게이트 · 남은 과제"}
</properties>
<iconMetadata>{"type":"emoji","emoji":"🧭"}</iconMetadata>
<content>
<callout icon="🗺️" color="green_bg">
	**CURRENT — 2026-10-07 W5/W5.5 · 5/13 약38%**
	현재 C01/C02 실제 적용·Save16 Calendar 기반은 유지한다. 수호자27ID·원문/축은 채택, C05 전체78ID는 REVIEW로 분리했다. 전체C05 실제Import/Unity16경로는 아직 대기다.
	최신 단계표·완료기준·C05 체크포인트4/7·출시까지 남은 이야기/생활/카드/전투/엔딩/기기/폴리싱은 아래13-12를 먼저 읽는다. 과거13-10 전문은13-12 하위의 이전 기록으로 이동해 내용·하위페이지를 보존했다.
	단계38%는 출시 준비율이나 남은 시간의 비율이 아니다. 기존 새 Seed 대표 플레이와 체감 검토 대기를 임의 완료 처리하지 않는다.
</callout>
<page url="https://app.notion.com/p/3f15072731a7810eb1d4d3210337a7d7">13-12. CURRENT 제작 워크플로우·출시까지 남은 작업 — W7 · 7/13 약54% · 2026-10-07</page>
<callout icon="✅" color="green_bg">
	**최신 구현 — 2026-10-06 · W5 여름 Seed Calendar 자동 검수 PASS / Owner 대표 플레이 대기**
	<mention-page url="https://app.notion.com/p/3f15072731a78186a8f1f913c6ae16d1"/>
	SaveVersion16. C01은 1년차5월후반, C02는 C01 완료 후 1년차6\~8월 여섯 반달 후보 중 독립 RunSeed로 배치합니다. 기존 승인 WINDOW_Y1_C02_SUMMER를 회수했으며 신규 게임 Stable ID는 없습니다. 배치를 저장하므로 재실행해도 날짜가 바뀌지 않습니다. 기존 ‘C02 날짜 Canon Gap’ 표기는 해소되었습니다.
	최종 SeedCalendar audit-03: 실제 Play5·중단/재개3·26Core경로·8계획32활동·18화면·14layout PASS. seed1024사례/11283검사, Save16 전체회귀 regression-10의 이행30fixture·거절16·생활/NPC11묶음·전투35120검사 PASS. 컴파일 오류0·경고0. Owner 저장과 Production 실행 입력 보호 확인. 승인 원고·선택·UI 디자인은 변경하지 않았습니다.
	W0\~W4 완료5/13=38.46%≈38%, 현재 W5 대표 통합 플레이 대기. 전체 게임 제작률이 아닙니다. 새 메뉴: UDT3 → Play Tests → 최신 생활·C01 C02 통합 테스트. 전용 life_phase7_seed_owner.json 슬롯.
	다음은 새 13-11/13-11-A REVIEW에 따른 W5.5 나레이션 표시 압축·24/48활동 체감 검토 후 W6 C03 이후 확장입니다. 압축은 아직 구현하지 않았으며 REVIEW 목표를 완료로 표시하지 않습니다. W5.5는 추가 품질 Gate로13단계 분모를 늘리지 않습니다.
	이전 보고 전문은 R-F 하위 기록에 보존했습니다. 아래 작성 당시 검사 수치와 Save15 도입 설명은 과거 범위이며 위 최신 상태를 덮지 않습니다.
</callout>
<callout icon="📌" color="blue_bg">
	**최신 상태 — 2026-10-06**
	Phase 1\~7 설계/원고는 OWNER LOCKED. 실제 Unity Save16, 최신 C01/C02 Catalog 적용과 저장 이행 W4 완료. W5 기능 대표 플레이는 Owner가 확인했습니다. UI 통일 후 실제 화면 자동·독립 검수 PASS이며 C02 여름 날짜 연결은 자동 검수 PASS이며 새 통합 대표 플레이와 W5.5 체감 검토는 대기입니다.
	접수/Registry/준비 당시의 전문과 이 페이지 변경 전 전문은 삭제 없이 이전 기록으로 보관했습니다. 과거35% 설계 진척을 실제 구현률로 사용하지 않습니다.
</callout>
# 1. 최신 업데이트부터 읽기
**실행 순서의 최신 기준:** 상단 13-12를 먼저 읽습니다. 이전 13-10 전문은 13-12 하위에 보존합니다. 최신 테스트 대조·단계별 산출물·수용 기준·대사 검수·PC/모바일 기기 검사와 미확정 항목을 자세히 기록했습니다. 새 Canon 승인 또는 Unity 실행 PASS를 뜻하지 않습니다.
<mention-page url="https://app.notion.com/p/3f05072731a78133a8cae94f1d5de59b"/>
<mention-page url="https://app.notion.com/p/3f05072731a78123b978c149c4db7800"/>
<page url="https://app.notion.com/p/3db5072731a78134a85ceb67c604af19">13-7. CURRENT Unity Production Workflow v1.0 LOCKED — 설계 종료 → 작은 완성본</page>
<page url="https://app.notion.com/p/3df5072731a78135bfa5db367d0d2f6a">13-8. CURRENT Codex Production Handoff — Phase7 LOCK · Save15 · C01/C02 적용 · W5 검수 · 2026-10-06</page>
<page url="https://app.notion.com/p/3e65072731a781a0a2bbf79fabae3f35">13-9. 기억 카드 Combat System v0.2 CURRENT LOCKED — Y3+ 희귀 Encounter · 기억전투 Core Loop</page>
# 2. 최초 접수 당시 정리 — 이후 구현은 상단 최신 보고
1. Phase7 최종 TXT와 PDF 배포 정본 접수.
2. Unity 실제 경로/Save14/Bootstrap·Catalog 참조 등7개 Marker 존재 확인.
3. C01 장인·수호자 Style 의미 차이, C02 Foundation과 최신 책임 차이 확인.
4. Basic37/Deep12 전수 집계,49개 선택 원문 및 능력별 경로 검수 전문 보존.
5. 과거 인계·진행률·카드 후보 본문을 '이전 기록' 하위 메뉴로 보존.
6. 현재 구현/향후 명세/Owner 미확정안/역사 기록을 구분.
7. Registry dry-run: 392파일/107 ID, Tombstone15·미승인 후보12·C01/C02 의미 충돌14를 분리. Production 코드·Asset·Owner Save를 바꾸지 않고 다음 구현 단위의 근거를 마련.
# 3. 현재 실제 다음 순서
1. W5 기능 대표 플레이 Owner 확인 이후: 통일된 Core UI의 가독성·버튼 반응·장면 호흡만 대표 확인. 책임·방법·Basic/Deep·재개·생활 복귀는 자동 회귀를 유지합니다.
C02 여름 Calendar 연결은 승인된 여섯 후보·기존 Window ID·C01 완료 선행 조건으로 구현 및 검수했습니다. 현재 필요한 확인은 새 생활·C01 C02 통합 메뉴의 대표 플레이입니다. 그 다음에는 13-11 REVIEW의 W5.5 나레이션 압축·체감 Gate를 검토하고 W6 C03 이후 확장으로 이어갑니다. 원고·선택·점수·Stable ID를 임의 변경하지 않습니다.
1. W5의 남은 Gate를 닫고 W6 C03부터 승인 원고·데이터·경로·저장·실제 화면을 같은 방식으로 확장.
2. 생활8모드·세계조건과 자연관계, 실제 Capture/카드 보유·편성, Y3+본편 전투, C19/C20·엔딩으로 연결.
3. 5년/PC·모바일 검수와 최종 폴리싱. 단계별 상세는 13-10 및 <mention-page url="https://app.notion.com/p/3f15072731a781d2a5eec34463aa8a26"/>를 따릅니다.
# 4. 아직 확정하거나 완료라고 쓰면 안 되는 항목
- 능력 카드1장의 적용 단위와 여섯 콘텐츠 획득 조건.
- Registry v6 전체 최종 LOCK, 전체 세계 Calendar, 전체 C01\~C20 Unity 구현 완료. SaveVersion16와 최신 C01/C02 실제 적용은 이번 W4에서 완료됐습니다.
- 문서 수량/설계 검수만 근거로 242경로·100Finale·10,000seed 실행 QA PASS 선언.
- C02 과거 발명가 이력을 새 연금술사 이력으로 일괄 치환.
- 새 대사·미확정 Stable ID/정확 Location ID의 추정 생성.
# 5. 제작 기준 문서
다음 문서는 각자 적용 범위를 가진 기존 근거입니다. '2년' 등 과거 설계가 현재5년 정본과 충돌하면 현재 정본을 우선합니다. 승인된 세부 계약은 제목의 날짜만으로 폐기하지 않습니다.
<page url="https://app.notion.com/p/3d65072731a781778169f44666d44f2d">13-1. 2년·192 Activity 재설계 개발 로드맵 v0.1</page>
<page url="https://app.notion.com/p/3d75072731a7817bbb76caab140bedeb">13-2. Narrative Content Production Workflow v1.2 — SSOT Integration → C01 Reference → Core20</page>
<page url="https://app.notion.com/p/3d85072731a7811abb68f210ca495f3f">13-3. 통합 설계 감사 · 구현 알고리즘 · 앞으로의 제작 워크플로우 v1.0</page>
<page url="https://app.notion.com/p/3d85072731a781b995f5ef16000eefbb">13-4. 현행 정본 통합 설계 명세 v2.0 LOCKED — 5년·480 Activity·20 Core·8 Mode·World-first</page>
<page url="https://app.notion.com/p/3d85072731a78153b7afdd52cdeeb366">13-5. Historical → Current Migration Map v1.0 — 구형 구조 폐기·유지·대체 근거</page>
<page url="https://app.notion.com/p/3da5072731a7816585a4dd26000d46fc">13-6. CURRENT Narrative Development Workflow v2.0 LOCKED — Story Canon → Core20 → Reference Core → Branch</page>
# 6. 이전 기록
단계별5%/90%/100% 경과와 과거 블로커 로그를 아래 메뉴에 전문 보존했습니다. 현재 상태를 찾을 때 과거 중간 점검을 최신 지시로 사용하지 않습니다.
<page url="https://app.notion.com/p/3f05072731a781af963dd9e29a28e4f1">이전 기록 — Workflow 진행 로그 · 2026-10-06 정리 전</page>
<page url="https://app.notion.com/p/3f15072731a781f48ef5c882971890c2">13-11. Player Experience Reinforcement v0.1 — W6 전 체감·개인화·연출 보강 REVIEW</page>
</content>
</page>
