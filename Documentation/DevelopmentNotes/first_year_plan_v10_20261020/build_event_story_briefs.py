"""Develop four existing REVIEW candidates, without promoting them to canon.

Writes planning artifacts only. These rewards/casts are not injected into the
numeric life witness: that model's event-input assumptions remain separate.
"""
import json
from pathlib import Path

HERE=Path(__file__).resolve().parent
SOURCE='https://app.notion.com/p/3ef5072731a781cab750f9269d2ed001'

cards=[
 dict(source_candidate_id='S1-SP4',title='첫 새싹 자리 바꾸기',season='봄',
      allowed_months=[3,4,5],suggested_boundary='해당 RunSeed가 고른 봄의 안전 경계. C01과 축제의 반달을 피해 배치하는 제안.',
      location='농경지·약초공간',cast=[dict(npc='뵈뵈',npc_id='NPC_HERBALIST')],
      problem='새싹이 한쪽에 몰려 약한 싹이 빛과 공간을 받지 못한다.',
      player_actions=['뵈뵈와 잎·뿌리 상태를 살핀다.','옮길 싹과 남길 싹의 자리를 표시한다.','작은 삽으로 옮겨 심고 이름 대신 관리 표식을 붙인다.'],
      choice_scope='누가 옳은지를 고르지 않고 같은 작업을 어떤 배치로 마무리할지 정한다.',
      choices=[dict(label='햇빛을 받는 줄부터 맞춘다',outcome='밭 가장자리의 낮은 줄에 약한 싹이 자리 잡는다.',
                    state_value='sunlit_rows',later_callback='다음 뵈뵈 방문에서 플레이어가 고른 줄과 실제로 옮겨 심은 싹을 다시 본다.'),
               dict(label='돌보기 쉬운 모둠으로 나눈다',outcome='돌보기 쉬운 작은 모둠마다 관리 표식이 남는다.',
                    state_value='care_groups',later_callback='다음 뵈뵈 방문에서 모둠 표식을 함께 확인한다.')],
      persistent_effect='선택한 배치와 직접 돌본 싹을 저장한다. 이후 약재 판별 기본수업에 같은 밭을 살피는 문맥 변형을 붙일 수 있다.',
      future_activity='뵈뵈 기본수업의 기존 해금·40XP·비용은 유지한다. 계절장면 자체가 첫 신뢰별이나 수업권을 주지는 않는다.',
      fixed_xp_proposal={'OBS':4,'KNOW':4,'DEX':4},
      xp_action_basis='상태 구분=관찰, 뵈뵈와 심는 기준 익히기=지식, 옮겨 심기=재주.',
      forbidden=['새싹의 마법적 급성장','지워진 이름 단서','장면만 보고 플레이어가 미완료한 의뢰를 완료했다고 회상']),
 dict(source_candidate_id='S1-SU2',title='해질녘 시장',season='여름',
      allowed_months=[6,7,8],suggested_boundary='C02와 겹치지 않는 여름 반달의 안전 경계. 정확한 날짜는 회차 배치로 결정.',
      location='시장',cast=[dict(npc='루디아',npc_id='NPC_MERCHANT'),dict(npc='마르다',npc_id='NPC_INNKEEPER')],
      problem='더위를 피하려 늦게 열린 시장에서 물·불빛·정리 시간이 서로 어긋난다.',
      player_actions=['루디아와 마르다에게 각자 필요한 마감 준비를 듣는다.','남은 상자와 통행을 살펴 맡을 순서를 나눈다.','작업자에게 신호를 전하고 실제 마감을 함께 끝낸다.'],
      choice_scope='두 가지 유효한 운영 방식을 고르며, 정답·성공등급으로 서열화하지 않는다.',
      choices=[dict(label='가판별 마감 순서를 맞춘다',outcome='먼저 정리한 가판부터 상자가 빠져나간다.',
                    state_value='stall_order',later_callback='다음 루디아 일하기는 이 마감 순서를 써 보는 문맥 변형으로 연결할 수 있다.'),
               dict(label='쉬는 자리와 이동 통로를 나눈다',outcome='잠깐 쉴 자리와 운반 통로가 분리된다.',
                    state_value='rest_and_flow',later_callback='다음 마르다 일하기는 시장에서 정한 역할 나누기를 회상하는 문맥 변형으로 연결할 수 있다.')],
      persistent_effect='시장 마감 방식과 함께 맡았던 역할을 저장해 배경 배치와 다음 일상 대사에 반영한다.',
      future_activity='연결되는 기존 일의 접근조건·14XP·임금·피로는 유지한다. 신뢰2별의 협동 변형은 별도 조건을 충족할 때만 열리고, 이번 장면만으로 자동 개방하지 않는다.',
      fixed_xp_proposal={'PRED':4,'LEAD':4,'EMP':4},
      xp_action_basis='마감 순서 예상=예측, 실제 역할·신호 조율=통솔, 다른 작업자의 요구 듣기=공감.',
      forbidden=['무료 품삯·수업료할인·영구 임금배율','소지 Gold가 많은 선택을 정답으로 처리','시장 시간을 실제 방문 가능시간 변경으로 임의 적용']),
 dict(source_candidate_id='S1-AU2',title='빈 자루를 꿰매는 오후',season='가을',
      allowed_months=[9,10,11],suggested_boundary='C03과 겹치지 않는 가을 반달의 안전 경계.',
      location='재봉공방·창고',cast=[dict(npc='다비다',npc_id='NPC_TAILOR'),dict(npc='요안나',npc_id='NPC_STOREKEEPER')],
      problem='수확물을 담을 자루의 약한 자리와 보관할 순서를 함께 정리해야 한다.',
      player_actions=['다비다와 솔기·구멍을 실제로 살핀다.','몇 자루를 직접 꿰매고 매듭을 묶는다.','요안나와 먼저 쓸 자루와 나중에 둘 자루의 표식을 나눈다.'],
      choice_scope='수선과 분류를 모두 수행한 뒤 어떤 관리 방식을 남길지 정한다.',
      choices=[dict(label='솔기마다 보강 표식을 남긴다',outcome='손본 자루의 솔기 옆에 작은 표식이 남는다.',
                    state_value='seam_marks',later_callback='다비다의 다음 수선 보조 대사에서 그 표식을 다시 확인한다.'),
               dict(label='꺼낼 순서대로 묶음 표식을 남긴다',outcome='먼저 쓸 묶음이 앞에 놓이고 그 순서가 표식에 남는다.',
                    state_value='storage_order',later_callback='요안나의 다음 배송물자 분류 대사에서 그 순서가 쓰인다.')],
      persistent_effect='겨울에 다시 꺼낼 수 있는 수선·보관 표식을 기록한다. 어떤 물건을 어떻게 돌봤는지 다음 장면에서 회수한다.',
      future_activity='기본 수선·분류의 자원·XP를 바꾸지 않는다. 자루를 팔 수 있는 상품이나 의뢰 납품 재고로 자동 지급하지 않는다.',
      fixed_xp_proposal={'DEX':4,'OBS':4,'PRED':4},
      xp_action_basis='바느질·매듭=재주, 약한 부분 찾기=관찰, 실제 보관·사용 순서 정리=예측.',
      forbidden=['Gold 절약만을 목표로 하는 이벤트','장면 소품을 실제 수집의뢰 재고로 중복 지급','Core C03의 단서를 먼저 공개']),
 dict(source_candidate_id='S1-WI1',title='등불을 지키는 밤',season='겨울',
      allowed_months=[12,1,2],suggested_boundary='C04와 겹치지 않는 겨울 반달의 안전 경계. Y1에 귀환이벤트를 새로 추가하지 않는다.',
      location='광장·마을 어귀',cast=[dict(npc='로다',npc_id='NPC_MUSICIAN'),dict(npc='바룩',npc_id='NPC_SCRIBE')],
      problem='긴 밤에 길과 모임 자리를 밝힐 작은 등불의 위치와 교대 몫을 정한다.',
      player_actions=['로다·바룩과 길목과 모임 자리에 필요한 불빛을 살핀다.','등불을 놓을 모양을 정하고 참여자에게 켜고 살필 몫을 나눈다.','짧은 이야기를 듣고 등불을 함께 켠다.'],
      choice_scope='두 배치 모두 같은 밤을 무사히 마무리한다. 취향과 공동생활의 기억을 남긴다.',
      choices=[dict(label='길을 따라 이어 놓는다',outcome='어귀에서 광장까지 짧은 불빛의 길이 남는다.',
                    state_value='path_lights',later_callback='다음 바룩 방문에서 그날의 배치 기록과 실제 함께한 일을 한 줄 회상한다.'),
               dict(label='이야기 자리를 둘러 놓는다',outcome='이야기하는 사람 둘레로 등불이 모인다.',
                    state_value='circle_lights',later_callback='다음 로다 방문에서 등불 둘레의 이야기와 짧은 후렴을 회상한다.')],
      persistent_effect='등불 배치와 실제 참여자의 역할을 저장한다. 이전 생활을 회수할 때는 그 시점까지 완료한 활동·의뢰만 참조한다.',
      future_activity='친밀도는 실제 동석한 로다·바룩에만 적용한다. 다른 주민이나 부재중 원정대에 자동 관계 보상을 주지 않는다.',
      fixed_xp_proposal={'CREA':4,'EMP':4,'LEAD':4},
      xp_action_basis='불빛의 배치 구성=창의, 주민의 이야기 듣기=공감, 실제 교대·점등 역할 조율=통솔.',
      forbidden=['지워진 이름 특별 지목','C04 외지 노인 단서 선공개','미획득 NPC100카드를 계절 선물로 지급'])
]

