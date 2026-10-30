from pathlib import Path
import hashlib, json, re, shutil, subprocess, uuid

review = Path(__file__).resolve().parent
source = Path('D:/unity/project/UDT3/UDT3')
site = Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
windows = Path('D:/Temp/UDT3TrustQuestAudit_20261020')
web = Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/Project')
for clone in [windows, web]:
    assert clone.resolve() != source.resolve() and (clone/'ProjectSettings/ProjectVersion.txt').is_file()
review.mkdir(parents=True, exist_ok=True)

def sha(path):
    with path.open('rb') as stream:
        return hashlib.file_digest(stream, 'sha256').hexdigest()

manifest = []
copies = {str(windows): [], str(web): []}
for directory in ['Assets', 'Packages', 'ProjectSettings']:
    for path in sorted((source/directory).rglob('*')):
        if not path.is_file():
            continue
        rel = path.relative_to(source).as_posix()
        digest = sha(path)
        manifest.append(dict(path=rel, sha256=digest, bytes=path.stat().st_size))
        for clone in [windows, web]:
            # Keep each owned clone's Editor/platform preferences and output identities.
            if directory == 'ProjectSettings' and rel != 'ProjectSettings/EditorBuildSettings.asset':
                continue
            target = clone/rel
            if not target.exists() or sha(target) != digest:
                target.parent.mkdir(parents=True, exist_ok=True)
                shutil.copy2(path, target)
                copies[str(clone)].append(rel)
(review/'source_manifest.json').write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding='utf-8')
(review/'clone_sync.json').write_text(json.dumps(copies, ensure_ascii=False, indent=2), encoding='utf-8')

settings = windows/'ProjectSettings/ProjectSettings.asset'
text = settings.read_text(encoding='utf-8-sig')
text, c = re.subn(r'(?m)^  companyName:.*$', '  companyName: UDT3_AutomatedAudit', text)
text, p = re.subn(r'(?m)^  productName:.*$', '  productName: C02ResponsibilityConfirm', text)
assert c == p == 1
settings.write_text(text, encoding='utf-8')

# Preserve exact current hosted assets, including all prior retained loaders.
retained = site/'retained-host/v121-ime-before-v122'
assert not retained.exists(), 'Do not overwrite retained publication evidence'
for name in ['index.html', 'host.css', 'host.js', 'name-input.js', 'telemetry-client.js', 'game-sw.js', 'build-manifest.json', 'packaging-report.json']:
    target = retained/name
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_bytes(subprocess.check_output(['git', 'show', 'HEAD:web-host/'+name], cwd=site))
for path in (site/'web-host/unity').rglob('*.loader.js'):
    relative = path.relative_to(site/'web-host')
    target = retained/relative
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_bytes(subprocess.check_output(['git', 'show', 'HEAD:web-host/'+relative.as_posix()], cwd=site))

helper = (site/'tools/unity-adapters/Scripts/Editor/SitesWebDemoBuildV121.cs').read_text(encoding='utf-8-sig')
helper = helper.replace('D:/unity/project/UDT3/Review/sites_v121_20261027', review.as_posix())
helper = helper.replace('sites-web-v121-build-report.json', 'sites-web-v122-build-report.json')
helper = helper.replace('0.1.0-demo.rc5.v121', '0.1.0-demo.rc5.v122')
helper = helper.replace('Latest v121 Web build with isolated browser audio, persistence and telemetry adapters;', 'v122 message dialogue log and image title with isolated audio, persistence, Korean name input and compatible telemetry adapters;')
(site/'tools/unity-adapters/Scripts/Editor/SitesWebDemoBuildV122.cs').write_text(helper, encoding='utf-8')
(web/'Assets/_UDT3/Scripts/Editor/SitesWebDemoBuild.cs').write_text(helper, encoding='utf-8')

target = windows/'Assets/_UDT3/Scripts/Editor/WindowsV122Build.cs'
shutil.copy2(review/'WindowsV122Build.cs', target)
meta = Path(str(target)+'.meta')
if not meta.exists():
    meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL, 'udt3-v122-windows-build').hex+'\n', encoding='utf-8')
print(json.dumps(dict(sourceFiles=len(manifest), copied={k:len(v) for k,v in copies.items()}, windowsAuditIdentity=True, webBuildHelper='v122')))
