import sys,time,json
sys.path.insert(0,'D:/Temp/UDT3DialogueV94Evidence')
from start import *
from native_input import os_click
session='palette_core';pid=status(session)['pid']
waitfor(session,lambda s:active(s,'대화 · 스킵'))
os_click(session,pid,'대화 · 스킵');os_click(session,pid,'스킵')
s=waitfor(session,lambda s:not s['skipping']and sum(b['interactable']and b['name'].startswith('ChoicePopupOption')for b in s['buttons'])>=4)
focus(pid);send(session,'screenshot',file='01_palette_core_choices.png')
bs=[b for b in s['buttons']if b['name'].startswith('ChoicePopupOption')and b['interactable']];tool=[b for b in s['buttons']if b['name'].startswith('대화 ·')]
ok=all(t['y']+t['height']<min(b['y']for b in bs)for t in tool)
r=dict(toolbarAboveChoices=ok,errors=s['errors'],choices=len(bs));print(r);(OUT/'palette_choice_audit.json').write_text(json.dumps(r),encoding='utf-8');assert ok and not s['errors'];send(session,'quit')
