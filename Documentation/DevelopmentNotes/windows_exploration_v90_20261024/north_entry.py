import time,json
from player_client import *
S='north90';focus(145948)
def click(target):
 until=time.monotonic()+40
 while time.monotonic()<until:
  s=status(S)
  if not s['focused']:focus(145948);time.sleep(.3);continue
  if any(b['interactable'] and (b['name']==target or b['text'].strip()==target)for b in s['buttons']):
   send(S,'click',target=target);time.sleep(1.2);return
  time.sleep(.2)
 raise RuntimeError('No target '+target)
click('이어하기');click('Slot 0');click('Button · 스케줄');click('Button · 첫번째 활동');click('Button · 탐방');click('DrawExplorationDirectionCards/Button/3');send(S,'screenshot',file='25_north_plan.png');click('계획 실행');click('다음')
until=time.monotonic()+30
while time.monotonic()<until:
 s=status(S)
 if s['host']=='Exploration' and not s['transitioning'] and any(b['interactable']and b['name']=='위 · 방향키'for b in s['buttons']):break
 time.sleep(.2)
send(S,'screenshot',file='26_north_entry.png')
d=json.loads(shared_text(Path(s['savePath'])));(OUT/'26_north_entry.save.json').write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8');print(d['explorationProgress'],flush=True)
