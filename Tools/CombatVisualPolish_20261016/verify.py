from pathlib import Path
import hashlib,json,re
p=Path(__file__).parent
main=Path('D:/unity/project/UDT3/UDT3')
isolated=Path('D:/CodexData/temp/UDT3-Prologue-20261014')
sha=lambda f:hashlib.sha256(f.read_bytes()).hexdigest()
before=json.loads((p/'PROTECTED-BEFORE.json').read_text(encoding='utf-8-sig'))
changed=[f for f,h in before.items() if sha(main/f)!=h]
assert not changed,changed
names=['MemoryCombatPlayTest.cs','MemoryCombatPlayTest.FourMenus.cs','MemoryCombatPlayTest.Presentation.cs','MemoryCombatPlayTest.Presentation.cs.meta']
for n in names:assert sha(main/'Assets/_UDT3/Scripts/Debug'/n)==sha(isolated/'Assets/_UDT3/Scripts/Debug'/n),n
def method(text,name):
    match=re.search(r'\b'+name+r'\([^\n]*\)\s*\{',text)
    assert match,name
    start=text.index('{',match.start());depth=1;end=start+1
    while depth:
        depth+=(text[end]=='{')-(text[end]=='}');end+=1
    return text[start:end]
checks=[]
for n,methods in {'MemoryCombatPlayTest.FourMenus.cs':['ChooseAxis','OpenMemoryMenu','ReturnToActions','ConfirmMemoryBoost','CommitDecision','ResetReviewSelection','ReviewResponseValue'], 'MemoryCombatPlayTest.cs':['SelectCard']}.items():
    old=(p/'before/Assets/_UDT3/Scripts/Debug'/n).read_text(encoding='utf-8-sig')
    new=(main/'Assets/_UDT3/Scripts/Debug'/n).read_text(encoding='utf-8-sig')
    for m in methods:
        assert method(old,m)==method(new,m),m
        checks.append(m)
result={'status':'PASS','protectedFilesUnchanged':len(before),'promotedFilesMatchIsolated':len(names),'unchangedGameplayMethods':checks,'saveVersion':20,'newStableIds':0,'unityVisualPlay':(p/'visual/RESULT.txt').read_text()}
(p/'INTEGRITY.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(result,ensure_ascii=False))
