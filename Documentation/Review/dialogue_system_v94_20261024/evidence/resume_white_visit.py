import sys,time
sys.path.insert(0,'D:/Temp/UDT3DialogueV94Evidence')
from start import *
s='white_visit';pid=status(s)['pid'];focus(pid);time.sleep(.6);send(s,'click',target='여기에는 어떤 기록이 있어요?');waitfor(s,lambda x:active(x,'대화 · 자동 진행'));time.sleep(2);focus(pid);send(s,'mouse',x=630,y=615);time.sleep(1);focus(pid);send(s,'screenshot',file='01_white_dialogue_auto_A.png');print(brief(status(s)),flush=True);send(s,'quit')
