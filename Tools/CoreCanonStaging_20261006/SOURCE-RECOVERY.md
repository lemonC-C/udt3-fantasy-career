# C01/C02 검증 오류 대장 출처 회수 — 2026-10-06

상태: **PREPARED / SOURCE RECOVERY**. 기존 승인 존재를 복구하는 읽기 검토이며, Runtime 동기화·새 ID 승인·Registry v6 LOCK·Save 변경을 실행한 자료가 아니다.

audit-02의 미등록 참조 13건은 모두 기존 C01 Runtime Sample LOCKED 본문에서 정확한 문자열을 찾았다. 따라서 이 13건은 정본에 없는 신규 ID가 아니라 W1 출처 대장 범위의 누락이었다. LOCAL/CURRENT_APPROVAL_UNVERIFIED의 고유 82개 중 73개의 exact 승인 근거를 추가 회수했다. 합계 고유 95개 중 86개(참조 발생 195건)를 회수했고, 9개(24건)는 exact 채택 근거가 남는다.

**승인 존재와 최신 의미 유효성은 분리한다.** C01 A 장인 J/P·B 수호자 S/N의 old Style ID가 과거 Sample에서 승인됐다는 사실은 확인됐다. 현재 장인 S/N·수호자 J/P로 같은 ID를 재해석하거나 저장 Observation을 바꾸는 승인은 아니다. C02 v1 B=Guardian/D=Inventor는 역사 이력이고 v2에서 B=Leader/D=Messenger로 의미가 바뀌었다. v2의 B E/I·C J/P도 최신 Phase7의 B T/F·C E/I보다 오래된 층이다.

## 1. 조사와 검증 범위

- Notion access 조회: AI 검색은 plan_required여서 keyword 검색을 사용했다. 관련 Notion 18페이지를 fresh fetch했다.
- C01/C02 Runtime Sample, Registry, Contract 6개 primary fetch를 `notion-sources/`에 원문 JSON으로 보존했다. 추가 12페이지 원문은 `source-recovery.json.sources`에 함께 보존했다.
- 기존 승인/위임된 로컬 Addenda·생활 연결표 10개를 확인했고, 이전 대장 SHA와 현재 파일 SHA는 10/10 일치했다. 이 자료의 960 NPC 실행 ID와 생활 ID는 해당 범위로만 보존한다. Core ID 승인으로 확대하지 않는다.
- C01/Unity/캐릭터 기획 채팅 JSON 3개도 이전 다운로드 경로 대신 현재 N 드라이브 파일을 확인했다. 남은 9개 exact 문자열을 찾지 못했다. 이 기록 안의 과거 지시는 현재 실행 명령이 아니다.
- 로컬 Builder·Asset 정의·이전 테스트 통과·접두사 규칙만으로 승인 상태를 승격하지 않았다. 표시에 사용한 순번으로 C01 A/B 슬롯을 교환하지 않았다.
- Notion native verification state는 unverified로 돌아왔으며 문서의 명시적 Owner 승인 문구와 별개다. truncated/unknown-block 수치는 응답에 없었고 18페이지 모두 content/page 종료 태그를 확인했다. 반환되지 않은 값을 0/false로 단정하지 않는다.

## 2. 미등록 13개 — 기존 승인 출처 확인

