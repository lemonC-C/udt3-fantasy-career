from pathlib import Path
import sys,time,json,datetime
sys.path.insert(0,str(Path(__file__).parent));from route_client import *
send('visit','focus-owned');end=time.monotonic()+45
while time.monotonic()<end:
 s=status('visit')
 if s['flowScreen']=='Title' and any(b['visible'] and b['interactable'] and b['text']=='이어하기' for b in s['buttons']):break
 time.sleep(.2)
else:raise RuntimeError('Actual title continue unavailable')
send('visit','click',target='이어하기');time.sleep(1.2);send('visit','click',target='Slot 0');end=time.monotonic()+30
while time.monotonic()<end:
 s=status('visit')
 if any(t['visible'] and '마르다와 친밀도' in t['text'] for t in s['texts']):break
 time.sleep(.1)
else:raise RuntimeError('Actual common affinity toast not visible')
time.sleep(.7);s=send('visit','screenshot',file='163_A_recovery_pending_click_before.png');before=s['disk']
send('visit','mouse-click',x=640,y=360,holdSeconds=.14);time.sleep(.9);s=send('visit','screenshot',file='164_A_recovery_click_ack_after.png');after=s['disk']
(OUT/'validation'/'recovery_click_observation.json').write_text(json.dumps({'before':before,'after':after,'actualPointer':True},ensure_ascii=False,indent=2),encoding='utf-8');print('Before/after half/pending',before['halfMonth'],before['pendingAffinityDelta'],after['halfMonth'],after['pendingAffinityDelta'],flush=True)
if before['halfMonth']!=5 or before['pendingAffinityDelta']!=1 or after['halfMonth']!=6 or after['pendingAffinityDelta']!=0:raise RuntimeError('Click ACK boundary mismatch')
