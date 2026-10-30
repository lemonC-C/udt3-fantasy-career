# SETTLEMENT-01 — 현재 능력에 슬롯 XP 반영 검증 결과

2026-09-19. Unity 6.6 / 6000.6.0f1.
**일반 성장 구간의 XP 반영과 독립 Unity Play 검증 PASS.**
Owner가 승인한 `StatStateEntry.xp` 의미는 **현재 능력 단계의 잔여 XP**다.
능력100 이후 초과분 소멸/보관은 별도 답변 대기이며, 해당 계획은 실제 반영 전에 차단한다.

## 동작과 경계

- 승인된 카탈로그의 3개 Card와 XP8/8/0만 사용한다. 신규 콘텐츠 Stable ID·대사를 추가하지 않았다.
- 현재 PlayerState의 value/xp에서 미리보기를 계산한다. 미리보기는 상태를 쓰지 않는다.
- 최초 XP 반영 전에 계획 전체의 카드·대상 능력·수치·상한을 검증하고 입력을 고정한다.
- 순서에 맞는 슬롯만 한 번 처리한다. 같은 카드를 여러 슬롯에 배치하는 것은 허용한다.
- 처리 도중 편집·재확정을 막고, 완료 후 새 계획에는 성장한 PlayerState를 유지한다.
- 초기화 또는 Play 재진입은 능력10·XP0의 빈 계획으로 돌아간다.
- 집 휴식은 XP0 처리만 한다. 회복·Gold·기력·피로·날짜·생활 활동 전체 완료는 연결하지 않았다.
- **중복 방지는 메모리의 계획/정산 세션 범위다.** 디스크 저장·종료 후 정산 재개는 미구현이다.
- 기존 value/xp 직렬화 필드를 그대로 사용해 **SaveVersion3**을 유지했다.

## 확인한 결과

| 검사 | 결과 |
| --- | --- |
| 체력 수련4회, 32XP | 체력13·잔여 XP7 |
| 같은 Player로 다음 계획 수련4회 | 체력16·잔여 XP10 |
| 현재13·XP7에서 +8 | 14·XP6 |
| 수련 체력2회·기민1회·휴식1회 | 체력12·XP0, 기민11·XP0, 휴식 XP 변화 없음 |
| 현재 능력 기반 반복 미리보기 | 기존 누적량과 이번 지급량 구분, 상태 변화 없음 |
| 이전/중복/건너뛴 슬롯, 완료 후 재요청 | XP·cursor·결과 개수 변화 없이 거부 |
| 잘못된 ID·음수·비정상 상태·늦은 슬롯 오류 | 반영 전 거부, 부분 지급 없음 |
| 처리 중 카탈로그 효과 변경 | 고정한 입력 유지 |
| 처리 중 대상 능력 외부 변경 | 다음 지급 거부 |
| 상한 정책 미정 상태에서 초과분 발생 | 전체 계획 사전검증에서 거부, 상태 변화 없음 |
| 상한에 정확히 도달, 초과0 | 100·XP0 허용 |
| value/xp를 RunState JSON으로 왕복 후 다음 계획 | 비0 잔여량 유지, 후속 성장 정상 |
| 비관련 능력·자원·Core·Memory·관계·Evidence | 변화 없음 |
| 새 계획·전체 초기화·Play 재진입 | 유지/초기화 의미대로 동작 |
| C01 / C02 | C01 7 Route, C02 책임4 Branch·Evidence once·Save/Resume PASS |
| 달력 / Bootstrap | 120반달, 달력 Play2회·Bootstrap Play1회 PASS |

소멸/보관 분기 검사에는 명시적인 기술 fixture를 사용했다. 그 검사 통과가 어느 정책의 Owner 승인을 뜻하지 않는다.

## 실행 증거

제작 프로젝트를 batch로 열지 않고 별도 제품 이름을 사용하는 복제본에서 실행했다.

- 1차 통합: `D:/CodexData/temp/UDT3-Settlement-01-Apply/attempt-01`
  - `foundation.log`: 정산·성장·카탈로그·계획·달력·C01/C02 회귀 PASS.
  - `plan-play.log`: 실제 Plan Play2회, Repaint 관찰, 조작 API와 연속 성장 PASS.
  - `calendar-play.log`: 실제 달력 Play2회·Bootstrap Play1회 PASS.
  - 모두 Exit0, C# 오류/경고0, 감사 실패0, Exception0.
- 최종 UI: `D:/CodexData/temp/UDT3-Settlement-01-Apply/ui-final`
  - 긴 결과에서도 실행 버튼이 먼저 보이도록 배치 후 Plan Play2회 재검사 PASS.
  - `plan-play.log`, `plan-play-exit-code.txt`, `plan-screenshots/*.png` 보존.
  - 1100×799 실제 Game 화면에서 편집·확정·카탈로그 무효·부분 반영·완료·다음 계획을 캡처했다.
  - 완료와 다음 계획 화면에서 현재 능력·잔여 XP·핵심 버튼을 시각 확인했다.

보호 검사: `D:/CodexData/temp/UDT3-Settlement-01-Apply/protection-check.json`.
기존 Assets/Packages/ProjectSettings 280개 중 의도한 C#5개만 변경, C#3개와 meta3개 추가.
예상 밖 변경·삭제0, 감사 복제본과 제작 코드 불일치0.
제작 Save와 tmp/bak의 존재 여부·SHA-256은 실행 전과 동일하다.
Bootstrap·콘텐츠 데이터·ProjectSettings·Notion은 변경하지 않았다.

재현 명령:

```powershell
& 'D:/unity/project/UDT3/UDT3/Tools/Run-PlanPlayTestAudit.ps1' `
  -IncludeSettlementAudit `
  -IsolatedProject 'D:/CodexData/temp/UDT3-C02-03/Project' `
  -EvidenceDirectory '<기존 로그가 없는 새 절대 경로>'
```

## Owner 플레이 확인

메뉴 **UDT3 > Play Tests > 반달 활동 계획 테스트 실행**.
맨몸 기초 단련4칸 확정 → XP를4번 반영 → **13·잔여7** 확인 →
**성장을 유지하고 새 계획** → 같은4칸 반영 → **16·잔여10** 확인.
전체 초기화/Play 재진입은 **10·잔여0**이다.

날짜 진행과 디스크 저장은 다음 연결 작업의 범위다. 이번 결과를 생활 루프 전체 완료나 출시 빌드 검증으로 취급하지 않는다.
