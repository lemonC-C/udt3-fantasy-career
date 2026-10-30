from pathlib import Path
import sys,time
sys.path.insert(0,str(Path(__file__).parent));from route_client import *
route=sys.argv[1];prefix=sys.argv[2];until=time.monotonic()+160;last=''
while time.monotonic()<until:
 s=status(route)
 if not s['playing'] or not s['ownsForeground'] or not s['applicationFocused'] or s['saveBlocked']:raise RuntimeError('Unsafe/blocked input boundary')
 if not s['viewportMatches']:time.sleep(.2);continue
 extras=[b for b in s['buttons'] if b['visible'] and b['interactable'] and b['text'].strip() not in ['','메뉴']]
 if extras:
  print('BOUNDARY',[(b['name'],b['text']) for b in extras],flush=True);send(route,'screenshot',file=prefix+'_boundary.png');break
 labels=[t['text'] for t in s['texts'] if t['visible']]
 key='|'.join(labels)
 if key!=last:print('TEXT',key,flush=True);last=key
 if s['prologuePage']>=0 and s['prologueTransitioning']:time.sleep(.2);continue
 complete=s['prologueComplete'] if s['prologuePage']>=0 else '다음' in labels
 try:send(route,'mouse-click',x=1100,y=620,holdSeconds=.14 if complete else 1.0)
 except RuntimeError as e:
  if 'being used by another process' not in str(e) and 'outside the rendered viewport' not in str(e):raise
  print('IPC collision, fresh state observed next iteration',flush=True)
 time.sleep(.15)
else:print('BOUNDED STOP',flush=True)
