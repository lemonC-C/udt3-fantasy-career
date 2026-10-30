import sys,json
sys.path.insert(0,'D:/Temp/UDT3DialogueV94Evidence')
from client import *
session='palette_core';s=status(session);pid=s['pid'];focus(pid);send(session,'screenshot',file='01_palette_core_choices.png')
bs=[b for b in s['buttons']if b['interactable']and b['text'] in ['必要','필요한 짐을 나눠 보낸다','무너지는 길을 받친다','막힌 물길을 뚫는다','들어오는 수레에 길을 알린다']];tool=[b for b in s['buttons']if b['name'].startswith('대화 ·')];ok=len(bs)==4 and len(tool)==3 and all(t['y']+t['height']<min(b['y']for b in bs)for t in tool)
r=dict(toolbarAboveChoices=ok,errors=s['errors'],choices=len(bs));(OUT/'palette_choice_audit.json').write_text(json.dumps(r),encoding='utf-8');print(r);send(session,'quit');assert ok and not s['errors']
