NPC 이미지 스타일·비율 정리 결과 (2026-10-11)

13개 캐릭터 / 총 84개 개별 표정 PNG.
모든 캐릭터 이미지: 512×1024, RGBA, 투명 배경.
캐릭터 폴더별 6개 표정. Rhoda/Instrument에는 악기 변형 6개를 별도 보관.

표정 순서
01_Normal: 기본 / 02_Happy: 기쁨 / 03_Sad: 슬픔
04_Surprised: 놀람 / 05_Worried: 걱정 / 06_Angry: 화남
Phoebe의 06은 확정 원본의 Content(만족) 표정 그대로 유지.
Martha 원본 시트의 걱정·놀람 위치는 위 표준 순서에 맞춰 이름을 정리.

작업 기준
확정 캐릭터의 얼굴, 머리색, 의상, 소품, 원래 표정·자세를 기준으로 보정.
기존 판타지 애니메이션풍의 가는 선과 부드러운 채색에 맞춤.
여성 얼굴 폭 83px, 남성 90px을 기준으로 약 8.4% 차이 적용.
얼굴 폭은 머리카락·귀·수염을 제외한 관자놀이/윗볼의 보이는 피부 폭을 기준으로 수동 추정.
얼굴 방향·기울기와 수동 측정 오차가 있어 모든 표정의 실제 보이는 폭이 정확히 같은 값이라는 뜻은 아님.
머리 크기에 맞춰 목·몸통·팔다리 비율을 부드럽게 연결해 보정.
몸의 높이는 남성 930px, 여성 900px, Martha 850px 기준이며 원래 체격과 자세 차이 유지.
발 기준선 y=984, 캔버스 중앙과 여백 정리. 원본 자세에 따른 팔다리 위치 차이는 유지.
원본 NPC.zip과 원래 캐릭터 폴더는 변경하지 않음.

확인
84개 파일의 크기·RGBA·투명도·캔버스 가장자리 잘림 검사 통과.
밝은/어두운 배경에서 비율 연결부·머리·발·소품을 시각 점검.
Previews/All_Characters.jpg: 전체 크기 비교.
Previews/*_Expressions.jpg: 캐릭터별 표정 비교.
Production/Prompts.json: 내장 image_gen 편집 프롬프트 기록.
Production/Sprite_Index.csv: 표정별 파일 목록.
Production/Measured_Normal_Faces.json: 얼굴 크기 측정 기준.
geometry_manifest.json, validation.json: 최종 크기·비율·알파 검사 기록.

Unity 대화용 이미지로 사용할 때 동일한 Canvas/RectTransform 크기로 표시 가능.
이미지 아래쪽에 40px의 공통 투명 여백이 있으므로 발 기준 피벗은 (0.5, 0.0390625).
