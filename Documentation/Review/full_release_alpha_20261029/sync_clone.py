from pathlib import Path
import hashlib,json,shutil,uuid,re

MAIN=Path('D:/unity/project/UDT3/UDT3')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
REVIEW=Path(__file__).resolve().parent
def sha(p):
    with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def main():
    assert (REVIEW/'baseline.json').exists()
    for p in [MAIN/'Assets/_UDT3/Scripts/Runtime/GameReleaseProfile.cs',MAIN/'Assets/_UDT3/Scripts/Editor/FullReleaseAlphaTools.cs',
              MAIN/'Assets/_UDT3/Resources/Production',MAIN/'Assets/_UDT3/Resources/Production/FirstYearAlpha.json']:
        meta=Path(str(p)+'.meta')
        if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,p.relative_to(MAIN).as_posix()).hex+'\n'+('folderAsset: yes\n' if p.is_dir() else ''),encoding='utf-8')
    c04=MAIN/'Assets/_UDT3/Data/CoreEvents/C04_Phase7.asset'
    text=c04.read_text(encoding='utf-8-sig')
    def fix(m):
        return m.group(0).replace('NPC_HERBALIST','FRIEND_DEBORAH') if json.loads(m.group(1))=='드보라' else m.group(0)
    corrected=re.sub(r'value: NPC_HERBALIST\n\s+speakerLabel: ("[^\n]*")',fix,text)
    if corrected!=text:
        before=REVIEW/'before/C04_Phase7.asset';before.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(c04,before)
        c04.write_text(corrected,encoding='utf-8',newline='\r\n')
    rows=[]
    for source in (MAIN/'Assets/_UDT3').rglob('*'):
        if not source.is_file():continue
        target=CLONE/source.relative_to(MAIN)
        if not target.exists() or sha(source)!=sha(target):
            rows.append({'path':source.relative_to(MAIN).as_posix(),'before':sha(target) if target.exists() else None,'after':sha(source)})
            if target.exists():
                backup=REVIEW/'before-clone'/source.relative_to(MAIN);backup.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(target,backup)
            target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(source,target)
    for p in REVIEW.glob('FullReleaseAlpha*.cs'):
        target=CLONE/'Assets/_UDT3/Scripts/Editor'/p.name;shutil.copy2(p,target)
        meta=Path(str(target)+'.meta')
        if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-full-alpha-'+p.name).hex+'\n',encoding='utf-8')
    (REVIEW/'clone-sync.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps({'synced':len(rows),'c04SpeakerCorrected':corrected!=text}))
if __name__=='__main__':main()
