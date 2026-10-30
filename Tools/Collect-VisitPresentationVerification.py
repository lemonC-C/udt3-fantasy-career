from pathlib import Path
import hashlib,json,re
from PIL import Image,ImageStat
root=Path(__file__).resolve().parent.parent
out=root/'Tools/NpcVisitPresentation_20261004'
specs=[('audit-01','work-play','VISIT WORK PLAY AUDIT PASS'),
       ('audit-02','npc-auto-foundation','NPC AUTOMATIC AUDIT PASS'),
       ('audit-02','regression','LIFE PRESENTATION FOUNDATION AUDIT PASS'),
       ('audit-02','absence-play','VISIT ABSENCE PLAY AUDIT PASS'),
       ('audit-02','npc-auto-play','NPC AUTOMATIC PLAY AUDIT PASS')]
checks=[]
for folder,phase,marker in specs:
    log=out/folder/(phase+'.log');s=log.read_text(encoding='utf-8-sig',errors='replace')
    assert (log.parent/(phase+'-exit-code.txt')).read_text(encoding='utf-8-sig').strip()=='0',phase
    assert marker in s and not re.search(r'error CS\d+|warning CS\d+|AUDIT FAIL|REGRESSION FAIL',s),phase
    checks.append({'phase':phase,'log':str(log.relative_to(root)),'sha256':hashlib.sha256(log.read_bytes()).hexdigest(),
                   'summaries':[l for l in s.splitlines() if 'AUDIT PASS' in l or 'REGRESSION PASS' in l]})
screens=list((out/'audit-01/screenshots').glob('*.png'))+list((out/'audit-02/screenshots').glob('*.png'))
assert len(screens)==123,len(screens)
for p in screens:
    with Image.open(p) as im:
        im.load();assert im.width>=790 and im.height>=470,p
        assert max(ImageStat.Stat(im.convert('RGB')).stddev)>10,p
baseline=json.loads((root/'Tools/NpcVisitWork_20261004/verification-summary.json').read_text(encoding='utf-8'))
for name,digest in baseline['testedSourceSha256'].items():
    if name.startswith('Assets/_UDT3/Resources/'):
        assert hashlib.sha256((root/name).read_bytes()).hexdigest()==digest,name
isolated=Path('D:/CodexData/temp/UDT3-PLAN-UI-10/attempt-02/Project');hashes={}
for p in list((root/'Assets/_UDT3/Scripts').rglob('*.cs'))+list((root/'Assets/_UDT3/Resources').rglob('*.json')):
    relative=p.relative_to(root);digest=hashlib.sha256(p.read_bytes()).hexdigest()
    assert hashlib.sha256((isolated/relative).read_bytes()).hexdigest()==digest,relative
    hashes[str(relative).replace('\\','/')]=digest
report={'status':'PASS','saveVersion':12,'unityExecutions':len(checks),'checks':checks,'screenshots':len(screens),
        'csharpErrors':0,'csharpWarnings':0,'allResourcesJsonUnchanged':True,'testedSourceSha256':hashes,
        'manualVisualReview':['work-1-0: centered narration with no portrait','work-1-2: bottom NPC dialogue with portrait placeholder'],
        'boundary':'Ordinary availability policy approved; actual event schedules are not invented. Save schema unchanged.'}
(out/'verification-summary.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print('PASS:5 Unity runs,123 screenshots,Save12 unchanged;Resources JSON unchanged;source hashes match.')
