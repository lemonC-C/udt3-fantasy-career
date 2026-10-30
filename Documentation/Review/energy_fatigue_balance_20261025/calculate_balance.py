from pathlib import Path
from itertools import product
import re,json,hashlib
PROJECT=Path('D:/unity/project/UDT3/UDT3')
OUT=Path(__file__).resolve().parent
asset=PROJECT/'Assets/_UDT3/Data/System/LifeResources_Prototype.asset'
original=asset.read_bytes();text=original.decode('utf-8-sig')
part=text.split('  modes:',1)[1].split('  wages:',1)[0]
modes={}
for block in part.split('  - modeId:')[1:]:
 name=re.search(r'value: (\w+)',block).group(1)
 modes[name]={'energy':int(re.search(r'energyCost: (-?\d+)',block).group(1)),'fatigue':int(re.search(r'fatigueDelta: (-?\d+)',block).group(1))}
thresholds=[int(x) for x in re.search(r'fatigueThresholds: \[([^]]+)\]',text).group(1).split(',')]
base=int(re.search(r'  baseEnergyBudget: (\d+)',text).group(1));penalty=int(re.search(r'  energyPenaltyPerStep: (\d+)',text).group(1));cap=int(re.search(r'  maximumEnergyPenalty: (\d+)',text).group(1))
A={'T':(modes['TRAIN_SELF']['energy'],modes['TRAIN_SELF']['fatigue']),'W':(modes['WORK']['energy'],6),'B':(modes['WORK']['energy'],8),'L':(modes['LEARN']['energy'],modes['LEARN']['fatigue']),'V':(modes['VISIT']['energy'],modes['VISIT']['fatigue']),'R':(modes['REST_HOME']['energy'],modes['REST_HOME']['fatigue']),'E':(modes['EXPLORE']['energy'],modes['EXPLORE']['fatigue'])}
def budget(f):return base-min(cap,penalty*sum(f>=x for x in thresholds))
def run(f,seq,recovery=50):
 cost=sum(A[x][0] for x in seq)
 if cost>budget(f):return {'allowed':False,'cost':cost,'budget':budget(f)}
 initial=f
 for x in seq:f=max(0,min(100,f+(-recovery if x=='R' else A[x][1])))
 return dict(allowed=True,start=initial,cost=cost,budget=budget(initial),end=f,next_budget=budget(f))
plans={k:{str(f):run(f,k) for f in [0,29,30,59,60,79,80,100]} for k in ['TTTT','WWWW','BBBB','LLLL','WWWV','WLTV','WWTV','WWTR','TTTR','VVVV','EETR']}
combinations=sorted({tuple(sorted(x)) for x in product('TWLVR',repeat=4)})
feasible={b:sum(sum(A[x][0] for x in seq)<=b for seq in combinations) for b in [100,90,80,70]}
longrun={}
for recovery in [50,40,35,30]:
 f=0;trace=[]
 for half in range(1,121):
  seq='WWTR' if f>=30 else 'WWTV'
  row=run(f,seq,recovery);assert row['allowed'];f=row['end'];trace.append(dict(half=half,plan=seq,**row))
 longrun[recovery]={'trace':trace,'rests_4':sum(t['plan']=='WWTR' for t in trace[:4]),'rests_24':sum(t['plan']=='WWTR' for t in trace[:24]),'rests_120':sum(t['plan']=='WWTR' for t in trace)}
assert [budget(f) for f in [0,29,30,59,60,79,80,100]]==[100,100,90,90,80,80,70,70]
assert run(0,'BBBB')['end']==32 and not run(30,'WWWW')['allowed']
assert run(0,'RBBB')['end']==24 and run(0,'BBBR')['end']==0
assert asset.read_bytes()==original
result={'model':'Read-only numerical model, not an in-game playtest. Ignores Gold, unlocks, NPC repetition limits, seasonal events and rewards. W uses representative fatigue +6; B uses blacksmith +8. Rest is last when selected.','source_sha256':hashlib.sha256(original).hexdigest(),'source_modes':modes,'boundary_budgets':{f:budget(f) for f in [0,29,30,59,60,79,80,100]},'plans':plans,'rest_order':{'first':run(0,'RBBB'),'last':run(0,'BBBR')},'feasible_abstract_multisets':feasible,'longrun':longrun}
(OUT/'calculations.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:{'rests_4':v['rests_4'],'rests_24':v['rests_24'],'rests_120':v['rests_120']} for k,v in longrun.items()},indent=2))
