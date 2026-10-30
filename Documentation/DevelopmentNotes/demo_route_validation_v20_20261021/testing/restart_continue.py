from pathlib import Path
import sys,time,json
sys.path.insert(0,str(Path(__file__).parent));from route_client import *
route=sys.argv[1];prefix=sys.argv[2];choice=sys.argv[3] if len(sys.argv)>3 else '0'
if '--already-restarted' not in sys.argv:
 try:send(route,'restart')
 except RuntimeError as ex:
  if 'Input or frame wait timed out' not in str(ex):raise
  print('Known harness fixed-viewport await timed out; inspect real Boot/Title and refocus owned viewport',flush=True)
send(route,'focus-owned');until=time.monotonic()+40
while time.monotonic()<until:
 s=status(route)
 if s['flowScreen']=='Title' and any(b['visible'] and b['interactable'] and b['text']=='이어하기' for b in s['buttons']):break
 time.sleep(.2)
else:raise RuntimeError('Normal Title continue not ready')
send(route,'click',target='이어하기');until=time.monotonic()+15
while time.monotonic()<until:
 s=status(route)
 if any(b['name']=='Slot '+choice and b['visible'] and b['interactable'] for b in s['buttons']):break
 time.sleep(.2)
else:raise RuntimeError('Actual requested QA continue slot unavailable')
send(route,'screenshot',file=prefix+'_continue_menu.png');send(route,'click',target='Slot '+choice)
until=time.monotonic()+25
while time.monotonic()<until:
 s=status(route)
 if s['flowScreen']=='Life' and s['memory']['available']:break
 time.sleep(.2)
else:raise RuntimeError('Actual restored life not ready')
time.sleep(4);s=send(route,'screenshot',file=prefix+'_restored.png')
print('RESTORED',s['memory']['runId'],'gold',s['memory']['gold'],'guide',s['guideMode'],'locks',s['slot0Locked'],s['slot1Locked'],'screen',s['hostScreen'],flush=True)
