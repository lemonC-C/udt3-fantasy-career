# CURRENT W5/W5.5–W6 — 승인 범위 내부 제작·검수 완료 / Owner 통합 플레이 대기

2026-10-07. Owner는 신규 Stable ID 채택 권한 전체를 위임하고 W5/W5.5 및 W6 제작 후 최종 플레이 검수를 요청했다. 대사·설계 수치 미확정을 임의 확정하는 권한으로 해석하지 않았다.

## 진행 단계

현재는 W5/W5.5–W6 최종 통합 플레이 Gate다. 확정 완료 큰 단계는 W0–W4, **5/13 = 38.46%**다. 이번 묶음의 내부 제작·검수는 끝났고 Owner 통합 플레이는 대기한다. 해당 Gate를 승인하면 W5 및 W6를 닫아 **7/13 = 53.85%**로 기록할 수 있다. W5.5는 별도 분모로 더하지 않는다. 단계 수 비율이며 출시 준비율·남은 시간 비율이 아니다.

## 반영한 결과

- Production Catalog에 C01~C18. Default EV_CORE_C01, Stable String ID 저장 권위 유지.
- 별도 Full18 달력·생활 테스트 씬·저장 슬롯. 1225년3월~1230년2월, 120반달·480활동의 기존 날짜/활동 규칙 유지.
- C01~C18 Final4·Method144·Basic37·Deep12·Result121을 유지한다. C05 승인 Bonus는 기존 별도 검수 메뉴에 보존했다.
- C03~C18의 정본 연결·완료·재개·생활 복귀. C09 하타 증언은 실제 기억 태그이며 Truth 확정이 아니다. C18 자기 증명 압박은 기존 Global Memory Tag 컨테이너의 FLAG이고 새로운 Mystery Truth가 아니다.
- C06 물고기 흔적은 silent SceneCue만. 발견 Memory/Flag/지문으로 전환하지 않는다.
- C08 편지는 책임 선택 이후 해당 Branch 진입에서 읽고 방법 선택으로 이어진다. 문안 및 선택 의미를 보존한다.
- 짧고 연속된 나레이션은 content의 opt-in 표시 옵션으로 묶는다. 한 묶음 최대3줄·160문자이며 대사/중요 Reveal/SceneCue/선택 노드는 보호한다. 노드·Operation·checkpoint를 병합하지 않는다.
- TARGET/PRIORITY/TOOL_OR_APPROACH는 기존 선택 배치 위의 최소 문맥 표시 파일럿이다. 별도 지도/도구 그래픽 선택판을 완성했다고 집계하지 않는다. 에이투지체14·책임 버튼35높이와 기존 글꼴/색/입력 디자인 유지.
- ‘직전 일정 복사’는 기존 저장된 4활동을 편집 초안으로 복사한다. 해금 확인 후 복사하고 계획 확정·활동 실행·보상 지급을 하지 않는다. 작은 화면에서 자원 헤더와 겹치지 않도록 배치했다.
- 초반 Core 재생성 도구가 이후 C03~C18 Catalog 등록과 표시 메타데이터를 제거하지 않도록 보호했다.
- RunState 저장 구조 변경 없음, **SaveVersion16 유지**. 기존 2-event 달력의 fingerprint 및 저장 배치는 보존한다.

## 검증 근거

