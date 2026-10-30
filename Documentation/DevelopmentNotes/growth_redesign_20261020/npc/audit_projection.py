"""Independent integer/closed-form audit of exported NPC projections."""
import json
from pathlib import Path

OUT = Path(__file__).resolve().parent
adults = json.loads((OUT / 'adult_growth_projection.json').read_text(encoding='utf-8'))
model = json.loads((OUT / 'friend_rank_projection.json').read_text(encoding='utf-8'))
adult_map = {n['name']:n for n in adults['adults']}
friend_map = {n['name']:n for n in model['friends']}
profiles = {p['kind']:p for p in model['profiles']}


def cumulative(level):
    n = level - 10
    q,r = divmod(n,5)
    return 6*n + 5*q*(q-1)//2 + q*r


def independent_level(xp):
    lo,hi = 10,100
    while lo < hi:
        middle = (lo + hi + 1)//2
        if cumulative(middle) <= xp + 1e-8:
            lo = middle
        else:
            hi = middle - 1
    return lo


def integer_score(stats,event,formula):
    start={'wood':0,'fishing':3,'music':6}[event]
    a,b,c=stats[start:start+3]
    return a+b+c if event=='music' or formula=='arithmetic' else a*b*c


assert cumulative(100)==1305
player_cells=0
for profile in model['profiles']:
    life=model['tight_life_xp_by_year'] if profile['kind'].startswith('six_caps') else model['normal_life_xp_by_year']
    for y in range(5):
        festival_xp=sum(life[:y])+life[y]/8+sum(model['event_xp_by_year'][:y])
        end_xp=sum(life[:y+1])+sum(model['event_xp_by_year'][:y+1])
        assert abs(festival_xp-profile['festival_1_to_5_xp'][y])<1e-8
        assert end_xp==profile['year_1_to_5_end_xp'][y]
        assert [independent_level(festival_xp*s)for s in profile['shares']]==profile['festival_1_to_5_stats'][y]
        assert [independent_level(end_xp*s)for s in profile['shares']]==profile['year_1_to_5_end_stats'][y]
        player_cells+=18
friend_cells=0
for friend in model['friends']:
    previous=[0]*9
    for year in friend['festival_1_to_5'] + [friend['five_year_end']]:
        assert abs(sum(year['allocated_xp']) + year['discarded_over_cap_xp'] - sum(friend['initial_xp_before_game']) - year['activity_xp'])<1e-6
        raw=[initial + year['activity_xp']*share for initial,share in zip(friend['initial_xp_before_game'],friend['shares'])]
        assert all(abs(x-min(1305,w))<1e-6 for x,w in zip(year['allocated_xp'],raw))
        assert abs(sum(max(0,w-1305)for w in raw)-year['discarded_over_cap_xp'])<1e-6
        assert all(0<=x<=1305+1e-8 for x in year['allocated_xp'])
        assert [independent_level(x) for x in year['allocated_xp']]==year['stats']
        assert all(a<=b for a,b in zip(previous,year['stats']))
        previous=year['stats']
        friend_cells+=9

adult_cells=0
for adult in adults['adults']:
    for y,stats in enumerate(adult['festival_1_to_5_stats']):
        assert all(10<=x<=100 for x in stats)
        assert stats==[min(100,a+y*d)for a,d in zip(adult['festival_1_to_5_stats'][0],adult['yearly_increment'])]
        if y:
            diff=sum(cumulative(new)-cumulative(old)for old,new in zip(adult['festival_1_to_5_stats'][y-1],stats))
            assert diff==adult['new_candidate_formula_xp_required_per_interval'][y-1]
        adult_cells+=9

ranking_rows=0
for case in model['comparison']:
    yi=case['festival']-1
    totals={}
    for event,rows in case['events'].items():
        integer_scores={}
        for row in rows:
            if row['name']=='주인공':
                stats=profiles[case['profile']]['festival_1_to_5_stats'][yi]
            elif row['name'] in adult_map:
                stats=adult_map[row['name']]['festival_1_to_5_stats'][yi]
            else:
                stats=friend_map[row['name']]['festival_1_to_5'][yi]['stats']
            integer_scores[row['name']]=integer_score(stats,event,case['formula'])
        for row in rows:
            rank=1+sum(x>integer_scores[row['name']]for x in integer_scores.values())
            assert rank==row['rank']
            points={1:5,2:3,3:1}.get(rank,0)
            assert points==row['points']
            totals[row['name']]=totals.get(row['name'],0)+points
            ranking_rows+=1
    assert totals==case['living_event_points']

for row in model['first_festival_main_training_4_2_2']:
    start={'wood':0,'fishing':3,'music':6}[row['event']]
    xp=[0]*9
    xp[start:start+3]=[8*row['slots'],4*row['slots'],4*row['slots']]
    assert row['stats']==[independent_level(x)for x in xp]
    assert next(n['rank']for n in row['ranking_common_two']if n['name']=='주인공')==3

audit={
    'status':'passed',
    'independent_method':'Closed-form cumulative XP and integer product/sum comparisons; implementation functions not imported.',
    'adult_stat_cells':adult_cells,
    'friend_stat_cells':friend_cells,
    'player_festival_and_year_end_stat_cells':player_cells,
    'scenario_count':len(model['comparison']),
    'ranking_rows_checked':ranking_rows,
    'first_festival_training_cases':len(model['first_festival_main_training_4_2_2']),
    'fixed_friend_route_cap_policy':'Earned XP above 100 discarded, independently checked; never reassigned to another stat.',
    'limits':'Confirms internal arithmetic. Does not certify a legal activity schedule, final contest formula, tie policy, combat result or actual NPC canon values.',
}
(OUT/'projection_audit.json').write_text(json.dumps(audit,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(audit,ensure_ascii=True))
