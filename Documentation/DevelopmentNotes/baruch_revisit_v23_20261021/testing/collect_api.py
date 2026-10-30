from pathlib import Path
from datetime import datetime,timezone
import json,hashlib,shutil,sys

root=Path('N:/개인/0게임개발/UDT3/output/baruch_revisit_v23_20261021')
validation=root/'validation';number=sys.argv[1] if len(sys.argv)>1 else '01'
assert number.isdigit() and len(number)==2
receipt=json.loads((validation/'batch_runner_result.json').read_text(encoding='utf-8-sig'))
assert receipt['company']=='UDT3_AutomatedAudit' and receipt['product']=='BaruchRevisitV2320261021'
persistent=Path(receipt['persistent']).resolve();assert persistent.parts[-2:]==('UDT3_AutomatedAudit','BaruchRevisitV2320261021')
source=Path(receipt['reportPath']).resolve();assert source.name=='report.json' and source.parent.parent==persistent/'V23'
target=validation/('api'+number);assert not target.exists();shutil.copytree(source.parent,target)
rows=[]
for path in sorted(source.parent.rglob('*')):
    if not path.is_file():continue
    copied=target/path.relative_to(source.parent);a=path.read_bytes();b=copied.read_bytes();assert a==b
    rows.append({'relativePath':path.relative_to(source.parent).as_posix(),'sourceSha256':hashlib.sha256(a).hexdigest(),'copySha256':hashlib.sha256(b).hexdigest(),'bytes':len(a)})
for src,name in [(source,'baruch_revisit_api_'+number+'.json'),(validation/'batch_runner_result.json','batch_runner_result_'+number+'.json'),(Path('D:/CodexData/temp/UDT3-BaruchRevisitV23-api'+number+'.log'),'unity_api_'+number+'.log')]:
    dest=validation/name;assert not dest.exists();shutil.copyfile(src,dest)
(validation/('api_'+number+'_provenance.json')).write_text(json.dumps({'utc':datetime.now(timezone.utc).isoformat(),'source':str(source),'copy':str(target/'report.json'),'files':rows,'fileCount':len(rows),'originalEditorAccess':False,'userSaveAccess':False},ensure_ascii=False,indent=2),encoding='utf-8')
report=json.loads(source.read_text(encoding='utf-8-sig'))
print(json.dumps({k:report[k] for k in ['status','passed','failed','assertions','priorAssertions','scope'] if k in report},ensure_ascii=False,indent=2))
