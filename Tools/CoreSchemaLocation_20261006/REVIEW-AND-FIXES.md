# 독립 검토·첫 실패 보완·격리 보호 / 2026-10-06

상태: 최종 audit-02 PASS. 현재 실제 Core Import는 HOLD. 이 자료는 승인되지 않은 ID/binding을 승인으로 승격하지 않는다.

## 코드 검토와 보완

담당 구현과 root 검토를 분리했다. 기존 Definition은 metadata/location 필드 및 getter만, Runner는 읽기 전용 조회 메서드만 변경했다. 신규 resolver/validator에 파일 IO·Save·AssetDatabase·Operation 실행·디버그 Error 발생 호출은 없다. 입력이 잘못되면 false/진단을 반환하고 이전 Runtime 진행을 새롭게 막지 않는다.

root 검토에서 validator가 빈 nodes도 진단하도록 보완했고 Candidate를 폐기값과 구분해 승인대기 Gap으로 기록했다. Historical/Tombstone은 현행 장소 사용 오류로 유지했다.

독립 검토는 테스트의 잘못된 예상 진단을1개 찾아냈다. 기존 Registry의 Item 타입은 고정 Prefix를 요구하지 않으므로 Location 이름을 Item으로 등록한 fixture는 ledger구조상 유효하고 새 장소검사에서 SCENE_LOCATION_KIND 오류를 내야 한다. 테스트 기대를 해당 진단으로 수정했다. 구현의 타입검사를 생략하지 않았다.

PowerShell AST 검사와 경로/저장 보호 구조 검토도 통과했다. optional 추가 검사를 필수 완료라고 기록하지 않았고, 최종검증 범위는 실제 실행한145 자체검사를 기준으로 했다.

## audit-01 첫 실행 실패

C# 컴파일 오류0/경고0이었지만 장소 자체검사99번째에서 테스트 fixture가 실패했다. Schema1 Event fallback 시험에서 JsonUtility.FromJsonOverwrite가 생략한 sceneLocationId를 이전값으로 보존했다. 실제 대상은 빈 Node가 아니라 명시 override가 남은 Node였고 resolver가 Schema1 override를 거절한 것이 정상이다.

예외 원문: `Scene location self-test 99: Expected a declared location: A Node location override requires Core content schema 2.`

빈 override를 명시적으로 직렬화해 fixture를 고쳤고 Schema1 override의 직접 거절도 검사했다. 실제 Runtime 규칙/대사를 느슨하게 변경하지 않았다. audit-01 로그와 source/Owner 지문은 그대로 남겼다. 첫 runner는 생성되지 않은 scene-location-report를 읽어 예외 표면을 가렸으므로 보고 파일 존재 여부도 처리해 원래 Unity 실패를 보존하도록 수정했다.

## audit-02 실제 최종 검수

장소145, Registry85, staging200 자체검사 PASS. 기존 C01 결과7경로, C02 책임4경로 및 Builder round-trip/디스크 Save/Resume/중복/Visual Seed 회귀 PASS. C# 오류·경고0, exit0이다.

현재 Catalog의C01 31/C02 14 노드는 legacy schema1/content1, location은 여전히 비었다. 읽기진단이 ERROR0/GAP45를 출력했다. raw Runtime context lookup은 이 공백을 숨기지 않고 RunState JSON을 바꾸지 않는다. 현재 Canon currentERROR20/GAP24, targetERROR50/GAP122는 별도보고에 그대로 남았다.

## 격리 실행 경계

- 실행 전후 고정 격리project/product, 열린 Editor, 경로 겹침, 복사 원본 SHA를 확인했다. Background Unity는Hidden으로 실행했다.
- 실제 Owner Save는 시험 fixture로 복사하거나 덮어쓰지 않았다. 두 실행의 저장 지문이 UNCHANGED다.
- audit-02 실행 보호 source1,031파일이 전후 일치한다. 원래1,021파일 기준 변경은 명시 Definition/Runner2개뿐이며 Production Core Asset·RunState·기존대장은 그대로다.
- 장소 감사는 currentAsset 읽기와 hash 확인을 먼저 수행한다. 기존C02 책임감사는 그뒤 오직 격리프로젝트에서 Builder/시험Save를 실행한다. 이 테스트의 내부 쓰기를 Production 콘텐츠 수정으로 보고하지 않는다.
- 새schema/location의contentmetadata는RunState저장구조에추가하지않았다. SaveVersion14를 유지했고 live Import는false다.

일반 배경·인물·연출 소비, 새C01/02 정본경로, Save15 이행, C03~20와 모바일기기검수를 이 실행의PASS로 주장하지 않는다.
