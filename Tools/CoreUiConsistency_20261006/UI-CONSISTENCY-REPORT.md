# Core UI 일관성 적용 및 최종 검수 — 2026-10-06

기존 생활·방문 UI와 최신 Core UI를 동일한 색상·글꼴·패널·버튼 반응으로 맞췄습니다. Owner가 대표 기능 테스트를 확인한 상태이며, 이번 새 디자인의 체감 확인만 별도로 남깁니다.

## 변경

- GameGuiTheme에 기존 팔레트와 동일한 rounded texture factory·폰트 역할·hover/hold 버튼을 공유합니다.
- Core 화면은 기존 LifeLandscapeViewport의 scale≤1·최대1120×820·safeArea를 사용합니다. NPC 대사는 하단, 나레이션은 중앙, NPC 초상 임시는 해당 NPC 발화 차례에만 표시합니다.
- 책임 선택은 2×2, 방법/추가 행동은 2열입니다. 승인 문구 전체를 표시하며 제목·본문·선택지 모두 실제 폰트 높이로 검증했습니다.
- 진입 시 0.18초 black fade, 타이핑28문자/초 및 0.25초 후 hold4배 규칙을 유지합니다.
- 버튼 눌림은 3.5% 축소/2px 이동이며 hold 중 유지되고 복귀합니다.
- CoreProductionPlayTest의 시작/완료/저장 재시도 화면에도 같은 테마를 적용합니다.
- HalfMonth 기존 배치 변경 없이 기존 색 참조와 같은 pixel texture factory만 공유합니다.
- 포인터가 영역을 벗어나거나 focus를 잃는 것을 release로 오인하던 문제를 수정했습니다. 밖에서 release하거나 누른 채 재진입하는 동작은 취소이며 새 press/release가 필요합니다.

## 검증

| 항목 | 최종 결과 |
|---|---|
| Unity | 6000.6.0f1 / 실제 격리 graphics Play |
| Compile·Warning·Exit | 0 / 0 / 0 |
| Core 표시 경로 | C01 14 + C02 12 = 26 |
| 실제 Play·checkpoint 재개 | 4 / 2 |
| 생활 계획·활동 | 6 / 24 |
| 실제 desktop 화면 | 1280×720 / 1920×1080, 15 PNG |
| 실제 Core Repaint layout | 12 capture · safeArea/fulltext/scale |
| actual InputSystem Update 취소 | outside release + hold 재진입 2묶음 |
| Assertions | 63356; frame 반복 포함, 고유 콘텐츠 수와 구분 |
| 보호 입력 | 1161파일, 실행 전후 동일 |
| Owner Save·Production·격리 source | 동일 |
| 독립 검수 | 새15 PNG 모두 확인, blocking 잘림/겹침 없음 |
| Notion | 현재9문서·과거전문8문서 재조회 일치; 기존 native 하위 구조 보존 |

audit-01/02는 글꼴 높이 검사가 적발한 실패 기록으로 보존합니다. speaker21px의 실제 높이27.8125에 맞춰 header32로 수정한 뒤 최종 audit-03이 통과했습니다. 이전 W4 audit-05와 CoreProductionPlay audit-03은 별도 역사적 실행 근거이며 덮어쓰지 않았습니다.

800×480은 코드 geometry/font metrics 검토만 했으며 실제 Unity 화면 검증으로 확대하지 않습니다. 실제 모바일 설치·입력과 최종 아트/사운드는 후속입니다.

## 정본 및 저장

SaveVersion15·RunState 구조·승인 전문387문장/선택34개·Stable ID·Operation/Result·Job/Style·Memory·Calendar 날짜는 수정하지 않았습니다. C02 자연 달력의 exact 날짜/Window/선행조건은 Canon Handoff Gap으로 남습니다. 전용 C01→C02 handoff와 자연 Calendar 예약을 구분합니다.

## Notion 및 진행

[최신 상세 UI 보고서](https://app.notion.com/p/3f15072731a781a98b09d1b94f10b896)를 R의 첫 하위 문서로 배치했습니다. SSOT/13/13-8/13-10/Phase8/R-C/R-E의 현재 상태도 갱신했고 변경 전 전문8개는 R-F 이전 기록 아래에 보관했습니다. 승인 원고 전문 R-D는 수정하지 않았습니다.

현재 **W5 진행 중**, 완료 **W0~W4 = 5/13 = 38.46%, 약38%**입니다. 이 비율은 정본 전환 워크플로우 단계 수로 계산하며 전체 게임 제작률·출시율과 다릅니다. Owner 대표 기능은 확인받았고 이번 UI 체감과 C02 날짜 Gate가 남았습니다.

## Owner 확인

1. Unity에서 **UDT3 → Play Tests → 최신 C01 C02 통합 테스트**.
2. 이미 완료했다면 Play 종료 후 **최신 C01 C02 검수 기록 초기화**로 별도 Core 검수 슬롯만 초기화할 수 있습니다. 이번 작업에서는 Owner 저장을 초기화하지 않았습니다.
3. 대사/중앙 지문·선택 버튼·폰트·여백·hover/hold만 대표 확인합니다. 기능26경로 전체를 다시 반복할 필요 없습니다.

최종 근거: UI-ACCEPTANCE-RECEIPT.json, audit-03/runner-summary.json, graphical/core-production-play-report.json, independent-review-audit03.json 및 NOTION-PUBLICATION-VERIFICATION.json.
