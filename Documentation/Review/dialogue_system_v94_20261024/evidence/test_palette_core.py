import sys,time,json
sys.path.insert(0,'D:/Temp/UDT3DialogueV94Evidence')
import start
from client import *
from native_input import os_click
start.EXE=Path('D:/Temp/UDT3WindowsV94Build4/UDT3Demo.exe')
session='palette_core';p=start.start(session,'D:/Temp/UDT3DialogueV94Evidence/checkpoints/A_core_boundary.save.json');print('pid',p.pid,flush=True)
start.waitfor(session,lambda s:s['coreText']!='');time.sleep(1)
os_click(session,p.pid,'대화 · 스킵');os_click(session,p.pid,'스킵')
s=start.waitfor(session,lambda s:not s['skipping'] and sum(b['interactable']and b['name'].startswith('ChoicePopupOption') for b in s['buttons'])>=4)
focus(p.pid);send(session,'screenshot',file='01_palette_core_choices.png')
bs=[b for b in s['buttons']if b['name'].startswith('ChoicePopupOption')and b['interactable']]
tool=[b for b in s['buttons']if b['name'].startswith('대화 ·')]
check=all(t['y']+t['height']<min(b['y']for b in bs)for t in tool)
print(json.dumps(dict(toolbarAboveChoices=check,errors=s['errors'],choices=len(bs)),ensure_ascii=False),flush=True)
assert check and not s['errors']
send(session,'quit')
