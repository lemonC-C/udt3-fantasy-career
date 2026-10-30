import sys,time,ctypes
sys.path.insert(0,'D:/Temp/UDT3DialogueV94Evidence')
from start import *
from native_input import os_click
s='palette_newgame';pid=status(s)['pid'];os_click(s,pid,x=620,y=254)
u=ctypes.windll.user32
for k in [0x56,0x39,0x34]:u.keybd_event(k,0,0,0);time.sleep(.06);u.keybd_event(k,0,2,0);time.sleep(.06)
os_click(s,pid,'결정')
waitfor(s,lambda x:active(x,'대화 · 자동 진행'),60);time.sleep(1);focus(pid);send(s,'screenshot',file='02_prologue_auto_icon.png');print(brief(status(s)),flush=True)
