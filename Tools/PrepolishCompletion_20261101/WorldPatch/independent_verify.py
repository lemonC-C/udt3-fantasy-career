"""Independent integer/seed/calendar/counter arithmetic. No Unity, saves or production writes."""
from pathlib import Path
import hashlib,json,re,struct,xml.etree.ElementTree as ET
import yaml
HERE=Path(__file__).resolve().parent
PROJECT=HERE.parents[2]
REVIEW=PROJECT.parent/'Review/prepolish_completion_20261101/world-events'
count=0
def need(ok,msg):
 global count
 count+=1
 if not ok:raise AssertionError(msg)
def offset(y,m,h):return (y-1)*24+((m-3)%12)*2+h-1
def date(x):return x//24+1,(x//2+2)%12+1,x%2+1
def draw(seed,prefix):return int.from_bytes(hashlib.sha256(prefix.encode()).digest()[:4],'little')
def content_draw(key,limit):return int.from_bytes(hashlib.sha256(key.encode()).digest()[:4],'big')%limit
raw=(PROJECT/'Assets/_UDT3/Data/System/LifeCoreSchedule_Full18.asset').read_text(encoding='utf-8-sig')
doc=yaml.safe_load('\n'.join(l for l in raw.splitlines() if not l.startswith(('%','---'))))['MonoBehaviour']
entries=doc['entries'];need(len(entries)==18,'Actual Core18 resource')
def core_dates(seed,bm,bh):
 result={};occupied=set()
 for n,e in enumerate(entries,1):
  if not e['candidateDates']:
   x=offset(e['year'],e['month'],e['half']);result[f'EV_CORE_C{n:02}']=x;occupied.add(x)
 for n,e in enumerate(entries,1):
  if not e['candidateDates']:continue
  candidates=[]
  for c in e['candidateDates']:
   x=offset(c['year'],c['month'],c['half'])
   if x in occupied:continue
   w=c['weight']-(60 if(c['month'],c['half'])==(bm,bh) else 0)
   for j,previous in enumerate(entries,1):
    if previous['year']==c['year']-1 and previous['repeatGroupId']==e['repeatGroupId']:
     prior=result.get(f'EV_CORE_C{j:02}')
     if prior is not None and date(prior)[1]==c['month']:w-=30;break
   candidates.append((x,max(0,w)))
  total=sum(w for _,w in candidates);need(total>0,'Core candidates')
  selection=draw(seed,f"CorePlacement1|{seed}|{e['windowId']['value']}")%total
  for x,w in candidates:
   if selection<w:result[f'EV_CORE_C{n:02}']=x;occupied.add(x);break
   selection-=w
 return result
def world_rules(bound):
 result=[]
 def add(i,kind,order,lo,hi,after,repeat):
  windows=list(range(max(lo,bound),min(hi,117)+1))
  if windows:result.append((kind,order,i,windows,after,repeat))
 for y in range(2,6):
  a=f'EV_WORLD_RETURN_Y{y}_A'
  add(a,5,y*2,offset(y,9 if y==5 else 6,1),offset(y,1 if y==5 else 8,2),[f'EV_CORE_C{18 if y==5 else (y-1)*4+1:02}'],'RETURN_A')
  if y<5:add(f'EV_WORLD_RETURN_Y{y}_B',5,y*2+1,offset(y,9,1),offset(y,1,2),[a],'RETURN_B')
 for y in range(3,6):
  for n in range(2 if y==5 else 3):
   start=(y-1)*24
   add(f'EV_WORLD_COMBAT_Y{y}_{chr(65+n)}',6,y*3+n,start+(n*11 if y==5 else n*8),start+((10 if n==0 else 21)if y==5 else n*8+7),[f'EV_CORE_C{(y-1)*4:02}'],f'COMBAT_{n}')
 return sorted(result)
def world_dates(seed,bm,bh,cores,bound):
 festival={offset(y,4,2)for y in range(1,6)};occupied=set(cores.values());known=dict(cores)
 density={(date(x)[0],date(x)[1])for x in occupied|festival};placed=[];unplaced=[]
 for kind,order,i,windows,after,repeat in world_rules(bound):
  if any(p not in known for p in after):unplaced.append(i);continue
  minimum=max((known[p]for p in after),default=-1)
  choices=[]
  for x in windows:
   if x<=minimum or x in occupied or x in festival or x>=118:continue
   y,m,h=date(x)
   prev=any(k==kind and r==repeat and date(px)[0]==y-1 and date(px)[1]==m for k,r,_,px in placed)
   w=max(0,100-(60 if(m,h)==(bm,bh)else 0)-(30 if prev else 0)-(40 if(y,m)in density else 0))
   choices.append((x,w))
  total=sum(w for _,w in choices)
  if not total:unplaced.append(i);continue
  selected=draw(seed,f'WorldCalendar1|{seed}|{i}')%total
  for x,w in choices:
   if selected<w:
    placed.append((kind,repeat,i,x));occupied.add(x);known[i]=x;density.add((date(x)[0],date(x)[1]));break
   selected-=w
 result=[(7,'FESTIVAL',f'EV_WORLD_FESTIVAL_Y{x//24+1}',x)for x in festival if x>=bound and x not in cores.values()]+placed
 return result,unplaced
