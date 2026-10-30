# C02-03 책임 확정 검증

승인된 `OP_C02_A_ADD_JOB`, `OP_C02_B_ADD_JOB`, `OP_C02_C_ADD_JOB`,
`OP_C02_D_ADD_JOB`을 각각 기존 ENTER에 연결한다. 책임 선택 문구와 Branch는
그대로이며, 직업은 장인 / 수호자 / 교역가 / 발명가다.

공통 Runtime 및 RunState 구조는 변경하지 않는다. SaveVersion은 3이다.
새로운 Style 선택지나 대사는 이 단계의 범위가 아니다.

## Unity에서 데이터만 검사

`UDT3 > Data > Validate C02 Foundation Data`

정상이면 `C02 Foundation Validation PASS` 및 `JobOperations: 4/4`가 표시된다.
데이터 재생성이 필요할 때만 `UDT3 > Data > Rebuild C02 Foundation Data`를 사용한다.
기존 C02-01 메뉴 이름은 호환성을 위해 유지했다.

## 저장·재개 자동 감사

프로젝트 루트에서 PowerShell로 실행한다.

```powershell
& ./Tools/Run-C02ResponsibilityAudit.ps1
```

Unity 설치 경로가 다르면 `-UnityEditor '설치 경로/Editor/Unity.exe'`를 전달한다.
이 스크립트는 Assets / Packages / ProjectSettings를 임시 프로젝트로 복사하고,
복사본의 회사명·제품명을 테스트용으로 바꾼 다음 Unity를 batch mode로 실행한다.
열린 원본 프로젝트 및 실제 플레이 저장 파일에 자동 감사를 실행하지 않는다.
첫 실행은 복사본의 Library 생성과 패키지 Import 때문에 시간이 걸릴 수 있다.

자동 감사 진입점은 `UDT3.EditorTools.C02ResponsibilityConfirmAudit.Execute`다.
이 진입점은 테스트용 회사명·제품명과 batch mode를 확인한 후에만 실행된다.
로그와 복사본 경로는 스크립트가 출력하며 검토를 위해 그대로 보관한다.
성공 판정은 Unity 종료 코드 0과 `C02-03 RESPONSIBILITY AUDIT PASS`를 모두 요구한다.

## 확인할 저장 동작

- 책임 확정 전에는 C02 JobEvidence가 없다.
- A/B/C/D 중 고른 책임의 ENTER에서 C02 JobEvidence가 정확히 1개 기록된다.
- `RESPONSIBILITY_CONFIRMED`는 ENTER에서 실제 디스크에 저장된다.
- 동일 Operation 재적용, 저장 후 재개로 증거가 증가하지 않는다.
- ENTER에서 다음을 누르면 해당 STYLE Anchor에 도착한다.
- STYLE 진입만으로 자동 저장하지 않으므로 재실행은 마지막 ENTER에서 이어진다.
- C01 완료·기억·관계·누적 증거를 보존하고 C02는 미완료 상태다.
- 지워진 흔적 발견 Memory/Flag를 생성하지 않는다.

STYLE Anchor에는 승인된 선택 세트가 아직 없다. 화면에서 선택 세트가 없다고
표시되는 지점이 이번 구현의 끝이다. Style ID·한국어 문구 승인 후 확장한다.

## 정본

- [11-3-5 C02 Runtime Sample](https://app.notion.com/p/3db5072731a781c99ce2f0532b9987d9)
- [11-3-2 Stable ID Registry](https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910)

두 문서의 2026-09-18 C02-03 Owner Approval을 기준으로 구현했다.
