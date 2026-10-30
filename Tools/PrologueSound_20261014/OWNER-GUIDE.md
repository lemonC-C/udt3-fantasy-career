# 프롤로그 효과음 설정과 생성 프롬프트

UDT3 → 프롤로그 → 원고 편집 → 페이지와 추가 문장 선택.
‘이 문장의 효과음’에 Project의 AudioClip을 넣고 ‘효과음 음량’(0~1), ‘문장 시작 후 지연(초)’을 설정한 뒤 원고 저장.

효과음은 해당 문장의 출력 시작을 기준으로 한 번 재생한다. 새 배경의 최초0.42초 배경 표시 이후 문장 시작에 맞춘다. 홀드·타이핑 갱신으로 재생을 반복하지 않는다. 파일 미지정은 무음. 게임 설정 효과음 음량과 문장별 음량을 곱한다.

다음 문장으로 넘어가면 아직 시작하지 않은 예약은 취소한다. 같은 페이지에서 이미 재생 중인 소리는 자연스럽게 끝나며 새 효과음이 시작되면 교체된다. 다른 페이지로 넘어가거나 프롤로그 종료/컴포넌트 비활성화 시 효과음과 예약을 정리한다. 문장 순서 변경/삭제 시 연결 효과음도 함께 이동/삭제한다. 페이지 복제는 효과음을 포함하고 새 빈 페이지는 무음으로 초기화한다.

이번 작업은 설정 기능이며 음원 파일을 생성하거나 임의 배정하지 않았다. 프롤로그 원고/배경과 SaveVersion18 유지.

## AI 효과음 프롬프트

1. 종소리 / 약6초: Small village bell tolls exactly three times, evenly spaced, crisp strikes and gentle outdoor decay. Six seconds. No music, no voices.
2. 귀환길 / 약3초: Slow tired footsteps and horse hooves on cobblestones, faint leather and gear rattles. Three seconds. No music, no voices.
3. 환영 / 약4초: Warm applause and brief wordless cheers from a small village crowd, gently fading out. Four seconds. No music, no intelligible speech.
4. 돌벽 / 약2초: Two distinct light chisel-and-hammer taps on stone, tiny stone chips falling. Two seconds. No music, no voices.
5. 지워진 자리 / 약3초: A faint cold breeze brushes across an old stone wall, fading into silence. Three seconds. No music, no voices, no scraping, no horror sting.
6. 떠나는 길 / 약5초: Gentle spring breeze along a quiet country road, soft bare branches rustling, natural fade-out. Five seconds. No music, no voices.

길이와 종소리 횟수는 생성 후 직접 들어보고 확인한다. 종소리3회는 한 파일로 만들어 해당 문장에 한 번만 연결한다. 5번 장면은 소리 크기를 낮추어 정적을 유지한다.

검증 증거: unity-validation.log / PrologueSoundAudit.cs.txt. 실제 생성 음원의 품질·믹스·청감은 이후 Play에서 확인한다.

진행: 데모 D1 효과음 Inspector. W7 HOLD / 기존 대단계7/13≈54% 유지(출시 완성률 아님).
