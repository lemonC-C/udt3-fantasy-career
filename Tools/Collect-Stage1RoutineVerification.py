"""Verify final audit evidence without counting earlier failed attempts as passes."""
from pathlib import Path
import hashlib,json,re
from PIL import Image,ImageStat
ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'Tools/GaiusStage1Routine_20261004'
ISOLATED=Path('D:/CodexData/temp/UDT3-STAGE1-20261004/Project')
specs=[('stage1-foundation','STAGE1 ROUTINE AUDIT PASS'),('stage1-play','STAGE1 ROUTINE PLAY AUDIT PASS'),
       ('regression','LIFE PRESENTATION FOUNDATION AUDIT PASS'),('npc-auto-foundation','NPC AUTOMATIC AUDIT PASS')]
checks=[]
for phase,marker in specs:
    p=OUT/'audit-02'/(phase+'.log');s=p.read_text(encoding='utf-8-sig',errors='replace')
    assert (p.parent/(phase+'-exit-code.txt')).read_text(encoding='utf-8-sig').strip()=='0',phase
    assert marker in s and not re.search(r'error CS\d+|warning CS\d+|AUDIT FAIL|REGRESSION FAIL',s),phase
    checks.append(dict(phase=phase,sha256=hashlib.sha256(p.read_bytes()).hexdigest(),
        summaries=[l for l in s.splitlines() if 'AUDIT PASS' in l or 'REGRESSION PASS' in l]))
screens=list((OUT/'audit-02/screenshots').glob('*.png'));assert len(screens)==10,len(screens)
for p in screens:
    with Image.open(p) as im:
        im.load();assert im.width>=790 and im.height>=470
        assert max(ImageStat.Stat(im.convert('RGB')).stddev)>10
baseline=json.loads((ROOT/'Tools/NpcVisitPresentation_20261004/verification-summary.json').read_text(encoding='utf-8'))
for name,digest in baseline['testedSourceSha256'].items():
    if name.startswith('Assets/_UDT3/Resources/'):
        assert hashlib.sha256((ROOT/name).read_bytes()).hexdigest()==digest,name
hashes={}
for p in list((ROOT/'Assets/_UDT3/Scripts').rglob('*.cs'))+list((ROOT/'Assets/_UDT3/Resources').rglob('*.json')):
    relative=p.relative_to(ROOT);digest=hashlib.sha256(p.read_bytes()).hexdigest()
    assert hashlib.sha256((ISOLATED/relative).read_bytes()).hexdigest()==digest,relative
    hashes[relative.as_posix()]=digest
report=dict(status='PASS',saveVersion=12,unityExecutions=len(checks),checks=checks,screenshots=len(screens),
    csharpErrors=0,csharpWarnings=0,priorResourcesJsonUnchanged=True,testedSourceSha256=hashes,
    earlierAttempts='audit-01 had two compiler errors, corrected before final audit-02; logs retained.',
    scope='Two explicit Stage1 routine tests, not natural relationship progression or entry scene.',
    sourceValidation=json.loads((OUT/'source-validation.json').read_text(encoding='utf-8')))
(OUT/'verification-summary.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print('PASS: 4 Unity runs / 10 screenshots / source coverage / previous Resources unchanged / Save12.')
