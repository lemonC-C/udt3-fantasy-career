from pathlib import Path
import sys,time,json
sys.path.insert(0,str(Path(__file__).parent));from route_client import *
route=sys.argv[1]; codes=sys.argv[2];prefix=sys.argv[3]
def ready():
 deadline=time.monotonic()+20
 while time.monotonic()<deadline:
  s=status(route)
  if not s['pendingCommand'] and not s['hostTransitioning']:return s
  time.sleep(.15)
 raise RuntimeError('Existing transition did not settle')
def clickcontains(text):
 deadline=time.monotonic()+20
 while time.monotonic()<deadline:
  s=ready();bs=[b for b in s['buttons'] if b['visible'] and b['interactable'] and text in b['text']]
  if len(bs)==1:
   send(route,'click',target=bs[0]['path']);time.sleep(.4);return ready()
  if len(bs)>1:raise RuntimeError('Ambiguous actual UI button '+text)
  time.sleep(.2)
 raise RuntimeError('Actual UI button did not become ready '+text)
s=ready()
if s['hostScreen']=='Home':s=clickcontains('스케줄')
assert s['hostScreen']=='Calendar',s['hostScreen']
for idx,code in enumerate(codes):
 if code=='-':continue
 s=ready();buttons=[b for b in s['buttons'] if b['visible'] and b['interactable'] and abs(b['screenRect']['width']-273.097)<3 and abs(b['screenRect']['y']-(192.19+idx*66.2857))<3]
 until=time.monotonic()+15
 while len(buttons)==0 and time.monotonic()<until:
  time.sleep(.25);s=ready();buttons=[b for b in s['buttons'] if b['visible'] and b['interactable'] and abs(b['screenRect']['width']-273.097)<3 and abs(b['screenRect']['y']-(192.19+idx*66.2857))<3]
 if len(buttons)!=1:raise RuntimeError('Exactly one active actual calendar slot required: '+str(idx)+' '+str(len(buttons)))
 send(route,'click',target=buttons[0]['path']);time.sleep(.4);ready()
 if code=='R':clickcontains('혼자 쉬기')
 elif code in 'CSAWL':
  mode='개인수련' if code in 'CSA' else '일하기' if code=='W' else '배우기';clickcontains(mode)
  title={'C':'매듭·손기술 연습','S':'맨몸 기초 단련','A':'발놀림·균형 연습','W':'문서 분류·필사 보조','L':'기초 체력훈련 배우기'}[code];clickcontains(title)
 elif code in 'VI':
  clickcontains('방문');target='VisitMapHotspot_ACT_VISIT_'+('SCRIBE' if code=='V' else 'INNKEEPER')+'/Button/0'
  send(route,'click',target=target);time.sleep(.6);send(route,'click',target=target);time.sleep(.5);ready()
 else:raise ValueError('Unsupported UI selection')
 print('SLOT',idx,code,status(route)['hostScreen'],flush=True)
send(route,'screenshot',file=prefix+'_plan_'+codes+'.png')
print('PLAN COMPLETE; execution deliberately not invoked',flush=True)
