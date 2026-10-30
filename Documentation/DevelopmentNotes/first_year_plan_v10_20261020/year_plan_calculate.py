"""v10 conditional, preconfirmed life plans; no production or prior outputs changed.

Only observed history and the player's own remaining deterministic reservations
inform planning. Field randomness/hidden enemies are not available to the planner.
"""
from __future__ import annotations

from collections import Counter
import copy
import hashlib
import importlib.util
import json
from pathlib import Path
import statistics
import sys

sys.dont_write_bytecode = True
HERE = Path(__file__).resolve().parent
OUT = HERE.parent
V9 = OUT / 'lesson_curriculum_v9_20261020'
V8 = OUT / 'life_integration_v8_20261020'
sys.path.insert(0, str(V9))
from replay_curriculum_v9 import WholeHalfCampaign, m

PROPOSAL = m.read(V9 / 'curriculum_proposal.json')
CAT = {o['name']: {k:copy.deepcopy(o[k]) for k in ['name','mode','owner','xp']}
       for o in PROPOSAL['options']}
OLD = m.read(V8 / 'solve_life_curriculum_results.json')
FRIEND = {o['name']:o for o in OLD['catalog'] if o['mode']=='friend'}
ANNUAL = m.read(OUT/'growth_redesign_20261020/routes/route_calculations.json')['A']['profiles']['normal']['annual_slots']
REL = ['이드로','가이오','뵈뵈','바룩','요안나','루디아']
WORK_RES = {'뵈뵈':40,'바룩':24,'요안나':20,'루디아':41}
LEARN_RES = {'가이오':13,'바룩':7}
VISIT_RES = {'이드로':21,'가이오':8,'뵈뵈':1,'바룩':1,'요안나':11,'루디아':1,
             **{n:1 for n in m.NPCS if n not in REL}}


class StateTrace(list):
    def __init__(self, campaign):
        super().__init__();self.campaign=campaign;self.lesson_seen=set()

    def append(self,row):
        c=self.campaign;row=dict(row);owner=row.get('owner')
        prior=self[-1] if self else None
        row['date_label']=f"{row['year']}년 {row['month']}월 {'전반' if row['half_in_month']==1 else '후반'} {row['position']}칸"
        definition=next((o for o in PROPOSAL['options'] if o['name']==row['name']),None)
        row['title']=definition['title'] if definition else ((owner+' 방문') if row['mode']=='visit' else row['name'])
        row['fatigue_before']=prior['fatigue_after'] if prior else 0
        row['fatigue_after']=c.fatigue
        row['affinity_before']=prior['affinity_after'] if prior else dict.fromkeys(m.NPCS,0)
        row['affinity_after']={n:c.affinity[n]/4 for n in m.NPCS}
        row['stars_after']=c.stars.copy()
        row['xp_after']=c.xp.copy()
        row['cap_waste_after']=c.waste
        row['allocated_xp_after']=c.allocated.copy()
        row['books_bought_half']=c.books_bought_half
        row['inventory_after']=dict(c.inventory)
        row['quest_gates_here']=[copy.deepcopy(g) for g in c.gates if g['sequence']==row['sequence']]
        row['handins_here']=[copy.deepcopy(g) for g in c.handoffs if g['sequence']==row['sequence']]
        row['first_lesson']=row['mode']=='learn' and owner not in self.lesson_seen and row['status']=='completed'
        if row['first_lesson']:self.lesson_seen.add(owner)
        row['energy_budget_at_confirmation']=c.confirmation_energy
        row['energy_before']=c.confirmation_energy if row['position']==1 else prior['energy_left']
        row['access_at_confirmation']=next((copy.deepcopy(a) for a in c.confirmation_access if a['sequence']==row['sequence']),None)
        super().append(row)


def plain(mode, owner=None):
    return dict(name='계획_'+mode,mode=mode,owner=owner,xp=[0]*9)


