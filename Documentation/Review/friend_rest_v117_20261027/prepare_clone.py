from pathlib import Path
import hashlib, json, shutil, uuid, difflib

root = Path('D:/unity/project/UDT3/UDT3')
clone = Path('D:/Temp/UDT3TrustQuestAudit_20261020')
out = Path(__file__).resolve().parent
files = [
    'Assets/_UDT3/Data/System/ActivityPlanCatalog.asset',
    'Assets/_UDT3/Data/System/LifeResources_Prototype.asset',
    'Assets/_UDT3/Resources/ActivityPresentationMedia.asset',
    'Assets/_UDT3/Scripts/Runtime/FriendRestPresentation.cs',
    'Assets/_UDT3/Scripts/Runtime/FriendRestPresentation.cs.meta',
    'Assets/_UDT3/Scripts/Runtime/ProgressionActivityRules.cs',
    'Assets/_UDT3/Scripts/UI/ActivityIllustrationMedia.cs',
    'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ActivityDays.cs',
    'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.Transitions.cs',
    'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs',
]
diff = []
for relative in files:
    source, destination = root / relative, clone / relative
    before = out / 'before' / relative
    if destination.exists() and not before.exists():
        before.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(destination, before)
    old = before.read_text(encoding='utf-8-sig').splitlines(keepends=True) if before.exists() else []
    new = source.read_text(encoding='utf-8-sig').splitlines(keepends=True)
    diff.extend(difflib.unified_diff(old, new, fromfile='before/' + relative, tofile='after/' + relative))
    destination.parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(source, destination)

# Images are already imported; confirm all selected originals remain byte-for-byte intact.
manifest = json.loads((out.parent / 'extra_activity_art_v116_20261026/all_asset_manifest.json').read_text(encoding='utf-8'))
for row in manifest['entries']:
    source, destination = root / row['assetPath'], clone / row['assetPath']
    assert hashlib.sha256(source.read_bytes()).hexdigest() == row['sha256'], source
    assert destination.read_bytes() == source.read_bytes(), destination
for relative in ('Assets/_UDT3/Resources/Growth/ProgressionCurriculumV17.json',):
    assert (root / relative).read_bytes() == (clone / relative).read_bytes(), relative

for name in ('FriendRestV117Audit.cs', 'WindowsV117Build.cs'):
    destination = clone / 'Assets/_UDT3/Scripts/Editor' / name
    shutil.copy2(out / name, destination)
    Path(str(destination) + '.meta').write_text('fileFormatVersion: 2\nguid: ' + uuid.uuid4().hex + '\n', encoding='utf-8')
(out / 'changes.diff').write_text(''.join(diff), encoding='utf-8')
(out / 'source_files.json').write_text(json.dumps(files, indent=2), encoding='utf-8')
(out / 'source_hash.json').write_text(json.dumps([
    dict(file=relative, sha256=hashlib.sha256((root / relative).read_bytes()).hexdigest()) for relative in files
], indent=2), encoding='utf-8')
print('Synced10 scoped files;37 art originals unchanged; immutable curriculum preserved; audit/build helpers installed only in owned clone.')
