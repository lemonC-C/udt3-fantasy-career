"""Send one pointer/screenshot IPC command to the owned profile visual clone."""
from pathlib import Path
import sys, json, time, uuid
variant,action=sys.argv[1:3]
assert variant in {'shared','completed'}
folder=Path('D:/CodexData/temp/UDT3-MultiTrustQuestVisual-20261021-'+variant)
out=Path('N:/개인/0게임개발/UDT3/output/multi_quest_implementation_v18_20261021/validation/native_ui')
command=dict(cmdid=uuid.uuid4().hex,action=action)
if action=='click': command['target']=sys.argv[3]
if action=='screenshot': command['file']=sys.argv[3]
pending=folder/'command.json.tmp';pending.write_text(json.dumps(command),encoding='utf-8');pending.replace(folder/'command.json')
deadline=time.monotonic()+25
while time.monotonic()<deadline:
    try:result=json.loads((folder/'result.json').read_text(encoding='utf-8-sig'))
    except (OSError,json.JSONDecodeError):time.sleep(.1);continue
    if result.get('cmdid')==command['cmdid'] and result.get('state') in {'completed','failed'}:
        target=out/variant;target.mkdir(parents=True,exist_ok=True)
        receipt=target/(str(sys.argv[3]) if action=='screenshot' else command['cmdid'])
        receipt=receipt.with_suffix('.json')
        status=json.loads((folder/'status.json').read_text(encoding='utf-8-sig'))
        receipt.write_text(json.dumps(dict(command=command,result=result,status=status),ensure_ascii=False,indent=2),encoding='utf-8')
        print(json.dumps(result,ensure_ascii=False))
        if action=='click' and result.get('success'): time.sleep(1.2)
        sys.exit(0 if result.get('success') else 1)
    time.sleep(.1)
raise TimeoutError('No completed command response in owned visual harness.')
