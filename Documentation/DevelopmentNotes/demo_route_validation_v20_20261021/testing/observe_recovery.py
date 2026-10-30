from pathlib import Path
import sys,time,json
sys.path.insert(0,str(Path(__file__).parent));from route_client import *
s=send('visit','mouse-click',x=640,y=360,holdSeconds=.14)
obs=[];start=time.monotonic();done=set()
while time.monotonic()-start<8:
 s=status('visit');obs.append({'utc':s['utc'],'texts':[t['text'] for t in s['texts'] if t['visible']],'disk':s['disk']})
 for second in [0,1,3,6]:
  if time.monotonic()-start>=second and second not in done:
   send('visit','screenshot',file='154_A_after_Marda_'+str(second)+'sec.png');done.add(second)
 time.sleep(.1)
(OUT/'validation'/'A_Marda_recovery_live_observation.json').write_text(json.dumps(obs,ensure_ascii=False,indent=2),encoding='utf-8')
print('texts',list(dict.fromkeys(t for o in obs for t in o['texts'])),flush=True)
