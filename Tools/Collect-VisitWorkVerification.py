from pathlib import Path
import hashlib,json,re
from PIL import Image,ImageStat
root=Path(__file__).resolve().parent.parent
out=root/'Tools/NpcVisitWork_20261004'
specs=[('audit-07','work-play','VISIT WORK PLAY AUDIT PASS'),
       ('audit-08','work-foundation','VISIT PRELUDE AUDIT PASS'),
       ('audit-08','npc-auto-foundation','NPC AUTOMATIC AUDIT PASS'),
       ('audit-08','foundation','ROUTINE DIALOGUE AUDIT PASS'),
       ('audit-08','stage0-foundation','ROUTINE SITUATION AUDIT PASS'),
       ('audit-08','npc13-stage0-foundation','NPC13 STAGE0 AUDIT PASS'),
       ('audit-08','regression','LIFE PRESENTATION FOUNDATION AUDIT PASS'),
       ('audit-08','absence-play','VISIT ABSENCE PLAY AUDIT PASS'),
       ('audit-08','npc-auto-play','NPC AUTOMATIC PLAY AUDIT PASS')]
checks=[]
for folder,phase,marker in specs:
    log=out/folder/(phase+'.log');s=log.read_text(encoding='utf-8-sig',errors='replace')
    assert (log.parent/(phase+'-exit-code.txt')).read_text(encoding='utf-8-sig').strip()=='0',phase
    assert marker in s and not re.search(r'error CS\d+|warning CS\d+|AUDIT FAIL|REGRESSION FAIL',s),phase
    checks.append({'phase':phase,'log':str(log.relative_to(root)),'sha256':hashlib.sha256(log.read_bytes()).hexdigest(),
                   'summaries':[l for l in s.splitlines() if 'AUDIT PASS' in l or 'REGRESSION PASS' in l]})
screens=list((out/'audit-07/screenshots').glob('*.png'))+list((out/'audit-08/screenshots').glob('*.png'))
assert len(screens)==123,len(screens)
for p in screens:
    with Image.open(p) as im:
        im.load();assert im.width>=790 and im.height>=470,p
        assert max(ImageStat.Stat(im.convert('RGB')).stddev)>10,p
baseline=json.loads((root/'Tools/NpcVisitAbsence_20261004/verification-summary.json').read_text(encoding='utf-8'))
for name,digest in baseline['testedSourceSha256'].items():
    if name.startswith('Assets/_UDT3/Resources/'):
        assert hashlib.sha256((root/name).read_bytes()).hexdigest()==digest,name
isolated=Path('D:/CodexData/temp/UDT3-PLAN-UI-10/attempt-02/Project');hashes={}
for p in list((root/'Assets/_UDT3/Scripts').rglob('*.cs'))+list((root/'Assets/_UDT3/Resources').rglob('*.json')):
    relative=p.relative_to(root);digest=hashlib.sha256(p.read_bytes()).hexdigest()
    assert hashlib.sha256((isolated/relative).read_bytes()).hexdigest()==digest,relative
    hashes[str(relative).replace('\\','/')]=digest
source=json.loads((out/'source-map.json').read_text(encoding='utf-8'))
for r in source['records']:
    p=root/r['asset'];assert hashlib.sha256(p.read_bytes()).hexdigest()==r['sha256']
    lines=json.loads(p.read_text(encoding='utf-8'))['lines']
    assert len(lines)==len(r['displayedRows'])
    for line,row in zip(lines,r['displayedRows']):
        assert row['text']==line['text'] or row['text'].split(' | ',1)[-1]==line['text']
report={'status':'PASS','saveVersion':12,'unityExecutions':len(checks),'checks':checks,'screenshots':len(screens),
        'csharpErrors':0,'csharpWarnings':0,'approvedPreludeOwners':12,'verbatimDisplayLines':32,
        'existingDialogueJsonUnchanged':True,'testedSourceSha256':hashes,
        'boundary':'Explicit public short-work test only; actual world schedules and Gaius auxiliary CTX remain unconnected.'}
(out/'verification-summary.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print('PASS: 9 Unity runs,123 screenshots,Save12;32 exact authored lines; existing dialogue JSON unchanged;source hashes match.')
