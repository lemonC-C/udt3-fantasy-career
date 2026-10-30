from client import *
import subprocess
BASE=Path('D:/Temp/UDT3DialogueV95Evidence')
EXE=Path('D:/Temp/UDT3WindowsV95Build1/UDT3Demo.exe')
SAVE=Path('C:/Users/미디어사역자/AppData/LocalLow/UDT3_AutomatedAudit/UDT3_DialogueV95QA/UDT3_DebugSave/game_flow_prototype_slot0.json')
def active(s,target):return any(x['interactable']and(x['name']==target or x['text'].strip()==target)for x in s['buttons'])
def waitfor(session,predicate,limit=45):
 until=time.monotonic()+limit
 while time.monotonic()<until:
  try:s=status(session)
  except:time.sleep(.1);continue
  focus(s['pid'])
  if predicate(s):return s
  time.sleep(.15)
 raise RuntimeError('wait timeout '+str(brief(s)))
def click(session,pid,target):
 focus(pid);time.sleep(.12);return send(session,'click',target=target)
def start(session,checkpoint):
 SAVE.parent.mkdir(parents=True,exist_ok=True)
 if SAVE.exists()and not(BASE/'owned_save_before.json').exists():(BASE/'owned_save_before.json').write_bytes(SAVE.read_bytes())
 SAVE.write_bytes(Path(checkpoint).read_bytes());folder=ROOT/session;folder.mkdir(parents=True,exist_ok=True)
 p=subprocess.Popen([str(EXE),'-screen-width','1280','-screen-height','720','-screen-fullscreen','0','-udt3AuditV95',str(folder),'-logFile',str(folder/'player.log')])
 for _ in range(100):
  try:focus(p.pid);break
  except:time.sleep(.2)
 waitfor(session,lambda s:active(s,'이어하기'));click(session,p.pid,'이어하기');waitfor(session,lambda s:active(s,'Slot 0'));click(session,p.pid,'Slot 0');return p
if __name__=='__main__':
 p=start('visit','D:/Temp/UDT3DialogueV95Evidence/checkpoints/09_baruch_first_choice.save.json');print('pid',p.pid);time.sleep(8);print(json.dumps(brief(status('visit')),ensure_ascii=False));send('visit','screenshot',file='01_visit_choices.png')
