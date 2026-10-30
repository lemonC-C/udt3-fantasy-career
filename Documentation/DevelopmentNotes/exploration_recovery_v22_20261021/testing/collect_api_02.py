from pathlib import Path
import json, hashlib, shutil
from datetime import datetime, timezone

root=Path('N:/개인/0게임개발/UDT3/output/exploration_recovery_v22_20261021')
validation=root/'validation'
receipt=json.loads((validation/'batch_runner_result.json').read_text(encoding='utf-8-sig'))
assert receipt['company']=='UDT3_AutomatedAudit' and receipt['product']=='ExplorationRecoveryV2220261021'
persistent=Path(receipt['persistent']).resolve()
assert persistent.parts[-2:]==('UDT3_AutomatedAudit','ExplorationRecoveryV2220261021')
source=Path(receipt['reportPath']).resolve()
assert source.name=='report.json' and source.parent.parent==persistent/'V22'
target=validation/'api02'
assert not target.exists()
shutil.copytree(source.parent,target)
rows=[]
for path in sorted(source.parent.rglob('*')):
    if not path.is_file():continue
    copied=target/path.relative_to(source.parent)
    a=path.read_bytes();b=copied.read_bytes()
    assert a==b
    rows.append({'relativePath':path.relative_to(source.parent).as_posix(),'sourceSha256':hashlib.sha256(a).hexdigest(),'copySha256':hashlib.sha256(b).hexdigest(),'bytes':len(a)})
report=json.loads(source.read_text(encoding='utf-8-sig'))
shutil.copyfile(source,validation/'exploration_recovery_api_02.json')
shutil.copyfile(validation/'batch_runner_result.json',validation/'batch_runner_result_02.json')
shutil.copyfile('D:/CodexData/temp/UDT3-ExplorationRecoveryV22-api02.log',validation/'unity_api_02.log')
(validation/'api_02_provenance.json').write_text(json.dumps({'utc':datetime.now(timezone.utc).isoformat(),'source':str(source),'copy':str(target/'report.json'),'files':rows,'fileCount':len(rows),'originalEditorAccess':False,'userSaveAccess':False},ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:report[k] for k in ['status','assertions','priorAssertions','passed','failed','normalizations','scope']},ensure_ascii=False,indent=2))
