"""Compare temporally constrained activity-witness stats with fixed NPC growth.

Uses integer products/sums and competition ranks. No combat simulation.
"""
import hashlib
import json
from pathlib import Path

OUT=Path(__file__).resolve().parent
SOURCE=OUT.parent/'math/temporal_curriculum_results.json'
source_bytes=SOURCE.read_bytes()
temporal=json.loads(source_bytes)
adults=json.loads((OUT/'adult_growth_projection.json').read_text(encoding='utf-8'))['adults']
friend_model=json.loads((OUT/'friend_rank_projection.json').read_text(encoding='utf-8'))
friends=friend_model['friends']
COMMON=['가이오','루디아']
PLAYER='주인공'
POINTS={1:5,2:3,3:1}


def score(stats,event):
    start={'wood':0,'fishing':3,'music':6}[event]
    a,b,c=stats[start:start+3]
    return a+b+c if event=='music' else a*b*c


result={
    'status':'PROPOSAL comparison of temporally constrained activity witnesses with proposed NPC growth; not implemented game balance',
    'source':str(SOURCE),
    'source_sha256':hashlib.sha256(source_bytes).hexdigest(),
    'stat_order':friend_model['stat_order'] if 'stat_order' in friend_model else ['체력','기민','재주','지식','관찰','예측','공감','통솔','창의'],
    'event_xp_by_year':friend_model['event_xp_by_year'],
    'npc_policy':'Adult main+3/support+2,+1 each year, baseline first festival; friends fixed earned 1100 XP/year with overflow discarded.',
    'comparison_formula':'wood and fishing compare integer product of three stats, music integer sum; rankings equal to unrounded geometric/arithmetic indices',
    'tie_policy':'Competition ranks and equal points on exact integer-score ties. Actual contest ties not locked.',
    'combat_sufficiency_policy':'Points 5/3/1/0. Strictly exceed every rival even if highest-living-score rival takes the largest combat score compatible with player score (3 if player champion, otherwise 5). No combat win is simulated.',
    'limits':[
        'Witnesses depend on the proposed curriculum, activity resources and event timing. They do not prove current-game unlocks, currency or combat outcomes.',
        'Normal route targets execution. Tight route targets execution and insight. Other field-focused paths are not certified by these two temporal witnesses.',
        'Common-two roster has equal four-event entry opportunity. Full-adult sensitivity excludes same-event hosts/judges and should not be confused with a locked, equal-entry overall field.',
        'Failure of the sufficient condition is not proof that overall victory is impossible; rival combat outcomes could be lower.',
    ],
    'cases':[],
}
ranking_rows=0
for route in temporal['cases']:
    assert route['witness_found']
    for roster in ['common_two','full']:
        case={'route':route['route'],'roster':roster,'player_rank_trace':{'wood':[],'fishing':[],'music':[]},'festivals':[]}
        for snap in route['festival_snapshots']:
            yi=snap['year']-1
            totals={}
            events={}
            for event in ['wood','fishing','music']:
                entries=[]
                for adult in adults:
                    if event in adult['excluded_events']:
                        continue
                    if roster=='common_two' and adult['name'] not in COMMON:
                        continue
                    entries.append({'name':adult['name'],'stats':adult['festival_1_to_5_stats'][yi]})
                entries += [{'name':f['name'],'stats':f['festival_1_to_5'][yi]['stats']}for f in friends]
                entries += [{'name':PLAYER,'stats':snap['stats']}]
                for row in entries:
                    row['integer_score']=score(row['stats'],event)
                entries.sort(key=lambda r:r['integer_score'],reverse=True)
                for row in entries:
                    row['rank']=1+sum(other['integer_score']>row['integer_score']for other in entries)
                    row['points']=POINTS.get(row['rank'],0)
                    totals[row['name']]=totals.get(row['name'],0)+row['points']
                    ranking_rows+=1
                case['player_rank_trace'][event].append(next(r['rank']for r in entries if r['name']==PLAYER))
                events[event]=entries
            player_points=totals[PLAYER]
            rival_max=max(v for name,v in totals.items()if name!=PLAYER)
            conditions=[]
            for cp in [0,1,3,5]:
                max_other=3 if cp==5 else 5
                conditions.append({'player_combat_points':cp,'player_total':player_points+cp,
                                   'highest_possible_rival_total':rival_max+max_other,
                                   'strict_win_sufficient':player_points+cp>rival_max+max_other,
                                   'tie_or_better_sufficient':player_points+cp>=rival_max+max_other})
            sufficient=[c['player_combat_points']for c in conditions if c['strict_win_sufficient']]
            case['festivals'].append({'year':snap['year'],'elapsed_slots':snap['elapsed_slots'],'player_stats':snap['stats'],
                                      'events':events,'living_event_points':totals,'player_living_event_points':player_points,
                                      'highest_rival_living_event_points':rival_max,'combat_score_conditions':conditions,
                                      'minimum_combat_points_for_strict_sufficient_condition':min(sufficient)if sufficient else None})
        result['cases'].append(case)
