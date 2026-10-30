"""Normalize NPC evidence drafts and calculate explicit item acquisition burdens."""
from pathlib import Path
import json, math
from collections import Counter

BASE=Path(__file__).resolve().parent
def read(p): return json.loads((BASE/p).read_text(encoding='utf-8'))
routes={
 '동쪽':['초장','숲길','호수'],
 '서쪽':['초장','숲길','성벽','성 광장'],
 '남쪽':['초장','광야','갈라진 바다'],
 '북쪽':['저녁별길','골고다','죽음길','빛의 하늘길']
}
order=['이드로','가이오','뵈뵈','브나야','바룩','요안나','루디아','마르다','후람','다비다','디도','에단','로다']
evidence=json.loads((BASE.parent/'festival_npc_balance_20261020/npc_sources/npc_evidence_summary.json').read_text(encoding='utf-8'))
sources={n['name']:n for n in evidence['npcs']}
prepared_a={('이드로',3),('가이오',3),('브나야',2),('브나야',3),('디도',3),('요안나',3)}
def canon(t): return {'갈라진바다':'갈라진 바다','성광장':'성 광장','빛의하늘길':'빛의 하늘길'}.get(t,t)

npcs=[]
for filename in ['npc_items_a.json','npc_items_b.json']:
 for n in read(filename)['npcs']:
  name=n['name']; quests=[]
  for src in n['quests']:
   stage=src['stage']
   if filename.endswith('a.json'):
    it=src['requested_item']; loc=src['location']
    item=it['name']; qty=it['quantity']; unit=it['quantity_unit']
    direction=loc['direction']+'쪽'; theme=canon(loc['area'])
    prepared=(name,stage) in prepared_a
    acquisition_type='지정 물품 인수·회수' if prepared else '채집·습득'
    reason=src['why_needed']; scene=src['acquisition']; completion=src['completion']; response=src['npc_response']; meaning=src['relationship_reason']; site=loc['site']
   else:
    it=src['item'];loc=src['destination']
    item=it['name']; qty=it['quantity_count'];unit=it['quantity_unit']
    direction=loc['direction']+'쪽'; theme=canon(loc['theme'])
    acquisition_type=src['acquisition_type'];prepared=any(s in acquisition_type for s in ['조달','회수'])
    reason=src['need_reason'];scene=src['acquisition_scene'];completion=src['delivery_completion'];response=src['npc_short_reaction'];meaning=src['relationship_meaning'];site=theme+' 안의 해당 발견 지점'
   # Shared materials have one yield rule regardless of which NPC asks.
   if name=='후람' and stage==1:
    qty=2
    scene=scene.replace('네 덩이','두 덩이')
    completion=completion.replace('네 덩이','두 덩이')
   if name=='다비다' and stage==3:
    qty=2;unit='장'
    reason='다비다가 이미 받은 수선 두 건에 필요한 규격 천 두 장을 미리 확보했다. 새 주문을 더 받기 전에 기존 약속을 지킬 물량을 정확히 가져오려 한다.'
    scene='성 광장 공방의 예약 물품 인수 지점에서 수선용 규격 천 두 장을 수령한다.'
    completion='다비다에게 예약 수선용 천 두 장을 전달하면 실물 수령을 확인하고 의뢰가 완료된다.'
   if name in ['다비다','로다'] and stage==2:
    item='온전한 빈 조개껍데기'
   assert direction in routes and theme in routes[direction],(name,stage,direction,theme)
   assert isinstance(qty,int) and qty>=1
   # Prepared parcels are collected intact. Early common materials are abundant.
   # Later raw-material tasks get at least half their quantity on a successful
   # reached-target survey; bonus yields can only shorten this baseline.
   guaranteed_min=qty if prepared or stage==1 else math.ceil(qty/2)
   if item=='송진 덩이': guaranteed_min=2
   if item=='온전한 빈 조개껍데기': guaranteed_min=3
   visits=math.ceil(qty/guaranteed_min)
   q={
    'key':f'{name}_{stage}','npc':name,'stage':stage,'affinity_threshold':[30,60,90][stage-1],
    'previous_stars_required':stage-1,'title':src['title'],'item':item,'quantity':qty,'unit':unit,
    'direction':direction,'theme':theme,'depth':routes[direction].index(theme)+1,
    'acquisition_type':acquisition_type,'prepared_parcel':prepared,
    'resource_id':f'quest_parcel:{name}:{stage}' if prepared else f'material:{item}',
    'why_needed':reason,'site':site,'acquisition_scene':scene,'delivery_completion':completion,
    'npc_response':response,'relationship_meaning':meaning,
    'minimum_yield_per_successful_target_visit':guaranteed_min,'baseline_successful_visits':visits,
    'numbers_status':'요구 수량·기본 획득량·기준 탐방횟수는 이번 설계 제안. 성공 귀환·목표지역 도달·사전 재고0 조건.',
    'source_draft':filename
   }
   quests.append(q)
  assert [q['stage'] for q in quests]==[1,2,3]
  npcs.append({'name':name,'job':sources[name]['job'],'character_source_url':sources[name]['evidence_url'],'quests':quests})
