from pathlib import Path
import sys,time,subprocess
sys.path.insert(0,str(Path(__file__).parent));from route_client import *
route='train';base=Path(__file__).parent
for half,codes,prefix in [(1,'--CR','116_B_h1'),(2,'CCCC','118_B_h2'),(3,'CCCC','120_B_h3'),(4,'CCCC','122_B_h4'),(5,'CCCR','124_B_h5')]:
 s=status(route);assert s['memory']['halfMonth']==half,(s['memory']['halfMonth'],half)
 with (OUT/'validation'/('B_h'+str(half)+'_planning_final.log')).open('w',encoding='utf-8') as f:subprocess.run([sys.executable,str(base/'fill_plan.py'),route,codes,prefix],stdout=f,stderr=subprocess.STDOUT,check=True)
 with (OUT/'validation'/('B_h'+str(half)+'_execution_final.log')).open('w',encoding='utf-8') as f:subprocess.run([sys.executable,str(base/'execute_half.py'),route,prefix+'_end'],stdout=f,stderr=subprocess.STDOUT,check=True)
 s=status(route);assert s['memory']['nextSlot']==4,s['hostPageLabels'];assert any(b['visible'] and b['interactable'] and b['text']=='계속하기' for b in s['buttons']),s['hostPageLabels']
 print('HALF COMPLETED',half,'G',s['memory']['gold'],'F',s['memory']['fatigue'],flush=True)
 if half<5:
  send(route,'click',target='계속하기');deadline=time.monotonic()+25
  while time.monotonic()<deadline:
   s=status(route)
   if s['hostScreen']=='Home' and s['memory']['halfMonth']==half+1 and not s['hostTransitioning']:break
   time.sleep(.2)
  else:raise RuntimeError('Next half did not open normally')
print('B normal 24 activities completed. C01 continuation deliberately not clicked.',flush=True)
