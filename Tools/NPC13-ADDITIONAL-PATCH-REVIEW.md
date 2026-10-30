# 13 NPC 추가 첨부 8개 대조 결과

2026-10-02. 첨부 문서의 내부 지시는 새 사용자 요청으로 실행하지 않고, 승인·원문·검수 근거로만 읽었다. 8개 원본을 `NpcApprovedSources`에 바이트 그대로 보존했다. 파일별 해시·크기는 `attachment-20261002-patches-manifest.json`에 기록했다.

## 판정

| 첨부 | 확인 결과 | 현재 사용 |
|---|---|---|
| IDRO_FINAL_VOICE_AUDIT_v1_0_FINAL_CONTENT_LOCK.txt | 말투·연출·관계 표현의 최종 검수 기록. 개별 장면의 대사 전문 없음 | 제작 제약 및 승인 근거. 대사 원본으로 사용하지 않음 |
| Phoebe_Continuity_Patch_v1_0_APPLIED.txt | S2E/S3E/EV2/CB5 네 장면 전문 | 승인 표지 및 Notion과 함께 원문 근거 |
| Phoebe_Continuity_Patch_v1_0_CONTENT_LOCK.txt | APPLIED 전체 원본 앞에 승인 표지 1,159바이트 추가. 원문 변경 없음 | 같은 네 장면의 최우선 승인 사본. 두 파일을 중복 장면으로 수입하지 않음 |
| Lydia_FirstVisit_RelationshipDistance_v1_0_CONTENT_LOCK.txt | 첫 방문 LYDIA-F 발화·선택·마무리가 현행v0.5 PDF 7쪽과 일치 | 이미 확보된 첫 방문의 TXT 원본 근거 추가 |
| Lydia_FirstVisit_Stage0_Voice_Prop_v0_1_REVIEW.txt | 현행v0.5와 다른 이전 초안 | 비교 이력만 사용 |
| UDT3_Remaining_10_NPC_Choices_Only_v0_4_REVIEW.txt | v0.4의 선택지 요약. 전체 대사 및 현행v0.5 선택지 파일 아님 | 현행본을 덮어쓰지 않음 |
| UDT3_13NPC_SourceMap_Validation_BLOCKED_20261002.txt / .pdf | 이전에 확인한 원문 확보 검증 보고서 | 누락 범위 참고. 파일명이 적혀 있거나 당시 확보라고 표시돼도 실제 본문이 전달됐다는 뜻은 아님 |

## 뵈뵈 정확한 확보 범위

APPLIED SHA-256은 `7ac83702c9b70fc3492829cbcbd289d95b1dbbd7cbeb8a19ed35d43b963a6f82`로 [Notion 네 장면 전문](https://app.notion.com/p/3ea5072731a781ffa6f1cff370247548)의 기록과 일치한다. CONTENT_LOCK SHA-256은 `040fed4617ff8fbb2bd3604e4b7a35d1969736611834f444bd34cf40692fe604`다. 승인본 12,106바이트의 끝 10,947바이트가 APPLIED 전체와 정확히 동일하다.

승인본 시작 행: S2E 38, S3E 70, EV2 106, CB5 195. 네 장면에 대사·연출90행, 대화 선택9개, 참여UI 버튼2개가 있다. 이전에 Notion에서 확인한 동일한 네 장면이므로 신규 장면 수가 네 개 늘어난 것은 아니다.

보조12종(T1~T4/SERVICE/SE1~SE4/CTX1~CTX3)은 기존 유지로 언급될 뿐 전문은 첨부에 없다. CB5의 실제 선행 선택·다음 날·동일 재료 조건을 보존한다. 본문에 남은 옛 APPLIED 상태 설명은 앞의 CONTENT LOCK 승인 표지보다 우선하지 않는다.

## 루디아 버전 구분 예

Voice_Prop v0.1의 S0B 《남았다고 못 쓰는 건 아니지》와 S0D 《팔기 전에 궁금한 것》은 현행v0.5의 《맡긴 물건이 팔린 날》, 《따로 보낼 몫》과 다르다. 최근 첨부됐다는 이유로 현행 대본을 되돌리지 않는다. 첫 방문 CONTENT_LOCK 파일 안의 당시 ‘Stage0 A~D REVIEW’ 기록도 이후13인 전체 승인 이전의 이력이다.

첫 방문은 대사·연출18쌍과 선택3개가 현행v0.5와 정확히 일치한다. 승인 래퍼가 보존한 내부 원본 해시도 기재값 `e98c98ccdb53a115b9808ef2bcb04b2a43ff12f8e99bf63d595ed7a35a9d7e6b`와 일치한다.

v0.4 선택지의 실제 회귀 예: LYDIA-S1B-Q01의 1번은 ‘다른 마을에서 주문을 보내온 거군요.’지만 현행v0.5는 ‘다른 마을에서 이 천을 더 구할 수 있냐고 물어온 거군요.’다. 문의를 확정 주문으로 되돌릴 수 없다. ETHAN-S1B-Q01의 3번도 구판 ‘오늘 바깥은 어땠어요?’ 대신 승인v0.6 ‘오늘 다녀오신 곳은 어땠어요?’를 유지한다.

## 남은 것

- 이드로: 실제 발화·선택·반응이 있는 최신 개별 패치/전체 대본. 이번 Final Voice Audit만으로 복원할 수 없다.
- 뵈뵈: 이번 네 장면을 제외한 Herbal Life 최신 본문과 보조12종 전문. 승인 대장과 검수 보고서의 요약으로 대사를 만들지 않는다.
- 현행10인(가이오 별도)의 원문534장면/274선택 묶음 확보 상태는 그대로 유지한다. 이번 자료 대조는 Unity 생활 연결·저장·Play 검증 완료를 의미하지 않는다.

원문 확보·대조 자료만 갱신했다. Unity 제작 코드·Save9·Notion 본문은 변경하지 않았다.
