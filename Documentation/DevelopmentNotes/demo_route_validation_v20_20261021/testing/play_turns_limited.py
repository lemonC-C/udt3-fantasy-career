from pathlib import Path
import sys,time,json
sys.path.insert(0,str(Path(__file__).parent));from route_client import *
route=sys.argv[1];first=int(sys.argv[2]);axes=[int(x) for x in sys.argv[3].split(',')];prefix=sys.argv[4]
def active_axis(s):return [b for b in s['buttons'] if b['visible'] and b['interactable'] and b['name'] in ['Button/Button/1','Button/Button/2','Button/Button/3']]
for turn,axis in enumerate(axes,first):
 until=time.monotonic()+30
 while time.monotonic()<until:
  s=status(route)
  if len(active_axis(s))==3 and not s['pendingCommand']:break
  time.sleep(.2)
 else:raise RuntimeError('Next active actual combat menus not ready for turn '+str(turn))
 send(route,'click',target='Button/Button/'+str(axis+1));time.sleep(.2);send(route,'click',target='결정');time.sleep(.7)
 send(route,'screenshot',file=prefix+'_turn'+str(turn)+'_reaction.png')
 print('Actual axis+confirm',turn,axis,flush=True)
 if turn < first+len(axes)-1:
  until=time.monotonic()+30
  while time.monotonic()<until:
   s=status(route)
   if len(active_axis(s))==3 and not s['pendingCommand']:break
   time.sleep(.2)
  else:raise RuntimeError('Next menu did not return')
  send(route,'screenshot',file=prefix+'_turn'+str(turn)+'_settled.png')
 else:
  time.sleep(3);send(route,'screenshot',file=prefix+'_last_requested_turn_settled.png')
