from pathlib import Path
import sys,time,json,subprocess
sys.path.insert(0,str(Path(__file__).parent));from route_client import *
from advance_dialogue_limited import plan_step
route='visit';plans=['VCSR','WLCR','WWCR','VWSR','WWCR','IWAR']
# Starts at the actual resumed final result of half1. No state/clock/resource injection.
for half in range(1,6):
 until=time.monotonic()+300
 while time.monotonic()<until:
  s=status(route)
  if s['saveBlocked'] or s['errors']:raise RuntimeError('Live error: '+str(s['errors']))
  bs=[b for b in s['buttons'] if b['visible']and b['interactable']]
  if not s['hostTransitioning'] and any(b['text']=='계속하기' for b in bs):break
  time.sleep(.2)
 else:raise RuntimeError('Final result not ready')
 send(route,'screenshot',file='A'+str(half)+'_stable_result.png')
 send(route,'click',target='계속하기');time.sleep(2)
 if half==5:print('STOP: entered C01 boundary',flush=True);break
 until=time.monotonic()+20
 while time.monotonic()<until:
  s=status(route)
  if not s['hostTransitioning'] and s['hostScreen'] in ['Home','Calendar']:break
  time.sleep(.2)
 if s['disk']['halfMonth']!=half+1:raise RuntimeError('Calendar did not advance once')
 subprocess.run([sys.executable,str(Path(__file__).parent/'fill_plan.py'),route,plans[half+1],'A'+str(half+1)],check=True)
 send(route,'click',target='계획 실행');time.sleep(1)
 deadline=time.monotonic()+300
 while time.monotonic()<deadline:
  s=status(route);step=plan_step(s,'visit',1100,620,True)
  if step['kind']=='wait':time.sleep(.25);continue
  if step['kind']=='stop':
   why=step['reason']
   if 'Affinity/quest notice' in why:time.sleep(.5);continue
   if 'Final result boundary' in why:break
   if 'Choice/shop/other' in why:
    bs=[b for b in s['buttons'] if b['visible']and b['interactable'] and b['text'].strip() not in ['메뉴','다음','계속하기','']]
    if not bs or any(len(b['text'])<8 for b in bs):raise RuntimeError('Unreviewed shop/other boundary: '+why)
    b=min(bs,key=lambda b:b['screenRect']['y']);print('TEST CHOICE',b['text'],flush=True);send(route,'screenshot',file='A'+str(half+1)+'_choice.png');send(route,'click',target=b['path']);continue
   raise RuntimeError(why)
  if step['kind']=='click':send(route,'click',target=step['target'])
  else:send(route,'mouse-click',x=1100,y=620,holdSeconds=step['holdSeconds'])
  time.sleep(.15)
 else:raise RuntimeError('Half activity input limit')
 print('HALF COMPLETE',half+1,flush=True)