class ReservedCampaign(WholeHalfCampaign):
    """Build one legal four-slot plan at each half-month boundary, then freeze it."""
    def __init__(self, seed, *, startup_train=15, future_field_fraction=.8,
                 scene_affinity=True, combat_enabled=True, years=5):
        super().__init__(seed,lesson_stars=1,adaptive_training=False,
                         combat_enabled=combat_enabled)
        self.startup_train=startup_train
        self.future_field_fraction=future_field_fraction
        self.scene_affinity=scene_affinity
        self.years=years
        self.work_left=Counter(WORK_RES)
        self.learn_left=Counter(LEARN_RES)
        self.visit_left=Counter(VISIT_RES)
        self.train_committed=0
        self.first_lesson_committed=False
        self.confirmed=[]
        self.trace=StateTrace(self)
        self.confirmation_access=[]
        self.annual_left=None
        self.current_confirmation_half=0
        self.plan_policy='reserved deterministic future XP, no future field samples'

    def dispatch_events(self,row,skipped):
        if self.scene_affinity:
            return super().dispatch_events(row,skipped)
        # Same common event XP/timing, affinity explicitly zero; no invented gifts.
        self.pending_events += [i for i,e in enumerate(m.EVENTS) if e['slot_after_action']==row['sequence']]
        if skipped:return
        for i in self.pending_events:
            assert i not in self.event_awarded
            self.event_awarded.add(i)
            self.award_xp(m.EVENTS[i]['xp'])
        self.pending_events=[]

    def target(self,row):
        # A known, accepted entry quest may be the chosen destination. This is
        # not a look-ahead at any random material/encounter result.
        active=self.active_quests()
        entry=[q for q in active if q['npc'] in self.learn_left and
               self.learn_left[q['npc']]>0 and self.stars[q['npc']]==0]
        if entry:
            selected=min(entry,key=lambda q:(m.REGIONS[m.Q_REGION[q['key']]]['entry_distance'],q['key']))
            region=m.Q_REGION[selected['key']]
            same=[q for q in active if q['direction']==selected['direction']]
            tracked=[selected]+[q for q in same if q['key']!=selected['key']][:2]
            return region,tracked
        return super().target(row)

    def future_deterministic_xp(self,year):
        vector=[0.0]*9
        for mode,left in [('work',self.work_left),('learn',self.learn_left)]:
            suffix='_일하기' if mode=='work' else '_배우기'
            for owner,count in left.items():
                # Locked reservations remain plans, but cannot reduce the XP
                # deficit used by training until their entry has actually opened.
                if mode=='learn' and owner!='디도' and self.stars[owner]<1:continue
                if mode=='work' and not (owner in self.visited and self.visited[owner]<self.current_confirmation_half):continue
                for i,v in enumerate(CAT[owner+suffix]['xp']):vector[i]+=count*v
        future_friend=self.annual_left['friend']+sum(ANNUAL[y-1]['friend'] for y in range(year+1,6))
        future_explore=self.annual_left['explore']+sum(ANNUAL[y-1]['explore']+ANNUAL[y-1]['request'] for y in range(year+1,6))
        for i,v in enumerate(FRIEND['친구_이야기구성']['xp']):vector[i]+=future_friend*v
        # This is an explicitly discounted known *maximum* XP budget, not the
        # future realized exploration reward. Both 0 and 1 are sensitivity cases.
        for i,v in enumerate(m.XP_EXPLORATION):vector[i]+=future_explore*v*self.future_field_fraction
        return vector

    def train_option(self,row,projected_xp):
        if self.train_committed<self.startup_train:
            return copy.deepcopy(CAT['기존_기초체력'])
        ready=self.books_bought_half is not None and self.books_bought_half<row['global_half']
        options=[o for o in CAT.values() if o['mode']=='train' and
                 (row['year']>=2 or not o['name'].startswith('신규_')) and
                 (ready or not any(s in o['name'] for s in ['서책','둘러보기']))]
        future=self.future_deterministic_xp(row['year'])
        short=[max(0,m.CAP-projected_xp[i]-future[i]) if i in [3,4,5] else 0 for i in range(9)]
        # Fixed candidate vectors only; no manual redistribution of their XP.
        return copy.deepcopy(max(options,key=lambda o:(sum(o['xp'][i]*short[i] for i in [3,4,5]),
             sum(min(o['xp'][i],m.CAP-projected_xp[i]) for i in [3,4,5]),
             o['name']=='기존_서책읽기')))

    def candidates(self,row,projected_xp,projected_gold,energy,visits_this_half):
        result=[];year=row['year'];half=row['half']
        left=self.annual_left
        # Owner limits are five-year reservations, rather than free stat picks.
        if left['visit']:
            for owner,count in self.visit_left.items():
                if not count:continue
                if visits_this_half[owner]>=2:continue
                if year==1 and owner not in ['가이오','바룩','뵈뵈']:continue
                score=0
                if owner not in self.visited and self.work_left[owner]>0:score+=160
                if owner=='가이오' and self.affinity[owner]<120:score+=130
                if owner in REL:
                    stage=self.stars[owner]
                    threshold=[120,240,360,400][min(stage,3)]
                    if self.affinity[owner]<threshold:score+=45
                    if owner=='이드로':score+=12
                if owner not in self.visited:score+=8
                score+=count*.1
                result.append((score,plain('visit',owner)))
        if left['work']:
            for owner,count in self.work_left.items():
                if year==1 and owner not in ['바룩','뵈뵈']:continue
                if count and owner in self.visited and self.visited[owner]<row['global_half']:
                    stage=self.stars[owner]
                    score=22+count*.07
                    if self.affinity[owner]<[120,240,360,400][min(stage,3)]:score+=20
                    if stage==0:score+=max(0,120-self.affinity[owner])*.08
                    if projected_gold<110:score+=35
                    if projected_gold<5:score+=200
                    result.append((score,copy.deepcopy(CAT[owner+'_일하기'])))
        if left['learn'] and projected_gold>=60:
            for owner,count in self.learn_left.items():
                if count and (owner=='디도' or self.stars[owner]>=1):
                    result.append(((110 if not self.first_lesson_committed else 45)+count*.1,copy.deepcopy(CAT[owner+'_배우기'])))
        if left['train']:
            result.append((23,self.train_option(row,projected_xp)))
        # Urgency keeps exact annual mode counts, while the accesses above use
        # only the start snapshot. Equal modes retain their concrete owner caps.
        free_slots=sum(left[x] for x in ['work','learn','visit','train'])
        out=[]
        for base,opt in result:
            mode=opt['mode']
            if m.ENERGY[mode]>energy:continue
            pressure=left[mode]/max(1,free_slots)
            out.append((base+55*pressure,opt))
        return out

    def prepare_half(self,plan,rows,actions):
        row=rows[0];y=row['year'];half=row['half']
        self.current_confirmation_half=row['global_half']
        if half==1:
            self.annual_left=dict(ANNUAL[y-1]);self.annual_left['explore']+=self.annual_left.pop('request')
        start_gold=self.gold;projected_gold=self.gold
        energy=100-10*sum(self.fatigue>=t for t in [30,60,80]);initial_energy=energy
        self.confirmation_energy=energy
        projected_xp=self.xp.copy();selected=[];access=[];visits_this_half=Counter()
        # Exactly one rest per half: 16 homes and 8 friend rests each year.
        rest='friend' if half%3==0 else 'home'
        assert self.annual_left[rest]>0
        needs_explore=rest=='home' and half!=1
        if y>1 and rest=='home' and half==1:
            # Each normal year still has exactly15 expeditions, not16.
            needs_explore=False
        free_count=2 if needs_explore else 3
        for pos in range(free_count):
            r=rows[pos]
            if y==1 and half==1:
                opt=[plain('visit','바룩'),copy.deepcopy(CAT['기존_기초체력']),plain('visit','가이오')][pos]
            elif y==1 and half==2 and pos==0:
                opt=plain('visit','뵈뵈')
            else:
                cands=self.candidates(r,projected_xp,projected_gold-(5 if rest=='friend' else 0),energy,visits_this_half)
                if not cands:
                    raise RuntimeError(f'No legal preconfirm action at {r}: {self.annual_left}')
                _,opt=max(cands,key=lambda z:(z[0],z[1]['name']))
            mode=opt['mode'];owner=opt.get('owner')
            assert self.annual_left[mode]>0
            cost=60 if mode=='learn' else 0
            assert projected_gold>=cost and energy>=m.ENERGY[mode]
            assert mode!='work' or (owner in self.visited and self.visited[owner]<r['global_half'])
            assert mode!='learn' or owner=='디도' or self.stars[owner]>=1
            if mode=='visit':
                self.visit_left[owner]-=1;assert self.visit_left[owner]>=0
                visits_this_half[owner]+=1;assert visits_this_half[owner]<=2
            elif mode=='work':self.work_left[owner]-=1;assert self.work_left[owner]>=0
            elif mode=='learn':
                self.learn_left[owner]-=1;assert self.learn_left[owner]>=0
                self.first_lesson_committed=True
            elif mode=='train':self.train_committed+=1
            self.annual_left[mode]-=1
            projected_gold+=(m.WORK[owner][0]*m.WAGE_YEAR[y-1]+50)//100 if mode=='work' else -cost
            energy-=m.ENERGY[mode]
            projected_xp=[min(m.CAP,x+v) for x,v in zip(projected_xp,opt['xp'])]
            selected.append(opt)
            access.append(dict(sequence=r['sequence'],mode=mode,owner=owner,
                               stars_at_confirmation=self.stars.get(owner),
                               prior_visit_half=self.visited.get(owner),
                               books_bought_half_at_confirmation=self.books_bought_half,
                               gold_projected_after=projected_gold))
        rest_action=copy.deepcopy(FRIEND['친구_이야기구성']) if rest=='friend' else plain('home')
        if rest=='friend':
            assert projected_gold>=5
            projected_gold-=5
        assert energy>=m.ENERGY[rest];energy-=m.ENERGY[rest]
        self.annual_left[rest]-=1
        # Exploration LAST, so a faint never discards a planned later work/fee.
        selected.append(rest_action)
        if needs_explore:
            assert energy>=32 and self.annual_left['explore']>0
            energy-=32;self.annual_left['explore']-=1;selected.append(plain('explore'))
        assert len(selected)==4
        if half==24:assert not any(self.annual_left.values()),self.annual_left
        # Independent inherited check must accept the constructed plan unchanged.
        checked,checked_energy=super().prepare_half(plan,rows,selected)
        assert all(reason is None for _,reason in checked),checked
        assert [a for a,_ in checked]==selected
        self.confirmed+=copy.deepcopy(selected)
        self.confirmation_access+=access
        return checked,checked_energy

    def run(self):
        dummy=dict(id='v10_normal_reserved',targets=['KNOW','OBS','PRED'],relation_targets=REL,
                   actions=[plain('home') for _ in range(480)])
        result=super().replay(dummy)
        for row,action in zip(result['actions'],self.confirmed):row['planned_mode']=action['mode']
        result['outings']=self.outings
        result['quest_gates']=self.gates
        result['confirmed_actions']=self.confirmed
        result['confirmation_access']=self.confirmation_access
        result['remaining_owner_reservations']={'work':dict(self.work_left),'learn':dict(self.learn_left),'visit':dict(self.visit_left)}
        assert not any(self.work_left.values()) and not any(self.learn_left.values()) and not any(self.visit_left.values())
        assert not any(k.startswith('preconfirm_') for k in result['counts']),result['counts']
        return result


