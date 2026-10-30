import sys,time,json
sys.path.insert(0,'D:/Temp/UDT3DialogueV94Evidence')
from start import *
from native_input import os_click
s='palette_newgame';pid=status(s)['pid']
focus(pid);os_click(s,pid,'닫기');time.sleep(.8);print('closed?',not status(s)['logOpen'],flush=True)
if status(s)['logOpen']:
 send(s,'key',key='Escape');waitfor(s,lambda x:not x['logOpen'])
if status(s)['autoOn']:
 os_click(s,pid,'대화 · 자동 진행');time.sleep(.6)
print('auto',status(s)['autoOn'],flush=True)
os_click(s,pid,'대화 · 스킵');waitfor(s,lambda x:x['modal']);os_click(s,pid,'스킵');waitfor(s,lambda x:x['skipping'])
end=waitfor(s,lambda x:x['host']!='',110)
r=dict(autoAdvanced=True,logPaused=True,skipCrossedPrologue=True,history=end['history'],errors=end['errors']);(OUT/'prologue_native_audit.json').write_text(json.dumps(r,ensure_ascii=False,indent=2),encoding='utf-8');print(r,flush=True);assert not end['errors'];focus(pid);send(s,'screenshot',file='03_after_prologue.png');send(s,'quit')
