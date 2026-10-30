import sys,time,json,subprocess,ctypes
sys.path.insert(0,'D:/Temp/UDT3DialogueV95Evidence')
from start import *
from native_input import os_click
report=BASE/'qa_build_report.json';end=time.monotonic()+100
while time.monotonic()<end:
 if report.exists():
  q=json.loads(report.read_text(encoding='utf-8-sig'))
  if 'Build2/' in q.get('output','')and q['status']=='Succeeded':break
 time.sleep(.5)
else:raise RuntimeError('QA2 build not complete')
s='prologue';f=ROOT/s;f.mkdir(parents=True,exist_ok=True)
p=subprocess.Popen([q['output'],'-screen-width','1280','-screen-height','720','-screen-fullscreen','0','-udt3AuditV95',str(f),'-logFile',str(f/'player.log')]);print('pid',p.pid,flush=True)
for i in range(100):
 try:focus(p.pid);break
 except:time.sleep(.2)
waitfor(s,lambda x:active(x,'새 게임'),65);focus(p.pid);send(s,'click',target='새 게임');waitfor(s,lambda x:active(x,'결정'));time.sleep(2);os_click(s,p.pid,x=620,y=254)
u=ctypes.windll.user32
for k in [0x56,0x39,0x35]:u.keybd_event(k,0,0,0);time.sleep(.06);u.keybd_event(k,0,2,0);time.sleep(.06)
focus(p.pid);send(s,'click',target='결정');waitfor(s,lambda x:x['prologueComplete'],65);focus(p.pid);send(s,'screenshot',file='01_narration_cream.png')
steps=0;end=time.monotonic()+150
while time.monotonic()<end:
 focus(p.pid);q=status(s)
 if q.get('prologueDialogue')and q['prologueComplete']:break
 if q['prologueComplete']:
  send(s,'mouse',x=640,y=360);steps+=1;time.sleep(.4)
 else:time.sleep(.2)
else:raise RuntimeError('No spoken page')
q=status(s);box=q['prologueBounds'];top=box[1]/q['height'];bottom=(box[1]+box[3])/q['height'];check=dict(topUnchanged=abs(top-.71)<.003,bottomAboveLetterbox=bottom<1-q['letterboxFraction'],colors=q['dialogueColors']==['FFF6E6','192A51','1098F7','000000'],noPrologueToolbar=not any(b['name'].startswith('대화 ·')for b in q['buttons']),errors=q['errors'],panel=box,readingsAdvanced=steps)
assert all(check[k]for k in ['topUnchanged','bottomAboveLetterbox','colors','noPrologueToolbar'])and not q['errors'],check
focus(p.pid);send(s,'screenshot',file='02_dialogue_fixed_top_shorter.png');(BASE/'native_prologue_audit.json').write_text(json.dumps(check,ensure_ascii=False,indent=2),encoding='utf-8');print(check,flush=True);send(s,'quit')
