# 전투·C01 배경 연결 — 2026-10-17

Owner 지정 폴더를 확인했고 각각1장의 PNG가 있다. 원본을 수정 없이 본편에 복사했다. 두 원본은1672×941이다.

- `Art/BG/Battle/01.png` → `Assets/_UDT3/Art/BG/Battle/01.png`: 전투 기본 배경.
- `Art/BG/CoreEvent/c01.png` → `Assets/_UDT3/Art/BG/CoreEvent/c01.png`: EV_CORE_C01에만 연결.
- 연결 설정: `Assets/_UDT3/Resources/EncounterPresentationMedia.asset`. Inspector에서 Battle을 교체하거나 Core Events에 기존 이벤트 ID별 이미지를 추가할 수 있다.

다른 코어에는 C01 배경을 임의 적용하지 않는다. 미지정 코어는 기존 배경 선택을 유지한다. 일반 본편의 배경 선택과 코어 독립 검수 화면 모두 연결했다. 공통 편집 원고에서는 새 배경이 fallback으로 사용되며 원고에 명시적으로 지정된 페이지 배경은 유지한다.

전투·코어 배경을16:9 표시 영역에 비율을 유지해 채운다. 다른 창 비율에서도 코어 배경이 창 전체 크기로 잘리지 않도록 공통16:9 프레임을 사용했다. 기존 이미지의 극소수 가장자리 비율 차이는 ScaleAndCrop으로 처리한다.

전투 배경 위 상대 행동/설명 글씨가 묻혀서 기존 밝은 둥근 패널을 그 뒤에 추가했다. 제목/설명 위치와 기본 글씨 크기는 유지했다. 카드·능력 메뉴·상태 박스·캐릭터·메뉴 버튼 위치, 전투 규칙, 대사, 원고, 배경 전환/dim 시간, 코어 BGM 무음 규칙, 저장 형식은 바꾸지 않았다.

## 검증

격리 Unity 실제 Play에서 기존 전투 저장을 복원하여 전투 배경의 지정/렌더링을 검사했다. C01은 메모리 세션을 코어 표시 씬에서 실행하여 공통 대화와 배경의 실제 렌더링을 확인했다. C02에는 배경 매핑이 없는 것도 확인했다. 최종 `unity-audit-run4.log`와 `visual/RESULT.txt` PASS. 전투/C01 스크린샷을 직접 확인했다. 전체 이벤트 순회는 이번 범위에 포함하지 않았다.

본편 DLL에서 새 배경 연결 클래스와3개 적용 지점이 컴파일됐음을 확인했다. 변경 소스4개·신규 클래스·연결 에셋·PNG2장은 검증 프로젝트와 동일하다. 원본 PNG와 복사본의 SHA256도 동일하다. Owner 저장은 수정하지 않았고 격리 검증 저장은 원복했다.

증거: `visual/battle.png`, `visual/core-c01.png`, `visual/RESULT.txt`, `ORIGINALS.json`, `TESTED-SOURCES.json`, `MAIN-COMPILED.json`, `unity-audit-run4.log`.

진행: W0~W6 완료7/13 약54%, W7 확장 HOLD. 이번 데모 배경 적용 완료.
