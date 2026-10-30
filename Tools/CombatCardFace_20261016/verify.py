from pathlib import Path
import hashlib,json
p=Path(__file__).parent;main=Path('D:/unity/project/UDT3/UDT3');test=Path('D:/CodexData/temp/UDT3-Prologue-20261014')
sha=lambda f:hashlib.sha256(f.read_bytes()).hexdigest()
protected=json.loads((p.parent/'CombatVisualPolish_20261016/PROTECTED-BEFORE.json').read_text(encoding='utf-8-sig'))
approvedChange='Assets/_UDT3/Resources/CombatTests/PrototypeV05.json'
assert all(sha(main/f)==h for f,h in protected.items() if f!=approvedChange)
files=['Debug/MemoryCombatPlayTest.cs','Debug/MemoryCombatPlayTest.Presentation.cs','Debug/MemoryCombatPlayTest.FourMenus.cs','UI/MemoryDeckView.cs','UI/MemoryCardFace.cs','UI/MemoryCardFace.cs.meta']
assert all(sha(main/'Assets/_UDT3/Scripts'/f)==sha(test/'Assets/_UDT3/Scripts'/f) for f in files)
log=(p/'unity-play-run3.log').read_text(encoding='utf-8',errors='replace')
assert 'error CS' not in log and 'Exception:' not in log
assert sha(main/approvedChange)==sha(test/approvedChange)
old=json.loads((p/'PrototypeV05.json.before.txt').read_text(encoding='utf-8-sig'));new=json.loads((main/approvedChange).read_text(encoding='utf-8-sig'))
assert [k for k in old if old[k]!=new[k]]==['positiveResult','negativeResult','equalResult']
assert (p/'turn-results.txt').read_text().startswith('PASS')
result={'status':'PASS','sharedCardLayout':'MemoryCardFace.Draw','promotedFiles':len(files)+1,'protectedFilesUnchanged':len(protected)-1,'approvedContentChange':approvedChange,'saveVersion':20,'unityPlay':(p/'visual/RESULT.txt').read_text(),'turnResults':(p/'turn-results.txt').read_text(),'checks':['actual stored artwork Sprite present in combat','shared card footer labels present','card label fits','select and reserve memory boost','select axis and commit','duplicate decision rejected']}
(p/'INTEGRITY.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(result,ensure_ascii=False))
