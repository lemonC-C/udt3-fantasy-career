# C01/C02 구현 진입 전 Canon Handoff Gap — Owner 검토

2026-10-06. **검토 자료이며 이 문서로 ID를 승인하거나 Runtime에 등록하지 않는다.** 승인된 책임 원고·Job 의미·Style 축·능력 Gate를 다시 설계하지 않는다. 실행에 필요한 정확 ID 연결과 기존 저장의 해석을 구분한다.

기존 Owner 지시: “LOCKED Stable ID가 없으면 절대 임의로 만들지 말고 ‘Canon Handoff Gap’으로 보고한 뒤 Owner 승인을 기다려.” 아래 공백은 그 지시 때문에 실제 Core Import 전에 닫아야 한다. 일반 코드 구현·검증·노션 업데이트 권한을 다시 요청하는 자료가 아니다.

## 1. C01 장인·수호자의 최신 Style 연결

| 책임 의미 | 확정된 최신 축 | 기존 구현 identity | 아직 없는 최신 exact 연결 |
| --- | --- | --- | --- |
| 장인 | AXIS_SN / STYLE_S · STYLE_N | A / CHO_C01_RESP_A / JOB_ARTISAN | 새 축을 받을 Set 1·Choice 2·Style Operation 2의 정확 ID와 Action 연결 |
| 수호자 | AXIS_JP / STYLE_J · STYLE_P | B / CHO_C01_RESP_B / JOB_GUARDIAN | 새 축을 받을 Set 1·Choice 2·Style Operation 2의 정확 ID와 Action 연결 |

기존 A=장인·B=수호자 승인 출처는 회수했다. TXT 표시 1=수호자·2=장인을 근거로 A/B를 서로 바꾸지 않는다. 과거 장인의 J/P, 수호자의 S/N Choice/Operation을 새 역할의 값으로 옮기지 않는다. 새 ID 10개가 필요할 수 있으나 승인 원문에 없는 이름을 여기서 생성하지 않았다. 기존 공유 Node를 유지할 수 있는지와 새 Choice/Operation에 연결할 정확한 경로는 함께 검토한다.

관련 원문: [기존 C01 LOCKED Sample](https://app.notion.com/p/3da5072731a781d6ad5aef8e67adba5b), [최신 Y1 Style](https://app.notion.com/p/3ef5072731a781eb9942deaa959f0122), [최신 C01 Result/Memory Wiring](https://app.notion.com/p/3f05072731a7815b839be18e2284adb4).

## 2. 코드에 사용 중인 C01 ID 9개의 채택 근거

아래는 실제 기존 문자열이다. 새 이름 후보가 아니며 ‘Canon에 없다’고 단정하지 않는다. 조사한 LOCKED 문서·채팅·승인 연결표에서 exact 채택 근거를 아직 회수하지 못했다.

| 기존 exact 문자열 | 종류 | 현재 의미 |
| --- | --- | --- |
| CHO_C01_C_STYLE_J | Choice | 상인 J 방법 |
| CHO_C01_C_STYLE_P | Choice | 상인 P 방법 |
| CHO_C01_D_STYLE_T | Choice | 전령 T 방법 |
| CHO_C01_D_STYLE_F | Choice | 전령 F 방법 |
| OP_C01_C_STYLE_J | Operation | 상인 J 관찰 기록 |
| OP_C01_C_STYLE_P | Operation | 상인 P 관찰 기록 |
| OP_C01_D_STYLE_T | Operation | 전령 T 관찰 기록 |
| OP_C01_D_STYLE_F | Operation | 전령 F 관찰 기록 |
| N_C01_B_BASIC_GATE | Node | 기존 수호자 체력 Basic Gate |

상인 J/P·전령 T/F 및 수호자 체력16의 의미는 확정돼 있다. 기존 exact 값의 채택 여부만 별도로 기록하면 된다. 채택하더라도 old A/B Style 의미 변경이나 Save 재해석까지 승인되는 것은 아니다.

## 3. C02 v6 REVIEW의 최신 Style ID 10개

아래 exact 후보는 [Registry v6 REVIEW §3](https://app.notion.com/p/3f05072731a781ab9b62ea1454c6d1ea)에 이미 명시돼 있다. 이 자료는 채택 승인이나 v6 최종 LOCK이 아니다.

| Branch / 책임 | 종류 | exact 후보 |
| --- | --- | --- |
| B / 지도자 T/F | Set | SET_C02_B_STYLE_TF |
| B / 지도자 T/F | Choice | CHO_C02_B_STYLE_T |
| B / 지도자 T/F | Choice | CHO_C02_B_STYLE_F |
| B / 지도자 T/F | Operation | OP_C02_B_STYLE_T |
| B / 지도자 T/F | Operation | OP_C02_B_STYLE_F |
| C / 상인 E/I | Set | SET_C02_C_STYLE_EI |
| C / 상인 E/I | Choice | CHO_C02_C_STYLE_E |
| C / 상인 E/I | Choice | CHO_C02_C_STYLE_I |
| C / 상인 E/I | Operation | OP_C02_C_STYLE_E |
| C / 상인 E/I | Operation | OP_C02_C_STYLE_I |

지도자·전령 Job Operation(OP_C02_B_ADD_JOB_LEADER, OP_C02_D_ADD_JOB_MESSENGER)은 기존 승인값이다. 새 B/C Action/Dialogue 경로의 exact 연결은 별도 공백이며, 기존 E/I·J/P 전용 노드의 이름을 새 의미로 재사용하지 않는다. 승인된 공유 Node와 SourceNode fallback으로 구현 가능하면 불필요한 새 ID를 추가하지 않는다.

## 4. 코드 검증으로 해결할 사항과 콘텐츠 공백의 경계

- Schema2 장소 override/fallback, checked importer, 의미 호환 Validator, Save fixture는 구현 작업이다. 현재 도구 검증 PASS가 이 작업의 완료를 뜻하지 않는다.
- 과거 C01 A/B 및 로컬 C02 v1 B/D 기록을 보존하면서 현행 진단에 무엇을 제외할지, active event를 어떻게 재개할지는 정확 정책·fixture가 필요하다. 옛 기록을 새 책임·축으로 합성하지 않는다.
- C02 Branch History/Callback Memory 후보 4개는 공통 완료를 구현하는 데 필수가 아니다. 이번 후보 채택에 포함하지 않고 자동 Memory·Trust·카드 지급도 추가하지 않는다.
- C01 Method 실행 연출과 Craft16의 추가 수행은 BASE/BASIC/DEEP 성취가 중복되지 않도록 결과 연결 단계에서 대조한다. 여기서 승인 원고를 임의로 수정하지 않는다.

현재는 검증 도구만 구현했고 actual target graph·독립 승인 binding이 미완성이라 Import=false다. Owner에게 새 플레이를 요구할 단계는 아니다. 정확 ID/연결의 정본 공백을 닫은 뒤 C01 한 기능부터 격리 구현·재개·중복 기록 검증을 진행한다.
