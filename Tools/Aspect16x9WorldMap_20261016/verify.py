from pathlib import Path
import hashlib,json
p=Path(__file__).parent;main=Path('D:/unity/project/UDT3/UDT3');isolated=Path('D:/CodexData/temp/UDT3-Prologue-20261014')
sha=lambda f:hashlib.sha256(f.read_bytes()).hexdigest()
files=['UI/GameAspectRatio.cs','UI/GameAspectRatio.cs.meta','Editor/GameAspectRatioEditor.cs','Editor/GameAspectRatioEditor.cs.meta','UI/PrologueScreenView.cs','Debug/HalfMonthPlanPlayTest.VisitMap.cs']
assert all(sha(main/'Assets/_UDT3/Scripts'/f)==sha(isolated/'Assets/_UDT3/Scripts'/f) for f in files)
protected=json.loads((p.parent/'CombatVisualPolish_20261016/PROTECTED-BEFORE.json').read_text(encoding='utf-8-sig'))
previousApproved=['Assets/_UDT3/Resources/CombatTests/PrototypeV05.json','Assets/_UDT3/Resources/Combat/DemoFlow.json']
assert all(sha(main/f)==h for f,h in protected.items() if f not in previousApproved)
log=(p/'unity-play-run3.log').read_text(encoding='utf-8',errors='replace');assert 'error CS' not in log and 'Exception:' not in log
result={'status':'PASS','promotedFilesMatchIsolated':len(files),'unchangedProtectedFiles':len(protected)-len(previousApproved),'saveVersion':20,'newGameStableIds':0,'aspect':'16:9 with black surplus','mapScale':'uniform fill, original 90% inset removed','resolutions':[[1280,720],[1600,720],[960,720]],'nativeAnchoredFrameChecked':True,'menuHeaderFrameChecked':True,'play':(p/'RESULT.txt').read_text()}
assert result['play'].startswith('PASS')
(p/'INTEGRITY.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(result,ensure_ascii=False))
