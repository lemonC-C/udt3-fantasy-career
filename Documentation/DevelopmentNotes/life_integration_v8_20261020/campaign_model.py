"""V8 planning campaign harness. Writes only v8 artifacts; no game edits.

Fixed 480-slot curriculum witnesses are replayed with actual named wages,
fatigue, quest inventory, affinity gates, proposed cards and v7 combat.
This is a conditional planning model, not a Unity/content playthrough.
"""
from __future__ import annotations

from collections import Counter, defaultdict
import csv
from dataclasses import dataclass
import hashlib
import importlib.util
import itertools
import json
import math
from pathlib import Path
import random
import statistics
import sys

sys.dont_write_bytecode = True
HERE = Path(__file__).resolve().parent
OUT = HERE.parent
STATS = ['STA','AGI','DEX','KNOW','OBS','PRED','EMP','LEAD','CREA']
ENERGY = {'train':18,'work':23,'learn':24,'visit':10,'home':0,'friend':8,'explore':32}
FATIGUE = {'train':4,'learn':6,'visit':2,'home':-50,'friend':-20,'explore':9}
WORK = {'후람':(14,8),'바룩':(11,4),'다비다':(12,5),'뵈뵈':(12,6),
        '요안나':(13,7),'루디아':(13,6),'마르다':(12,6),'로다':(11,4)}
WAGE_YEAR = [100,108,116,124,132]
CAP = 1305
XP_EXPLORATION = [4,0,0,0,12,8,0,0,0]

def load_module(name, path):
    spec = importlib.util.spec_from_file_location(name, path)
    m = importlib.util.module_from_spec(spec)
    sys.modules[name] = m
    spec.loader.exec_module(m)
    return m

def read(path):
    return json.loads(Path(path).read_text(encoding='utf-8-sig'))

KERNEL = load_module('v8_readonly_combat', OUT/'combat_exploration_v7_20261020/combat_balance_calculate.py')
POLICY = load_module('v8_readonly_policy', OUT/'combat_exploration_v7_20261020/card_policy_sensitivity.py')
AFF = load_module('v8_readonly_affinity', OUT/'exploration_affinity_v2_20261020/affinity_calculate.py')
MAP = read(OUT/'exploration_v6_20261020/map_plan.json')
QUESTS = read(OUT/'exploration_v6_20261020/quests_catalog.json')['quests']
ENEMIES = read(OUT/'combat_exploration_v7_20261020/balance_proposal.json')['regions']
CARDS = read(HERE/'npc_memory_cards_proposal.json')['cards']
NPCS = AFF.NPCS
REGIONS = {r['id']:r for r in MAP['regions']}
ENEMY = {r['region_id']:r for r in ENEMIES}
NPC_CARD = {c['npc']:c for c in CARDS}
Q_BY_KEY = {q['key']:q for q in QUESTS}
Q_BY_NPC = {n:sorted([q for q in QUESTS if q['npc']==n],key=lambda q:q['stage']) for n in NPCS}
PARCEL_REGION = {p['quest_key']:r['id'] for r in MAP['regions'] for p in r['parcels']}
Q_REGION = {}
for q in QUESTS:
    match = [r for r in MAP['regions'] if r['direction']==q['direction'] and r['theme']==q['theme']]
    assert len(match)==1
    Q_REGION[q['key']] = match[0]['id']

def xp_to_stat(xp):
    s = 10
    while s<100:
        cost = 6+(s-10)//5
        if xp<cost: break
        xp -= cost
        s += 1
    return s

