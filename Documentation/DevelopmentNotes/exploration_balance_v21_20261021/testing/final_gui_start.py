from pathlib import Path
import sys,time,datetime
sys.path.insert(0,str(Path(__file__).parent));from explore_client import *
start=json.loads((OUT/'validation/novice_final_execution_start.json').read_text(encoding='utf-8-sig'))['startUtc'];start=datetime.datetime.fromisoformat(start.replace('Z','+00:00'));end=time.monotonic()+80
while time.monotonic()<end:
 s=status('novice');u=datetime.datetime.fromisoformat(s['utc'].replace('Z','+00:00'))
 if u>start and not s['compiling']:break
 time.sleep(.2)
else:raise RuntimeError('Final owned GUI status not ready')
print('freshstatus',s['stage'],s['playing'],s['frame'],flush=True)
if not s['playing']:
 send('novice','start');print('Requested actual Editor Play start in edit mode',flush=True)
end=time.monotonic()+45
while time.monotonic()<end:
 s=status('novice')
 if s['playing'] and s['flowScreen']=='Title' and any(b['visible'] and b['interactable'] and b['text']=='이어하기' for b in s['buttons']):break
 time.sleep(.2)
else:raise RuntimeError('Final owned GUI actual title unavailable')
send('novice','focus-owned');print('Owned focus succeeded',flush=True)
