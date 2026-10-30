# 우당탕 원정대 Sites — v122

공유 주소: https://udt3.happycurry1.chatgpt.site
제작자 통계: https://udt3.happycurry1.chatgpt.site/admin

최신 Unity v122를 브라우저용으로 빌드한다. 본편에는 메시지형 대화 로그와 이미지 타이틀을 반영하고 Windows v122도 별도로 만든다. 웹 전용 오디오·저장·한글 입력·통계 어댑터는 별도 웹 클론에만 설치한다. 기존 Site ID·공개 접근·R2 BUCKET·D1 DB·이전 릴리스는 유지한다.

## 플레이와 저장

- 이전 v121의 최초 다운로드는537,656,616바이트(약513MiB)였다. 현재 크기는 web-host/build-manifest.json의 totalBytes를 기준으로 한다. 게임 원고·규칙을 줄이지 않는다.
- 브라우저 저장은 같은 사이트의 IndexedDB에 남으며 Windows 저장과 별개다. 기존 웹판의 DefaultCompany/UDT3 식별자를 유지한다.
- v121의 MBTI·활동 집계와 엔딩 후 타이틀 복귀를 유지한다. 브라우저 그만하기는 저장 동기화 후 실행 화면을 닫고 시작 화면으로 돌아온다.
- 서비스 워커는 사용하지 않는다. 큰 Unity data는20MiB이하 R2 청크에서 서버가 스트리밍한다. 이전 loader와 streamed route도 보존한다.

## 선택적 익명 통계

- 시작 전 통계 참여 체크박스는 기본 해제다. 미참여도 플레이 가능하다.
- 수집: 익명 회차·진행 반달·저장된 선택/활동 발생·판정 반영 여부·최신8성향 횟수·직업 가능성·완료 여부.
- 입력한 이름·생일·자유 입력·전체 저장 파일·파일 경로는 보내지 않는다. Unity 내부 회차 키는 브라우저에서 별도 UUID로 매핑한다.
- 현재 회차 기록을 읽으므로 중간에 참여하면 해당 회차의 저장된 선택도 포함할 수 있다. 선택 당시 자원·알 수 없는 대안은 만들어내지 않는다.
- 같은 선택 발생의 재전송은 중복 저장하지 않는다. 반복 활동과 질문별 대화 중복 제거는 v121의 counted 플래그/최신 횟수를 따른다.
- 참여 철회 또는 수집 기록 삭제는 현재 연결된 익명 수집 세션의 서버 기록을 삭제하며 게임 저장은 유지한다. 실패 시 수집을 멈추고 삭제를 재시도할 수 있다.

## 관리자

/admin은 Sign in with ChatGPT를 통해 사이트 소유자의 검증된 계정만 허용한다. 공개 게임은 로그인 없이 접근한다. DB에 플레이어 이메일·이름을 저장하지 않는다.

통계는 참여 브라우저 수, 회차 수·완료율, 반달별 도달, 활동/선택 빈도, 최신 성향과 직업 가능성 분포를 보여주며 CSV를 받을 수 있다. 브라우저 수는 사람 수와 다르며 성향 횟수는 성격 확률이 아니다.

v122 새 회차는 v122로 기록한다. 기존 v121 회차를 이어하면 최초 기록 버전과 분석 ID를 유지하여 업데이트 자체를 새 플레이로 중복 집계하지 않는다. 기존 미전송 기록도 v122로 재태깅하지 않는다. 관리자 기본 조회는 v122이며 이전 회차는 v121 필터로 볼 수 있다.

## 구현과 운영

- web-host/: 시작 화면·통계 동의·Unity 실행 호스트.
- worker/: R2 스트리밍·수집 API·관리자와 로컬 검증.
- drizzle/: 이미 적용한 SQL과 journal은 변경하지 않고 후속 migration을 추가한다.
- tools/unity-adapters/: 최신 Unity 소스에 대한 웹 전용 audio/quit/telemetry adapter와 설치/빌드 도구.
- retained-packages/, retained-host/: 이전 게임 탭이 사용하던 주소를 유지하는 메타데이터와 작은 호스트 파일.
- .openai/hosting.json: 기존 Site ID, R2 BUCKET, D1 DB 선언. 비밀값은 넣지 않는다.
- 관리자 정책 런타임 키: UDT3_STATS_OWNER_EMAIL_SHA256. 값은 Sites secret에만 둔다.
- 자산 업로드용 임시 UDT3_UPLOAD_SECRET과 업로드 경로는 최종 배포에서 제거/비활성화한다.

조립: node tools/build-worker.mjs --input web-host --output dist --manifest .openai/hosting.json --retain-reports retained-packages --disable-uploads
검증: node --test worker/server.test.mjs worker/build-worker.test.mjs worker/telemetry.test.mjs worker/telemetry-client.test.mjs

