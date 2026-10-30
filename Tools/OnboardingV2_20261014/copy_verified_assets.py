from pathlib import Path
import hashlib,shutil,re,yaml
main=Path('D:/unity/project/UDT3/UDT3')
clone=Path('D:/CodexData/temp/UDT3-Prologue-20261014')
folder=Path('Assets/_UDT3/Resources/DialogueSequences')
def read(path):
    text=path.read_text(encoding='utf-8-sig');text=re.sub(r'^%.*\n','',text,flags=re.M);text=re.sub(r'^--- !u!.*$','---',text,flags=re.M)
    return yaml.safe_load(text)['MonoBehaviour']
def digest(path):return hashlib.sha256(path.read_bytes()).hexdigest()
changed=[];protected=0
for source in (clone/folder).glob('*.asset'):
    asset=read(source);key=asset.get('targetKey','')
    if not key.startswith('chief:'):continue
    dest=main/folder/source.name;before=main/'Tools/OnboardingV2_20261014/OwnerSequences'/source.name
    if dest.exists() and before.exists():
        assert digest(dest)==digest(before),'Owner modified during work; do not overwrite '+source.name
    approved=key.startswith(('chief:R12:','chief:R22:','chief:R32:','chief:CLOSE:'))
    if not approved and dest.exists():
        assert read(dest)==asset,'Protected owner/people presentation drift '+key
        protected+=1;continue
    if not dest.exists() or digest(dest)!=digest(source):
        shutil.copy2(source,dest);changed.append(key)
        if not dest.with_suffix('.asset.meta').exists():shutil.copy2(source.with_suffix('.asset.meta'),dest.with_suffix('.asset.meta'))
books=Path('Assets/_UDT3/Editor/DialogueAuthoring/Books')
for source in (clone/books).glob('ChiefOnboarding*'):shutil.copy2(source,main/books/source.name)
guide=Path('Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ChiefGuide.cs.meta')
if not (main/guide).exists():shutil.copy2(clone/guide,main/guide)
print('Protected owner/people assets:',protected,'Updated approved bindings:',len(changed))
