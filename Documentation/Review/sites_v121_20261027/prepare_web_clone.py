from pathlib import Path
import hashlib,json,shutil,uuid

source=Path('D:/unity/project/UDT3/UDT3').resolve()
clone=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/Project').resolve()
out=Path(__file__).resolve().parent
site=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
assert source!=clone and str(clone).startswith('D:\\CodexData\\temp\\UDT3-Sites-Web-20261019')
out.mkdir(parents=True,exist_ok=True)
def sha(path):
    with path.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
manifest=[];copied=[];preserved=[];archived=[]
for dirname in ('Assets','Packages','ProjectSettings'):
    expected={p.relative_to(source).as_posix():p for p in (source/dirname).rglob('*') if p.is_file()}
    for target in (clone/dirname).rglob('*'):
        if not target.is_file():continue
        rel=target.relative_to(clone).as_posix()
        if rel not in expected:
            assert target.resolve().is_relative_to(clone)
            backup=out/'old_clone_only'/rel;backup.parent.mkdir(parents=True,exist_ok=True)
            if backup.exists():
                assert backup.read_bytes()==target.read_bytes(),('Existing archive differs',rel)
                target.unlink()
            else:shutil.move(str(target),str(backup))
            archived.append(rel)
    for rel,path in expected.items():
        digest=sha(path);target=clone/rel
        manifest.append(dict(path=rel,sha256=digest,bytes=path.stat().st_size))
        if not target.exists() or sha(target)!=digest:
            target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(path,target);copied.append(rel)
        else:preserved.append(rel)
(out/'production_source_manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
(out/'clone_sync_report.json').write_text(json.dumps(dict(source=str(source),clone=str(clone),sourceFiles=len(manifest),copied=copied,preserved=preserved,archivedCloneOnly=archived),ensure_ascii=False,indent=2),encoding='utf-8')
# Only this browser audio override is intentionally retained; never reuse old whole demo-flow code.
audio='Assets/_UDT3/Scripts/UI/NarrativeSoundPlayer.cs'
shutil.copy2(site/'tools/unity-adapters/Scripts/UI/NarrativeSoundPlayer.cs',clone/audio)
# Save a new auditable build helper, retaining the old helper and its evidence untouched.
helper=(site/'tools/unity-adapters/Scripts/Editor/SitesWebDemoBuild.cs').read_text(encoding='utf-8-sig')
helper=helper.replace('const string ReceiptFile = "sites-web-demo-build-report.json";',
    'const string ReceiptFile = "sites-web-v121-build-report.json";')
helper=helper.replace('string receiptPath = Path.Combine(parent, ReceiptFile);',
    'string receiptPath = Path.Combine("D:/unity/project/UDT3/Review/sites_v121_20261027", ReceiptFile);')
helper=helper.replace('var started = DateTime.UtcNow;',
    'PlayerSettings.companyName = "DefaultCompany";\n            PlayerSettings.productName = "UDT3";\n            PlayerSettings.bundleVersion = "0.1.0-demo.rc5.v121";\n            var started = DateTime.UtcNow;')
helper=helper.replace('public string scope = "Web build only; no browser execution, source-scene save, fixture injection, or gameplay change.";',
    'public string scope = "Latest v121 Web build with isolated browser audio, persistence and telemetry adapters; original source remains unchanged. Browser execution is not verified by this build receipt.";')
stored=site/'tools/unity-adapters/Scripts/Editor/SitesWebDemoBuildV121.cs'
stored.write_text(helper,encoding='utf-8')
target=clone/'Assets/_UDT3/Scripts/Editor/SitesWebDemoBuild.cs';target.write_text(helper,encoding='utf-8')
Path(str(target)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
(out/'browser_override_manifest.json').write_text(json.dumps([dict(path=audio,sha256=sha(clone/audio),purpose='WebGL asynchronous clip readiness'),dict(path='Assets/_UDT3/Scripts/Editor/SitesWebDemoBuild.cs',sha256=sha(target),purpose='Isolated WebGL v121 build helper')],indent=2),encoding='utf-8')
print(json.dumps(dict(sourceFiles=len(manifest),copied=len(copied),unchanged=len(preserved),archivedCloneOnly=len(archived),cloneReady=True)))