| 범위 | 최종 결과 |
|---|---|
| C06~C18 checked packs | 180 canonical routes; 해당 pack 및 C01/C02 회귀 포함185,227검사·15,712 Disk Resume·4,834 checkpoint write PASS |
| 전체 Core 수량 | Core18·Final4×18·Style144·Basic37·Deep12·Result121 |
| 5년 달력 | 1,024 Seed·43,292검사 PASS; 기존 C01/C02 달력11,283검사 PASS |
| 실제 Unity Play | 120반달·480활동·18Core·방법 확정 뒤 Play 종료/재시작18회·생활 복귀 exactly once PASS |
| 나레이션 표시 | 검사 대상1,011 resolved source lines→671 display groups; 원문/화자/조건 일치, 미완성 다음 입력671회 차단, 보호 대사/발견207개 PASS |
| 최종 화면 | 911×512 실제 GameView, C01/C02 및48활동·초안 복사·실제 재시작 PASS |
| 생활 회귀 | 승인 v9 결과52/52·설명8/8·개인수련7개·반복/능력 승급·불완전 구형 이력·Seed 선택·생활 저장·XP중복 방지 PASS |
| 재생성/등록 | 초반 재생성 후18 Catalog 유지, 저장 CurrentEvent18개 Resolve, 표시 메타데이터/정본 문안 보존 PASS |
| 본 프로젝트 반영 | 22에셋의 검증 사본 SHA 일치; 변경 코드7개 검증 프로젝트와 일치; 중복 Asset GUID0; 기존 씬/달력 및 Owner Save 보호 |

185,227검사를 새로운13개 Core만의 독립 검사 수로 과장하지 않는다. 기존 C01/C02 회귀가 포함된다. 1,011→671은 resolved variant 검사 대상의 표시 단위 감소이며 실제 한 회차 클릭 감소율이 아니다. 전체 Play 검사에서는 첫24활동 애니메이션을 실제 속도로 실행하고 이후 애니메이션 대기 시간을 검사기만 단축했다. 활동 정산·Save·Core 실행 규칙은 실제 API를 사용했다. 사용자 손으로 누른 재미/호흡 QA와 PC·모바일 빌드/실기기 QA는 별도다.

내부 검사에서 자동 검사기의 미완성 대사 선택 순서, 선택 노드의 wrapper 소유 위치, 기존 승인 화자 role 기준선, 작은 캡션 높이, 무제목 Editor 씬의 additively 생성 제한을 찾아 수정했다. 최종 검수에서 해결되지 않은 Unity Error는 없다.

## 정본 공백과 후속 단계

F 자동 공명 정책의 정확 threshold/window/weight/cooldown은 여전히 REVIEW다. 기본 회차는 Final4로 진행하며 별도 승인 C05 Bonus 검수만 가능하다. 자동 정책을 강제 적용하거나 미제시를 거절로 기록하지 않았다. NPC Callback/Seasonal/Return/Festival 콘텐츠 확장·기억 카드 획득 및 편성·본편 전투/정산은 W7~W9의 후속 작업이다. C08 새 노랫말과 C18 이후10직업 회수의 미확정 전문은 작성해서 메우지 않는다. 엔딩·회고는 W10이다.

## Owner 최종 플레이

Unity의 **UDT3 → Play Tests → 최신 생활·C01~C18 통합 테스트**를 실행한다. 새 기술 저장 슬롯 `life_phase7_full18_owner.json`을 사용하고 기존 테스트 진행은 지우지 않는다.

1. 생활 일정에서 활동을 고르고 실행한다. 다음 반달에서 ‘직전 일정 복사’ 후 한 칸을 바꿔본다.
2. 예정된 코어에서 책임과 방법을 선택한다. 방법 선택 뒤 Play를 종료하고 같은 메뉴로 재실행해 선택 이후 위치에서 이어지는지 확인한다.
3. 코어 완료 뒤 원래 달력으로 돌아오는지, 대사·나레이션 묶음과 선택 문구가 읽기 편한지 확인한다.

전 경로·480활동을 다시 재현하거나 모든 로그를 보내줄 필요는 없다. 대표1~2개 코어의 흐름/재개/복귀와 체감만 확인하면 된다. 로그가 필요할 때는 이상한 장면과 당시 상황을 함께 받는다.

노션 최신 입구: https://app.notion.com/p/3f25072731a78198ba99e8ea259cdc1e

## 보존된 증거

`evidence/final-full18-play-report.json`, `quick-play-report.json`, `grouping-pass.json`, `calendar-pass.json`, `promotion-pass.json`, `promotion-manifest.json`, `regression.log`, 각 Core의 원문·source-manifest·static-validation·runtime-report. 이전 문서는 최신 문서의 하위 이전 기록으로 보존한다.