def calendar():
    result=[]
    for y in range(1,6):
        for mo in list(range(3,13))+[1,2]:
            days = 28 if mo==2 else 30 if mo in [4,6,9,11] else 31
            for half, length in enumerate([15,days-15],1):
                lengths=[length//4+(i<length%4) for i in range(4)]
                for pos,d in enumerate(lengths,1):
                    result.append({'sequence':len(result)+1,'year':y,'month':mo,
                                   'half_in_month':half,'half':(len(result)//4)%24+1,
                                   'global_half':len(result)//4+1,'position':pos,
                                   'days':d})
    assert len(result)==480 and sum(r['days'] for r in result)==1825
    assert Counter(r['days'] for r in result)=={4:385,3:95}
    return result

CALENDAR = calendar()

def event_calendar():
    """Keep the declared old scene cast and common-only fixed XP control table.

    The two uncast zero-XP closing core scenes remain visible, with no inferred
    participant affinity. These synthetic timing/cast/reward maps need authoring.
    """
    sys.path.insert(0,str(OUT/'growth_redesign_20261020/math'))
    old = load_module('v8_readonly_curriculum', OUT/'growth_redesign_20261020/math/verify_curriculum_milp.py')
    common = [e for e in old.event_catalog(list(range(9)))
              if e['name'].startswith(('core_','season_','festival_','return_'))]
    pools=defaultdict(list)
    for e in common: pools[(e['year'],e['name'].rsplit('_',1)[0])].append(e)
    result=[]
    for s in AFF.scene_catalog(False):
        kind=s['kind']
        reward=([0]*9 if kind=='birthday' else pools[(s['year'],kind)].pop(0)['xp'])
        result.append({**s,'xp':reward,'source_status':'existing synthetic cast/timing and fixed common-XP control scenario'})
    for slot in [66,84]:
        result.append({'year':5,'slot_after_action':384+slot,'kind':'closing_core_unassigned_cast',
                       'awards_quarters':{},'xp':[0]*9,
                       'source_status':'C19/C20 have zero XP; real participants/timing unassigned, no invented affinity'})
    assert sum(sum(e['xp']) for e in result)==930
    assert len(result)==56
    return sorted(result,key=lambda e:(e['slot_after_action'],e['kind']))

EVENTS = event_calendar()

def route_tiles(target_id):
    target=REGIONS[target_id]
    result=[]
    for r in MAP['regions']:
        if r['direction']!=target['direction'] or r['index']>target['index']:continue
        limit=1000 if r['id']==target_id else r['through_length']
        hazard=-math.expm1(math.log1p(-r['encounter_p_per100_new_tiles'])/100)
        for offset in range(1,limit+1):
            result.append((r['id'],offset,0. if offset in r['safe_no_encounter_tile_offsets'] else hazard))
    return result

ROUTES = {r:route_tiles(r) for r in REGIONS}

def weighted_pick(rng, values, weights):
    v=rng.random()*sum(weights)
    for value,weight in zip(values,weights):
        v-=weight
        if v<0:return value
    return values[-1]

@dataclass
class Campaign:
    seed: int
    combat_enabled: bool=True
    npc_cards_enabled: bool=True
    lesson_stars: int=2
    proportional_explore_xp: bool=True
    card_policy: str='highest_if_needed'
    escape_choice: bool=True
    adaptive_training: bool=False

    def __post_init__(self):
        self.rng=random.Random(self.seed)
        self.xp=[0]*9
        self.allocated=[0]*9
        self.waste=0
        self.gold=0
        self.fatigue=0
        self.affinity=dict.fromkeys(NPCS,0) # quarters
        self.stars=dict.fromkeys(NPCS,0)
        self.visited={}
        self.inventory=Counter()
        self.parcels=set()
        self.opened_chests=set()
        self.card_names=[]
        self.card_awards=[]
        self.handoffs=[]
        self.gates=[]
        self.seen_gates=set()
        self.event_awarded=set()
        self.pending_events=[]
        self.books_bought_half=None
        self.trace=[]
        self.outings=[]
        self.year_ends=[]
        self.festivals=[]
        self.counter=Counter()
        self.target_npcs=set()

    @property
    def stats(self):return [xp_to_stat(x) for x in self.xp]

    def award_xp(self,vector):
        assert len(vector)==9 and all(type(x) is int and x>=0 for x in vector)
        for i,x in enumerate(vector):
            self.allocated[i]+=x
            gain=min(x,CAP-self.xp[i]);self.xp[i]+=gain;self.waste+=x-gain

    def training_choice(self,action,row):
        if not self.adaptive_training or row['year']==1:return action
        # Nine fixed16XP curricula from the earlier redesign, including its two
        # explicit proposed additions. Choice uses CURRENT XP only, not future
        # finds, hidden enemies or optimizer rewards.
        options=[('기초체력',[8,4,0,0,0,4,0,0,0]),
                 ('서책읽기',[0,0,0,8,4,0,0,0,4]),
                 ('민첩몸풀기',[4,8,0,0,0,0,0,0,4]),
                 ('손끝훈련',[0,0,8,0,4,0,0,0,4]),
                 ('둘러보기',[0,0,0,0,8,0,4,0,4]),
                 ('대화되짚기',[0,0,0,4,4,0,8,0,0]),
                 ('아이디어스케치',[0,0,0,4,0,4,0,0,8]),
                 ('신규반복작업',[8,4,4,0,0,0,0,0,0]),
                 ('신규현장가설',[0,0,0,4,4,8,0,0,0])]
        ready_books=self.books_bought_half is not None and self.books_bought_half<row['global_half']
        options=[(n,x) for n,x in options if (ready_books or n not in ['서책읽기','둘러보기']) and
                 (self.visited or n!='대화되짚기')]
        deficits=[max(0,CAP-x) if i in self.target_indices else 0 for i,x in enumerate(self.xp)]
        name,vector=max(options,key=lambda z:(sum(z[1][i]*deficits[i] for i in range(9)),
                  sum(min(z[1][i],CAP-self.xp[i]) for i in range(9))))
        return {'name':name,'mode':'train','owner':None,'xp':vector}

    def gain_affinity(self,npc,quarters,row,reason):
        self.affinity[npc]=min(400,self.affinity[npc]+quarters)
        if self.affinity[npc]==400 and npc not in self.card_names:
            self.card_names.append(npc)
            self.card_awards.append({'npc':npc,'sequence':row['sequence'],'year':row['year'],
                                     'month':row['month'],'half':row['half'],
                                     'stars_at_award':self.stars[npc],'reason':reason,
                                     'id':NPC_CARD[npc]['id'],'axes':NPC_CARD[npc]['axes']})
        self.unlock_quests(row)

    def unlock_quests(self,row):
        for npc in NPCS:
            stage=self.stars[npc]
            if stage<3 and self.affinity[npc]>=[120,240,360][stage]:
                key=Q_BY_NPC[npc][stage]['key']
                if key not in self.seen_gates:
                    self.seen_gates.add(key)
                    self.gates.append({'key':key,'sequence':row['sequence'],'affinity':self.affinity[npc]/4,
                                       'previous_stars':stage})

    def active_quests(self):
        return [Q_BY_NPC[n][self.stars[n]] for n in NPCS if self.stars[n]<3 and
                self.affinity[n]>=[120,240,360][self.stars[n]]]

    def handin(self,row):
        # Auto visit/hand-in is an explicit zero-slot/XP operating assumption.
        # Each completed current stage is consumed before any later stage check.
        while True:
            possible=[q for q in self.active_quests() if self.inventory[q['resource_id']]>=q['quantity']]
            if not possible:break
            q=possible[0];npc=q['npc'];before=self.inventory[q['resource_id']]
            assert q['previous_stars_required']==self.stars[npc]
            assert self.affinity[npc]>=q['affinity_threshold']*4
            self.inventory[q['resource_id']]-=q['quantity']
            self.stars[npc]+=1
            self.handoffs.append({'key':q['key'],'npc':npc,'stage':q['stage'],
                                  'sequence':row['sequence'],'year':row['year'],
                                  'resource_before':before,'consumed':q['quantity'],
                                  'resource_after':self.inventory[q['resource_id']]})
            self.gain_affinity(npc,[8,12,16][q['stage']-1],row,'quest_handin')
        assert min(self.inventory.values(),default=0)>=0

    def cards(self):
        # ReturnDay is conditional on capture/equip; assumed captured in this scenario.
        cards=[KERNEL.Card('RETURN_DAY_222',(2,2,2))]
        if self.npc_cards_enabled:
            cards += [KERNEL.Card(NPC_CARD[n]['id'],tuple(NPC_CARD[n]['axes'])) for n in self.card_names]
        # Proposed before-departure equip order: acquisition order, first eight.
        return tuple(cards[:8])

    def target(self,row):
        active=self.active_quests()
        if active:
            def score(q):
                missing=max(0,q['quantity']-self.inventory[q['resource_id']])
                # Lowest stage first; target six relations, then shortest missing route.
                return (q['npc'] not in self.target_npcs,q['stage'],
                        REGIONS[Q_REGION[q['key']]]['entry_distance'],missing,q['key'])
            selected=sorted(active,key=score)[0]
            target=Q_REGION[selected['key']]
            same=[q for q in sorted(active,key=score) if q['direction']==REGIONS[target]['direction']]
            tracked=same[:3]
        else:
            # With no quest, seek unopened chests in reachable regions rather than
            # inventing repeatable request XP or repeatable fixed-chest income.
            unopened=[r for r in MAP['regions'] if any(c['id'] not in self.opened_chests for c in r['chests'])]
            target=min(unopened,key=lambda r:(r['entry_distance'],r['id']))['id'] if unopened else 'E3'
            tracked=[]
        return target,tracked

    def exploration(self,row):
        # Independent per-activity stream: an earlier stop cannot shift the
        # random stream of a later scheduled expedition in a comparison run.
        self.rng=random.Random((self.seed<<12)+row['sequence'])
        raw=self.stats
        maximum=sum(raw)//9
        daily2=170+sum(raw[:3]) # exact fractional field mean; speed may be .5 tile/day
        duration=row['days']*24
        ticks=duration*3600*daily2
        full_ticks=ticks
        margin=10*maximum
        target,tracked=self.target(row)
        total_requirements=Counter()
        for q in tracked:total_requirements[q['resource_id']]+=q['quantity']
        pfind=.25+.006*(sum(raw[3:6])/3-10)
        pflee=.20+.006*(sum(raw[6:])/3-10)
        camps=moved=encounters=battles=loss=0
        ended='time_expired'
        reached=set()
        chests_attempted=set()
        start_gold=self.gold
        battle_log=None
        for region_id,offset,hazard in ROUTES[target]:
            if margin==0:
                if ticks<21600*daily2+172800:break
                ticks-=21600*daily2;margin=10*maximum;camps+=1
            if ticks<172800:break
            if self.combat_enabled and not encounters and ticks>=4500*daily2 and self.rng.random()<hazard:
                encounters=1
                if self.escape_choice:
                    ticks-=900*daily2
                    if self.rng.random()<pflee:
                        self.counter['escape_success']+=1
                        do_battle=False
                    else:
                        do_battle=True
                else:do_battle=True
                if do_battle:
                    battles=1;ticks-=3600*daily2
                    enemy=ENEMY[region_id]
                    axes=weighted_pick(self.rng,[h['axes'] for h in enemy['hidden_pool']],
                                       [h['weight'] for h in enemy['hidden_pool']])
                    bonus=weighted_pick(self.rng,enemy['vigor_bonus_values'],enemy['vigor_bonus_weights'])
                    actions=KERNEL.cycle_action_orders()[self.rng.randrange(3)]
                    raw_field_before=margin/10
                    entry=KERNEL.field_entry(margin)
                    definition=KERNEL.Encounter(KERNEL.raw_stats_to_combat_axes(tuple(raw)),
                        tuple(axes),actions,entry,maximum+bonus,self.cards())
                    if self.card_policy=='highest_if_needed':
                        result=POLICY.public_replay(KERNEL,definition,enemy['public_threat'])
                    else:result=KERNEL.visible_policy_replay(definition,'visible_estimate',include_receipts=False)
                    margin=KERNEL.field_after_battle(margin,entry,result['ending_composure'],maximum,result['outcome'])
                    loss=result['composure_lost']
                    self.counter['battle_'+result['outcome']]+=1
                    battle_log={'region':region_id,'field_before':raw_field_before,'maximum':maximum,
                                'cards_owned':len(self.card_names)+1,'cards_equipped':len(self.cards()),
                                'entry':entry,'enemy_vigor':maximum+bonus,**{k:result[k] for k in
                                ['outcome','ending_composure','composure_lost','cards_used','completed_turns']}}
                    if result['outcome'] in ['Faint','Retreat']:
                        ended=result['outcome'];break
            # A zero field balance after the battle needs rest before moving;
            # do not repeat the already resolved encounter check.
            if margin==0:
                if ticks<21600*daily2+172800:break
                ticks-=21600*daily2;margin=10*maximum;camps+=1
            if ticks<172800:break
            ticks-=172800;margin-=1;moved+=1;reached.add(region_id)
            region=REGIONS[region_id]
            for parcel in region['parcels']:
                q=Q_BY_KEY[parcel['quest_key']]
                if (parcel['offset']==offset and q['key'] not in self.parcels
                    and any(a['key']==q['key'] for a in self.active_quests())):
                    self.inventory[q['resource_id']]+=q['quantity'];self.parcels.add(q['key'])
            for chest in region['chests']:
                if chest['offset']==offset and chest['id'] not in self.opened_chests and chest['id'] not in chests_attempted:
                    chests_attempted.add(chest['id'])
                    if self.rng.random()<pfind:
                        self.opened_chests.add(chest['id']);self.gold+=chest['gold']
            if region['resources'] and self.rng.random()<.05 and self.rng.random()<pfind:
                pool=region['resources']
                needs=[r for r in pool if self.inventory[r['resource_id']]<total_requirements[r['resource_id']]]
                r=self.rng.choice(needs if needs and self.rng.random()<.8 else pool)
                self.inventory[r['resource_id']]+=r['bundle']
        elapsed=(full_ticks-ticks)/(3600*daily2)
        # Ordinary automatic return uses the whole reserved activity. On an early
        # combat stop only the actually spent fraction is rewarded, an operating proposal.
        ratio=min(1.,max(0.,elapsed/duration)) if ended in ['Faint','Retreat'] and self.proportional_explore_xp else 1.
        amount=math.floor(24*ratio+1e-10)
        values=[v*amount/24 for v in XP_EXPLORATION]
        awarded=[math.floor(v) for v in values]
        for i in sorted(range(9),key=lambda i:(-(values[i]-awarded[i]),i))[:amount-sum(awarded)]:awarded[i]+=1
        assert sum(awarded)==amount
        self.award_xp(awarded)
        self.counter['encounters']+=encounters;self.counter['battles']+=battles
        self.outings.append({'sequence':row['sequence'],'year':row['year'],'days':row['days'],
                            'target':target,'tracked':[q['key'] for q in tracked],
                            'moved_tiles':moved,'camps':camps,'ending':ended,'field_margin':margin/10,
                            'actual_elapsed_hours':elapsed,'awarded_xp':amount,'chest_gold':self.gold-start_gold,
                            'target_reached':target in reached,'battle':battle_log})
        return ended

    def snapshot(self,row):
        return {'year':row['year'],'sequence':row['sequence'],'stats':self.stats,'xp':self.xp.copy(),
                'cap_count':sum(x==CAP for x in self.xp),'gold':self.gold,'fatigue':self.fatigue,
                'affinity':{n:self.affinity[n]/4 for n in NPCS},'stars':self.stars.copy(),
                'npc_cards':len(self.card_names),'completed_quests':sum(self.stars.values()),
                'total_awarded_xp':sum(self.allocated),'cap_waste_xp':self.waste,
                'chests_opened':len(self.opened_chests)}

    def dispatch_events(self,row,skipped):
        self.pending_events += [i for i,e in enumerate(EVENTS) if e['slot_after_action']==row['sequence']]
        if skipped:return
        for event_index in self.pending_events:
            event=EVENTS[event_index]
            if event['kind']=='festival':
                snap=self.snapshot(row)
                snap['scheduled_year']=event['year']
                snap['scheduled_sequence']=event['slot_after_action']
                self.festivals.append(snap)
        for i in self.pending_events:
            assert i not in self.event_awarded
            self.event_awarded.add(i)
            event=EVENTS[i];self.award_xp(event['xp'])
            for npc,quarters in event['awards_quarters'].items():
                self.gain_affinity(npc,quarters,row,'scene_'+event['kind'])
        self.pending_events=[]

    def replay(self,plan):
        self.target_npcs=set(plan.get('relation_targets',[]))
        self.target_indices=[STATS.index(s) for s in plan['targets']]
        skip_half=None
        for row,action in zip(CALENDAR,plan['actions']):
            if row['position']==1:
                budget=100-10*sum(self.fatigue>=t for t in [30,60,80]);energy_left=budget
            planned=action['mode'];mode=planned;owner=action.get('owner')
            effective_action=self.training_choice(action,row) if mode=='train' else action
            status='completed';reason=None;ended=None
            before_xp=sum(self.allocated);before_gold=self.gold
            before_aff=self.affinity.get(owner,0)
            # Recorded loss is a skipped real opportunity, not a second activity.
            if skip_half==row['global_half']:
                status='skipped_faint';self.counter['skipped_faint']+=1
            else:
                if mode in ['work','learn'] and (owner not in self.visited or self.visited[owner]>=row['global_half']):
                    mode='visit';reason='provider_not_yet_open';self.counter[reason]+=1
                if mode=='learn' and owner!='디도' and self.stars[owner]<self.lesson_stars:
                    mode='visit';reason='trust_lesson_gate';self.counter[reason]+=1
                if mode=='train' and any(s in effective_action['name'] for s in ['서책','둘러보기']) and (self.books_bought_half is None or self.books_bought_half>=row['global_half']):
                    mode='train';reason='book_not_ready';self.counter[reason]+=1
                cost=60 if mode=='learn' else 5 if mode=='friend' else 0
                if cost>self.gold:
                    mode='home';reason='insufficient_gold';self.counter[reason]+=1
                if ENERGY[mode]>energy_left:
                    mode='home';reason='insufficient_half_energy';self.counter[reason]+=1
                energy_left-=ENERGY[mode]
                if mode=='visit':
                    owner=owner or plan.get('visit_fallback','이드로')
                    self.visited.setdefault(owner,row['global_half'])
                    self.gain_affinity(owner,16,row,'visit')
                elif mode=='work':
                    wage,fatigue_delta=WORK[owner]
                    self.gold+=(wage*WAGE_YEAR[row['year']-1]+50)//100
                    self.gain_affinity(owner,8,row,'work');self.award_xp(action['xp'])
                elif mode=='learn':
                    self.gold-=60;self.gain_affinity(owner,16,row,'learn');self.award_xp(action['xp'])
                elif mode=='friend':
                    self.gold-=5;self.award_xp(action['xp'])
                elif mode=='train':
                    self.award_xp([8,4,0,0,0,4,0,0,0] if reason=='book_not_ready' else effective_action['xp'])
                elif mode=='explore':ended=self.exploration(row)
                delta=WORK[owner][1] if mode=='work' else FATIGUE[mode]
                self.fatigue=max(0,min(100,self.fatigue+delta))
                if ended!='Faint' and self.books_bought_half is None and self.gold>=50:
                    self.gold-=50;self.books_bought_half=row['global_half']
                if ended=='Faint':skip_half=row['global_half']
                if ended!='Faint':self.handin(row)
                self.counter['completed_'+mode]+=1
            self.dispatch_events(row,status!='completed' or ended=='Faint')
            if row['position']==4:self.handin(row) if status=='completed' and ended!='Faint' else None
            assert self.gold>=0 and energy_left>=0
            assert sum(self.xp)+self.waste==sum(self.allocated)
            assert len(self.card_names)==len(set(self.card_names))
            self.trace.append({**row,'planned_mode':planned,'mode':mode,'owner':owner,'name':effective_action['name'],
                               'original_curriculum':action['name'],
                               'status':status,'replacement_reason':reason,'xp_awarded':sum(self.allocated)-before_xp,
                               'gold_before':before_gold,'gold_after':self.gold,'fatigue':self.fatigue,
                               'energy_left':energy_left,'stats':self.stats,'affinity_owner':self.affinity.get(owner,0)/4,
                               'npc_cards':len(self.card_names),'completed_quests':sum(self.stars.values())})
            if row['sequence']%96==0:self.year_ends.append(self.snapshot(row))
        assert len(self.trace)==480
        return {'plan_id':plan['id'],'seed':self.seed,'lesson_stars':self.lesson_stars,'adaptive_training':self.adaptive_training,
                'combat_enabled':self.combat_enabled,'npc_cards_enabled':self.npc_cards_enabled,
                'card_policy':self.card_policy,'final':self.year_ends[-1],
                'year_ends':self.year_ends,'festivals':self.festivals,'counts':dict(self.counter),
                'card_awards':self.card_awards,'quest_handoffs':self.handoffs,'quest_gates':self.gates,
                'outings':self.outings,'actions':self.trace,'pending_events':len(self.pending_events),
                'events_awarded':len(self.event_awarded),
                'all_slot_and_xp_gold_checks':'PASS'}
