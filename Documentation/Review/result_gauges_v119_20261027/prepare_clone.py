from pathlib import Path
import difflib, hashlib, json, shutil, uuid

root=Path('D:/unity/project/UDT3/UDT3')
clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
out=Path(__file__).resolve().parent
debug='Assets/_UDT3/Scripts/Debug/'
files=[debug+'HalfMonthPlanPlayTest.'+part+'.cs' for part in
       ('ActivityDays','RecoveryResults','VisitPurchase','RoutineDialogue','Transitions','TrustQuests','Combat')]
files += [debug+'HalfMonthPlanPlayTest.cs',debug+'HalfMonthPlanPlayTest.ResultGauges.cs',debug+'HalfMonthPlanPlayTest.ResultGauges.cs.meta',
          'Assets/_UDT3/Scripts/Runtime/ActivityResultGaugePresentation.cs','Assets/_UDT3/Scripts/Runtime/ActivityResultGaugePresentation.cs.meta']
diff=[]
for relative in files:
    source=root/relative; before=out/'before'/relative
    isnew=relative.endswith('ResultGauges.cs') or relative.endswith('ResultGauges.cs.meta') or '/ActivityResultGaugePresentation.cs' in relative
    assert before.is_file() or isnew,before
    old=before.read_text(encoding='utf-8-sig').splitlines(keepends=True) if before.exists() else []
    diff.extend(difflib.unified_diff(old,source.read_text(encoding='utf-8-sig').splitlines(keepends=True),fromfile='before/'+relative,tofile='after/'+relative))
    shutil.copy2(source,clone/relative)
manifest=json.loads((out.parent/'extra_activity_art_v116_20261026/all_asset_manifest.json').read_text(encoding='utf-8'))
for row in manifest['entries']:
    content=(root/row['assetPath']).read_bytes()
    assert hashlib.sha256(content).hexdigest()==row['sha256'],row['assetPath']
    assert (clone/row['assetPath']).read_bytes()==content,row['assetPath']
previous=json.loads((out.parent/'friend_rest_v118_20261027/source_hash.json').read_text(encoding='utf-8'))
for row in previous:
    if row['file'] not in files:
        assert hashlib.sha256((root/row['file']).read_bytes()).hexdigest()==row['sha256'],row['file']
for name in ('ResultGaugesV119Audit.cs','WindowsV119Build.cs'):
    target=clone/'Assets/_UDT3/Scripts/Editor'/name
    shutil.copy2(out/name,target)
    Path(str(target)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
(out/'changes.diff').write_text(''.join(diff),encoding='utf-8')
(out/'source_files.json').write_text(json.dumps(files,indent=2),encoding='utf-8')
(out/'source_hash.json').write_text(json.dumps([dict(file=relative,sha256=hashlib.sha256((root/relative).read_bytes()).hexdigest())for relative in files],indent=2),encoding='utf-8')
print('Synced12 scoped files. Existing activity rewards/resources/37 art originals preserved. Audit/build helpers installed only in owned clone.')