calendar_cases=0;minimum_count=999;maximum_count=0
for seed in range(128):
 for month in range(1,13):
  for half in(1,2):
   cores=core_dates(seed,month,half);need(len(set(cores.values()))==18,'Core collision')
   placements,missing=world_dates(seed,month,half,cores,0);calendar_cases+=1
   need(not missing and len(placements)==20,'Fresh20 '+str((seed,month,half,missing)))
   need(len({x for *_,x in placements})==20,'World collision')
   need(all(x<118 and x not in cores.values()for *_,x in placements),'Reserved/Core changed')
   for bound in(1,24,49,73,96,118,120):
    future,_=world_dates(seed,month,half,cores,bound)
    need(all(bound<=x<118 for *_,x in future),'Retroactive migration')
   minimum_count=min(minimum_count,len(placements));maximum_count=max(maximum_count,len(placements))

# Source tables independently extracted from the known Notion snapshot, not generated code.
source=(PROJECT.parent/'Review/prepolish_completion_20261101/workflow-sources/3ff5072731a7819c82c2f1e8e651e32e.txt').read_text(encoding='utf8')
section=source[source.index('### 3-1.'):source.index('### 3-2.')]
table=ET.fromstring(re.search(r'<table\b.*?</table>',section,re.S).group())
source_numbers=[]
for row in list(table)[1:]:
 cells=[''.join(c.itertext()).strip()for c in row]
 source_numbers.append([int(x)for s in cells[2:]for x in s.split('·')])
profiles=(HERE/'Assets/_UDT3/Scripts/Runtime/WorldActorProfiles.cs').read_text(encoding='utf8')
body=profiles[profiles.index('static readonly int[][] Base='):profiles.index('static readonly int[][] Growth=')]
implemented=[[int(x)for x in s.split(',')]for s in re.findall(r'new\[\]\{([\d,]+)\}',body)]
need(source_numbers==implemented,'NPC13 first-festival source mismatch')

# Record/score identities with abilities10..100 and independent repeated deterministic draws.
counter_cases=0
for value in(10,20,35,50,75,100):
 for seed in range(40):
  key=f'independent|{seed}|{value}'
  interval=max(1,6-value//20);max_attempts=min(32//interval,value*3//5)
  valid=sum(content_draw(key+f'|hit|{t}',10000)<min(9200,2000+value*56)for t in range(interval,(max_attempts+1)*interval,interval))
  need(0<=valid<=max_attempts,'Wood visible count/rank')
  interval=max(2,6-value//25);attempts=32//interval
  fish=sum(content_draw(key+f'|bait|{t}',10000)<min(9100,2500+value*65)and content_draw(key+f'|place|{t}',10000)<min(9500,2000+value*75)for t in range(interval,33,interval))
  need(0<=fish<=attempts,'Fishing visible count/rank')
  counters=[sum(content_draw(key+f'|{name}|{t}',100)<value for t in range(1,33))for name in('heart','join','surprise')]
  audience=sum(counters)*100*60//96;judges=(value*3)*40*32//96
  score=audience+judges;need(0<=score<=10000,'Music normalized score')
  need((96*100*60//96,300*40*32//96)==(6000,4000),'Music actual60/40')
  counter_cases+=1
doc=json.loads((HERE/'Assets/_UDT3/Resources/World/DelegatedV1.json').read_text(encoding='utf8'))
need(len(doc['scenes'])==20 and len({x['id']for x in doc['scenes']})==20,'World script count')
for scene in doc['scenes']:
 need(all(l['text'] and '\\n'not in l['text']for l in scene['lines']),'Manuscript line breaks')
for p in(HERE/'Assets/_UDT3/Resources/MemoryCards').glob('World_*.json'):
 card=json.loads(p.read_text(encoding='utf8'));need(card['id'].startswith('MEM_WORLD_')and len(card['routes'])==1,'Memory family')
 need(sum(card['routes'][0][x]for x in('execution','insight','connection'))==5,'Memory sum5')
old=(PROJECT/'Assets/_UDT3/Resources/Growth/ProgressionCurriculumV17.json').read_bytes()
need(hashlib.sha256(old).hexdigest()=='7fc4a840d00bce1dfde63af8965b830dd572f4ffaf4fc4c9b2bbfec2d328840d','Original42-row curriculum changed')
REVIEW.mkdir(parents=True,exist_ok=True)
report=dict(status='PASS',checks=count,calendarCases=calendar_cases,worldEventsPerFreshRun=[minimum_count,maximum_count],counterCases=counter_cases,
 ownerSaveAccess=False,unityExecuted=False,scope='Independent arithmetic over actual Core18 asset/Notion NPC tables. Does not execute C# service or prove UI/play balance.')
(REVIEW/'independent-arithmetic.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf8')
print(json.dumps(report,ensure_ascii=False))
