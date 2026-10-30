"""Reapply only the frozen Web runtime overlay to the owned progressive clone."""
from pathlib import Path
import hashlib,json,shutil
ROOT=Path(__file__).resolve().parent
FROZEN=ROOT/'runtime-frozen'
CLONE=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive').resolve()
assert CLONE.name=='ProjectProgressive' and CLONE.is_dir()
assert CLONE!=Path('D:/unity/project/UDT3/UDT3').resolve()
rows=[]
for source in sorted(FROZEN.rglob('*')):
    if not source.is_file():continue
    relative=source.relative_to(FROZEN)
    assert str(relative).replace('\\','/').startswith('Assets/_UDT3/')
    target=CLONE/relative;target.parent.mkdir(parents=True,exist_ok=True)
    shutil.copy2(source,target)
    assert target.read_bytes()==source.read_bytes()
    rows.append({'path':str(relative).replace('\\','/'),'sha256':hashlib.sha256(source.read_bytes()).hexdigest()})
(ROOT/'runtime-frozen-install.json').write_text(json.dumps({'status':'PASS','clone':str(CLONE),'files':rows},indent=2),encoding='utf-8')
print(json.dumps({'status':'PASS','files':len(rows),'logicChanges':False}))
