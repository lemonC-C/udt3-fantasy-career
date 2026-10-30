from pathlib import Path
import hashlib,json,re

root=Path(__file__).resolve().parent.parent
out=root/'Tools/NpcVisitAbsence_20261004'
specs=[('audit-03','npc-auto-foundation','NPC AUTOMATIC AUDIT PASS'),
       ('audit-05','absence-play','VISIT ABSENCE PLAY AUDIT PASS'),
       ('audit-05','foundation','ROUTINE DIALOGUE AUDIT PASS'),
       ('audit-05','stage0-foundation','ROUTINE SITUATION AUDIT PASS'),
       ('audit-05','npc13-stage0-foundation','NPC13 STAGE0 AUDIT PASS'),
       ('audit-06','regression','LIFE PRESENTATION FOUNDATION AUDIT PASS'),
       ('audit-06','npc-auto-play','NPC AUTOMATIC PLAY AUDIT PASS')]
checks=[]
for folder,phase,marker in specs:
    log=out/folder/(phase+'.log')
    text=log.read_text(encoding='utf-8-sig',errors='replace')
    assert (log.parent/(phase+'-exit-code.txt')).read_text(encoding='utf-8-sig').strip()=='0',phase
    assert marker in text and not re.search(r'error CS\d+|warning CS\d+|AUDIT FAIL|REGRESSION FAIL',text),phase
    checks.append({'phase':phase,'log':str(log.relative_to(root)),'sha256':hashlib.sha256(log.read_bytes()).hexdigest(),
                   'summaries':[line for line in text.splitlines() if marker in line or 'VISIT ABSENCE AUDIT PASS' in line]})
screens=list((out/'audit-05/screenshots').glob('*.png'))+list((out/'audit-06/screenshots').glob('*.png'))
assert len(screens)==91,len(screens)
from PIL import Image,ImageStat
for p in screens:
    with Image.open(p) as im:
        im.load()
        assert im.width>=790 and im.height>=470,p
        assert max(ImageStat.Stat(im.convert('RGB')).stddev)>10,p
baseline=json.loads((root/'Tools/NpcWorldFacts_20261004/verification-summary.json').read_text(encoding='utf-8'))
for name,digest in baseline['testedSourceSha256'].items():
    if name.startswith('Assets/_UDT3/Resources/'):
        assert hashlib.sha256((root/name).read_bytes()).hexdigest()==digest,name
isolated=Path('D:/CodexData/temp/UDT3-PLAN-UI-10/attempt-02/Project')
files=list((root/'Assets/_UDT3/Scripts').rglob('*.cs'))+list((root/'Assets/_UDT3/Resources').rglob('*.json'))
hashes={}
for p in files:
    relative=p.relative_to(root); digest=hashlib.sha256(p.read_bytes()).hexdigest()
    assert hashlib.sha256((isolated/relative).read_bytes()).hexdigest()==digest,relative
    hashes[str(relative).replace('\\','/')]=digest
report={'status':'PASS','saveVersion':11,'unityExecutions':len(checks),'checks':checks,'screenshots':len(screens),
        'csharpErrors':0,'csharpWarnings':0,'expectedAbsenceSaveFailureRetries':13,
        'dialogueJsonUnchanged':True,'testedSourceSha256':hashes,
        'boundary':'Explicit absence test only. Actual event absence periods and busy-context integration are not implemented.'}
(out/'verification-summary.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print('PASS: 7 Unity runs, 91 screenshots; Save11; existing dialogue JSON unchanged; isolated/current source hashes match.')
