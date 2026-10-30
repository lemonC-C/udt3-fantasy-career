import sys,time,json
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from route_client import *
route=sys.argv[1] if len(sys.argv)>1 else 'visit'
last=None;until=time.monotonic()+240;count=0
while time.monotonic()<until:
 s=status(route)
 if s['flowScreen']!='Prologue':print('STOP',s['flowScreen'],s['hostScreen']);break
 key=(s['prologuePage'],s['prologueReading'])
 if key!=last:print('PAGE',key,'complete',s['prologueComplete'],flush=True);last=key
 if s['prologueTransitioning']:time.sleep(.3);continue
 buttons=[b for b in s['buttons'] if b['visible'] and b['interactable']]
 if buttons:
  print('BUTTONS',[(b['name'],b['text']) for b in buttons],flush=True)
  b=next((b for b in buttons if b['text']=='생활 시작'),None)
  if b:send(route,'click',target=b['path']);time.sleep(2);continue
 if not s['applicationFocused'] or not s['ownsForeground']:send(route,'focus-owned');time.sleep(.2);continue
 try:send(route,'mouse-click',x=1100,y=620,holdSeconds=.14 if s['prologueComplete'] else 1.0);count+=1
 except RuntimeError as e:
  if 'being used by another process' in str(e):print('TOOL FILE COLLISION',str(e),flush=True);time.sleep(.4);continue
  raise
 time.sleep(.15)
else:print('TIMEOUT')
(OUT/'validation'/('prologue_'+route+'_summary.json')).write_text(json.dumps(dict(inputCount=count,lastStatus=status(route),scope='Actual pointer/long-press through all authored pages. No BeginLife API or state mutation.'),ensure_ascii=False,indent=2),encoding='utf-8')