result['audit']={'ranking_rows_checked':ranking_rows,'festival_snapshots':20,'comparison_cases':4,
                 'all_source_witnesses_found':all(c['witness_found']for c in temporal['cases'])}
(OUT/'temporal_festival_comparison.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
lines=[
    '실제 시간 결합 성장 경로와 새봄 대축제 NPC 비교',
    '제안 계산. 원본 게임 및 노션 변경 없음. 전투 승률은 추정하지 않음.',
    '출처: math/temporal_curriculum_results.json의 normal/tight 축제 스냅샷.',
    'NPC 및 친구: 최신 고정 성장안, 100 초과 XP 소멸. 사건 연도별 250/265/250/265/170.',
    '장작·낚시는 세 능력의 정수 곱, 음악은 정수 합으로 비교. 같은 값은 공동 순위와 동일 점수.',
    '주최자/심사위원은 자기 종목에서 제외. common_two는 가이오·루디아·친구 3명·주인공.',
    '현재 게임의 해금·통화·장비·최종 대회식은 검증하지 않은 제안 활동 경로임.', '',
]
for case in result['cases']:
    lines.append(f"[{case['route']} / {case['roster']}]")
    for event,trace in case['player_rank_trace'].items():
        lines.append(f'  {event}: {trace}')
    for year in case['festivals']:
        needed=year['minimum_combat_points_for_strict_sufficient_condition']
        text='5점도 최악 조건에서 우승을 보장하지 않음'if needed is None else f'최소 {needed}점이면 엄격한 충분조건 만족'
        lines.append(f"  Y{year['year']} 생활 {year['player_living_event_points']}점 / 최고 경쟁자 생활 {year['highest_rival_living_event_points']}점 / 무예 {text}")
    lines.append('')
lines += [
    '무예 충분조건 해석:',
    '주인공이 5점을 얻으면 경쟁자는 최대 3점, 주인공이 0/1/3점이면 경쟁자는 최대 5점으로 계산.',
    '가장 높은 생활 점수의 경쟁자가 그 최대치를 가져가도 주인공 총점이 더 높은지 비교.',
    '충분조건 미충족은 종합우승 불가능을 뜻하지 않으며, 다른 경쟁자가 무예에서 낮은 성적을 받으면 우승 가능성이 달라짐.',
    'normal은 실행 3개, tight는 실행·통찰 6개를 목표로 한 두 실제 제안 경로다.',
    '다른 분야의 시간 결합 경로까지 검증한 결과로 확대 해석하지 않는다.',
    '성인 전원 모형은 참가층 민감도이며 종합 참가 기회가 확정된 운영 명단과 구분한다.',
]
(OUT/'temporal_festival_comparison_notes.txt').write_text('\n'.join(lines),encoding='utf-8')
for case in result['cases']:
    print(json.dumps({'route':case['route'],'roster':case['roster'],'ranks':case['player_rank_trace'],
                      'living_points':[y['player_living_event_points']for y in case['festivals']],
                      'combat_sufficient_points':[y['minimum_combat_points_for_strict_sufficient_condition']for y in case['festivals']]},ensure_ascii=True))
