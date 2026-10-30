"""Planning arithmetic only. Does not change Unity or establish time tuning."""
from pathlib import Path
import json

BASE=Path(__file__).resolve().parent

def capacity(stats):
    assert len(stats)==9 and all(10<=s<=100 for s in stats)
    return sum(stats)//9

def move_ticks(current_ticks,tiles):
    assert isinstance(tiles,int) and 0<=tiles<=current_ticks
    return current_ticks-tiles

def time_used_hours(distance,tiles_per_hour,camps,camp_hours,searches,search_hours,battles,battle_hours):
    return distance/tiles_per_hour+camps*camp_hours+searches*search_hours+battles*battle_hours

# One reserve unit is ten integer ticks. One tile consumes one tick.
max_reserve=capacity([10]*9)
ticks=max_reserve*10
samples=[]
for distance in [0,1,49,50,90,99,100]:
    after=move_ticks(ticks,distance)
    samples.append({'tiles_moved':distance,'remaining_ticks':after,'reserve':after/10})
assert samples[3]['reserve']==5
assert move_ticks(ticks,49)/10==5.1
assert move_ticks(ticks,50)-10==40 # a combat loss of one reserve unit
assert (move_ticks(ticks,50)-10)/10==4

# Illustrative values, not adopted settings: 8 active hours/day, round trip
# of180 tiles,1tile/6min, one2h camp, three1h searches, one2h battle.
# A possible reserve trace is80tiles->2, one-point battleloss->1,
# camp->10, then100remainingtiles->0 outside combat. Time example only.
example=time_used_hours(180,10,1,2,3,1,1,2)
assert example==25
result={
    'date':'2026-10-20',
    'status':'User rules plus explicitly separated planning examples; no implementation changes',
    'confirmed':{
        'activity_slot_days':[4,4,4,3],
        'tiles_per_reserve_unit':10,
        'camping':'Fixed time passes; current reserve restored to maximum',
        'encounters':'No ability-stat modifier to encounter probability; map/theme opponents',
        'retreat':'Return and continue with next planned activity',
        'faint':'Skip remaining activities of the current half-month',
        'quest_collection':'Retain acquired items; collect missing quantities in later exploration',
        'npc_memory':'Grant the corresponding NPC memory card upon affinity100'
    },
    'existing_conversion_kept_as_reference':{'formula':'maximum reserve=floor(sum of9stats/9)','range':[10,100],'full_movement_capacity_tiles':[100,1000]},
    'proposed_precision':{'integer_ticks_per_reserve':10,'movement_cost_ticks_per_tile':1,'fractional_examples':samples},
    'not_automatically_faint_outside_combat':'Recommendation: zero reserve during movement stops movement and requires rest; not an automatic battle KO',
    'time_formula':'T_move + T_search + T_camp + T_battle + T_return <= slot_days * active_hours_per_day; count return distance only once',
    'unfixed_time_parameters':['active hours per day or elapsed-time clock','time per tile','camp duration','search duration','battle duration','return time and reserve cost'],
    'illustrative_time_case_not_adopted':{
        'active_hours_per_day':8,'tiles_per_hour':10,'round_trip_tiles':180,
        'camps':1,'camp_hours':2,'searches':3,'search_hours_each':1,
        'battles':1,'battle_hours_each':2,'total_hours':example,
        'three_day_budget_hours':24,'four_day_budget_hours':32,
        'fits_three_days':False,'fits_four_days':True,
        'limits':'Time feasibility only, using a one-point illustrative combat reserve loss. Not a regional distance table or win-rate model.'
    },
    'superseded_or_unverified':[
        'Exploration retreat no longer skips the rest of the half-month',
        'Old19-sortie schedule assumed destination reachability; not verified under time/camping movement',
        'Old encounter sensitivity assumed retreat andKO both lost remaininghalf-month slots; no longer applicable',
        'Existing enemy vigor=current battle startingreserve+k would scale down enemies after travel; propose independent theme/enemy vigor',
        'Previous v1 maximumone encounter per exploration is retained as baseline pending explicit reconsideration; map-probability application must be specified'
    ]
}
(BASE/'travel_resource_calculation.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'reserve10_after50tiles':5,'reserve10_after49tiles':5.1,'example_hours':example,'adopted_time_values':False},ensure_ascii=True))