def compact(r):
    return dict(seed=r['seed'],final=r['final'],counts=r['counts'],year_ends=r['year_ends'])


def validate_run(r):
    """Independent arithmetic and frozen-entry checks over an already-run trace."""
    assert len(r['actions'])==480 and len(r['confirmed_actions'])==480
    chest={o['sequence']:o['chest_gold'] for o in r['outings']}
    prev_xp=prev_waste=0;book_half=None
    repeats=Counter()
    for a in r['actions']:
        mode=a['mode'];owner=a['owner'];done=a['status']=='completed'
        assert a['preconfirm_repair'] is None
        expected=a['gold_before']
        if done:
            if mode=='work':expected+=(m.WORK[owner][0]*m.WAGE_YEAR[a['year']-1]+50)//100
            if mode=='learn':expected-=60
            if mode=='friend':expected-=5
            expected+=chest.get(a['sequence'],0)
            assert a['energy_before']-m.ENERGY[mode]==a['energy_left']
            fatigue_delta=m.WORK[owner][1] if mode=='work' else m.FATIGUE[mode]
            assert max(0,min(100,a['fatigue_before']+fatigue_delta))==a['fatigue_after']
        if a['books_bought_half']!=book_half:
            assert book_half is None and a['position']==4
            expected-=50;book_half=a['books_bought_half']
        assert expected==a['gold_after'] and expected>=0,(a['sequence'],expected,a['gold_after'])
        assert sum(a['xp_after'])+a['cap_waste_after']-prev_xp-prev_waste==a['xp_awarded']
        prev_xp=sum(a['xp_after']);prev_waste=a['cap_waste_after']
        assert a['stats']==[m.xp_to_stat(x) for x in a['xp_after']]
        access=a['access_at_confirmation']
        if mode=='work':assert access['prior_visit_half']<a['global_half']
        if mode=='learn' and owner!='디도':assert access['stars_at_confirmation']>=1
        if mode=='train' and any(s in a['name'] for s in ['서책','둘러보기']):assert access['books_bought_half_at_confirmation']<a['global_half']
        if mode=='train' and a['year']==1:assert not a['name'].startswith('신규_')
        if mode=='visit':repeats[a['global_half'],owner]+=1
    assert max(repeats.values())<=2
    for y in range(1,6):
        actual=Counter(a['mode'] for a in r['actions'] if a['year']==y)
        desired=dict(ANNUAL[y-1]);desired['explore']+=desired.pop('request')
        assert actual==desired,(y,actual,desired)
    assert r['actions'][0]['mode']=='visit' and r['actions'][0]['owner']=='바룩'
    assert r['actions'][1]['name']=='기존_기초체력'
    assert sum(e['xp'][i] for e in m.EVENTS if e['year']==1 for i in range(9))==180
    return dict(arithmetic='PASS',frozen_access='PASS',annual_96_counts='PASS',year1_old7_only='PASS',maximum_same_npc_visits_per_half=max(repeats.values()),all_preconfirm_repairs=0)


