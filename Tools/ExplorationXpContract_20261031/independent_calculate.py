"""Exploration XP design arithmetic only; no production or Unity execution.

Conditional manual-action traces use exact rational source timing. They are not
actual map-path replays, random combat forecasts, or player-frequency estimates.
All proposed XP policies remain unapproved and preserve the 24-XP slot ceiling.
"""
from __future__ import annotations

from collections import Counter
from datetime import datetime, timezone
from fractions import Fraction as F
import hashlib
import importlib.util
import json
from pathlib import Path
import re
import sys

sys.dont_write_bytecode=True
ROOT=Path('D:/unity/project/UDT3/UDT3')
REVIEW=Path('D:/unity/project/UDT3/Review/exploration_xp_contract_20261031')
PRIOR=Path('D:/unity/project/UDT3/Review/energy_balance_apply_20261031')
SPEC=importlib.util.spec_from_file_location('read_life_source',ROOT/'Tools/FirstYearBalance_20261031/independent_verify.py')
BASE=importlib.util.module_from_spec(SPEC);SPEC.loader.exec_module(BASE)
SOURCE=BASE.load_source(ROOT)
FULL=SOURCE['activities']['ACT_EXPLORE_WEST_PASTURE']['grants']
CHECKS=0


def check(condition,message):
    global CHECKS
    CHECKS+=1
    if not condition:raise AssertionError(message)


def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def floor(value):return value.numerator//value.denominator
def clamp_xp(value):return max(0,min(24,floor(value)))
def numeric(value):return round(float(value),9)


