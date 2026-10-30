"""Summarize final entry audits and verify that tested sources match production."""
from pathlib import Path
import hashlib,json,re
from PIL import Image,ImageStat
ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'Tools/GaiusStage1Entry_20261004'
ISO=Path('D:/CodexData/temp/UDT3-STAGE1-20261004/Project')
specs=[('','stage1-entry-foundation','STAGE1 ENTRY AUDIT PASS'),('','stage1-entry-play','STAGE1 ENTRY PLAY AUDIT PASS'),
       ('stage1-foundation','stage1-foundation','STAGE1 ROUTINE AUDIT PASS'),
       ('npc-foundation','npc-foundation','NPC FIRST VISIT AUDIT PASS'),
       ('npc13-stage0-foundation','npc13-stage0-foundation','NPC13 STAGE0 AUDIT PASS'),
       ('npc-auto-foundation','npc-auto-foundation','NPC AUTOMATIC AUDIT PASS'),
       ('regression','regression','LIFE PRESENTATION FOUNDATION AUDIT PASS'),
       ('npc-auto-play','npc-auto-play','NPC AUTOMATIC PLAY AUDIT PASS')]
checks=[]
for folder,phase,marker in specs:
    p=OUT/'audit-02'/folder/(phase+'.log');s=p.read_text(encoding='utf-8-sig',errors='replace')
    assert (p.parent/(phase+'-exit-code.txt')).read_text(encoding='utf-8-sig').strip()=='0',phase
    assert marker in s and not re.search(r'error CS\d+|warning CS\d+|AUDIT FAIL|REGRESSION FAIL',s),phase
    checks.append(dict(phase=phase,sha256=hashlib.sha256(p.read_bytes()).hexdigest(),
        summaries=[l for l in s.splitlines() if 'AUDIT PASS' in l or 'REGRESSION PASS' in l]))
screens=list((OUT/'audit-02/screenshots').glob('*.png'))+list((OUT/'audit-02/npc-auto-play/screenshots').glob('*.png'))
assert len(screens)==83,len(screens)
for p in screens:
    with Image.open(p) as im:
        im.load();assert im.width>=790 and im.height>=470
        assert max(ImageStat.Stat(im.convert('RGB')).stddev)>10
baseline=json.loads((ROOT/'Tools/GaiusStage1Routine_20261004/verification-summary.json').read_text(encoding='utf-8'))
for name,digest in baseline['testedSourceSha256'].items():
    if name.startswith('Assets/_UDT3/Resources/'):
        assert hashlib.sha256((ROOT/name).read_bytes()).hexdigest()==digest,name
hashes={}
for p in list((ROOT/'Assets/_UDT3/Scripts').rglob('*.cs'))+list((ROOT/'Assets/_UDT3/Resources').rglob('*.json')):
    relative=p.relative_to(ROOT);digest=hashlib.sha256(p.read_bytes()).hexdigest()
    assert hashlib.sha256((ISO/relative).read_bytes()).hexdigest()==digest,relative
    hashes[relative.as_posix()]=digest
report=dict(status='PASS',saveVersion=12,unityExecutions=len(checks),checks=checks,screenshots=len(screens),
    csharpErrors=0,csharpWarnings=0,priorResourcesJsonUnchanged=True,testedSourceSha256=hashes,
    earlierAttempts='audit-01 empty-name fixture incorrectly used a rejecting setter; corrected fixture and rerun, logs retained.',
    sourceValidation=json.loads((OUT/'source-validation.json').read_text(encoding='utf-8')),
    boundary='Entry after first general visit only; no natural relationship promotion, C01 first-ever-visit alternate or Routine A memory variants.',
    ctx3='Source audit only: 12 approved and 1 auxiliary, NPC-specific greeting runtime remains unconnected.')
(OUT/'verification-summary.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print('PASS: 8 Unity runs / 83 screenshots / prior content unchanged / Save12.')