def first_year(r, *, scene_affinity):
    actions=copy.deepcopy(r['actions'][:96])
    for a,confirmed in zip(actions,r['confirmed_actions'][:96]):
        a['planned_action']=copy.deepcopy(confirmed)
        a['model_events_here']=[copy.deepcopy(e) for e in m.EVENTS if e['slot_after_action']==a['sequence']]
    halves=[]
    for start in range(0,96,4):
        rows=actions[start:start+4]
        halves.append(dict(global_half=rows[0]['global_half'],month=rows[0]['month'],half_in_month=rows[0]['half_in_month'],action_sequences=[r['sequence'] for r in rows],gold_before=rows[0]['gold_before'],gold_after=rows[-1]['gold_after'],energy_budget=rows[0]['energy_budget_at_confirmation'],energy_used=sum(m.ENERGY[r['mode']] for r in rows if r['status']=='completed'),fatigue_before=rows[0]['fatigue_before'],fatigue_after=rows[-1]['fatigue_after']))
    gates=[copy.deepcopy(g) for g in r['quest_gates'] if g['year']==1] if r['quest_gates'] and 'year' in r['quest_gates'][0] else [copy.deepcopy(g) for g in r['quest_gates'] if g['sequence']<=96]
    return dict(plan_id='v10_normal_first_year_no_scene_affinity' if not scene_affinity else 'v10_normal_first_year_with_synthetic_scenes',seed=r['seed'],scene_affinity=scene_affinity,actions=actions,half_plans=halves,quest_gates=gates,handins=[g for g in r['quest_handoffs'] if g['year']==1],first_lessons=[a for a in actions if a['first_lesson']],outings=[o for o in r['outings'] if o['year']==1],mode_counts=dict(Counter(a['mode'] for a in actions)),final=copy.deepcopy(r['year_ends'][0]),event_control=dict(common_xp=180,core=4,season=4,festival=1,birthday=1,return_count=0,dates_and_casts='synthetic control except C01 after action24; not final authored schedule'),book_policy='50G mixed-price two-book reserve, bought only after finishing a half; usable from next half',tutorial_policy='Job-provider visit in slot1, free stamina training in slot2; optional tutorial60G receipt excluded',role='A specialization example; not a forced universal tutorial requiring eight Gaius visits')