birthday=dict(
    source_url='https://app.notion.com/p/3ef5072731a7814f8d45dcfc4899ad6a',
    primary_candidate_id='B01-05',title='올해 처음 알게 된 사람들',
    unit='연차별1회 FullScene, 슬롯소비0은 기존 LOCK. 고정 날짜는 플레이어가 정한 MM-DD.',
    xp=0,trust_star=0,card_award='생일을 이유로 NPC100카드를 지급하지 않는다.',
    eligible_cast='생일의 실제 시점까지 상호작용 완료 기록이 있는 사람. 온보딩 만남은 회상에는 쓸 수 있지만 정상방문·일하기 해금 증거로 바꾸지 않는다.',
    scene='현재 알려진 사람 중 실제 참석이 가능한1~3명의 짧은 축하와, 함께 끝낸 생활 하나를 회수한다. 전NPC가 모이는 시상식으로 만들지 않는다.',
    history_selection='미래 사건·미완료 의뢰를 제외한다. 이미 기록된 작업·방문·함께한 장면 중 최근의 구체적 경험을 참조하고, 동점은 고정된 선택규칙으로 결정해 재로드 재추첨을 막는다.',
    fallback=['초반이라 기록이 적으면 B01-08의 구조를 빌려 오늘의 시작·실제 온보딩 경험만 짧게 회수한다.',
              '혼자 쉬기를 선택한 흐름에서는 B01-07처럼 쪽지·빵 등 짧은 흔적으로 표현할 수 있다. 비대면 전달자에게 동석 친밀도를 주지 않는다.'],
    intimacy='현장에 실제 동석한NPC만 일회 증가. 생일 전용 단가는 미정이며 숫자를 선지급하지 않는다.',
    ordering='축제 병합과 Core 후 이월은 기존 충돌계약을 따른다. 배치 우선순위와 실제 UI실행순서를 혼동하지 않는다.',
    early_march='3월 초 생일도 실제MM-DD 당일 Recognition을 유지한다. 시작일 생일은 온보딩 뒤 그날 FullScene을 예약하는 제안이며 반달말·다음편성까지 임의이월하지 않는다. Core가 실제 같은 날 충돌한 경우에만 기존1~3일 안전일 이월 계약을 적용한다. 전혀 만나지 않은NPC를 축하 손님으로 만들지 않는다.',
    january_february='1~2월생은 Y1의 마지막 겨울에 배치한다. 시작 전에 지나간 생일로 처리하지 않는다.',
    leap_day='현행 평년 달력에 없는2월29~31일은 선택할 수 없고 저장입력 검증도 거부한다.',
    persistence='예정·이월·정상완료·축제병합완료를 같은 연차 생일의 원장에서 관리한다. 병합 장면과 독립 장면을 두 번 지급하지 않는다.',
    implemented=False
)

