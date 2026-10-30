import sys,time,json
sys.path.insert(0,'D:/Temp/UDT3DialogueV95Evidence')
import start as startup
from start import *
from native_input import os_click
startup.EXE=Path('D:/Temp/UDT3WindowsV95Build2/UDT3Demo.exe');s='visit';p=startup.start(s,'D:/Temp/UDT3DialogueV94Evidence/checkpoints/09_baruch_first_choice.save.json');print('pid',p.pid,flush=True)
waitfor(s,lambda x:active(x,'여기에는 어떤 기록이 있어요?'),65);focus(p.pid);send(s,'click',target='여기에는 어떤 기록이 있어요?');waitfor(s,lambda x:x['lifeComplete']and active(x,'대화 · 자동 진행'));old=status(s)['lifeIdentity'];focus(p.pid);send(s,'mouse',x=630,y=565);waitfor(s,lambda x:x['lifeIdentity']!=old and x['lifeComplete']);focus(p.pid);send(s,'screenshot',file='01_dialogue_scoped_palette.png')
q=status(s);tools=[b for b in q['buttons']if b['name'].startswith('대화 ·')];assert len(tools)==3;assert all(abs(b['width']-34.1333)<1 for b in tools),tools
focus(p.pid);send(s,'click',target='대화 · 자동 진행');waitfor(s,lambda x:x['autoOn']);focus(p.pid);send(s,'screenshot',file='02_auto_blue_cream_icon.png')
q=status(s);result=dict(threeTools=True,toolPixelWidth=tools[0]['width'],toolsAtEightyPercent=True,autoOn=q['autoOn'],errors=q['errors']);assert not q['errors'];(BASE/'native_visit_audit.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8');print(result,flush=True);send(s,'quit')
