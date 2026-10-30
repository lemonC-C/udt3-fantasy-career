from player_client import *
import subprocess
EXE=Path('D:/Temp/UDT3WindowsV92Build5/UDT3Demo.exe')
SAVE=Path('C:/Users/미디어사역자/AppData/LocalLow/UDT3_AutomatedAudit/WindowsDemoV89QA/UDT3_DebugSave/game_flow_prototype_slot0.json')
def waitfor(session,predicate,limit=40):
 until=time.monotonic()+limit
 while time.monotonic()<until:
  s=status(session)
  if predicate(s):return s
  time.sleep(.2)
 raise RuntimeError('Timed out '+str(brief(s)))
def active(s,target):return any(x['interactable'] and (x['text'].strip()==target or x['name']==target) for x in s['buttons'])
def click(session,pid,target):
 focus(pid);time.sleep(.15);send(session,'click',target=target);time.sleep(.6)
def start(session,source):
 SAVE.write_bytes(Path(source).read_bytes())
 folder=ROOT/session;folder.mkdir(exist_ok=True)
 p=subprocess.Popen([str(EXE),'-screen-width','1280','-screen-height','720','-screen-fullscreen','0','-udt3AuditV89',str(folder),'-logFile',str(folder/'player.log')])
 for _ in range(80):
  try:focus(p.pid);break
  except:time.sleep(.2)
 waitfor(session,lambda s:active(s,'이어하기'),35)
 click(session,p.pid,'이어하기');waitfor(session,lambda s:active(s,'Slot 0'));click(session,p.pid,'Slot 0')
 waitfor(session,lambda s:s['host']!='' and not s['transitioning'],40)
 return p
if __name__=='__main__':
 session='feedback92c';p=start(session,'N:/개인/0게임개발/UDT3/output/demo_end_to_end_v88_20261024/validation/native_ui/visit/07_schedule_guide.save.json')
 click(session,p.pid,'Button · 스케줄');waitfor(session,lambda s:active(s,'DrawCalendarScreen/Button/0'))
 s=status(session);assert not any(x['interactable'] and x['text'].strip()=='뒤로가기' for x in s['buttons'])
 click(session,p.pid,'DrawCalendarScreen/Button/0');waitfor(session,lambda s:active(s,'Button · 13'));click(session,p.pid,'Button · 13')
 waitfor(session,lambda s:active(s,'VisitMapHotspot_ACT_VISIT_SCRIBE/Button/0'));click(session,p.pid,'VisitMapHotspot_ACT_VISIT_SCRIBE/Button/0')
 waitfor(session,lambda s:active(s,'예'));send(session,'screenshot',file='01_single_click_confirmation.png')
 click(session,p.pid,'아니오');waitfor(session,lambda s:active(s,'VisitMapHotspot_ACT_VISIT_SCRIBE/Button/0'))
 click(session,p.pid,'VisitMapHotspot_ACT_VISIT_SCRIBE/Button/0');waitfor(session,lambda s:active(s,'예'));click(session,p.pid,'예')
 waitfor(session,lambda s:s['host']=='Calendar' and not s['transitioning']);send(session,'screenshot',file='02_registered.png')
 print(json.dumps(brief(status(session)),ensure_ascii=False))
