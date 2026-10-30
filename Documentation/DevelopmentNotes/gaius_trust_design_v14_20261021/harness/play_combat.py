from pathlib import Path
import json,time,subprocess,sys
folder=Path('D:/CodexData/temp/UDT3-TrustQuestDesign-20261021')
client=Path(__file__).with_name('qa_short.py')
def status():
 for attempt in range(30):
  try:return json.loads((folder/'status.json').read_text(encoding='utf-8-sig'))
  except (PermissionError,json.JSONDecodeError):time.sleep(.05)
 raise RuntimeError('status busy')
def send(*args):
 r=subprocess.run([sys.executable,'-X','utf8',str(client),*args],capture_output=True,text=True,encoding='utf-8')
 if r.returncode:raise RuntimeError(r.stdout+r.stderr)
 return json.loads(r.stdout)
for i in range(6):
 end=time.monotonic()+10
 while time.monotonic()<end:
  s=status();c=s.get('explorationCombat',{});b=c.get('session',{})
  if not c.get('available') or c.get('showingOutcome'):break
  if not c.get('inputBlocked') and not b.get('awaitingAdvance'):break
  time.sleep(.1)
 if not c.get('available') or c.get('showingOutcome'):break
 assert not c.get('inputBlocked') and not b.get('awaitingAdvance'), 'input did not unlock'
 turn=b['turn'];x,y={'Execution':(180,500),'Insight':(530,500),'Connection':(180,600)}[b['actionAxis']]
 send('click','--x',str(x),'--y',str(y),'--wait','.35')
 result=send('click','결정','--wait','4.5')
 print(json.dumps({'decidedTurn':turn,'state':result.get('state'),'combat':result.get('combat')},ensure_ascii=False),flush=True)
 if result.get('combat',{}).get('showingOutcome'):break
