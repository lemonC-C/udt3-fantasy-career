from pathlib import Path
import json,hashlib,shutil,subprocess,sys,uuid,os

ROOT=Path(__file__).resolve().parent
SOURCE=Path('D:/unity/project/UDT3/UDT3').resolve()
CLONE=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/Project').resolve()
SITE=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019').resolve()
OUTPUT=CLONE.parent/'WebBuildV122Compact_20261028'
assert CLONE!=SOURCE and (CLONE/'ProjectSettings/ProjectVersion.txt').is_file()
assert not OUTPUT.exists(), 'Keep previous build outputs intact'
assert not (ROOT/'source-manifest.json').exists(), 'Do not overwrite the source freeze'
assert not (CLONE/'Assets/_WebDemoExcluded').exists(), 'Clone already has an optimization; inspect before synchronizing'

def sha(p):
    with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()

manifest=[];copied=[]
for folder in ['Assets','Packages','ProjectSettings']:
    for p in sorted((SOURCE/folder).rglob('*')):
        if not p.is_file():continue
        rel=p.relative_to(SOURCE).as_posix();digest=sha(p)
        manifest.append({'path':rel,'sha256':digest,'bytes':p.stat().st_size})
        if folder=='ProjectSettings' and rel!='ProjectSettings/EditorBuildSettings.asset':continue
        target=CLONE/rel
        if not target.exists() or sha(target)!=digest:
            target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,target);copied.append(rel)
(ROOT/'source-manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
for name in ['install-web-platform.py','install-gameplay-telemetry.py','install-web-name-input.py']:
    subprocess.run([sys.executable,str(SITE/'tools'/name)],cwd=SITE,check=True,env={**os.environ,'UDT3_SITES_EVIDENCE_DIR':str(ROOT)})
for name in ['PruneDemoMedia.cs','WebMediaImportOptimizer.cs','WebSizeBuild.cs']:
    target=CLONE/'Assets/_UDT3/Scripts/Editor'/name
    target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ROOT/name,target)
    meta=Path(str(target)+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-web-size-'+name).hex+'\n',encoding='utf-8')
# Retain the currently published host and loader metadata for a reproducible fallback.
for p in (SITE/'web-host').rglob('*'):
    if not p.is_file():continue
    rel=p.relative_to(SITE/'web-host')
    if p.suffix!='.js' and len(rel.parts)>1:continue
    target=ROOT/'retained-host'/rel;target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,target)
(ROOT/'preparation.json').write_text(json.dumps({'source':str(SOURCE),'clone':str(CLONE),'output':str(OUTPUT),'source_files':len(manifest),'copied':copied,'product_version':'0.1.4-demo.rc5.v122','gameplay_changes':False,'host_statistics_consent_default':False},ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'source_files':len(manifest),'copied_files':len(copied),'output':str(OUTPUT)}))
