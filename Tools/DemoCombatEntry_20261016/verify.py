from pathlib import Path
import json,hashlib
p=Path(__file__).parent;main=Path('D:/unity/project/UDT3/UDT3');test=Path('D:/CodexData/temp/UDT3-Prologue-20261014')
sha=lambda f:hashlib.sha256(f.read_bytes()).hexdigest()
files=['Assets/_UDT3/Scripts/UI/DemoCombatFlow.cs','Assets/_UDT3/Resources/Combat/DemoFlow.json','Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.MemoryCards.cs']
assert all(sha(main/f)==sha(test/f) for f in files)
before=json.loads((p.parent/'CombatVisualPolish_20261016/PROTECTED-BEFORE.json').read_text(encoding='utf-8-sig'))
allowed=['Assets/_UDT3/Resources/CombatTests/PrototypeV05.json','Assets/_UDT3/Resources/Combat/DemoFlow.json']
assert all(sha(main/f)==h for f,h in before.items() if f not in allowed)
old=json.loads((p/'DemoFlow.json.before.txt').read_text(encoding='utf-8-sig'));new=json.loads((main/files[1]).read_text(encoding='utf-8-sig'))
assert all(new[k]==v for k,v in old.items())
assert new['entryNarration']=='집으로 돌아가는 길에 작은 새싹을 밟을 뻔했다.\n\n어? 그런데 새싹의 상태가?'
result={'status':'PASS','promotedFilesMatchIsolated':len(files),'protectedFilesUnchanged':len(before)-len(allowed),'preservedOriginalDemoFlowFields':len(old),'saveVersion':20,'entryTest':(p/'RESULT.txt').read_text(),'popupTest':(p.parent/'MemoryGuidePopupLayer_20261016/RESULT.txt').read_text()}
assert result['entryTest'].startswith('PASS') and result['popupTest'].startswith('PASS')
for log in [p/'unity-play-run2.log',p.parent/'MemoryGuidePopupLayer_20261016/unity-play-run2.log']:
    text=log.read_text(encoding='utf-8',errors='replace');assert 'error CS' not in text and 'Exception:' not in text
(p/'INTEGRITY.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(result,ensure_ascii=False))
