from pathlib import Path
import subprocess,sys,json,time
p=Path(__file__).with_name('qa_control.py')
args=sys.argv[1:]
if len(args)>1 and args[0]=='click' and not args[1].startswith('--'):
 for attempt in range(30):
  try:
   data=json.loads(Path('D:/CodexData/temp/UDT3-TrustQuestDesign-20261021/status.json').read_text(encoding='utf-8-sig'));break
  except (PermissionError,json.JSONDecodeError):time.sleep(.05)
 matches=[b['text'] for b in data.get('buttons',[]) if b.get('visible') and b.get('interactable') and b.get('text','').strip()==args[1]]
 if len(matches)==1: args[1]=matches[0]
r=subprocess.run([sys.executable,'-X','utf8',str(p),*args,'--compact'],capture_output=True,text=True,encoding='utf-8')
try:
 s=json.loads(r.stdout);s['buttons']=[x['text'] for x in s.get('buttons',[])];c=s.get('combat')
 if c:
  battle=c.get('session',{});s['combat']={k:c.get(k) for k in ('available','inputBlocked','showingOutcome','error')};s['combat']['session']={k:battle.get(k) for k in ('turn','completedTurns','awaitingAdvance','finished','composure','enemyVigor','outcome','actionAxis','actionTitle','cardUsed','lastMatchingAxis','lastComposureLost','lastEnemyVigorLost')}
 print(json.dumps(s,ensure_ascii=False))
except Exception:print(r.stdout,r.stderr)
raise SystemExit(r.returncode)
