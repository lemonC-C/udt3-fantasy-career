# v23 현재 생산 대화 등록 범위

2026-10-21. Resources/RoutineDialogues의 실제17개JSON 헤더를 한 차례 읽은 목록에, 이번 명시 채택한 바룩 A1건을 합쳤다. 생산 수정·추가검수0. 승인 원고 전체를 현재 자동선정 목록으로 계산하지 않았다.

기본 폴더는 첫방문13건+가이오 일반재방문4건이다. 바룩A를 더하면 총18정의이며, 재방문 등록은 가이오·바룩2명이고 나머지11명은 아직0이다. 아래 수는 후보 정의 수이며 지금 어느 저장에서 모두 시작 가능하다는 뜻이 아니다.

| NPC | 첫방문 Stage0 | 일반재방문·선택없음·0별 | 일반재방문·선택없음·★1이상 | 이번 선택형 A | Stage0 재방문 범위 |
|---|---:|---:|---:|---:|---|
| 이드로 | 1 | 0 | 0 | 0 | 없음 |
| 가이오 | 1 | 3 | 1 | 0 | 0별3건 / ★1이상1건 |
| 뵈뵈 | 1 | 0 | 0 | 0 | 없음 |
| 브나야 | 1 | 0 | 0 | 0 | 없음 |
| 바룩 | 1 | 0 | 0 | 1 | 반달 첫가능방문ordinal1만1건 |
| 요안나 | 1 | 0 | 0 | 0 | 없음 |
| 루디아 | 1 | 0 | 0 | 0 | 없음 |
| 마르다 | 1 | 0 | 0 | 0 | 없음 |
| 후람 | 1 | 0 | 0 | 0 | 없음 |
| 다비다 | 1 | 0 | 0 | 0 | 없음 |
| 디도 | 1 | 0 | 0 | 0 | 없음 |
| 에단 | 1 | 0 | 0 | 0 | 없음 |
| 로다 | 1 | 0 | 0 | 0 | 없음 |

첫방문13건은 requiredStage0, allowHigherStages=false(생략시기본false), repeatable=false, ordinaryRevisit=false, choiceFree=false다. 최초 일반대화용 장면이며 재방문 수에 넣지 않았다.

가이오4건은 requiredStage0·allowHigherStages=true·repeatable/ordinaryRevisit/choiceFree=true다. 첫대화 실제완료가 선행하며,3건은 신뢰0별이고1건은★1이상이므로 같은상태에서4건을동시에선정하지 않는다. 관계Stage와 실제신뢰별조건도 구분한다.

바룩A는 requiredStage0·allowHigherStages=false·repeatable=true·ordinaryRevisit/choiceFree=false다.3선택을 가진 별도생산선정경로이며, 실제첫대화완료·현재방문가능정책·반달첫가능방문ordinal1을 요구한다. 같은반달두번째방문이나Stage1이후까지 해결하지 않는다.

등록0인NPC에게 승인된Stage0 A~D 원고가 있을 수 있으나, 이것이 곧 생산로드·실제적격성·자동선정·저장재개 연결완료라는뜻은아니다. 다음작업은 이 잔여목록에서 한정해 선정하면 된다. 이번에11명을추가로만들거나검수하지않았다. D/E·전체데모·첫해/5년완료판정도아니다.

정의별리소스·sceneID·단계/반복/ordinary/choiceFree조건은 production_catalog_coverage.json에같이기록했다.
