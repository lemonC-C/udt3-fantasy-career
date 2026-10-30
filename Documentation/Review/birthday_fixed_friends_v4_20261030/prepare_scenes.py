from pathlib import Path
import re,sys
sys.stdout.reconfigure(encoding='utf-8')
root=Path(__file__).resolve().parent
titles=['조금 서툰 축하','네 자리부터','아직 따뜻할 때','말이 겹쳐도','다음에도 같이']
labels=['첫 번째','두 번째','세 번째','네 번째','다섯 번째']
for n in range(1,6):
    if n==1:
        source=root.parent/'birthday_script_v1_20261030/02_year1_full_script.txt'
        s=source.read_text(encoding='utf-8')
        body='나레이션\n'+s.split('\n\n나레이션\n',1)[1].split('\n\n마무리 연출\n',1)[0]
        body=body.replace('[참석 NPC A 축하 대사]\n03_year1_npc_lines.txt에서 해당 인물 대사1개 삽입.','[참석 NPC A]').replace('[참석 NPC B 축하 대사]\n다른 참석 인물이 있을 때만 해당 인물 대사1개 삽입. A와 B 외 나머지 NPC 대사는 재생하지 않는다.','[참석 NPC B]')
    else:
        source=root.parent/f'birthday_script_v2_20261030/02_year{n}_full_script.txt'
        body=source.read_text(encoding='utf-8').split('[통본 시작]\n',1)[1].split('\n[통본 끝]',1)[0]
    body=re.sub(r'(우리야\n[^\n]*생일 축하해![^\n]*)',r'나레이션\n우리야가 반갑게 목소리를 높인다.\n\n\1',body,count=1)
    assert body.count('[참석 NPC A]')==body.count('[참석 NPC B]')==1
    text=f'''{labels[n-1]} 생일 — {titles[n-1]}
상태: REVIEW / 친구 고정 공통 장면 복원안 / 게임 미반영

사용 기준
플레이어의{labels[n-1]} 생일 공통 장면. 친구 셋은 고정 참석하고 아래 대화를 그대로 주고받는다. 친구별 참석 횟수 입력/독립 대사 슬롯은 없다.
NPC A/B는 실제 만난 일반 NPC 친밀 상위2명이며, 각자 자기의 실제 이번 참석 횟수1~5에 맞는 축하말만 삽입한다. 이 생일 장면의 차례로 NPC 대사 단계를 고르지 않는다.
일과 후 집에서 축하하는 기본 상황. 음식/잔/의자는 연출 소품이며 새 아이템 지급이 아니다. 이야기 진행도나 NPC 과거 동석을 가정하지 않는다.

[통본 시작]
{body.strip()}
[통본 끝]

연결 메모
이전 v1/v2의 친구들 간 생활 대화를 복원했다. 우리야가 축하를 먼저 크게 전하는 연출만 명시했다. 원고 복원으로 NPC를 연차에 연결하거나 친구 참석 카운터를 복구하지 않는다.
기억 회수 대체안은 이번 기본형에 포함하지 않는다. NPC 첫 참석의 승인 문장은 유지하고 추가 대사는03_npc_attendance_lines.txt를 사용한다. 보상/저장 연결과 날짜 충돌은 별도 구현 대상이다.
원본 이력: {source.as_posix()}
'''
    (root/f'02_scene{n}.txt').write_text(text,encoding='utf-8')
print('Prepared five fixed-friend scene manuscripts')
