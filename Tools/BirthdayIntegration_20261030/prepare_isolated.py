from pathlib import Path
import shutil, uuid, json, hashlib

ROOT=Path('D:/unity/project/UDT3/UDT3')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
HERE=Path(__file__).resolve().parent
REVIEW=Path('D:/unity/project/UDT3/Review/birthday_integration_20261030')
def digest(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
    assert (CLONE/'ProjectSettings/ProjectVersion.txt').is_file()
    REVIEW.mkdir(parents=True,exist_ok=True)
    copied=[]
    for directory in ['Assets/_UDT3/Scripts','Assets/_UDT3/Resources/Birthday']:
        source_root=ROOT/directory
        for source in source_root.rglob('*'):
            if not source.is_file():continue
            target=CLONE/source.relative_to(ROOT)
            if target.exists() and target.stat().st_size==source.stat().st_size and digest(target)==digest(source):continue
            if target.exists():
                before=HERE/'before-clone'/source.relative_to(ROOT);before.parent.mkdir(parents=True,exist_ok=True)
                if not before.exists():shutil.copy2(target,before)
            target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(source,target)
            copied.append(source.relative_to(ROOT).as_posix())
    for name in ['BirthdayRewardPipelineAudit.cs','BirthdayLearningDecoratorAudit.cs','BirthdayBatchAudit.cs','BirthdayPlayAudit.cs','BirthdayBuild.cs','BirthdayDiskMigrationAudit.cs']:
        source=HERE/name
        if not source.exists():continue
        target=CLONE/'Assets/_UDT3/Scripts/Editor'/name;shutil.copy2(source,target)
        meta=Path(str(target)+'.meta')
        if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-birthday-audit-'+name).hex+'\n',encoding='utf-8')
    (HERE/'clone-sync.json').write_text(json.dumps(copied,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps({'syncedFiles':len(copied),'clone':str(CLONE)}))
if __name__=='__main__':main()
