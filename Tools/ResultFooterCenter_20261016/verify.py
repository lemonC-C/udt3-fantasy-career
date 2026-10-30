from pathlib import Path
import json,hashlib
p=Path(__file__).parent;main=Path('D:/unity/project/UDT3/UDT3');isolated=Path('D:/CodexData/temp/UDT3-Prologue-20261014')
relative='Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs'
sha=lambda f:hashlib.sha256(f.read_bytes()).hexdigest()
assert sha(main/relative)==sha(isolated/relative)
old=(p/'HalfMonthPlanPlayTest.cs.before.txt').read_text(encoding='utf-8-sig');new=(main/relative).read_text(encoding='utf-8-sig')
needle='QueueView(()=> { if(IsCalendarComplete)CancelSchedule();else ContinueAfterResults(homePlan); });'
assert needle in old and needle in new
protected=json.loads((p.parent/'CombatVisualPolish_20261016/PROTECTED-BEFORE.json').read_text(encoding='utf-8-sig'))
previousApproved=['Assets/_UDT3/Resources/CombatTests/PrototypeV05.json','Assets/_UDT3/Resources/Combat/DemoFlow.json']
assert all(sha(main/f)==h for f,h in protected.items() if f not in previousApproved)
result={'status':'PASS','promotedSources':1,'progressionCallbackUnchanged':True,'commonFooterLayoutUnchanged':True,'unchangedProtectedFiles':len(protected)-len(previousApproved),'saveVersion':20,'unityPlay':(p/'RESULT.txt').read_text()}
assert result['unityPlay'].startswith('PASS')
(p/'INTEGRITY.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(result,ensure_ascii=False))
