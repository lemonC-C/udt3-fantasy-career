from pathlib import Path
import hashlib,json
p=Path(__file__).parent;main=Path('D:/unity/project/UDT3/UDT3');isolated=Path('D:/CodexData/temp/UDT3-Prologue-20261014')
sha=lambda f:hashlib.sha256(f.read_bytes()).hexdigest()
files=['Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs','Assets/_UDT3/Scripts/Debug/MemoryCombatPlayTest.cs']
assert all(sha(main/f)==sha(isolated/f) for f in files)
life=(main/files[0]).read_text(encoding='utf-8-sig');footer=life[life.index('private void DrawResultActions('):life.index('private void DrawResultActions(')+5000]
footer=footer[:footer.index('\n        private ',20)]
assert '메인으로' not in footer and '테스트 도구' not in footer and '전체 초기화' not in footer
combat=(main/files[1]).read_text(encoding='utf-8-sig');assert 'platform.size*=1.2f' in combat and 'side*=1.2f' in combat and 'fontSize=30,fontStyle=FontStyle.Bold' in combat
protected=json.loads((p.parent/'CombatVisualPolish_20261016/PROTECTED-BEFORE.json').read_text(encoding='utf-8-sig'))
previousApproved=['Assets/_UDT3/Resources/CombatTests/PrototypeV05.json','Assets/_UDT3/Resources/Combat/DemoFlow.json']
assert all(sha(main/f)==h for f,h in protected.items() if f not in previousApproved)
result={'status':'PASS','promotedSources':2,'resultFooterRemoved':['메인으로','테스트 도구','전체 초기화'],'opponentAndPlatformScale':1.2,'threatFontSize':30,'threatFontStyle':'Bold','unchangedProtectedFiles':len(protected)-len(previousApproved),'saveVersion':20,'unityPlay':(p/'visual/RESULT.txt').read_text()}
assert result['unityPlay'].startswith('PASS')
(p/'INTEGRITY.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(result,ensure_ascii=False))
