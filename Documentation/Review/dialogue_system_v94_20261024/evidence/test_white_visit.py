import sys,time,json
sys.path.insert(0,'D:/Temp/UDT3DialogueV94Evidence')
import start as startup
from start import *
from native_input import os_click
startup.EXE=Path('D:/Temp/UDT3WindowsV94Build6/UDT3Demo.exe');s='white_visit';p=startup.start(s,'D:/Temp/UDT3DialogueV94Evidence/checkpoints/09_baruch_first_choice.save.json');print('pid',p.pid,flush=True)
waitfor(s,lambda x:active(x,'여기에는 어떤 기록이 있어요?'),65);os_click(s,p.pid,'여기에는 어떤 기록이 있어요?');waitfor(s,lambda x:x['lifeComplete']and active(x,'대화 · 자동 진행'));old=status(s)['lifeIdentity'];os_click(s,p.pid,x=630,y=615);waitfor(s,lambda x:x['lifeIdentity']!=old);time.sleep(1);q=status(s)
assert len([b for b in q['buttons']if b['name'].startswith('대화 ·')])==3
focus(p.pid);send(s,'screenshot',file='01_white_dialogue_auto_A.png');assert not q['errors']
os_click(s,p.pid,'대화 · 대화 로그');waitfor(s,lambda x:x['logOpen']);os_click(s,p.pid,'닫기');waitfor(s,lambda x:not x['logOpen']);r=dict(ingameToolsPreserved=True,logOpenClose=True,errors=status(s)['errors']);(OUT/'white_visit_audit.json').write_text(json.dumps(r,indent=2),encoding='utf-8');print(r,flush=True);send(s,'quit')