| ID | 종류 | 승인 출처의 정확 항목 | 현재 연결 시 주의 |
| --- | --- | --- | --- |
| `CUE_C01_BLOCKAGE_SHIFT` | SceneCue | [C01 Runtime Sample](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 106행 | C01 §5 sceneCueIds exact 승인. Actor/환경 연출 참조이며 JobEvidence write 근거로 사용하지 않는다. |
| `CUE_C01_COACHMAN_CART` | SceneCue | [C01 Runtime Sample](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 116행 | C01 §5 sceneCueIds exact 승인. Actor/환경 연출 참조이며 JobEvidence write 근거로 사용하지 않는다. |
| `CUE_C01_DEBORAH_FIRST_AID` | SceneCue | [C01 Runtime Sample](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 114행 | C01 §5 sceneCueIds exact 승인. Actor/환경 연출 참조이며 JobEvidence write 근거로 사용하지 않는다. |
| `CUE_C01_HORSE_STOPS` | SceneCue | [C01 Runtime Sample](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 105행 | C01 §5 sceneCueIds exact 승인. Actor/환경 연출 참조이며 JobEvidence write 근거로 사용하지 않는다. |
| `CUE_C01_OVERFLOW_SPREAD` | SceneCue | [C01 Runtime Sample](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 107행 | C01 §5 sceneCueIds exact 승인. Actor/환경 연출 참조이며 JobEvidence write 근거로 사용하지 않는다. |
| `CUE_C01_TIMOTHY_OBSERVE` | SceneCue | [C01 Runtime Sample](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 115행 | C01 §5 sceneCueIds exact 승인. Actor/환경 연출 참조이며 JobEvidence write 근거로 사용하지 않는다. |
| `CUE_C01_URIYA_SAFETY` | SceneCue | [C01 Runtime Sample](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 113행 | C01 §5 sceneCueIds exact 승인. Actor/환경 연출 참조이며 JobEvidence write 근거로 사용하지 않는다. |
| `FLAG_PROLOGUE_COMPLETE` | WorldFlag | [C01 Runtime Sample](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 1. CoreEventDefinition · 본문 25행 | C01 §1 선행조건에 명시된 기존 LOCKED Flag다. 실제 온보딩 완료 write의 구현 유무와는 별개이며 테스트를 위해 완료를 추정하지 않는다. |
| `TXT_C01_RESP_A` | TextKey | [C01 Runtime Sample](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 6. Responsibility Choice Set · 본문 141행 | C01 §6의 displayTextKey exact 승인 회수. 새 Phase7 한국어 문구와 직업 의미를 맞춘 연결표가 필요하며 옛 표시문구를 현행으로 복사하지 않는다. |
| `TXT_C01_RESP_B` | TextKey | [C01 Runtime Sample](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 6. Responsibility Choice Set · 본문 148행 | C01 §6의 displayTextKey exact 승인 회수. 새 Phase7 한국어 문구와 직업 의미를 맞춘 연결표가 필요하며 옛 표시문구를 현행으로 복사하지 않는다. |
| `TXT_C01_RESP_C` | TextKey | [C01 Runtime Sample](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 6. Responsibility Choice Set · 본문 155행 | C01 §6의 displayTextKey exact 승인 회수. 새 Phase7 한국어 문구와 직업 의미를 맞춘 연결표가 필요하며 옛 표시문구를 현행으로 복사하지 않는다. |
| `TXT_C01_RESP_D` | TextKey | [C01 Runtime Sample](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 6. Responsibility Choice Set · 본문 162행 | C01 §6의 displayTextKey exact 승인 회수. 새 Phase7 한국어 문구와 직업 의미를 맞춘 연결표가 필요하며 옛 표시문구를 현행으로 복사하지 않는다. |
| `WINDOW_Y1_C01_SPRING` | WindowRule | [C01 Runtime Sample](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 1. CoreEventDefinition · 본문 22행 | C01 §1 기존 승인 WindowRule ID. 최신 Calendar의 정확 슬롯·progress gate 구현 완료를 의미하지 않는다. |

13개는 CUE 7개, 책임 표시 TextKey 4개, WindowRule 1개, WorldFlag 1개다. Flag의 실제 완료 write·Window 배치·연출 실행 기능까지 이번 출처 회수로 구현된 것은 아니다.

## 3. 회수한 86개 exact 문자열 전체

| ID | 종류 | audit 발생 수 | primary 승인 항목 | 최신 의미 판정 |
| --- | --- | --- | --- | --- |
| `CHO_C01_A_STYLE_J` | Choice | 4 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 7. Branch A — Artisan / J-P / Craft16→28 · 본문 190행 | 과거 승인 회수 · 현재 Style 의미 충돌 유지 |
| `CHO_C01_A_STYLE_P` | Choice | 4 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 7. Branch A — Artisan / J-P / Craft16→28 · 본문 191행 | 과거 승인 회수 · 현재 Style 의미 충돌 유지 |
| `CHO_C01_B_STYLE_N` | Choice | 4 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 8. Branch B — Guardian / S-N / Stamina16 · 본문 253행 | 과거 승인 회수 · 현재 Style 의미 충돌 유지 |
| `CHO_C01_B_STYLE_S` | Choice | 4 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 8. Branch B — Guardian / S-N / Stamina16 · 본문 252행 | 과거 승인 회수 · 현재 Style 의미 충돌 유지 |
| `CHO_C01_RESP_A` | Choice | 4 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 6. Responsibility Choice Set · 본문 125행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `CHO_C01_RESP_B` | Choice | 4 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 6. Responsibility Choice Set · 본문 126행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `CHO_C01_RESP_C` | Choice | 4 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 6. Responsibility Choice Set · 본문 127행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `CHO_C01_RESP_D` | Choice | 4 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 6. Responsibility Choice Set · 본문 128행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `CUE_C01_BLOCKAGE_SHIFT` | SceneCue | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 106행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `CUE_C01_COACHMAN_CART` | SceneCue | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 116행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `CUE_C01_DEBORAH_FIRST_AID` | SceneCue | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 114행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `CUE_C01_HORSE_STOPS` | SceneCue | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 105행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `CUE_C01_OVERFLOW_SPREAD` | SceneCue | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 107행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `CUE_C01_TIMOTHY_OBSERVE` | SceneCue | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 115행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `CUE_C01_URIYA_SAFETY` | SceneCue | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 113행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `DLG_C01_A_APPROACH` | Dialogue | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 7. Branch A — Artisan / J-P / Craft16→28 · 본문 180행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `DLG_C01_ACTOR_AUTONOMY` | Dialogue | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 111행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `DLG_C01_NAME_ASK_VARIANT` | Dialogue | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 13. Name Recognition Graph · 본문 343행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `DLG_C01_NAME_BEAT` | Dialogue | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 13. Name Recognition Graph · 본문 340행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `DLG_C01_NAME_KNOWN_VARIANT` | Dialogue | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 13. Name Recognition Graph · 본문 342행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `DLG_C01_OPEN_WALK` | Dialogue | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 99행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `DLG_C01_SIGNAL_CART_STOPS` | Dialogue | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 103행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `FLAG_PROLOGUE_COMPLETE` | WorldFlag | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 1. CoreEventDefinition · 본문 25행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `GATE_C01_A_CRAFT_BASIC` | StatGate | 3 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) Basic Gate · 본문 201행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `GATE_C01_A_CRAFT_DEEP` | StatGate | 3 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) Deep Gate · 본문 218행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `GATE_C01_B_STAMINA_BASIC` | StatGate | 3 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) Basic Gate · 본문 261행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_A_APPROACH` | Node | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 6. Responsibility Choice Set · 본문 143행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_A_BASIC_ACTION` | Node | 3 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) Basic Gate · 본문 205행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_A_BASIC_GATE` | Node | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) Basic Gate · 본문 200행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_A_DEEP_ACTION` | Node | 3 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) Deep Gate · 본문 222행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_A_DEEP_GATE` | Node | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) Basic Action · 본문 213행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_A_RESULT_BASIC` | Node | 4 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) Deep Gate · 본문 223행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_A_RESULT_BASIC_SKIPPED` | Node | 4 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) Basic Gate · 본문 206행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_A_RESULT_DEEP` | Node | 4 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) Deep Action · 본문 230행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_A_STYLE` | Node | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 7. Branch A — Artisan / J-P / Craft16→28 · 본문 181행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_A_STYLE_RESULT` | Node | 4 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 7. Branch A — Artisan / J-P / Craft16→28 · 본문 193행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_AUTONOMY_02` | Node | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 108행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_B_APPROACH` | Node | 3 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 6. Responsibility Choice Set · 본문 150행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_B_RESULT_STYLE_ONLY` | Node | 4 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) Basic Gate · 본문 266행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_B_STYLE` | Node | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 8. Branch B — Guardian / S-N / Stamina16 · 본문 243행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_C_APPROACH` | Node | 3 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 6. Responsibility Choice Set · 본문 157행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_C_EXECUTE` | Node | 4 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 9. Branch C — Trader / J-P / No Stat · 본문 286행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_C_RESULT` | Node | 4 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 9. Branch C — Trader / J-P / No Stat · 본문 286행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_C_STYLE` | Node | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 9. Branch C — Trader / J-P / No Stat · 본문 274행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_COMPLETE` | Node | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 13. Name Recognition Graph · 본문 346행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_D_APPROACH` | Node | 3 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 6. Responsibility Choice Set · 본문 164행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_D_EXECUTE` | Node | 4 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 10. Branch D — Messenger / T-F / No Stat · 본문 304행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_D_RESULT` | Node | 4 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 10. Branch D — Messenger / T-F / No Stat · 본문 304행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_D_STYLE` | Node | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 10. Branch D — Messenger / T-F / No Stat · 본문 292행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_NAME_00` | Node | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 13. Name Recognition Graph · 본문 339행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_OPEN_00` | Node | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 1. CoreEventDefinition · 본문 30행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_RESP_03` | Node | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 117행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C01_SIGNAL_01` | Node | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 100행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C02_A_ENTER` | Node | 2 | [C02 Runtime v2](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0?pvs=204) 3. Responsibility v2 — Branch Slot ID 유지, Job 의미 최신화 · 본문 33행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C02_A_STYLE` | Node | 2 | [C02 Runtime v2](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0?pvs=204) 5. Branch A — 장인 / J-P / 재주16→28 · 본문 49행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C02_ASSIGN_01` | Node | 2 | [C02 Runtime v2](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0?pvs=204) 2. Common Graph — 기존 Anchor 유지 · 본문 26행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C02_B_ENTER` | Node | 2 | [C02 Runtime v2](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0?pvs=204) 3. Responsibility v2 — Branch Slot ID 유지, Job 의미 최신화 · 본문 34행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C02_B_STYLE` | Node | 2 | [C02 Runtime v2](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0?pvs=204) 6. Branch B — 지도자 / E-I / Stat 없음 · 본문 67행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C02_C_ENTER` | Node | 2 | [C02 Runtime v2](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0?pvs=204) 3. Responsibility v2 — Branch Slot ID 유지, Job 의미 최신화 · 본문 35행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C02_C_STYLE` | Node | 2 | [C02 Runtime v2](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0?pvs=204) 7. Branch C — 상인 / J-P / Stat 없음 · 본문 78행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C02_D_ENTER` | Node | 2 | [C02 Runtime v2](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0?pvs=204) 3. Responsibility v2 — Branch Slot ID 유지, Job 의미 최신화 · 본문 36행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C02_D_STYLE` | Node | 2 | [C02 Runtime v2](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0?pvs=204) 8. Branch D — 전령 / J-P / Stat 없음 · 본문 88행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C02_OPEN_00` | Node | 2 | [C02 Runtime v2](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0?pvs=204) 1. CoreEventDefinition v2 · 본문 21행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C02_RESP_04` | Node | 2 | [C02 Runtime v2](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0?pvs=204) 2. Common Graph — 기존 Anchor 유지 · 본문 29행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C02_STATE_02` | Node | 2 | [C02 Runtime v2](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0?pvs=204) 2. Common Graph — 기존 Anchor 유지 · 본문 27행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `N_C02_VISUAL_SEED_03` | Node | 2 | [C02 Runtime v2](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0?pvs=204) 2. Common Graph — 기존 Anchor 유지 · 본문 28행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `OP_C01_A_ADD_JOB` | ResultOperation | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) Primary Job write 위치 — LOCKED · 본문 170행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `OP_C01_A_STYLE_J` | ResultOperation | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 7. Branch A — Artisan / J-P / Craft16→28 · 본문 195행 | 과거 승인 회수 · 현재 Style 의미 충돌 유지 |
| `OP_C01_A_STYLE_P` | ResultOperation | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 7. Branch A — Artisan / J-P / Craft16→28 · 본문 196행 | 과거 승인 회수 · 현재 Style 의미 충돌 유지 |
| `OP_C01_B_ADD_JOB` | ResultOperation | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) Primary Job write 위치 — LOCKED · 본문 171행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `OP_C01_B_STYLE_N` | ResultOperation | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 8. Branch B — Guardian / S-N / Stamina16 · 본문 257행 | 과거 승인 회수 · 현재 Style 의미 충돌 유지 |
| `OP_C01_B_STYLE_S` | ResultOperation | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 8. Branch B — Guardian / S-N / Stamina16 · 본문 256행 | 과거 승인 회수 · 현재 Style 의미 충돌 유지 |
| `OP_C01_C_ADD_JOB` | ResultOperation | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) Primary Job write 위치 — LOCKED · 본문 172행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `OP_C01_D_ADD_JOB` | ResultOperation | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) Primary Job write 위치 — LOCKED · 본문 173행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `OP_C01_SET_LOCAL_NAME_MEMORY` | ResultOperation | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 13. Name Recognition Graph · 본문 345행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `SET_C01_A_STYLE_JP` | ChoiceSet | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 7. Branch A — Artisan / J-P / Craft16→28 · 본문 184행 | 과거 승인 회수 · 현재 Style 의미 충돌 유지 |
| `SET_C01_B_STYLE_SN` | ChoiceSet | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 8. Branch B — Guardian / S-N / Stamina16 · 본문 246행 | 과거 승인 회수 · 현재 Style 의미 충돌 유지 |
| `SET_C01_C_STYLE_JP` | ChoiceSet | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 9. Branch C — Trader / J-P / No Stat · 본문 277행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `SET_C01_D_STYLE_TF` | ChoiceSet | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 10. Branch D — Messenger / T-F / No Stat · 본문 295행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `SET_C01_RESP` | ChoiceSet | 2 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 5. Common Opening Graph · 본문 120행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `SET_C02_RESP` | ChoiceSet | 2 | [C02 Runtime v2](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0?pvs=204) 2. Common Graph — 기존 Anchor 유지 · 본문 30행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `TXT_C01_RESP_A` | TextKey | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 6. Responsibility Choice Set · 본문 141행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `TXT_C01_RESP_B` | TextKey | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 6. Responsibility Choice Set · 본문 148행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `TXT_C01_RESP_C` | TextKey | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 6. Responsibility Choice Set · 본문 155행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `TXT_C01_RESP_D` | TextKey | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 6. Responsibility Choice Set · 본문 162행 | 기존 승인 회수 · 연결/저장 검수 별도 |
| `WINDOW_Y1_C01_SPRING` | WindowRule | 1 | [C01 Runtime v1](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) 1. CoreEventDefinition · 본문 22행 | 기존 승인 회수 · 연결/저장 검수 별도 |

C02 14개는 v1과 v2에서 모두 유지 가능성을 확인했다. v1을 최신 의미의 권위로 사용하지 않는다. 각 항목의 `sourceRefs`에는 v2/Registry/Contract에도 exact 출현이 있으면 함께 기록했다. C01은 72개다.

## 4. 남은 exact ID Canon Handoff Gap — 9개

| ID | 종류 | audit 발생 수 | 이미 승인된 의미 | 남은 것 |
| --- | --- | --- | --- | --- |
| `CHO_C01_C_STYLE_J` | Choice | 4 | 상인 J/P | 이 정확한 문자열의 채택/인계 근거 미회수. 현재 local 정의 보존, 승인 자동 승격 금지. |
| `CHO_C01_C_STYLE_P` | Choice | 4 | 상인 J/P | 이 정확한 문자열의 채택/인계 근거 미회수. 현재 local 정의 보존, 승인 자동 승격 금지. |
| `CHO_C01_D_STYLE_F` | Choice | 4 | 전령 T/F | 이 정확한 문자열의 채택/인계 근거 미회수. 현재 local 정의 보존, 승인 자동 승격 금지. |
| `CHO_C01_D_STYLE_T` | Choice | 4 | 전령 T/F | 이 정확한 문자열의 채택/인계 근거 미회수. 현재 local 정의 보존, 승인 자동 승격 금지. |
| `N_C01_B_BASIC_GATE` | Node | 4 | 수호자 체력16 Basic Gate | 이 정확한 문자열의 채택/인계 근거 미회수. 현재 local 정의 보존, 승인 자동 승격 금지. |
| `OP_C01_C_STYLE_J` | ResultOperation | 1 | 상인 J/P | 이 정확한 문자열의 채택/인계 근거 미회수. 현재 local 정의 보존, 승인 자동 승격 금지. |
| `OP_C01_C_STYLE_P` | ResultOperation | 1 | 상인 J/P | 이 정확한 문자열의 채택/인계 근거 미회수. 현재 local 정의 보존, 승인 자동 승격 금지. |
| `OP_C01_D_STYLE_F` | ResultOperation | 1 | 전령 T/F | 이 정확한 문자열의 채택/인계 근거 미회수. 현재 local 정의 보존, 승인 자동 승격 금지. |
| `OP_C01_D_STYLE_T` | ResultOperation | 1 | 전령 T/F | 이 정확한 문자열의 채택/인계 근거 미회수. 현재 local 정의 보존, 승인 자동 승격 금지. |

C01 Runtime Sample §9/§10은 C/D 축·행동과 Style 후의 Execute/Result를 승인하지만 Choice/Operation exact 이름 8개를 열거하지 않는다. §8은 `GATE_C01_B_STAMINA_BASIC`를 승인하지만 진행 Node `N_C01_B_BASIC_GATE`를 열거하지 않는다. C01 Candidate/Branch 원고/최신 Y1 Style/Wiring에도 해당 exact 이름이 없다. 대표 exact Notion 검색 3종은 W1 검사 전문만 반환했다.

이 결과는 “이름 승인이 어디에도 없었다”는 전역 부재 판정이 아니다. 조사한 원문에서 채택 근거를 회수하지 못했다는 판정이다. Builder/선택 UI가 실제로 작동한다는 이유로 ID를 승인 처리하지 않는다. 새 ID 후보를 만들어 대체하지도 않는다.

## 5. 최신 의미와 남겨야 하는 별도 공백

- C01 기존 A/B Style ID 10개는 과거 승인 문자열로 대장 복구가 가능하다. 최신 장인 S/N·수호자 J/P의 target exact ChoiceSet/Choice/Operation 연결은 별도 공백이다. 현재 ID를 이름만 바꿔 치환하지 않는다.
- C01 책임 A=장인/B=수호자와 관련 Result/Gate/가이오 Branch Memory의 저장 의미는 유지한다. 최신 한국어 원고에서 수호자가 먼저 표시됐다는 사실은 A/B ID 교환 근거가 아니다.
- C02 v2의 B/D 새 Job Operation은 Registry v5에서 명시 승인됐으며 옛 OP_C02_B_ADD_JOB/OP_C02_D_ADD_JOB는 Tombstone다. old receipt를 새 Leader/Messenger로 재사용하지 않는다.
- 최신 C02 B T/F·C E/I의 exact 이름들은 Registry v6 REVIEW의 명시 목표다. v6 REVIEW를 최종 LOCK으로 올리지 않는다. 구 v2의 E/I·J/P 승인으로 새 뜻을 승인했다고 쓰지 않는다.
- C02 Visual Seed는 기존 CUE_C02_ERASED_MARK_01 유지. Memory/Flag/Journal 0. Core 완료로 Trust/Stage2를 만들지 않는다.
- source의 old Save3/Save8 및 Registry 버전 기록은 시점별 기록이다. 현재 프로젝트 SaveVersion14를 낮추거나 source의 버전을 코드에 그대로 복사하지 않는다.

## 6. 원문 SHA와 보존 위치

`rawFetchTextSha256`는 Notion 응답 text 필드의 정확 UTF-8 bytes, `contentSha256`는 `<content>`와 `</content>` 사이 본문의 정확 UTF-8 bytes, `cacheFileSha256`는 primary JSON 캐시 파일 bytes의 SHA-256이다. fetch wrapper 날짜와 본문 변경을 구분할 수 있도록 셋을 나눴다. 아래 표는 본문 SHA이며 전체 wrapper/JSON bytes SHA는 JSON 전문에 있다.

| Source | 승인/시점 상태 | 본문 SHA-256 |
| --- | --- | --- |
| [🌊 11-3-4. C01 Runtime Data Sample v1.0 LOCKED — EV_CORE_C01 Full Graph](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b?pvs=204) | OWNER_APPROVED_LOCKED_REFERENCE_OR_CONTENT | `85f3faa577ad4b72109295a732f45ca8090c77519c64e3c8d92ca24ffa5bad7f` |
| [📦 11-3-5. C02 Runtime Data Sample v1.0 LOCKED — EV_CORE_C02 Full Graph](https://app.notion.com/p/3db5072731a781c99ce2f0532b9987d9?pvs=204) | OWNER_APPROVED_HISTORICAL_IMPLEMENTATION_SNAPSHOT | `7f31d2094cea5bbb52adc01fa189ff7b4ebb4eba7bc67bc1d1b5bfe58231f6fc` |
| [📦 11-3-5B. C02 Runtime Data Sample v2.0 LOCKED — Final Authoring Sync](https://app.notion.com/p/3e65072731a781de987ac24e63363ec0?pvs=204) | OWNER_APPROVED_LOCKED_REFERENCE_OR_CONTENT | `7b3fff66d955c13290adabf06e4d4a1f86ad02228bf61199a814c5e7253bfee0` |
| [🪪 11-3-2. Enum Stable ID Registry v1.0 LOCKED — Core20 Implementation Data Pack Step 1](https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910?pvs=204) | OWNER_APPROVED_LOCKED_REFERENCE_OR_CONTENT | `8a83d2276269540c6785c7008d8aa964aa6344d8d6a39e8bf2f77c4d85faafca` |
| [🧩 11-3-1. Core20 Runtime · Data Handoff Contract v1.0 LOCKED — C01/C02 Reference · C19/C20 Exception](https://app.notion.com/p/3da5072731a7811ca02ae026a536d3ec?pvs=204) | OWNER_APPROVED_LOCKED_REFERENCE_OR_CONTENT | `bbca80955086e5fd4db8f6444d7552b2a9821e17f1106fc28a5625cdcb14abbf` |
| [🪪 11-4-C. Stable ID Registry v6 Migration Spec v0.1 REVIEW — Alchemist · C02 Style · C20 Payoff](https://app.notion.com/p/3f05072731a781ab9b62ea1454c6d1ea?pvs=204) | REVIEW_NOT_FINAL_LOCK | `781767bbc4b8d6c31c9e809f61cdd3c1ac2525b794608a6884c113497ce5cfbf` |
| [🧭 14-9-1. C01 Phase 7 Style 2-Choice Reference v1.0 LOCKED — 4-Choice Archive 보존](https://app.notion.com/p/3da5072731a781dea12ede58f8ffd91c?pvs=204) | OWNER_APPROVED_LOCKED_REFERENCE_OR_CONTENT | `4d590a45a90336dc66f07c6b117fc6d7ee93570e0324e006a49db897a22f4644` |
| [📦 14-9-4. C01 C 교역가 Branch Reference v1.0 LOCKED — J/P 3점 · 2차 종료](https://app.notion.com/p/3da5072731a7817b837bde259041f7d7?pvs=204) | OWNER_APPROVED_LOCKED_REFERENCE_OR_CONTENT | `27713cafe126009d0314d2231321a47b9e426ee097c786f98cbc5a1852b790c8` |
| [📣 14-9-5. C01 D 전령 Branch Reference v1.0 LOCKED — T/F 3점 · 2차 종료](https://app.notion.com/p/3da5072731a781d280ceda6bc4a82fd4?pvs=204) | OWNER_APPROVED_LOCKED_REFERENCE_OR_CONTENT | `6e8ab2ac35de80e26601200dc8422f00aa83ebf500cc3f1b41a2a1778bf548fe` |
| [🛡️ 14-9-3. C01 B 수호자 Branch Reference v1.0 LOCKED — S/N 3점 · 체력 Basic · No Deep](https://app.notion.com/p/3da5072731a78142bb4ad4a575befe2d?pvs=204) | OWNER_APPROVED_LOCKED_REFERENCE_OR_CONTENT | `8a46851c9de0e47cdbdef3390a07f431c0c88b97a69251f7a8c0a42cd4bd25f1` |
| [🌱 06-6-Y1. C01~C04 Primary Style v1.0 OWNER APPROVED — 16 Axis · 32 Buttons LOCKED](https://app.notion.com/p/3ef5072731a781eb9942deaa959f0122?pvs=204) | OWNER_APPROVED_LOCKED_REFERENCE_OR_CONTENT | `ca1579af026528b6abc1281d03e7a843b31f786f093fd10222642d26b9376d04` |
| [📦 06-10-C02. C02 Result · Reward · Memory · Callback Wiring v1.0 OWNER APPROVED — Reward NONE LOCKED](https://app.notion.com/p/3f05072731a7818785fef5be23bdffbd?pvs=204) | OWNER_APPROVED_LOCKED_REFERENCE_OR_CONTENT | `23f56479b23e9b0bcf531097892813418f75cba0a3264338e62b88d29edf1c1c` |
| [💧 06-10-C01. C01 Result · Memory · Callback Wiring v1.0 OWNER APPROVED — Reward NONE LOCKED](https://app.notion.com/p/3f05072731a7815b839be18e2284adb4?pvs=204) | OWNER_APPROVED_LOCKED_REFERENCE_OR_CONTENT | `35c1046d2528d1305f59347fa2f5a798311543aa51ba9c13797207638d966ef2` |
| [🌊 11-3-4. C01 Runtime Data Sample v0.1 CANDIDATE — EV_CORE_C01 End-to-End](https://app.notion.com/p/3da5072731a781b6993ae9c80543ace4?pvs=204) | CANDIDATE_NOT_APPROVAL | `bfcac867c2b5fb8ae5a27b210c8071256e90e316b6c50a6ccb910491358b28f9` |
| [📦 06-10-C02M. C02 Runtime Result · Memory Migration Audit v1.0 PASS — STYLE REPLACEMENT](https://app.notion.com/p/3f05072731a78169aa33eb9457a9bfde?pvs=204) | OWNER_APPROVED_LOCKED_REFERENCE_OR_CONTENT | `1d4cff538157abfa636266eb4a844f638cf51dde2276933d63269e34ad6b99b4` |
| [🌊 14-9. C01 「물이 넘친 날」 Reference Core v2.0 LOCKED — Full Vertical Slice](https://app.notion.com/p/3da5072731a7813bb1c3e859628572e5?pvs=204) | OWNER_APPROVED_LOCKED_REFERENCE_OR_CONTENT | `e5e693d8ca27b7ad9ed4ef87d4a772deccad84f0efa1479b05480b62c95daa81` |
| [🎬 14-9-8. C01 Dialogue · Scene Script Vertical Slice v1.0 LOCKED — 실제 플레이 대본](https://app.notion.com/p/3da5072731a78104826ecd45881c8d1b?pvs=204) | OWNER_APPROVED_LOCKED_REFERENCE_OR_CONTENT | `acd69f0952c473dfb3a27cf1633d92bf55d8812b1b6973f0431a175dcedd61f0` |
| [✅ 05-10-4. CURRENT C01~C18 Final Responsibility Matrix v1.0 OWNER APPROVED — 10직업+Temporal LOCKED](https://app.notion.com/p/3ef5072731a781ff8a74e1ae6f9073c2?pvs=204) | OWNER_APPROVED_LOCKED_REFERENCE_OR_CONTENT | `165a2873cb5b8765dc42c4dab2187aa5b7c4d7cc48f930c2a49b8a16e6128c02` |

## 7. 다음 연결 작업에 넘기는 자료

`source-recovery.json.resolved`의 86개는 **기존 승인 존재**를 회수한 근거 목록이다. 미회수 9개를 승인값으로 포함하지 않으며 현재 의미 충돌 10개를 활성 target으로 바꾸지 않는다. 각 값의 `sourceRefs`에 페이지·항목·원문 줄·excerpt·SHA를 기록했다. `sources`와 `notion-sources`가 재검수 원문이다.

현재 Asset/Builder/공통 Runtime/Save/Owner 파일/Notion은 이 검토에서 수정하지 않았다. root가 source-ledger를 근거 범위대로 보완하고 새 Unity dry-run으로 오류 감소와 남은 의미 충돌을 검증해야 한다. 이 출처 검토만으로 Catalog PASS나 Core 제작 완료를 선언하지 않는다.
