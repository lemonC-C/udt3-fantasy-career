# C01 후보 하위 보관 — 원문 우선권과 Historical 충돌 전문

이 문서는 현재 candidate의 별도 근거 보관 페이지다. 아래 historical 문장은 승인된 원문에서 삭제하지 않았으며 활성 표시에는 사용하지 않는다. 최신 구현 전문은 상위 페이지에서 확인한다.

## 현재 우선권 검토 전문

# C01 Phase7 candidate content precedence — 2026-10-06

이 자료는 별도 C01 후보의 원고 병합 근거다. 실제 Catalog, 기존 C01 Asset, Owner Save, Notion을 바꾸지 않는다. 신규 영구 대사·Variant·Speaker ID를 만들지 않았으며 기존 31노드, 책임/Style/Gate/Operation/7개 완료 payload도 그대로다.

## 정본 우선권

합본 PDF physical 9(Part I 인쇄 2쪽)는 “Part I과 Part III/IV의 현재 정본 상태가 우선합니다.”라고 명시한다. Physical 12(Part II 인쇄 2쪽)의 우선순위 6은 “통합 Full Draft의 연출·대사·Stat은 후속 정본과 충돌하면 Migration / Historical source로만 사용”이다. 따라서 Part II 전체를 버리지 않고, Part III/IV의 남은 가지·가이드·핀과 겹치는 성취 주장만 활성 표시에서 제외한다. Physical 9/112를 PNG로 렌더하여 원문을 시각 검수했다.

PDF의 표시 순서 A=수호자/B=장인은 기존 Stable Branch를 바꾸는 지시가 아니다. Stable A=장인 S/N, B=수호자 J/P, C=상인 J/P, D=전령 T/F를 유지하고 표시 순서만 B/A/C/D다. 기존 저장된 A J/P, B S/N의 의미를 새 축으로 재해석하지 않는다.

## 활성 표시에서 제외하고 전문에 보관한 문장

1. S “가장 크게 걸린 가지 제거”: Part III는 실제 재주16 수행 전에도 굵은 가지 하나가 가이드와 돌 사이에 남아 있다고 명시한다.
2. N “연결 중심 가지 해제”: 같은 수행 경계를 Method에서 먼저 소비하지 않도록 제외한다.
3. S “아까 걸린 건 이제 안 남았어.”: 남은 Basic 가지와 이어지는 Deep 가이드/핀 걸림에 비해 전부 해소했다고 단정한다.
4. S “수문 주변 개별 막힘이 정리되어 각 부품이 제자리에서 움직인다.”: 실제 Basic 후에만 드러나고 실제 Deep에서 조정되는 가이드·핀 상태를 앞당긴다.
5. N “여러 막힘을 전부 따로 치운 모습보다 연결을 끊어 흐름이 한 번에 열린 흔적이 보인다.”: 제외한 중심 가지 해제 성취를 다시 확정하므로 같은 범위에서 보관한다.

큰 가지와 굵은 가지가 서로 다른 물체라고 가정하지 않는다. S의 “끝까지 열리는지 확인”은 시험 동작이고 완전 복구 성취 주장이 아니므로 보존한다. N의 “여기 하나 풀리니까 저쪽도 같이 내려간다.”는 국소 물 흐름 변화이며 모든 가지 제거를 단정하지 않아 보존한다. S의 현장 반응에는 기존 승인 공통 대사 “오, 내려간다.”를 사용한다. 임의 문장 대체는 없다.

원문 PDF/Notion/TXT와 기존 24개 block 전체는 `narrative-mapping.json`에 보관했다. 제외 문장별 정확한 페이지·character span·SHA가 `historicalConflictArchive`에 있으며 표시되는 모든 줄은 `activeLineBindings`의 JSON pointer로 추적된다. 줄바꿈의 공백 합치기 및 원문에서 연속된 표시 부분 선택 이외의 글자·문장부호 변경은 없다. 제작 비교 접두부 “A와 동일하게”는 표시 범위 밖에 남기며 원문은 그대로 보존한다.

## 장면과 실제 수행 경계

기존 Opening/Signal/Actor Autonomy/Approach는 승인된 실제 플레이 Notion 원고와 PDF 공통 Spine을 사용한다. Method 8개는 physical 15~18의 첫 행동·Beat·현장 반응·기본 성공·흔적을 사용한다. Guard/Handoff/Evidence/직업 비교를 대사로 노출하지 않는다. 주민은 새 NPC ID 없이 원문 label과 빈 speakerId를 사용하고, 말하지 않고 고개를 끄덕이는 가이오는 연출 줄로 표시한다.

장인의 `N_C01_A_STYLE_RESULT` 두 Method 말미에는 physical 112의 “물 흐름이 기본적으로 회복된 뒤에도 굵은 가지 하나가 수문 가이드와 돌 사이에 비스듬히 끼어 있다.”를 넣는다. 재주16 actual action은 `N_C01_A_BASIC_ACTION`이다. `N_C01_A_DEEP_GATE`는 기존 graph에서 actual Basic 이후에만 도달하며, 숨겨져 있던 가이드/핀의 원문 인과 Trigger를 표시한다. Actual Deep은 `N_C01_A_DEEP_ACTION`; 7개 Result에는 실제 수행 깊이에 맞는 정상 결과만 넣었다. 수호자 체력16은 추가 들돌 받침이고 Deep 없음, 상인/전령은 Stat 없음이다.

