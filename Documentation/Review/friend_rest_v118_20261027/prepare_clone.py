from pathlib import Path
import difflib, hashlib, json, shutil, uuid

root=Path('D:/unity/project/UDT3/UDT3')
clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
out=Path(__file__).resolve().parent
files=[
    'Assets/_UDT3/Data/System/ActivityPlanCatalog.asset',
    'Assets/_UDT3/Data/System/LifeResources_Prototype.asset',
    'Assets/_UDT3/Resources/ActivityPresentationMedia.asset',
    'Assets/_UDT3/Scripts/Runtime/FriendRestPresentation.cs',
    'Assets/_UDT3/Scripts/Runtime/ProgressionActivityRules.cs',
    'Assets/_UDT3/Scripts/UI/ActivityIllustrationMedia.cs',
    'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ActivityDays.cs',
    'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs',
    'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.Notifications.cs',
]
diff=[]
for relative in files:
    source=root/relative; before=out/'before'/relative
    assert before.is_file(),before
    diff.extend(difflib.unified_diff(before.read_text(encoding='utf-8-sig').splitlines(keepends=True),
                source.read_text(encoding='utf-8-sig').splitlines(keepends=True),fromfile='before/'+relative,tofile='after/'+relative))
    shutil.copy2(source,clone/relative)
manifest=json.loads((out.parent/'extra_activity_art_v116_20261026/all_asset_manifest.json').read_text(encoding='utf-8'))
for row in manifest['entries']:
    source=root/row['assetPath']
    assert hashlib.sha256(source.read_bytes()).hexdigest()==row['sha256'],source
    assert (clone/row['assetPath']).read_bytes()==source.read_bytes(),row['assetPath']
assert (root/'Assets/_UDT3/Resources/Growth/ProgressionCurriculumV17.json').read_bytes()==(clone/'Assets/_UDT3/Resources/Growth/ProgressionCurriculumV17.json').read_bytes()
for name in ('FriendRestV118Audit.cs','WindowsV118Build.cs'):
    destination=clone/'Assets/_UDT3/Scripts/Editor'/name
    shutil.copy2(out/name,destination)
    Path(str(destination)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
(out/'changes.diff').write_text(''.join(diff),encoding='utf-8')
(out/'source_files.json').write_text(json.dumps(files,indent=2),encoding='utf-8')
(out/'source_hash.json').write_text(json.dumps([dict(file=relative,sha256=hashlib.sha256((root/relative).read_bytes()).hexdigest())for relative in files],indent=2),encoding='utf-8')
print('Synced9 scoped files. Original37 images and immutable curriculum unchanged. Audit/build helpers installed in owned clone only.')
