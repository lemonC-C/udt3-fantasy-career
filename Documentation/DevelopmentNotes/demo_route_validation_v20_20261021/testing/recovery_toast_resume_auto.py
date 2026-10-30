from pathlib import Path
import sys,time,json,subprocess
sys.path.insert(0,str(Path(__file__).parent));from route_client import *
send('visit','mouse-click',x=640,y=360,holdSeconds=.14);time.sleep(.85)
s=send('visit','screenshot',file='158_A_recovery_common_toast_before_resume.png')
print('Toast first actual texts',[t['text'] for t in s['texts'] if t['visible']],s['disk']['halfMonth'],s['disk']['pendingAffinityDelta'],flush=True)
if s['disk']['halfMonth']!=5 or s['disk']['pendingAffinityDelta']!=1:raise RuntimeError('Expected genuine award pending at original half5')
try:send('visit','restart')
except RuntimeError as ex:
 if 'Input or frame wait timed out' not in str(ex):raise
 print('Known harness fixed-view await timeout',flush=True)
subprocess.run([sys.executable,str(Path(__file__).with_name('restart_continue.py')),'visit','159_A_pending_affinity_actual_resume','0','--already-restarted'],check=True)
time.sleep(3)
s=send('visit','screenshot',file='160_A_recovery_after_auto_ack.png');print('After auto',s['disk']['halfMonth'],s['disk']['pendingAffinityDelta'],[t['text'] for t in s['texts'] if t['visible']],flush=True)
