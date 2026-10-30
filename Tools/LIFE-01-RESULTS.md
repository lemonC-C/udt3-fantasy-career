# LIFE-01 — 생활 저장·이어하기 검증 결과

2026-09-20. Unity6.6 / 6000.6.0f1. **PASS**. 이 단계의 SaveVersion은4다.

## 구현

- 생활 달력·4칸 초안·확정 계획·고정 XP 입력·영수증·다음 처리 위치를 동일 RunState에 저장한다.
- 생활과 C01은 같은 Player/Memory/Relation/Evidence를 공유한다. Core 확정 체크포인트는 기존 책임/Style/Stat/Completion 경계를 유지한다.
- 저장 실패는 입력을 막고 같은 스냅샷을 재시도한다. 재생·재실행·재시도가 XP/Node Operation을 다시 적용하지 않는다.
- 구버전3은 기존 데이터 그대로 메모리에서4로 변환한다. 구형 디버그 날짜로 생활 이력을 만들거나 원본을 자동 덮어쓰지 않는다.
- 스크립트 재로딩으로 일반 C# 세션이 사라져도 저장된 사건을 복원한다. 소유 호스트가 직접 만든 임시 자식만 정리해 중복 Runner/UI를 막는다.

## 검증

증거: `D:/CodexData/temp/UDT3-LIFE-01/final-01/`.

- 네 Unity 프로세스 모두 Exit0, C# 오류0·경고0, 감사 실패0.
- Foundation: C01 7결과 / C02 책임4개 / Style Anchor NO_AUTOSAVE / 발견 Memory·Flag 미생성 / 날짜120개 / 성장·잔여XP·순차정산 / 생활 Core 왕복 PASS.
- 저장: 초안·확정·1~4번 커서별 재개, 고정 입력, 분리된 스냅샷, 손상 저장 거부, v3 변환 후 원본 보존 PASS.
- 기존 화면·순차활동·게이지·스크롤 없는3화면 크기·독립 달력·Bootstrap 실제 Play PASS. 화면 PNG55개 생성, 대표 기록 화면 직접 확인.
- 새 저장 감사는 실제 Play를4회 실행했다. 첫 활동 후 재실행 → 남은 활동 → C01 책임 확정 후 재실행 → 같은 체크포인트 복원 → 실제 완료 → 같은 생활 계획 복귀 → 다음 날짜 재실행 PASS.
- 파일을 공유 잠금하여 실제 저장 교체 실패를 만들었다. 메모리 처리 결과 유지·기존 디스크 유지·입력 차단·재시도·반복 재시도에서 XP 중복 없음 PASS.
- C01 완료 후 복귀 저장을 실제로 실패시킨 뒤 파일 잠금을 풀고 `EditorUtility.RequestScriptReload()`를 실행했다. 완료한 Core 체크포인트 복원, 실제 Repaint, Runner1/UI1, 고아0, XP/Evidence 보존, 복귀 exactly once PASS.

초기 재로딩 검사에서는 Unity 전역 검색이 DontSave 오브젝트를 제외해 실제 객체를0개로 집계했다. 소유 호스트의 실제 자식 순회로 검사 방식을 수정하고 최종 전체 회귀를 다시 통과했다. 화면이 정상인데 이 실패를 제품 오류로 잘못 남기지 않는다.

자동 검사는 공개 API·실제 OnGUI·저장 파일·실제 재실행/재로딩을 사용한다. 모든 버튼의 물리 클릭을 자동 수행했다는 뜻은 아니다.

## 보존과 다음 단계

`D:/CodexData/temp/UDT3-LIFE-01/protection-check.json`: 기존 제작 Core 저장 SHA256 동일, 제작/검증 복제본 Scripts 불일치0. 변경·추가 Assets21개는 생활 저장 코드·감사·씬 연결에 한정됐다.
검증 완료 소스는 `D:/CodexData/temp/UDT3-LIFE-01/Source-after/`에 보관했다. 기존 제작 Unity 프로세스와 기존 Core 저장 슬롯을 조작하지 않았다. Notion 수정 없음.

이 결과는 LIFE-01 완료다. Owner 요청에 따라 자원 정산(LIFE-02), 승인 가능한 활동 확장(LIFE-03), 일정 사건 연결(LIFE-04)을 이어가며 전체 준비 전 중간 플레이 테스트를 요청하지 않는다.
정본 승인·구현 대조표는 `LIFE-CANON-IMPLEMENTATION-MAP.md`를 따른다.