for card in cards:
    card.update(source_url=SOURCE,status='v10 production-brief PROPOSAL expanding an existing REVIEW candidate',
                consumes_activity_slot_proposal=False,
                affinity_delta=None,
                intimacy_policy='실제 동석 NPC별 증가. 단가 미정. 선택 후보와 미등장 NPC에는 선지급하지 않는다.',
                variants_have_same_total_xp=True,
                trust_star_award=0,quest_inventory_award=None,
                stable_runtime_id=None,
                commit_contract='한 번 고정한 선택·참여자·세계변화·보상 결과를 저장하고 실제 커밋 뒤 팝업을 표시한다. 다음 방문 콜백이 동일 계절사건의 XP·친밀·별을 재지급하지 않는다. 새 방문 자체의 정상 친밀도 보상은 유지한다.')
    assert sum(card['fixed_xp_proposal'].values())==12

out=dict(date='2026-10-20',status='PROPOSALS_NOT_REGISTERED_OR_USER_FINALIZED',
         selected_seasonal_briefs=cards,birthday_brief=birthday,
         source_candidate_ids_preserved=True,
         model_separation='이번 저작안의 cast/선택/12XP벡터를 계산 샘플930XP·사건 친밀에 자동 주입하지 않았다. 숫자 재생은 별도 선언한 통제 입력이다.',
         count_policy='한 회차에서 첫해 계절4개가 실제 발생한다. 원래20후보 중 이번4개는 우선 제작 예시이며 다른16후보를 삭제하거나4개만 강제 추첨하지 않는다.',
         needs_implementation=['계절·생일 발생기와 충돌 처리','장면별 실제 행동·선택·참여자 원고','세계 변화 및 후속 일상/활동 문맥 참조',
                               '중복 없는 결과·관계 팝업·연차별 생일완료 저장','실제 날짜·XP·친밀 원장으로5년 검산 재실행'])
(HERE/'event_story_briefs_v10.json').write_text(json.dumps(out,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'seasonal_briefs':len(cards),'birthday':birthday['primary_candidate_id'],
                  'new_seasonal_xp_proposal':sum(sum(c['fixed_xp_proposal'].values()) for c in cards),
                  'injected_into_numeric_model':False},ensure_ascii=True))
