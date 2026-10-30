import sys,subprocess,time,json
sys.path.insert(0,'D:/Temp/UDT3DialogueV94Evidence')
from start import *
from native_input import os_click
if SAVE.exists():
 (BASE/'before_new_game_qa_slot.json').write_bytes(SAVE.read_bytes());SAVE.unlink()
session='palette_newgame';folder=ROOT/session;folder.mkdir(parents=True,exist_ok=True)
p=subprocess.Popen(['D:/Temp/UDT3WindowsV94Build5/UDT3Demo.exe','-screen-width','1280','-screen-height','720','-screen-fullscreen','0','-udt3AuditV94',str(folder),'-logFile',str(folder/'player.log')]);print('pid',p.pid,flush=True)
for i in range(100):
 try:focus(p.pid);break
 except:time.sleep(.2)
s=waitfor(session,lambda s:active(s,'새 게임'),60);print(brief(s),flush=True);os_click(session,p.pid,'새 게임');time.sleep(3);print(brief(status(session)),flush=True)
