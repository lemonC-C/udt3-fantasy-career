from pathlib import Path
import json,time,subprocess,sys
folder=Path('D:/CodexData/temp/UDT3-TrustQuestDesign-20261021')
client=Path('N:/개인/0게임개발/UDT3/output/gaius_trust_design_v14_20261021/harness/qa_control.py')
for i in range(8):
    until=time.monotonic()+9
    while time.monotonic()<until:
        s=json.loads((folder/'status.json').read_text(encoding='utf-8-sig'))
        if s.get('shouldPresentTrustNotice') or s.get('hostScreen') not in ('Results','TrustHandover'):break
        if s.get('dialogueTextComplete') and s.get('dialogueInteractionReady'):break
        time.sleep(.15)
    if s.get('shouldPresentTrustNotice') or s.get('hostScreen') not in ('Results','TrustHandover'):break
    if not s.get('dialogueInteractionReady'):break
    if s.get('hostScreen')=='TrustHandover' and any(b.get('visible') and b.get('interactable') and b.get('text','').strip()!='메뉴' for b in s.get('buttons',[])):break
    r=subprocess.run([sys.executable,'-X','utf8',str(client),'mouse-click','--x','800','--y','680','--wait','.8','--compact'],capture_output=True,text=True,encoding='utf-8')
    if r.returncode:print(r.stdout);raise SystemExit(r.returncode)
    s=json.loads((folder/'status.json').read_text(encoding='utf-8-sig'))
    print(json.dumps({'step':i,'screen':s.get('hostScreen'),'text':s.get('fullDialogueText'),'state':{k:s.get('memory',{}).get(k) for k in ('grass','stars','familiarity','lessonUnlocked','pendingAffinityDelta')}},ensure_ascii=False),flush=True)