가이오 이름 ASK/KNOWN의 기존 조건과 기존 전문은 그대로 보존한다. PDF physical 19 Closing 4줄은 각 이름 Variant 끝에 공통으로 붙인다. 마지막 Closing을 읽고 Next를 눌러야 `N_C01_COMPLETE`로 이동한다. COMPLETE 입장에서 이미 저장/완료 hook이 호출되므로 COMPLETE block에 필수 원고를 넣지 않는다. 가이오 callback 2개 block의 ID·순서·조건·문구는 기존 approved Asset과 동일하다.

장소는 PDF physical 14의 “외곽 농로 · 공동 물길 건넘목”과 채택된 `LOC_OUTER_WATERWAY_CROSSING`이다. 31노드의 기존 sceneLocationId는 바꾸지 않고 event Location fallback을 사용한다. 다른 장소나 Side Scene, 새 Location ID는 추가하지 않았다.

## 남은 수용 절차

원문·ID 측면의 새 Canon Gap은 발견되지 않았다. 병합은 원문 연결 준비이고 Runtime/렌더 수용 결과가 아니다. Root가 격리 Unity에서 14 route·7 result·Resume·exactly once·화면 원문/줄 길이를 검수해야 한다. Live Catalog 및 기존 Save 의미 migration은 아직 미수용이다. `candidate-manifest.json`의 해당 blockers와 `liveImportAccepted=false`를 유지한다.


## Historical 충돌 5개 — 원문/정확한 출처 보관

### 1. 활성 표시 제외 문장

```text
가장 크게 걸린 가지 제거
```

- Source PDF physical page: `16`
- Source file SHA256: `19810cdd559310e04a2ae51b4ad465aab73a71ab5e669e1f5467ef8210924627`
- Character span: `609~623` / original lines: `15~15`
- Raw span SHA256: `790b9256aab5de0c9335e9ea3dc7772eceb19d5decf3895b8bca697a962222e9`
- Display disposition: `HISTORICAL_SOURCE_PRESERVED_NOT_DISPLAYED`

Part III still leaves a thick branch between guide and stone until the actual Craft16 action. No claim that differently-worded branches are distinct objects is made.

정확한 원문 span:

```text
가장 크게 걸린 가지 제거
```

### 2. 활성 표시 제외 문장

```text
연결 중심 가지 해제
```

- Source PDF physical page: `16`
- Source file SHA256: `19810cdd559310e04a2ae51b4ad465aab73a71ab5e669e1f5467ef8210924627`
- Character span: `1116~1127` / original lines: `28~28`
- Raw span SHA256: `66ee09b4298c87149f07b2189b95e5dc09bdc6c78bcedf3be0c1c06b5202cfaf`
- Display disposition: `HISTORICAL_SOURCE_PRESERVED_NOT_DISPLAYED`

Pre-Stat removal would consume the explicitly remaining branch; retain the approved Part III action boundary.

정확한 원문 span:

```text
연결 중심 가지 해제
```

### 3. 활성 표시 제외 문장

```text
아까 걸린 건 이제 안 남았어.
```

- Source PDF physical page: `16`
- Source file SHA256: `19810cdd559310e04a2ae51b4ad465aab73a71ab5e669e1f5467ef8210924627`
- Character span: `704~721` / original lines: `18~18`
- Raw span SHA256: `7927149ff13163af0a8cfcccc9f56428dc7bfac307b9c74f9b467dcf02cc9394`
- Display disposition: `HISTORICAL_SOURCE_PRESERVED_NOT_DISPLAYED`

This all-cleared response conflicts with the remaining Basic branch and later concealed guide/pin catch.

정확한 원문 span:

```text
아까 걸린 건 이제 안 남았어.
```

### 4. 활성 표시 제외 문장

```text
수문 주변 개별 막힘이 정리되어 각 부품이 제자리에서 움직인다.
```

- Source PDF physical page: `16`
- Source file SHA256: `19810cdd559310e04a2ae51b4ad465aab73a71ab5e669e1f5467ef8210924627`
- Character span: `789~824` / original lines: `20~20`
- Raw span SHA256: `61ed6d97c20b618b79bf284cbeeb5314d17f6ac30a56f906e6e6c52c09ed7a24`
- Display disposition: `HISTORICAL_SOURCE_PRESERVED_NOT_DISPLAYED`

This all-components-restored claim preempts the Part III/IV residual guide/pin adjustment.

정확한 원문 span:

```text
수문 주변 개별 막힘이 정리되어 각 부품이 제자리에서 움직인다.
```

### 5. 활성 표시 제외 문장

```text
여러 막힘을 전부 따로 치운 모습보다 연결을 끊어 흐름이 한 번에 열린 흔적이 보인다.
```

- Source PDF physical page: `16`
- Source file SHA256: `19810cdd559310e04a2ae51b4ad465aab73a71ab5e669e1f5467ef8210924627`
- Character span: `1283~1331` / original lines: `33~33`
- Raw span SHA256: `e80d51e2fe1fd37be0d0f180797a69c9b7a597afc14ed8a23b3bc23833025afe`
- Display disposition: `HISTORICAL_SOURCE_PRESERVED_NOT_DISPLAYED`

This residue reasserts the removed central-branch-release achievement; keep the explicit remaining Basic branch instead.

정확한 원문 span:

```text
여러 막힘을 전부 따로 치운 모습보다 연결을 끊어 흐름이 한 번에 열린 흔적이 보인다.
```

## 정본 우선권 정확한 원문 근거

### PDF physical 9

```text
Part I과 Part III/IV의 현재 정본 상태가 우선합니다.
```

### PDF physical 12

```text
통합 Full Draft의 연출·대사·Stat은 후속 정본과 충돌하면 Migration / Historical source로만 사용
```