def scaled(total):
    result=[row['xp']*total//24 for row in FULL]
    order=sorted(range(len(FULL)),key=lambda i:(-(FULL[i]['xp']*total%24),i))
    for i in range(total-sum(result)):result[order[i]]+=1
    check(sum(result)==total,'largest-remainder XP conservation')
    return [{'statId':row['statId'],'xp':amount} for row,amount in zip(FULL,result)]


def growth_at_equal_profile(value,vector):
    point_gain=discarded=0;after=[]
    for grant in vector:
        current=value;remaining=grant['xp']
        while current<100:
            cost=6+(current-10)//5
            if remaining<cost:break
            remaining-=cost;current+=1
        if current==100:discarded+=remaining;remaining=0
        point_gain+=current-value
        after.append({'statId':grant['statId'],'value':current,'xp':remaining})
    return {'retainedXp':sum(g['xp'] for g in vector)-discarded,'discardedXp':discarded,'totalValueGain':point_gain,'after':after,
            'scope':'Exact current_v17 arithmetic from the declared equal-value/zero-progress sensitivity profile; not an edited run.'}


def rules(state):
    cap=state.capacity;elapsed=state.elapsed;walk=state.steps*state.tile_hours
    active=walk+state.encounter_hours
    unique=state.novel_steps*state.tile_hours
    repeat=state.outdoor_steps-state.novel_steps
    # A1 and B1 share the whole-step capacity denominator. Their only reward-source
    # difference is whether actual encounter time contributes to the slot budget.
    return {
        'current_elapsed':clamp_xp(24*elapsed/state.hours),
        'A0_exact_walk_diagnostic':clamp_xp(24*walk/state.hours),
        'A1_whole_step_walk':min(24,24*state.steps//cap),
        'B0_exact_active_diagnostic':clamp_xp(24*active/state.hours),
        'B1_whole_step_active':clamp_xp(24*(F(state.steps)+state.encounter_hours/state.tile_hours)/cap),
        'C1_unique_half_repeat':clamp_xp(24*(F(state.novel_steps)+F(repeat,2))/cap),
        'naive_elapsed_minus_completed_camps_REJECTED':clamp_xp(24*(elapsed-state.camps*6)/state.hours)
    }


class State:
    def __init__(self,profile,hours,sequence):
        self.profile=profile;self.hours=F(hours);self.sequence=sequence
        self.execution_sum=3*profile;self.tiles_per_day=F(510+3*self.execution_sum,10)
        self.tile_hours=24/self.tiles_per_day
        self.capacity=floor(self.hours*self.tiles_per_day/24)
        self.elapsed=F(0);self.padding=F(0);self.camp_hours=F(0);self.encounter_hours=F(0)
        self.steps=self.novel_steps=self.outdoor_steps=self.camps=self.encounters=0
        self.margin=F(profile);self.max_margin=F(profile);self.finished=False;self.finish_reason=''
        self.next_encounter=F(24);self.events=[];self.initial_camp_full=False
    def finish_padding(self,reason):
        self.padding+=self.hours-self.elapsed;self.elapsed=self.hours
        self.finished=True;self.finish_reason=reason
    def camp(self):
        if self.finished:return
        if self.elapsed==0 and self.margin==self.max_margin:self.initial_camp_full=True
        if self.hours-self.elapsed<6:
            self.finish_padding('camp remainder<6h: no full camp counted');return
        self.elapsed+=6;self.camp_hours+=6;self.margin=self.max_margin;self.camps+=1
        if self.elapsed==self.hours:self.finished=True;self.finish_reason='full camp exhausts outing'
    def move(self,novel=True,village=False):
        if self.finished:return
        if self.margin<=0:self.camp()
        if self.finished:return
        if self.hours-self.elapsed<self.tile_hours:
            self.finish_padding('move remainder<1 whole step: no move counted');return
        self.elapsed+=self.tile_hours;self.steps+=1;self.margin-=F(1,10)
        if not village:
            self.outdoor_steps+=1
            if novel:self.novel_steps+=1
        if self.elapsed==self.hours:self.finished=True;self.finish_reason='whole move exhausts outing'
    def encounter(self,kind='escape',fatal=False):
        if self.finished or self.hours-self.elapsed<F(5,4):return False
        self.encounters+=1
        time=F(1,4) if kind=='escape' else F(1)
        self.encounter_hours+=time;self.elapsed+=time
        if fatal:
            self.margin=F(0);self.finished=True;self.finish_reason='scripted Faint, actual combat outcome not simulated'
        elif kind=='combat':self.margin=max(F(0),self.margin-2)
        self.next_encounter+=24
        return True
    def output(self):
        walk=self.steps*self.tile_hours
        check(walk+self.camp_hours+self.encounter_hours+self.padding==self.elapsed,'exact time accounting')
        check(0<=self.steps<=self.capacity and 0<=self.novel_steps<=self.outdoor_steps<=self.steps,'whole-step capacities')
        probability=self.tile_hours/F(92,5)
        # Material rolls occur only on new eligible cells in a nonempty material pool.
        growth=min(F(46,10),max(F(1),F(1)+F(4,100)*(self.profile-10)))
        material_p=min(F(1),self.tile_hours/F(184,15)*growth)
        result={'profileAllNineStats':self.profile,'executionSum':self.execution_sum,'totalHours':int(self.hours),
                'sequence':self.sequence,'conditionalTrace':True,'geometryReplayPerformed':False,
                'elapsedHours':numeric(self.elapsed),'walkHours':numeric(walk),'campHours':numeric(self.camp_hours),
                'encounterHours':numeric(self.encounter_hours),'terminalPaddingHours':numeric(self.padding),
                'tileHours':numeric(self.tile_hours),'tilesPerDay':numeric(self.tiles_per_day),'capacity':self.capacity,
                'movedTiles':self.steps,'outdoorMovedTiles':self.outdoor_steps,'novelOutdoorTiles':self.novel_steps,
                'campCount':self.camps,'encounterCount':self.encounters,'initialFullMarginCampAccepted':self.initial_camp_full,
                'finalMargin':numeric(self.margin),'finishReason':self.finish_reason,
                'sourceEncounterProbabilityPerEligibleAttempt':numeric(self.tile_hours/(F(92,5)+self.tile_hours)),
                'expectedMaterialsConditionalOnNovelEligibleSteps':numeric(self.novel_steps*material_p),
                'expectedMaterialScope':'Arithmetic expectation only if all new outdoor cells have a nonempty pool and inventory grants succeed. No RNG replay, item type or gold value is predicted.',
                'xp':rules(self)}
        result['vectors']={key:scaled(value) for key,value in result['xp'].items()}
        result['growthAtDeclaredEqualProfile']={key:growth_at_equal_profile(self.profile,vector) for key,vector in result['vectors'].items()}
        result['xpPerPlanningEnergy']={key:round(value/38,6) for key,value in result['xp'].items()}
        result['hostFeasible']=self.sequence!='domain_village_loop_NOT_host_route'
        return result


SEQUENCES=(
    'camp_only','one_move_then_camp','about_24h_walk_then_camp','continuous_novel_no_encounter',
    'two_cell_loop_no_encounter','continuous_novel_escape_each24h','two_cell_loop_escape_each24h',
    'half_novel_backtrack_escape_each24h','quarter_novel_lost_escape_each24h',
    'ordinary_path_combat_each24h','north_path_combat_each24h','scripted_faint_after24h',
    'rest_after_each10_moves','near_entry_3_out_3_back_return','domain_village_loop_NOT_host_route')


def simulate(profile,hours,name):
    s=State(profile,hours,name)
    if name=='camp_only':
        while not s.finished:s.camp()
    elif name=='one_move_then_camp':
        s.move()
        while not s.finished:s.camp()
    elif name=='about_24h_walk_then_camp':
        while not s.finished and s.steps*s.tile_hours<24:s.move()
        while not s.finished:s.camp()
    elif name=='near_entry_3_out_3_back_return':
        for novel in (True,True,True,False,False,False):s.move(novel)
        s.finished=True;s.finish_reason='conditional valid village-edge early return; no return-hour charge'
    else:
        for guard in range(10000):
            if s.finished:break
            village=name=='domain_village_loop_NOT_host_route'
            if name=='rest_after_each10_moves' and s.steps and s.steps%10==0:s.camp()
            if s.finished:break
            has_encounter=('each24h' in name or name=='scripted_faint_after24h')
            combat='combat_each24h' in name
            # A declared cautious command policy camps before another movement attempt
            # when a scripted non-Faint combat could exhaust its composure.
            if combat and s.margin<=3:s.camp()
            if s.finished:break
            if has_encounter and s.elapsed>=s.next_encounter and s.hours-s.elapsed>=F(5,4):
                if name=='scripted_faint_after24h':s.encounter('combat',True)
                else:s.encounter('combat' if combat else 'escape')
                continue
            if name.startswith('two_cell_loop') or village:novel=s.steps==0
            elif name.startswith('half_novel') or combat:novel=s.steps%2==0
            elif name.startswith('quarter_novel'):novel=s.steps%4==0
            else:novel=True
            s.move(novel,village)
        else:raise AssertionError('Trace guard exceeded')
    row=s.output()
    row['riskScope']='North and ordinary combat traces use the same conditional time/loss inputs; they do not predict equal victory/faint chances. Threat affects real battle difficulty, not the present encounter clock or XP formula.'
    return row


def boundary_audit():
    rows=[];a0_short=0;tested=0
    for execution_sum in range(30,301):
        tiles=F(510+3*execution_sum,10)
        for hours in (72,96):
            exact=F(hours)*tiles/24;capacity=floor(exact);previous=-1
            for moves in range(capacity+1):
                a1=min(24,24*moves//capacity);a0=clamp_xp(24*F(moves)/exact)
                check(0<=a1<=24 and a1>=previous,'A1 range and M monotonic')
                check(a1-a0 in (0,1),'A1 whole-step rounding changes exact floor by at most1XP')
                previous=a1;tested+=1
            check(24*0//capacity==0 and 24*capacity//capacity==24,'A1 no-walk0/full-capacity24 endpoints')
            full_a0=clamp_xp(24*F(capacity)/exact)
            if full_a0<24:a0_short+=1
            rows.append({'executionSum':execution_sum,'totalHours':hours,'capacity':capacity,
                         'exactStepCapacity':numeric(exact),'A0AtFullWholeStepCapacity':full_a0,'A1AtFullWholeStepCapacity':24})
    check(len(rows)==542 and a0_short==459,'Entire542-boundary coverage and known459 substep floor cases')
    return {'profilesTimesDurations':542,'integerMoveCountsTested':tested,'A0FullCapacityStopsAt23Cases':a0_short,
            'A1RangeMonotonicityEndpoints':'PASS','A1MinusA0Range':[0,1],'rows':rows}


def opportunity():
    modes={}
    for mode in ('TRAIN_SELF','WORK','LEARN','REST_FRIEND','REST_HOME','EXPLORE'):
        activities=[a for a in SOURCE['activities'].values() if a['mode']==mode and a['id']!='ACT_REST_FRIEND']
        values=[]
        for a in activities:
            r=a['resource'];total=sum(g['xp'] for g in a['grants'])
            values.append({'activityId':a['id'],'totalXp':total,'grants':a['grants'],'energy':r['energyCost'],
                           'fatigue':r['fatigueDelta'],'baseGold':r['goldDeltaBase'],
                           'xpPerEnergy':round(total/r['energyCost'],6) if r['energyCost'] else None})
        modes[mode]=values
    keys={'E':'ACT_EXPLORE_WEST_PASTURE','W':'ACT_WORK_BLACKSMITH_COLD_HORSESHOE_SORT',
          'T':'ACT_TRAIN_SELF_STAMINA_BASIC','L':'ACT_LEARN_INSTRUCTOR_STAMINA_BASIC',
          'F':'ACT_REST_FRIEND_URIYA','R':'ACT_REST_HOME'}
    plan_names=('WTTF','EWTF','EWRF','TTTF','EEFF','EEFR','WWLF','ETFR','EERR','ERRR','TTTT','WTRF')
    plans=[]
    for fatigue in (0,30,60,80):
        budget=BASE.energy_budget(fatigue,SOURCE['policy'])
        for letters in plan_names:
            for explore_xp in (0,12,18,21,22,23,24):
                energy=reserve=xp=0;f=fatigue
                for letter in letters:
                    a=SOURCE['activities'][keys[letter]];r=a['resource']
                    energy+=r['energyCost'];reserve+=max(0,-r['goldDeltaBase'])
                    xp+=explore_xp if letter=='E' else sum(g['xp'] for g in a['grants'])
                    f=max(0,min(100,f+r['fatigueDelta']))
                plans.append({'requested':letters,'startingFatigue':fatigue,'budget':budget,'energyRequired':energy,
                              'budgetFeasible':energy<=budget,'exploreXpPerSlot':explore_xp,'rawXpIfFeasible':xp if energy<=budget else None,
                              'reservedGoldAtRegistration':reserve,'affordableFrom14G':reserve<=14,'affordableFrom65G':reserve<=65,
                              'endingFatigueIfFeasible':f if energy<=budget else None,'nextBudgetIfFeasible':BASE.energy_budget(f,SOURCE['policy']) if energy<=budget else None})
    finance=[]
    for value in (10,25,50,100):
        for wage in SOURCE['policy']['wages']:
            gold,_=BASE.wage(wage['baseWage'],value,1,SOURCE['policy'])
            count=(60+gold-1)//gold
            finance.append({'efficiencyStatValue':value,'npcId':BASE.uid(wage['npcId']),'year1GoldPerWork':gold,
                            'minimumWorkSlotsToFinance60GFrom0':count,'workPlusLessonRawXp':count*14+40,
                            'workPlusLessonSlots':count+1,'workPlusLessonEnergy':count*28+30,
                            'rawXpPerCombinedSlotIgnoringRest':round((count*14+40)/(count+1),6),
                            'scope':'Arithmetic financing lower bound only; actual access, four-slot plans, fatigue recovery and other expenses can require more time.'})
    return {'existingActivityComparisons':modes,'planArithmetic':plans,'lessonFinancing':finance}


def main():
    paths=[ROOT/'Assets/_UDT3/Scripts/State/ExplorationProgressState.cs',ROOT/'Assets/_UDT3/Scripts/State/ExplorationMapState.cs',
           ROOT/'Assets/_UDT3/Scripts/Runtime/ManualExplorationSession.cs',ROOT/'Assets/_UDT3/Scripts/Runtime/ExplorationSlotSession.cs',
           ROOT/'Assets/_UDT3/Scripts/Runtime/ExplorationMaterialDrops.cs',ROOT/'Assets/_UDT3/Scripts/State/ExplorationXpOutcomeState.cs',
           ROOT/'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ManualExploration.cs',ROOT/'Assets/_UDT3/Resources/CoreRewards/FirstYearV1.json',
           PRIOR/'exploration_rest_xp_audit.json',PRIOR/'models.json']
    hashes={str(p):sha(p) for p in paths}
    state_text=paths[0].read_text(encoding='utf-8-sig')
    check('Math.Floor(24 * elapsedHours / totalHours + 1e-9)' in state_text,'Current elapsed-time XP source is understood')
    check('60 + .9 * (execution - 10)' in state_text,'Current manual movement speed source is understood')
    check(SOURCE['activities']['ACT_EXPLORE_WEST_PASTURE']['resource']['energyCost']==38 and
          SOURCE['activities']['ACT_EXPLORE_WEST_PASTURE']['resource']['fatigueDelta']==12,'Approved exploration cost38/fatigue12')
    check(FULL==[{'statId':'STAT_STAMINA','xp':4},{'statId':'STAT_OBSERVATION','xp':12},{'statId':'STAT_INTUITION','xp':8}],
          'Current exploration24XP full vector')
    camp=json.loads((PRIOR/'exploration_rest_xp_audit.json').read_bytes())
    check(camp['status']=='PASS' and all(c['movedTiles']==0 and c['encounters']==0 and c['finalXp']==24 for c in camp['camping']),
          'Prior real engine stationary-camping finding')
    core_definition=json.loads((ROOT/'Assets/_UDT3/Resources/CoreRewards/FirstYearV1.json').read_bytes())
    check([core_definition[k] for k in ('baseXp','basicBonusXp','deepBonusXp')]==[18,6,12],
          'Already-applied Core18/24/30 contract remains separate')
    boundaries=boundary_audit()
    traces=[simulate(profile,hours,name) for profile in (10,25,50,100) for hours in (72,96) for name in SEQUENCES]
    for row in traces:
        x=row['xp'];check(x['A1_whole_step_walk']<=x['B1_whole_step_active'],'Including encounter time cannot reduce XP')
        if row['sequence']=='camp_only':check(x['A1_whole_step_walk']==x['B1_whole_step_active']==x['C1_unique_half_repeat']==0,'Stationary rest supplies no candidate XP')
        if row['sequence']=='one_move_then_camp':check(x['A1_whole_step_walk']==0,'One-step+camp does not farm candidate XP')
        check(all(0<=v<=24 for v in x.values()),'All candidates respect existing24 cap')
    prior=json.loads((PRIOR/'models.json').read_bytes())
    old_explore=[{k:s[k] for k in ('id','explorationXp','birthdayOffset','awardedXp','exploreCount','final')}
                 for s in prior['scenarios'] if int(s['preset'])==6]
    check(len(old_explore)==6,'Prior real engine exploration0/12/24 times birthday on/off contexts')
    for path,h in hashes.items():check(sha(Path(path))==h,'Read-only input preservation: '+path)
    result={'status':'CANDIDATE_ARITHMETIC_NOT_APPROVED_NOT_APPLIED','createdUtc':datetime.now(timezone.utc).isoformat(),
            'assertions':CHECKS,'sourceHashes':{**SOURCE['sourceHashes'],**hashes},'current':{'energy':38,'fatigue':12,'capXp':24,'fullVector':FULL,
                       'formula':'floor(24 * elapsedHours / totalHours), capped24','campFullMarginAllowed':True,
                       'movementPerDay':'(510+3*frozenExecutionStatSum)/10','encounterClockIndependentOfThreat':True},
            'alreadyAppliedCoreContract':{'base':18,'basicTotal':24,'deepTotal':30,'includedInExplorationCandidates':False,
                                         'scope':'Separate completion contract. No Core or separate fight reward is added to an exploration slot.'},
            'candidates':{'A1_whole_step_walk':{'formula':'capacity=floor(H*(510+3*S)/240); XP=min(24,floor(24*MovedTiles/capacity))',
                                               'priority':'Root review preference; still unapproved','rewardSources':'Actual successful whole walking steps only; no camp/encounter/padding XP',
                                               'repeatPolicy':'Revisited steps count, including legitimate pathfinding and return. Loot still rerolls only on new cells.'},
                          'B1_whole_step_active':{'formula':'min(24,floor(24*(MovedTiles+actualEncounterHours/tileHours)/capacity))',
                                                 'rewardSources':'Actual walking + encounter battle/escape time; camp and padding0. Still within one exploration cap; no separate combat reward.'},
                          'C1_unique_half_repeat':{'formula':'min(24,floor(24*(novelOutdoorSteps+0.5*revisitedOutdoorSteps)/capacity))',
                                                  'rewardSources':'New outdoor walking full weight; repeated outdoor walking half; camp/encounter0',
                                                  'tradeoff':'Cuts loops but also ordinary return/pathfinding. Extra hidden accounting/UI explanation needed.'}},
            'diagnostics':['A0 exact walking-hours floor can leave full whole-step-capacity travel at23XP due terminal substep residue.',
                           'B0 is exact active-hours floor before the same capacity normalization.',
                           'Naive elapsed−campCount×6 mistakenly includes terminal partial camp/move padding and is a rejected implementation.'],
            'boundaryVerification':boundaries,'conditionalTraces':traces,'opportunityCost':opportunity(),
            'priorEngineExplorationOutcomeModels':{'createdUtc':prior['createdUtc'],'sourceScope':prior['scope'],
                                                  'coreXpContractExecutedInTheseModels':False,'rows':old_explore},
            'limits':['All candidate amounts and policies remain unapproved; no production data, code, manuscript, build, Unity or Owner save changes.',
                      'Conditional traces follow source timing/clamps and declared commands. They do not replay exact grid geometry or natural RNG/battle success.',
                      'Profiles10/25/50/100 set all nine stat values equal only as arithmetic sensitivity; they are not modified player saves.',
                      'The all-nine100 trace displays raw reward arithmetic only; actual current_v17 growth discards those grants because every stat is capped.',
                      'The A1 manual speed formula applies to schema4. Historical automatic exploration uses another frozen speed and must not be silently reinterpreted if this candidate is later implemented.',
                      'North/ordinary equal conditional traces do not imply equal real safety. Threat changes actual combat losses/faint risk; no actual win-rate model is claimed.',
                      'Town-loop trace is domain-only and not a normal host route: the current host intercepts the village boundary and confirms return.',
                      'Materials have quest/gameplay value but no approved sell-price model; expected pickups are not gold rewards or guaranteed quest completion.',
                      'Prior annual exploration0/12/24 models were executed before the new Core XP contract; they are not candidate replays or a combined current-Core annual forecast.',
                      'Full-capacity24 is a mathematical endpoint, not a promise that a profile can spend the whole outing walking without camps/encounters.',
                      'One activity/per-energy comparisons do not establish global dominance: fatigue tiers, four slots, cash, access and XP destinations matter.'],
            'productionChanged':False,'unityExecuted':False,'ownerSaveRead':False}
    REVIEW.mkdir(parents=True,exist_ok=True)
    (REVIEW/'independent_comparison.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    lines=['탐방 XP 후보 독립 계산 — 미승인 / 생산 미적용','',
           '현행: 비용38 / 피로+12 / 최고24XP(체력4·관찰12·예측8). 전체 경과시간만 집계하여 제자리 휴식만으로24XP가 되는 기존 엔진 재현 결과가 있습니다.',
           'A1 우선 비교: 이동가능 온칸수 capacity=floor(H*(510+3*실행3능력합)/240), XP=floor(24*실제이동칸/capacity), 최고24.',
           '휴식·전투1시간·도주0.25시간·마지막 자투리 패딩은 성장 기여0. 실제 재방문 이동은 인정합니다.',
           'B1: 같은 capacity에서 실제 이동+조우시간을 인정합니다. C1: 신규칸1배·재방문0.5배로 이동을 인정합니다.','',
           f"정수경계 {boundaries['profilesTimesDurations']}개 / 이동횟수 {boundaries['integerMoveCountsTested']}개를 검산했습니다.",
           f"단순 정확시간 floor(A0)는 온칸을 전부 걸어도 {boundaries['A0FullCapacityStopsAt23Cases']}/542 경계에서23XP에 멈춥니다. A1은 모두24이며 같은 이동량의 A0 차이는0~1XP입니다.",'',
           '아래는 조건부 행동 산술입니다. 맵 좌표 경로·RNG·승률을 실제 재생한 결과가 아닙니다.',
           '능력 | 시간 | 행동 | 이동/휴식/조우/패딩h | 현행 / A0 / A1 / B1 / C1']
    key_sequences=('camp_only','one_move_then_camp','continuous_novel_no_encounter','two_cell_loop_escape_each24h',
                   'half_novel_backtrack_escape_each24h','north_path_combat_each24h','rest_after_each10_moves')
    for row in traces:
        if row['profileAllNineStats'] not in (10,25,50) or row['sequence'] not in key_sequences:continue
        x=row['xp'];lines.append(f"{row['profileAllNineStats']} | {row['totalHours']} | {row['sequence']} | "+
              '/'.join(f"{row[k]:.2f}" for k in ('walkHours','campHours','encounterHours','terminalPaddingHours'))+' | '+
              '/'.join(str(x[k]) for k in ('current_elapsed','A0_exact_walk_diagnostic','A1_whole_step_walk','B1_whole_step_active','C1_unique_half_repeat')))
    lines += ['', '기회비용(기본 보상만): 개인수련16XP/22기력/피로5, 일14XP/28기력/피로6~10+임금, 수업40XP/30기력/60G, 친구12XP/12기력/5G/피로-15.',
              '탐방 최고24XP/38기력=0.632XP/기력은 수련0.727보다 낮지만 한 슬롯 총량24는 수련16보다 높습니다. 단일 지표로 압도/열세를 단정하면 안 됩니다.',
              '건강100 예산의 E-W-T-F는 정확100기력, W-T-T-F는84기력입니다. 탐방의 추가8XP(최고24일 때)는 추가16기력·추가7피로와 재료 보상을 교환합니다.',
              '피곤80 예산에서는 E-W-T-F가 불가이고 E-W-R-F(78기력)가 가능합니다. E-E-F-F(100기력/친구 비용10G)는 건강일 때만 가능하므로 순수 슬롯 XP만 보면 수련보다 높아질 수 있습니다.',
              '왕복 야외 이동은 조우 위험을 계속 부담하고, 같은 칸 재방문에는 재료를 재추첨하지 않습니다. 현재 호스트는 마을 경계를 확인해 귀환시키므로 domain-only 마을 이동 실험과 구별해야 합니다.',
              '위험 지역은 같은 시간이면 같은 이동XP를 주되 실제 전투 난이도/기절/획득물을 통해 기회비용이 다릅니다. 이 계산은 전투 승률이나 재료의 골드 가치를 추정하지 않습니다.',
              '나머지 수동 행동/4단계 능력/72·96시간/벡터·계획·수업자금 비교는 JSON 참조.']
    (REVIEW/'independent_comparison.txt').write_text('\n'.join(lines)+'\n',encoding='utf-8')
    print(json.dumps({'status':result['status'],'assertions':CHECKS,'conditionalTraces':len(traces),'boundaryCases':542,
                      'moveCounts':boundaries['integerMoveCountsTested'],'A0SubstepShortfallCases':boundaries['A0FullCapacityStopsAt23Cases'],
                      'output':str(REVIEW/'independent_comparison.json')},ensure_ascii=True))


if __name__=='__main__':main()
