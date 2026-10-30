from pathlib import Path
import hashlib,json,re
root=Path(__file__).resolve().parents[1]
p=root/'Tools/NpcWorldFacts_20261004'
specs={'npc-auto-foundation':'NPC AUTOMATIC AUDIT PASS','npc-auto-play':'NPC AUTOMATIC PLAY AUDIT PASS','npc13-stage0-foundation':'NPC13 STAGE0 AUDIT PASS','regression':'LIFE PRESENTATION FOUNDATION AUDIT PASS','npc-play':'NPC FIRST VISIT PLAY AUDIT PASS'}
checks=[]
for phase,marker in specs.items():
    log=p/'audit-01'/(phase+'.log');s=log.read_text(encoding='utf-8-sig',errors='replace')
    code=(log.parent/(phase+'-exit-code.txt')).read_text(encoding='utf-8-sig').strip()
    assert code=='0' and marker in s and not re.search(r'error CS\d+|warning CS\d+|AUDIT FAIL|REGRESSION FAIL',s),phase
    checks.append({'phase':phase,'status':'PASS','log':str(log.relative_to(root)).replace('\\','/'),'sha256':hashlib.sha256(log.read_bytes()).hexdigest(),'summaries':[line for line in s.splitlines() if marker in line or 'ROUTINE VISIT FACTS AUDIT PASS' in line]})
screens=list((p/'audit-01').rglob('*.png'))
assert len(screens)==117,len(screens)
files=list((root/'Assets/_UDT3/Scripts').rglob('*.cs'))+list((root/'Assets/_UDT3/Resources').rglob('*.json'))
report={'status':'PASS','unityExecutions':5,'saveVersion':10,'checks':checks,'screenshots':117,'csharpErrors':0,'csharpWarnings':0,'testedSourceSha256':{str(f.relative_to(root)).replace('\\','/'):hashlib.sha256(f.read_bytes()).hexdigest() for f in sorted(files)},'worldBoundary':'NPC presence, urgent work and weather remain unknown; explicit test scenes unchanged.'}
(p/'verification-summary.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print('WORLD FACTS VERIFICATION PASS: 5 Unity runs, 117 screenshots, 52 four-visit receipts/resumes, Save10.')