npcs.sort(key=lambda n:order.index(n['name']))
qs=[q for n in npcs for q in n['quests']]
assert len(npcs)==13 and len(qs)==39
locations=Counter((q['direction'],q['theme']) for q in qs)
assert len(locations)==14,locations
counts=Counter(q['direction'] for q in qs)
work=Counter()
for q in qs:work[q['direction']]+=q['baseline_successful_visits']
out={
 'date':'2026-10-20','status':'사용자 요청을 구체화한 물품·획득량·탐방·조우 설계안; Unity 미반영',
 'user_confirmed':['NPC13명 각3단계, 친밀도30/60/90·앞 의뢰 완료 후 다음 노출','NPC에게 필요한 물건을 탐방에서 습득하고 전달','동서남북 확정14구간과 난이도·위협 분류','탐방 도중 적 조우'],
 'routes':routes,'npcs':npcs,
 'acquisition_proposal':{
  'activity_unit':'의뢰 메뉴에서 목표를 계획에 넣으면 의뢰 탐방1칸으로 실행. 탐방+의뢰를 두 칸 중복 차감하지 않는 제안.',
  'maximum_concurrent_quest_goals':3,
  'path_rule':'같은 방향에서 선택한 최심부까지 실제 들러 수색한 경유지역의 현재 열린 의뢰를 최대3개 진행. 통과만으로 자동 완료하지 않음.',
  'one_goal_per_npc_per_sortie':'이전 의뢰 인계 뒤에 다음 의뢰가 열리므로 같은 NPC의 두 단계를 한 탐방에서 미리 수집·자동완료하지 않음. 일반 재료 사전 재고 활용은 별도 가능.',
  'normal_completion_yield':'준비된 인수·회수품은 지정 묶음 전체1회. 일반 재료는 물품·지역의 공통 기준획득량으로 계산하며 의뢰 단계에 따라 바뀌지 않음. 이 표의 요구량은 첫 단계1회·이후대체로2회에 맞춘 제안.',
  'stats':'관련 능력치는 추가 발견·수량·우회 판단에 반영하는 후속 식 설계. 아래 계산은 추가 보너스0으로 둠.',
  'inventory':'일반 재료는 사전 재고 활용 가능. 동일 수량을 여러 NPC에게 중복 반납하지 않음. 지정 회수품은 해당 의뢰에 연결.',
  'return_and_turn_in':'귀환 후 의뢰인에게 전달하는 장면으로 완료. 별도 방문 활동칸은 추가하지 않는 제안. NPC 친밀도 팝업과 별은 해당 실제 만남·완료에서 처리.',
  'xp':'성공한 활동1회24XP를 한 번만. 함께한 의뢰3개에72XP를 주거나 탐방24+의뢰24를 더하지 않음. 실패·후퇴·기절 XP는 기존 결과정책과 별도 대조.'
 },
 'encounter_proposal':{
  'per_sortie_probability':{'동쪽':0.15,'남쪽':0.25,'서쪽':0.30,'북쪽':0.40},
  'maximum_encounters_per_sortie':1,
  'check_scope':'지역·발견 판정마다 독립적으로 굴리지 않고 탐방1회 전체에서1번 판정. 적 조우는 기존 전투시스템으로 처리.',
  'threat':'위 확률은 신규 조우율 제안이고 기존 전투의 적 위협 수치와 다른 값. 적 위협 수치·성공률·적종은 아직 확정하지 않음.',
  'retention_proposal':'이미 확정 취득한 의뢰품은 후퇴·기절에도 보존하고 아직 못 얻은 물품만 다음 탐방으로 남기는 제안. 일반 전투보상·달력 중단과 대조 필요.',
  'risk_model':'조우의 절반이 목표품 획득 전·절반이 획득 후 발생한다고 놓은 설명용 모형. 전투중단확률a는 가정이며 실승률이 아님.',
  'pre_loot_interrupt_share':0.5
 },
 'catalogue_totals':{
  'npcs':13,'quests':39,'unique_themes':len(set(q['theme'] for q in qs)),'branch_segments_used':len(locations),
  'quest_count_by_direction':dict(counts),'target_visit_units_by_direction':dict(work),
  'solo_successful_target_visits':sum(work.values()),
  'direction_capacity_lower_bound':sum(math.ceil(w/3) for w in work.values()),
  'location_counts':[{'direction':d,'theme':t,'quests':locations[(d,t)]} for d,ts in routes.items() for t in ts]
 },
 'calculation_limits':['전체39건의 묶음 계산은 해당 친밀도 조건이 마련됐다고 가정한다. 모든 플레이어가 한 회차에 전원90을 달성한다는 증명이 아니다.','지도 접근, 실제 전투·달력 중단, 활동 기력·피로, 친밀도 발생 시점은 별도 결합검증 대상이다.','동일 재료의 잉여 재고·대체 채집처를 자유롭게 활용하면 의뢰별 기본 탐색 단위보다 적게 들 수 있다. 19회는 표의 고정 경로·의뢰별 기본 탐색 단위 모형의 최적값이며 실제 게임 전체의 절대 최소 횟수는 아니다.'],
 'sources':{
  'map':'https://app.notion.com/p/3ff5072731a781aea081f13640eabecc',
  'trust':'https://app.notion.com/p/3ff5072731a781bf92e8c6ebd04440bd',
  'combat':'https://app.notion.com/p/3f85072731a781ac821ff466427e5d76',
  'activity':'https://app.notion.com/p/3d65072731a78184acb2cc5b072b7a6f'
 }
}
(BASE/'fetch_design_calculations.json').write_text(json.dumps(out,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(out['catalogue_totals'],ensure_ascii=True))
