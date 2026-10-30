import sys,time,json
sys.path.insert(0,'D:/Temp/UDT3DialogueV94Evidence')
from start import *
from native_input import os_click
s='palette_newgame';pid=status(s)['pid'];before=status(s)
os_click(s,pid,'대화 · 자동 진행');assert status(s)['autoOn']
waitfor(s,lambda x:x['history']>=2,35)
os_click(s,pid,'대화 · 대화 로그');a=status(s);assert a['logOpen'];time.sleep(2);b=status(s);assert a['history']==b['history'];os_click(s,pid,'닫기');os_click(s,pid,'대화 · 자동 진행');assert not status(s)['autoOn'];os_click(s,pid,'대화 · 스킵');os_click(s,pid,'스킵')
end=waitfor(s,lambda x:x['host']!='',100)
r=dict(autoAdvanced=True,logPaused=True,skipCrossedPrologue=True,history=end['history'],errors=end['errors']);(OUT/'prologue_native_audit.json').write_text(json.dumps(r,ensure_ascii=False,indent=2),encoding='utf-8');print(r,flush=True);assert not end['errors'];focus(pid);send(s,'screenshot',file='03_after_prologue.png');send(s,'quit')
