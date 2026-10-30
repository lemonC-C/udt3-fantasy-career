from pathlib import Path
import sys,time
sys.path.insert(0,str(Path(__file__).parent));from explore_client import *
end=time.monotonic()+75
while time.monotonic()<end:
 s=status('novice')
 if s['playing'] and s['flowScreen']=='Title' and any(b['visible'] and b['interactable'] and b['text']=='이어하기' for b in s['buttons']):break
 time.sleep(.25)
else:raise RuntimeError('Actual QA title not ready')
send('novice','focus-owned');send('novice','screenshot',file='002_novice_actual_title.png');send('novice','click',target='이어하기');end=time.monotonic()+15
while time.monotonic()<end:
 s=status('novice')
 if any(b['name']=='Slot 0' and b['visible'] and b['interactable'] for b in s['buttons']):break
 time.sleep(.2)
else:raise RuntimeError('Actual auto slot unavailable')
send('novice','click',target='Slot 0');end=time.monotonic()+35
while time.monotonic()<end:
 s=status('novice')
 if any(b['visible'] and b['interactable'] and b['text']=='싸운다' for b in s['buttons']):break
 time.sleep(.1)
else:raise RuntimeError('Actual new exploration did not reach encounter')
s=send('novice','screenshot',file='003_novice_first_encounter_drop1.png');print('ENCOUNTER',s['disk']['movedTiles'],s['disk']['collectedGrass'],s['disk']['margin'],flush=True)
