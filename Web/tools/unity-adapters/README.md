# v121 웹 어댑터 적용 기준

이 디렉터리를 Unity 프로젝트에 통째로 덮어쓰지 않는다. 이전 웹판의 전체 파일 어댑터는 이력 자료이며, 특히 구형 `DemoCombatFlow.cs`를 복사하면 최신 엔딩·MBTI·타이틀 복귀가 퇴행한다.

최신 원본을 별도 웹 빌드 클론에 동기화한 다음 `tools/install-web-platform.py`와 `tools/install-gameplay-telemetry.py`로 지정된 최소 웹 변경만 적용한다. 실제 v121 적용 범위와 해시는 `Review/sites_v121_20261027/clone_overlay_report.json` 및 `telemetry_install.json`을 확인한다.

원본 Unity 프로젝트와 Windows 릴리스에는 이 웹 어댑터를 적용하지 않는다. 브라우저 저장의 기존 `DefaultCompany/UDT3` 식별자와 v121 엔딩 후 타이틀 복귀를 보존한다.

2026-10-27 한국어 이름 입력 수정은 `tools/install-web-name-input.py`로 추가한다. 기존 플랫폼·통계 어댑터를 유지한 웹 클론에 `WebNameInputBridge.cs`와 `UDT3NameInput.jslib`만 설치한다. 브라우저 호스트에는 `name-input.js`가 필요하며, 기존 이름 칸 위의 HTML 입력에서 한글 조합을 완료한 전체 값을 기존 `InputField.text`로 전달한다. 이름·저장 규칙과 통계 스키마는 변경하지 않는다. 호스트가 준비되지 않으면 원래 입력칸을 유지한다.
