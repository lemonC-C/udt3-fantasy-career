# W4 저장 이행·실제 적용 / W5 플레이 준비 최종 보고 — 2026-10-06
최신 C01/C02의 실제 Catalog 적용과 Save15 이행을 완료했습니다. 실제 Unity 화면·입력·생활 복귀 자동 검수까지 통과했으며 Owner 대표 플레이를 준비했습니다. W0~W4 5/13=38.46%, 약38%입니다. W5 전체 완료와 출시 진행률을 뜻하지 않습니다.

## 변경 내용
- Save15: Job/Style의 raw historical 배열을 현재 계산 배열/집계와 분리하고, Core 이행 receipt를 저장합니다. 실제 직업/방법 의미가 달라진 옛 문자열을 새 의미로 바꾸지 않습니다.
- 재개: 전체 Catalog의 현재 콘텐츠를 resolve하고 이행 계획을 검증한 뒤 적용합니다. 호환 Job은 방법 경계, 호환 Style은 행동 경계, 비호환 C02 책임은 raw 보관 후 clean 시작으로 처리합니다. 완료 Memory를 다시 쓰거나 보상하지 않습니다. 잘못된 tuple은 변경 전에 거절하고 반복 이행은 no-op입니다.
- 디스크: 첫 상위 버전 저장 전에 구 파일의 알 수 없는 필드까지 포함한 immutable LegacySnapshot을 보관합니다. Save3~13 기존 upgrade와 실제 Save14→15 경계를 검사했습니다.
- 데이터: latest C01/C02 · 독립 Catalog · 생활 C01 예약 · Core/생활 검수 씬6개와 meta6개, 기존 Catalog/Bootstrap2개 총14파일의 검증 출력만 승격했습니다. Bootstrap Runner는 최신이며 읽기 전용 legacy DebugReader와 구 자산/생활 씬은 보존했습니다.
- 표시: source 화자/지문/선택을 공통 표시기로 소비합니다. 중앙 나레이션·하단대사·NPC발화portrait, 한글 글자 표시28/초·0.25초 뒤 hold4배·완성후새입력 진행을 적용했습니다. C02의 지워진 흔적은 Visual Seed이며 발견 이력/Flag/보상0입니다.

## 검증 근거
| 범위 | 최종 결과 |
| --- | --- |
| W4 audit-05 | 30 이행·16 거절·1935검사, legacy11버전, Compile0/Warning0 |
| 최신 C01 | 14경로·7결과·4971검사·172 Disk Resume |
| 최신 C02 | 12경로·6결과+정책8·9283검사·298 Resume(자동102/수동196) |
| 기존 회귀 | 생활/NPC Composite11묶음, legacy C01 7경로/C02 4책임, Registry85/Staging200 |
| 전투 규칙 | 35120검사·832 oracle대결 |
| W5 graphical audit-03 | 실제 Play4·checkpoint 재개2·26표시경로·6계획24활동·15PNG |
| 화면 | 1280×720 / 1920×1080 독립 시각 검수, 긴 C02 방법 문구 포함 |
| 보호 | Owner14파일 현재 fingerprint가 원본snapshot/W4/W5 총5기준 exact |
| 적용/원문 | 승격14파일·고정 W2/W3 출처36파일 SHA 오류0 |
| 게시 | Notion29페이지 readback, 원고387문장+선택34, 추가 ordered1001대조·구조33검사 PASS |

그래픽 assertion53202개는 프레임 반복 검사를 포함합니다. 고유 사례53202개가 아닙니다. 합성 InputSystem 마우스로 실제 Update의 press/hold/release를 검사했으며 Owner의 물리 장치·호흡·주관적 가독성은 대기입니다. W4 입력1138개와 W5 입력1154개는 서로 다른 보호 범위이며 원본 snapshot1189개와 혼동하지 않습니다.

실패한 W4 audit-01~04와 graphical audit-01/02를 보존했습니다. 이전 그래픽 audit-02는 내부PASS 뒤 입력해시 변경을 발견하여 수용하지 않았습니다. 수용된 최종 근거는 W4 audit-05와 graphical audit-03, actual promotion-01입니다.

## 노션 정리
11-4-R을 Phase8 첫 native child로 배치하고 A/B/C/D/E/G 현재 문서 뒤 F 이전 기록을 배치했습니다. 원고 D 아래6문서에 C01 179문장·C02 208문장·선택34개를 전문으로 보존했습니다. Q W3+W1/준비/접수4루트는 각 원고와 자식을 그대로 이전 기록으로 옮겼으며 변경 전 SSOT·13·13-8·13-10·Phase8 전문5개도 보관했습니다. 상위5문서의 현재 Save15/38%/W5 상태와 native 자식 보존을 readback으로 확인했습니다.

## 남은 Gate
1. Owner 대표 Unity 플레이. 정확한 메뉴와 순서는 OWNER-PLAYTEST.md 및 Notion R-C에 있습니다.
2. C02 자연 Calendar의 정확한 승인 날짜/Window/선행조건 회수. 현재 생활은 C01만 예약하며 C02는 직접 C01→C02 메뉴로 검수합니다. source가 없어 임의 날짜를 넣지 않았습니다.

정확 문장/글자cursor Resume, 실제 모바일 Build/성능, 최종 배경/인물/음향, C03~C20/Ending, 실제 기억 카드 지급/저장 통합은 이번 완료 범위가 아닙니다. W5 Gate가 닫히면 W6에서 C03부터 한 이벤트씩 확장합니다.

## 로컬 근거
- audit-05/runner-summary.json 및 migration/core-production-migration-report.json
- promotion-01/promotion-receipt.json
- ../CoreProductionPlay_20261006/audit-03/runner-summary.json 및 graphical/core-production-play-report.json
- INDEPENDENT-ACCEPTANCE-REVIEW.json/.md
- NOTION-PUBLICATION-VERIFICATION.json 및 notion-after/29개 fetch원본
- PRE-CHANGE-SNAPSHOT.json 및 D:/CodexData/temp/UDT3-W4-BEFORE-20261006

tracked git diff --check는 exit0이며 별도 untracked/pre-snapshot C# 코드 공백 진단은0입니다. Unity 생성 YAML의 빈 필드 뒤 공백1096진단은 정상 직렬화 표현으로 분리 기록하고 검증된 SHA를 그대로 유지했습니다.

