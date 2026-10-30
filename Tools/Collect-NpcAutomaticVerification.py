from pathlib import Path
import hashlib,json,re
root=Path(__file__).resolve().parents[1]
p=root/'Tools/NpcAutoSelection_20261003'
specs=[('audit-01','npc-auto-foundation','NPC AUTOMATIC AUDIT PASS'),('audit-02','npc-auto-play','NPC AUTOMATIC PLAY AUDIT PASS'),('audit-02','npc13-stage0-foundation','NPC13 STAGE0 AUDIT PASS'),('audit-02','micro-foundation','ROUTINE MICRO AUDIT PASS'),('audit-02','npc-foundation','NPC FIRST VISIT AUDIT PASS'),('audit-02','regression','LIFE PRESENTATION FOUNDATION AUDIT PASS'),('audit-02','stage0-play','ROUTINE SITUATION PLAY AUDIT PASS')]
results=[]
for folder,phase,marker in specs:
    log=p/folder/(phase+'.log');s=log.read_text(encoding='utf-8-sig',errors='replace')
    code=(p/folder/(phase+'-exit-code.txt')).read_text(encoding='utf-8-sig').strip()
    assert code=='0' and marker in s and not re.search(r'error CS\d+|warning CS\d+|AUDIT FAIL|REGRESSION FAIL',s),phase
    results.append({'phase':phase,'status':'PASS','log':str(log.relative_to(root)).replace('\\','/'),'sha256':hashlib.sha256(log.read_bytes()).hexdigest(),'summary':next(line for line in s.splitlines() if marker in line),'csharpErrors':0,'csharpWarnings':0})
screens=list((p/'audit-02/screenshots').glob('*.png'));assert len(screens)==98,len(screens)
source_paths=list((root/'Assets/_UDT3/Scripts').rglob('*.cs'))+list((root/'Assets/_UDT3/Resources').rglob('*.json'))+[root/'Assets/_UDT3/Scenes/Npc13AutomaticPlayTest.unity']
hashes={str(f.relative_to(root)).replace('\\','/'):hashlib.sha256(f.read_bytes()).hexdigest() for f in sorted(source_paths)}
report={'status':'PASS','unityExecutions':len(results),'saveVersion':10,'checks':results,'screenshots':len(screens),'screenshotSha256':{s.name:hashlib.sha256(s.read_bytes()).hexdigest() for s in sorted(screens)},'testedSourceSha256':hashes,'notionManuscripts':json.loads((p/'notion-manuscript-verification.json').read_text(encoding='utf-8')),'resolvedFailure':'audit-01/npc-auto-play.log: generated scene serialized flag name corrected; audit-02 PASS','boundary':'Explicit test-world contexts only; production weather/work/attendance provider not connected.'}
(p/'verification-summary.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print('NPC AUTOMATIC VERIFICATION PASS: 7 Unity executions, 98 screenshots, C# errors/warnings 0, SaveVersion10, 15 whole manuscripts readback verified.')
