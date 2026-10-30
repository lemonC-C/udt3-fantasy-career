from pathlib import Path
import sys,time,json
sys.path.insert(0,str(Path(__file__).parent));from route_client import *
from advance_dialogue_limited import plan_step
route=sys.argv[1];prefix=sys.argv[2];until=time.monotonic()+300;count=0;last=None
s=status(route)
if s['hostScreen']=='Calendar':
 send(route,'click',target='계획 실행')
 while time.monotonic()<until:
  s=status(route)
  if s['hostScreen']=='Results':break
  time.sleep(.2)
else:assert s['hostScreen']=='Results',s['hostScreen']
while time.monotonic()<until:
 s=status(route);step=plan_step(s,'visit',1100,620,True)
 if step['reason']!=last:print(step,flush=True);last=step['reason']
 if step['kind']=='stop':
  if 'Affinity/quest notice boundary' in step['reason']:
   send(route,'status');time.sleep(1);continue
  if 'Final result boundary' in step['reason']:
   send(route,'screenshot',file=prefix+'_all4_complete.png');print('FINAL stable snapshot saved',flush=True)
  break
 if step['kind']=='wait':time.sleep(.2);continue
 try:
  if step['kind']=='click':send(route,'click',target=step['target'])
  else:send(route,'mouse-click',x=1100,y=620,holdSeconds=step['holdSeconds'])
 except RuntimeError as e:
  if 'being used by another process' in str(e):print('KNOWN IPC file collision; inspect fresh status, no blind repeat',flush=True);time.sleep(.5);continue
  raise
 count+=1;time.sleep(.15)
else:print('BOUND TIMEOUT',flush=True)
