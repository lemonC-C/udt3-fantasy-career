from pathlib import Path
import sys,time
sys.path.insert(0,str(Path(__file__).parent));from route_client import *
route='train';until=time.monotonic()+300;mapClicks=0
while time.monotonic()<until:
 s=status(route)
 if s['flowScreen']!='Life' or s['pendingCommand'] or s['hostTransitioning']:time.sleep(.25);continue
 if s['saveBlocked'] or s['errors']:raise RuntimeError(str(s['errors']))
 bs=[b for b in s['buttons']if b['visible']and b['interactable']]
 if not s['chiefOnboardingPending'] and s['chiefFirstGuidePending']:print('SELF GUIDE READY',flush=True);break
 if s['hostScreen']=='Home':
  v=[b for b in bs if b['text'].strip()=='방문']
  if v:send(route,'click',target=v[0]['path']);time.sleep(1)
  else:time.sleep(.3)
  continue
 spot=[b for b in bs if 'VisitMapHotspot_ACT_VISIT_CHIEF/'in b['path']]
 if spot:
  send(route,'click',target=spot[0]['path']);time.sleep(.7);mapClicks+=1;continue
 if s['chiefNode']=='FIRST':
  if any(b['text']=='저도 다섯 해 뒤에는 원정대에 가고 싶어요.'for b in bs):send(route,'click',target='저도 다섯 해 뒤에는 원정대에 가고 싶어요.');print('FIRST CHOICE',flush=True)
  else:time.sleep(.25)
  continue
 if s['chiefNode'].startswith('SECOND'):
  if any(b['text']=='우선 혼자 할 수 있는 것부터 준비해보고 싶어요.'for b in bs):send(route,'screenshot',file='B_chief_self_choice.png');send(route,'click',target='우선 혼자 할 수 있는 것부터 준비해보고 싶어요.');print('SELF CHOICE',flush=True)
  else:time.sleep(.25)
  continue
 if s['dialogueInteractionReady']:
  send(route,'mouse-click',x=1100,y=620,holdSeconds=.14 if s['dialogueTextComplete']else 1.0)
 else:time.sleep(.25)
else:raise RuntimeError('Chief bounded timeout')
