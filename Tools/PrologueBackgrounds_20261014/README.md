# 프롤로그 정지 배경 6장 연결

Owner 제공 원본: N:/개인/0게임개발/UDT3/Art/BG/프롤로그
Unity 보관 위치: Assets/_UDT3/Art/BG/Prologue

1. 01.png — 광장 / 첫 아침과 종소리
2. 02.png — 귀환길 / 돌아오는 원정대
3. 03.png — 환영 / 광장에 들어선 원정대
4. 04_wall_of_names_khata_v3.png — 이름이 새겨진 돌벽
5. 05_erased_name_closeup_v3.png — 지워진 이름 자리 확대
6. 06.png — 떠나는 길 / 마지막 ‘다섯 해…’ 이후 두 페이지

마지막 독백 직전 ‘벽의 빈자리를 바라보았다’까지는 기존 돌벽 배경을 유지한다. 대사·화자·누적 추가 문장·페이지 순서를 수정하지 않는다. 배경 연결은 ReturnDayContent.asset의 Sprite 참조와 마지막 두 페이지의 배경 인덱스로 저장한다. Inspector의 6번째 배경 이름은 ‘떠나는 길’이다. 원고 변경 전 백업: OwnerManuscript.before.asset.txt.

이미지는 원본 그대로 복사하며 Single Sprite, Mipmap off, Clamp, 최대2048로 가져온다. 기존 정지 이미지/레터박스/배경 등장 후 dim70/누적 출력 규칙 유지. 게임 SaveVersion18 유지.

단계: 데모 D1 배경 연결. W7 HOLD / 기존 대단계 W0~W6 7/13≈54% (출시 완성률 아님).

검증 완료: Unity6000.6.0f1 격리 Play에서 현재38페이지·테스트51전환 PASS. 모든 페이지의 배경 Sprite 로드/활성화/연결 및 누적 출력·종료 게이트 확인. 원본6장 해시 동일, 원고는 배경 참조/최종두페이지 인덱스 외 내용 동일.