v121 초기 배포에서는 검증57개가 통과했다. 당시 실제 배포·브라우저 검증 범위는 D:/unity/project/UDT3/Review/sites_v121_20261027/의 증거와 Notion 제작 기록을 확인한다. 테스트 회차는 실제 사용자 통계에 남기지 않는다.

## 한국어 이름 입력 수정 / 2026-10-27

웹 이름 칸은 브라우저 HTML 입력으로 한글 조합을 처리하고 완성된 문자열을 기존 Unity InputField에 반영한다. 기존 자리·배경·1~20자 확인·생일·저장 식별자·통계 수집 정책은 유지한다. 조합 중 Enter가 게임 진행으로 전달되지 않으며, 이름은 서버·통계·로그에 추가하지 않는다. 설치는 플랫폼·통계 어댑터 다음 `python tools/install-web-name-input.py`를 실행한다.

당시 관련 검증은 `node --test worker/name-input.test.mjs worker/server.test.mjs worker/build-worker.test.mjs worker/telemetry.test.mjs worker/telemetry-client.test.mjs` 68개가 통과했다. 한글 수정의 빌드와 배포 증거는 `Review/sites_korean_input_20261027`에 별도로 남긴다.

## v122 대화 로그와 이미지 타이틀

대화 로그 폭을 기존의 절반으로 줄이고, 발화자 이름과 개별 말풍선을 사용한다. NPC는 왼쪽 원형 얼굴 사진과22pt 대사, 원고에서 명시된 플레이어 발화는 사진 없이 오른쪽 파란 말풍선이다. 나레이션은 이름을 생략한21pt 중앙 말풍선이다. 닫기는 밝은 바탕과 남색 글씨의 하단 버튼이다. 읽은 이력과 원고·자동/스킵 정책은 유지한다.

실제 Unity 타이틀에 새 투명 로고 PNG를 연결했다. 초기 v122의 두근거림은 후속 요청으로 제거했다. 현재는 고정 크기의 로고를2초간 왼쪽에서 오른쪽으로 드러내며 불투명도30%→100%와 작은 별빛이 진행 경계를 따른다. 메뉴는 효과 시작2초 후부터 등장한다. Sprite가 없으면 기존 텍스트에도 마스크·불투명도를 적용한다. 웹 시작 호스트의 두 텍스트 제목은 그대로다.

Unity 실제 로그 레이아웃95개·타이틀 연결28개, 웹 Node74개·C#통계21개·JS브리지32개가 통과했다. Windows 빌드는 오류0·경고0, WebGL 빌드는 오류0·기존TMP 컴파일 안내3개다. 두 UI의 실제 Unity 정적 렌더를 확인했다. 전체게임 재플레이와 v122 실제브라우저 플레이를 수행했다고 표기하지 않는다. 증거는 `Review/dialogue_log_title_v122_20261027`에 남긴다.

타이틀 연출 후속 수정은 게임 버전v122를 유지한0.1.1 UI 패치다. 원본 로고·씬·메뉴지연·로그·저장·통계 규칙을 유지하고, 별빛은 완료/숨김/취소/재시작/즉시 표시에서 정리한다. 새 검증과5단계 실제 Unity 렌더는 `Review/title_reveal_v122_20261027`에 보존한다. 웹 전용 감사 출력 경로는 `UDT3_SITES_EVIDENCE_DIR`로 분리해 이전 배포 증거를 덮지 않는다.

원형 프로필 로그는0.1.2 UI 패치다. 이미 등록한 NPC 사진과 관계도 얼굴 영역을 발화 시점에 기록해 원형 마스크에 표시하며, 장면을 바꾸어도 인물이 달라지지 않는다. 플레이어와 NPC는 이름 대신 명시된 역할·ID로 구별한다. 원본 사진·원고·타이틀 연출·저장·통계는 유지한다. 현재 검증 증거는 `Review/dialogue_log_portraits_v122_20261027`에 별도로 보존한다.

활동 결과 하단 버튼은0.1.3 UI 패치에서 일정·보상 연출 진행 중 숨긴다. 기존 진행 가능 조건을 만족한 시점에만 다음 일정의 ‘다음’ 또는 마지막 일정의 ‘계속하기’를 표시한다. 일차형·방문·휴식과 공통 결과 경로에 적용하며, 영수증 없는 준비 화면의 ‘활동 시작·다시 편집’은 유지한다. 날짜·경험치·보상·진행 시간·저장·통계는 바꾸지 않는다. 증거 경로는 `Review/result_footer_visibility_v122_20261027`이다.

0.1.4는 원고 편집기에서 사용자가 고친 두 표시용 원고를 포함한다. 마르다 첫 방문의 마지막 나레이션과 뵈뵈 첫 방문의 첫 나레이션 줄바꿈을 기존 DialogueSequences 연결로 반영한다. 기본 JSON의 sourceText 연결을 임의로 바꾸지 않는다. 전체 원고의 줄바꿈·문장 검토는 `Review/manuscript_review_v122_20261028`에 별도로 정리하며, 검토 후보 문구를 이번 배포에서 일괄 수정하지 않는다.
