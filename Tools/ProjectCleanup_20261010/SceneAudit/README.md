# Unity 씬·프리팹 정적 검수 — 2026-10-10

## 최종 적용 후 재검수

QA 검사를 통과한 5개 씬이 본 프로젝트에 반영된 뒤, 본 프로젝트를 다시 읽어서 확인했다. 초기 원장 `scene-inventory.json`은 유지하고 `final-scene-inventory.json`과 `final-preservation-check.json`을 별도로 저장했다. 5개 hierarchy 목록은 현재 상태로 갱신했고 이전 목록은 `BeforeCleanupHierarchy`에 보관했다.

- 현재 Assets: 씬 36개, 프리팹 0개, GameObject 합계 2,641개. 초기 씬 합계는 2,657개였고 불필요한 GameObject 16개가 제거됐다.
- 초기 검사했던 SceneUI 프리팹 31개(2,375개 GameObject)는 최신 씬과 혼동되지 않도록 Assets 밖 Tools로 보관됐다. 사용자 게임에서 사용 중인 PrefabInstance를 삭제한 것이 아니다.
- 누락 스크립트 0, 깨진 로컬 fileID 0, 누락 외부 GUID 0.
- 타이틀 54→48개, 인게임 1,997→1,987개 GameObject. 부트·생성·프롤로그 GameObject 수는 유지됐다.
- 생존 GameObject의 기존 RectTransform 위치·크기·부모가 모두 동일하다. 인게임 SceneUiControl 879개의 내부 key/group, 위치·크기 offset, 폰트·Sprite·문구 override 값이 초기 상태와 동일하다.
- 사용자가 지정한 결과 이미지 -278.5714, 설명 -612, 보상 -734의 PosY가 정확히 유지됐다.
- 5개 씬 모두 Camera / EventSystem / FlowSceneController 각각 1개다.

QA 정리 도구의 별도 실행 결과는 오브젝트 16개·컴포넌트 52개 제거, 직접 제거한 컴포넌트 7개, 표시 그룹명 18개·음악 설정명 5개 변경으로 기록됐다. 컴포넌트 52개에는 제거한 오브젝트에 붙어 있던 Transform·Image 등도 포함된다. 현재 보고서 아래의 구조 수치는 별도 표기된 최종 값을 제외하면 **작업 전 감사 기준**이다.

## 범위와 검수 방식

`Assets`의 `.unity` 36개와 `.prefab` 31개, 총 67개를 전부 검사했다. YAML 오브젝트/컴포넌트/Transform 부모 관계/로컬 fileID/외부 GUID를 직접 대조했다. `Assets`, `Packages`, 실제 `Library/PackageCache`의 메타데이터까지 확인했다. Unity 실행이나 사용자 저장 데이터 접근은 하지 않았다.

`scene-inventory.json`은 상세 원장이고, `00_Boot`~`04_InGame`의 `*-hierarchy.txt`는 각 씬의 오브젝트와 컴포넌트 목록이다. 5,032개 GameObject는 **정돈 작업 적용 전**의 전체 씬·프리팹 합계다. 프리팹/씬에 같은 UI 사본이 있으므로 실행 시 동시에 생기는 개수로 해석하면 안 된다.

## 확인 및 복구

| 항목 | 결과 |
|---|---:|
| Missing Script | 0 |
| 존재하지 않는 로컬 fileID 참조 | 0 |
| 존재하지 않는 외부 GUID | 복구 전 2 / 복구 후 0 |
| 현재 GameFlow 씬 내 Camera | 씬마다 1 |
| 현재 GameFlow 씬 내 EventSystem | 씬마다 1 |
| 현재 GameFlow 씬 내 FlowSceneController | 씬마다 1 |
| 현재 GameFlow 씬 내 PrefabInstance | 전부 0 |

`04_InGame`이 참조하던 두 생성 스프라이트가 본 프로젝트에서 누락되어 있었다. 동일한 검사 프로젝트에서 **PNG와 메타 파일을 정확히 한 쌍씩** 복원했다. GUID와 Sprite subasset fileID를 모두 유지했다.

| PNG | GUID | Sprite fileID |
|---|---|---:|
| `B1E4AFDE709980CFCE7E.png` | `e39365e47e9f6b04b8a7dbbfec1f0b96` | 513966786039712501 |
| `A626EED6CCA3BA448F7E.png` | `0193d2e6697af4e42aef92406647dfec` | 2066279495506454552 |

