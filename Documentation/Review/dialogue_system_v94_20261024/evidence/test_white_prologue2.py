import sys,subprocess,time,json,ctypes
sys.path.insert(0,'D:/Temp/UDT3DialogueV94Evidence')
import start
from start import *
from native_input import os_click
exe=Path('D:/Temp/UDT3WindowsV94Build6/UDT3Demo.exe')
until=time.monotonic()+80
while not exe.exists()and time.monotonic()<until:time.sleep(.5)
assert exe.exists()
s='white_prologue2';folder=ROOT/s;folder.mkdir(parents=True,exist_ok=True)
p=subprocess.Popen([str(exe),'-screen-width','1280','-screen-height','720','-screen-fullscreen','0','-udt3AuditV94',str(folder),'-logFile',str(folder/'player.log')]);print('pid',p.pid,flush=True)
for i in range(100):
 try:focus(p.pid);break
 except:time.sleep(.2)
waitfor(s,lambda x:active(x,'새 게임'),65);os_click(s,p.pid,'새 게임');waitfor(s,lambda x:active(x,'결정'));time.sleep(2);os_click(s,p.pid,x=620,y=254)
u=ctypes.windll.user32
for k in [0x56,0x39,0x34]:u.keybd_event(k,0,0,0);time.sleep(.06);u.keybd_event(k,0,2,0);time.sleep(.06)
os_click(s,p.pid,'결정');q=waitfor(s,lambda x:x['prologueComplete'],65);time.sleep(.5);q=status(s)
assert not any(b['name'].startswith('대화 ·')for b in q['buttons']),q
focus(p.pid);send(s,'screenshot',file='01_prologue_without_tools.png')
os_click(s,p.pid,x=640,y=370)
q=waitfor(s,lambda x:bool(x['prologueText'])and not x['prologueComplete'],45)
prefix=q['prologueText'];os_click(s,p.pid,x=640,y=370);q=waitfor(s,lambda x:x['prologueComplete'],5)
assert q['prologueText'].startswith(prefix)
r=dict(noToolbar=True,clickRevealsCurrentReading=True,errors=q['errors']);assert not q['errors'];(OUT/'white_prologue_audit.json').write_text(json.dumps(r,indent=2),encoding='utf-8');print(r,flush=True);send(s,'quit')