def main():
    sources=[Path(__file__).resolve(),V9/'curriculum_proposal.json',V9/'replay_curriculum_v9.py',
             V8/'campaign_model.py',OUT/'growth_redesign_20261020/routes/route_calculations.json',
             V8/'solve_life_curriculum_results.json',V8/'npc_memory_cards_proposal.json',
             OUT/'combat_exploration_v7_20261020/combat_balance_calculate.py',
             OUT/'combat_exploration_v7_20261020/card_policy_sensitivity.py',
             OUT/'exploration_affinity_v2_20261020/affinity_calculate.py',
             OUT/'growth_redesign_20261020/math/verify_curriculum_milp.py',
             OUT/'exploration_v6_20261020/map_plan.json',OUT/'exploration_v6_20261020/quests_catalog.json',
             OUT/'combat_exploration_v7_20261020/balance_proposal.json']
    before={str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in sources}
    rows=[];failures=[];representative=None;zero_representative=None
    for scene_affinity in [True,False]:
        runs=[]
        for k in range(32):
            try:r=ReservedCampaign(20261020+k,startup_train=15,future_field_fraction=.8,scene_affinity=scene_affinity).run()
            except (AssertionError,RuntimeError) as e:
                failures.append(dict(scene_affinity=scene_affinity,seed=20261020+k,error=str(e)));continue
            r['validation']=validate_run(r)
            runs.append(r)
            if k==0:
                if scene_affinity:representative=r
                else:zero_representative=r
        if not runs:continue
        goal=lambda r:all(r['final']['stats'][i]==100 for i in [3,4,5])
        relation=lambda r:all(r['final']['affinity'][n]==100 for n in REL)
        lesson_sequences=[min((a['sequence'] for a in r['actions'][:96] if a['first_lesson']),default=None) for r in runs]
        summary=dict(id='synthetic_scene_affinity' if scene_affinity else 'zero_scene_affinity',startup=15,future_field_fraction=.8,attempted_runs=32,runs=len(runs),planner_failures=32-len(runs),stat_success=sum(map(goal,runs)),relation_success=sum(map(relation,runs)),both_success=sum(goal(r) and relation(r) for r in runs),first_year_lesson_sequences=lesson_sequences,stat_ranges={s:[min(r['final']['stats'][i] for r in runs),max(r['final']['stats'][i] for r in runs)] for i,s in enumerate(m.STATS)},seed_results=list(map(compact,runs)),validation='All completed traces independently checked for gold/XP/fatigue/energy/access/annual counts')
        rows.append(summary)
        print(json.dumps({k:v for k,v in summary.items() if k!='seed_results'},ensure_ascii=True),flush=True)
    output=dict(status='INITIAL_CONDITIONAL_V10_PLAN_NOT_UNITY_OR_HUMAN_SUCCESS_RATE',date='2026-10-20',stat_order=m.STATS,summaries=rows,planner_failures=failures,representative=representative,zero_scene_representative=zero_representative,first_year=first_year(zero_representative,scene_affinity=False) if zero_representative else None,first_year_with_synthetic_scenes=first_year(representative,scene_affinity=True) if representative else None,source_sha256=before,
                assumptions=['Initial gold0; no tutorial60G receipt or gifts. Observed once-only chest gold remains part of the preserved field model.','First half: Baruk visit, free stamina training, Gaius visit, home rest.','The first visit/training pair matches the initial guide; the current next-half forced work-then-lesson EconomyGuide is NOT replayed. That guide needs a separate redesign for the trust-gated lesson proposal.','Only legal start-of-half candidates are selected; all four choices freeze before execution; no locked-action automatic replacement.','Same normal96 annual mode counts, one home/friend rest per half; request slots merge into exploration with no separate deliveryXP.','Work and lesson vectors are v9 proposals, not current production rewards.','Future lessonXP is excluded until actual first hand-in star; future workXP is excluded until actual earlier-half visit. Remaining accessible reservations may still be delayed by resources and are forecasts, not guaranteed earnings.','The 0.8 field factor is a planning coefficient selected during initial plan exploration, then fixed for the32-seed comparison. It forecasts80percent of the known24XP maximum per reserved future expedition; it does not multiply actual XP rewards.','No future loot seed, hidden enemy or combat outcome is passed to planning.','Original synthetic event scene casts/times/common930XP remain a control, not authored final scenes. Zero-affinity control removes all scene affinity for all five years, retaining common eventXP.','Actual C01 forced demo battle and actor Special effects remain unmodeled; no Unity execution.','32 seeded runs per fixed policy/scenario are conditional examples, not measured human success rates, independent holdout evidence, or a universal guarantee.'])
    assert before=={str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in sources}
    output['scope_clarifications']={'onboarding_Idro_affinity_plus1':'Actual onboarding +1 is excluded; model Idro starts0. This is a conservative control, not the current game starting state.','tutorial_menu_receipt60G':'Actual optional lesson-menu receipt is excluded. No claim that this is the actual game economy without opening that menu.','chest_income':'Observed once-only fixed-chest income is included; this is not a zero-bonus-income control.','revisit_content':'Requires authored repeat conversations and successful shared affinity commit. Current Gaius FirstVisit-only content does not establish eight executable normal visits in production.','absences':'Normal scheduled interaction assumes NPC is available; authored absence-event interruption is not simulated.','visits_per_half':'At most two same-NPC visits is a chosen scheduling policy, not a new friendship hard cap or evidence that a third visit cannot grant affinity.','new_training':'Two previously proposed added exercises are allowed only from year2, matching the earlier comparison condition.','first_lesson_priority':'Only the first confirmed lesson has increased planning priority; later lessons retain the previous45 priority.','stochastic_denominator':'All32 attempted seeds per condition are reported, including planner failures if any.','supply_forecast':'Only currently unlocked booked work/lessons reduce future training deficits. Future expedition XP is an explicitly assumed0.8 of the known24XP maximum; realized future field outcomes are not read.'}
    output['checks']={'trace_validation':f"PASS on all{sum(r['runs'] for r in rows)} completed runs",'attempted_runs':64,'planner_failures':len(failures),'common_event_xp_year1':180,'first_year_action_count':len(output['first_year']['actions']),'first_year_half_count':len(output['first_year']['half_plans']),'original_input_hashes_unchanged':True}
    (HERE/'year_plan_results.json').write_text(json.dumps(output,ensure_ascii=False,indent=2,allow_nan=False),encoding='utf-8')
    print('Saved',len(rows),'completed parameter cases; failures',len(failures),flush=True)


if __name__=='__main__':main()