원본 위치: `D:/CodexData/temp/UDT3-TestWorkbench-20261007/Assets/_UDT3/UI/SceneObjects/Generated/`.
복구 위치: `D:/unity/project/UDT3/UDT3/Assets/_UDT3/UI/SceneObjects/Generated/`.
대상 파일은 복구 직전에 PNG/메타 모두 존재하지 않았다. `RestoredSpriteAssets/restore-manifest.json`에 원본/복구 경로, SHA256, GUID, subasset fileID를 기록했다. 동 폴더의 복사본으로 복구 근거를 보관했다.

## 현재 게임 흐름 씬의 구성

| 씬 | GameObject | 자기 상태가 inactive인 오브젝트 | 중요한 구성 |
|---|---:|---:|---|
| 00_Boot | 13 | 1 | 로고 뷰/공통 표시 설정/단일 카메라·입력 |
| 01_Title | 54 | 4 | 타이핑 타이틀/6메뉴/저장 슬롯/폐기된 이미지 타이틀 |
| 02_CharacterCreation | 101 | 3 | 이름 입력/월·일 휠/비활성 생일 데이터 Dropdown |
| 03_Prologue | 17 | 0 | 임시 프롤로그/생활 시작 |
| 04_InGame | 1,997 | 26 | 생활·코어 UI 2개 Renderer / 메뉴 포함 Canvas 4개 / NPC 미디어 13명 |

04_InGame의 UI Renderer 2개와 Canvas 4개는 생활 UI, 코어 UI, 저장·설정 UI 등을 분리한 구성이다. Camera/EventSystem 중복으로 오인해서 제거하지 않는다. `SceneUiControl`은 884개이며, 25개 화면 그룹의 활성 상태를 Renderer가 바꾸는 구조다. 초기 inactive 화면들은 사용하지 않는 오브젝트라는 증거가 아니다.

## 삭제 근거가 확인된 대상

### 타이틀의 이전 표시

`01_Title`의 `02_Title · 타이틀` 아래:

- `Subtitle` — GO 152739608. 비활성 Text. 외부 컴포넌트 참조 없음.
- `Game Title` — GO 748526318. 비활성 Text. 외부 컴포넌트 참조 없음.
- `Title Logo · 순차 등장` — GO 1396506805 및 스프라이트 자식 3개. 비활성 `TitleLogoEntrance`와 이미지 3개. 서브트리 외부의 참조는 부모 Transform 자식 목록뿐이다.

현재 타이틀은 활성 `TitleTextEntrance`가 담당한다. `TitleScreenView`에서 이미지 연출의 존재 확인은 활성 상태를 조건으로 하므로, 이미 비활성인 이전 이미지 서브트리를 제거해도 타이핑 메뉴 대기 흐름을 바꾸지 않는다. 씬 삭제 대상은 총 6개 GO다. `TitleLogoEntrance.cs` 자체는 오래된 Editor 생성 도구에서 참조할 수 있으므로 씬 정리와 별개로 참조 확인이 필요하다.

### 캐릭터 생성의 화면을 가리던 컴포넌트

`03_CharacterCreation · 이름과 생일` — GO 1100907766:

- disabled `Image` — 1100907768. Sprite 없음, 크림색 불투명 채움, 외부 참조 없음.
- `CanvasRenderer` — 1100907769. 같은 disabled Graphic만 지원하며 외부 참조 없음.

두 컴포넌트만 제거할 수 있다. GameObject, RectTransform, 입력 자식, CanvasGroup은 유지한다. `CharacterCreationView.Initialize`의 `GetComponent<Image>()` 처리에는 null 검사도 있다.

### 제거된 전환 효과의 남은 네이티브 UI

현재 `BlackOverlay()` 호출은 `DrawFullVisit()` 안에서 static dim을 그리는 한 곳뿐이다. 호출 시 화면 그룹은 반드시 `Visit Dialogue` 또는 `Visit Shop`이다. 따라서 다음 키는 현재 코드에서 만들 수 없다.

- `Activity Cards · WORK/BlackOverlay/Image/0`
- `Life · Results/BlackOverlay/Image/0`
- `Visit Dialogue/BlackOverlay/Image/1`
- `Visit Dialogue/BlackOverlay/Image/2`
- `Visit Shop/BlackOverlay/Image/1`

5개 control GO와 각각의 Sprite 자식, 총 10개 GO는 남은 전환 스냅샷이다. 반면 `Visit Dialogue/BlackOverlay/Image/0` 및 `Visit Shop/BlackOverlay/Image/0`은 현재 static dim에 필요하므로 유지한다.

## 반드시 보존할 구성

- `Birthday Data · 기존 저장 연결`과 month/day Dropdown: CharacterCreationView가 실제 날짜와 options 목록을 읽고 월 변경 시 일 수를 갱신한다. 휠 UI 뒤에 가려진 데이터 연결이며, 비활성이라고 삭제하면 생일 생성이 깨진다.
- `Life Template · 시작 생활 데이터 설정`: 생활 복제와 시작값·데이터 연결에 사용하는 비활성 템플릿이다.
- 생활/코어 UI의 inactive 화면 그룹, 저장 메뉴 Overlay: 진행 상태와 메뉴 열기에 따라 활성화된다.
- 현재 `Title Menu · 버튼` 같은 코드에서 `Transform.Find`로 찾는 이름: 보기 좋은 이름으로 바꾸려면 코드도 함께 바꿔야 한다.
- `SceneUiControl.group`과 `key`: 화면 상태 및 네이티브 UI 바인딩의 내부 식별자다. Hierarchy 표시 이름과 분리해서 유지해야 한다.
- `DrawResultSchedule/Panel/4`~`/7`: 완료된 일정에는 흰 기본 패널과 색상 패널을 모두 그리므로 4일정에서 최대 8패널이 실제로 필요하다.
- 결과의 `BottomButton/Button/3`: 실행 전 `활동 시작`을 포함한 4버튼 결과 화면에서 사용된다.
- 현재 결과 위치: 이미지 `DrawActivityScene/Panel/1` PosY -278.5714, 설명 `ResultLabel/Label/0` PosY -612, 보상 `DrawActivityScene/Label/1` PosY -734.

## 오래된 프리팹 사본과 씬의 불일치

현재 GameFlow 씬의 UI는 PrefabInstance가 아니라 씬에 풀린 오브젝트다. `Assets/_UDT3/Prefabs/SceneUI`의 프리팹은 자동으로 현재 씬과 동기화되지 않는다.

- `Activity Cards · LEARN.prefab`: 120개 control. 현재 씬의 LEARN에는 107개가 있다. 프리팹에만 존재하는 이전 키 52개, 씬에만 존재하는 현재 키 39개. 이전 설명/XP/전환 배경 관련 control과 새로운 `DrawLearnCardContent` 표시가 서로 다르다.
- `Life · Results.prefab`: 55개 control. 현재 씬에는 57개. 프리팹에만 존재하는 이전 키 4개, 씬에만 존재하는 현재 키 6개. 최신 결과/보상 제목과 날짜·이름 박스가 프리팹에 없다.
- 다른 생활 UI 사본에도 삭제했던 `DrawPresentationLayout/Image/0`~`/2`, 이전 날짜 아래 label 키가 남아 있다.

**오래된 프리팹으로 현재 씬을 다시 만들면 사용자가 수정한 위치와 최근 UI 구성이 되돌아갈 수 있다.** 재사용이 필요하면 현재 씬에서 해당 그룹만 다시 저장하거나, 이전 사본임을 명확히 표시해야 한다. 최신 사용자 위치를 낡은 프리팹 기준으로 맞추지 않는다.

## 실제 오류가 아닌 항목 / 정적 검사의 한계

- SampleScene GUID가 PackageCache SpriteShape의 `Samples~/4 CustomGeometry.unity`와 같다. 이는 템플릿 씬 복사 흔적으로 보이며, 본 프로젝트 Assets 내부의 중복 GUID는 없다. PackageCache를 수정하지 않는다.
- `Bootstrap.unity`는 현재 빌드 목록 6번째에 있고 CoreEventRunner/DebugReader/MinimalUiController를 가진 초기 코어 검수 씬이다. 현재 GameFlow에서 사용하는 5씬과 용도는 다르지만 TypographyAudit 등 테스트가 이 경로를 사용한다. 빌드 포함 여부 정리와 씬 삭제를 구분한다.
- 프로젝트의 다른 PlayTest 씬들은 테스트 이름을 갖고 있으나 실제 검증 데이터 연결에 쓰인다. 사용 여부를 파일 이름만으로 판단해서 일괄 삭제하지 않는다.
- 이번 검사는 YAML 구조 및 GUID 수준의 검사다. PlayMode 이벤트 순서, 런타임 생성 오브젝트, 사용자 해상도에서의 실제 잘림은 별도 Unity 검사로 확인해야 한다.
