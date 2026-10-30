from pathlib import Path
import hashlib,json,shutil,uuid,os

SITE=Path(__file__).resolve().parents[1]
CLONE=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/Project')
EXPECTED='d:/codexdata/temp/udt3-sites-web-20261019/project'
assert CLONE.resolve().as_posix().lower()==EXPECTED
assert (CLONE/'Assets/_UDT3/Scripts/Runtime/DemoActivityTendency.cs').exists(),'Latest v121 source must be synced first.'
out=Path(os.environ.get('UDT3_SITES_EVIDENCE_DIR','D:/unity/project/UDT3/Review/sites_v121_20261027'));out.mkdir(parents=True,exist_ok=True)
files={
 'Scripts/Runtime/SitesGameplayTelemetryBridge.cs':'Assets/_UDT3/Scripts/Runtime/SitesGameplayTelemetryBridge.cs',
 'Plugins/WebGL/SitesGameplayTelemetry.jslib':'Assets/_UDT3/Plugins/WebGL/SitesGameplayTelemetry.jslib',
 'Scripts/Editor/SitesGameplayTelemetryBridgeAudit.cs':'Assets/_UDT3/Scripts/Editor/SitesGameplayTelemetryBridgeAudit.cs'}
rows=[]
for source,relative in files.items():
    src=SITE/'tools/unity-adapters'/source;dst=CLONE/relative;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst)
    meta=Path(str(dst)+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-sites-v121/'+relative).hex+'\n',encoding='utf-8')
    rows.append(dict(source=str(src),target=str(dst),sha256=hashlib.sha256(dst.read_bytes()).hexdigest()))
target=CLONE/'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs'
text=target.read_text(encoding='utf-8-sig')
needle='            bool saved = RunStateFileStore.TrySave(lifeRunState, LifeSavePath, out _);'
hook='''
#if UNITY_WEBGL && !UNITY_EDITOR
            if (saved) UDT3.Runtime.SitesGameplayTelemetryBridge.Emit(lifeRunState, reason);
#endif'''
if 'SitesGameplayTelemetryBridge.Emit(lifeRunState, reason)' not in text:
    assert text.count(needle)==1,'Expected exactly one canonical save checkpoint.'
    before=out/'telemetry_before/HalfMonthPlanPlayTest.cs';before.parent.mkdir(parents=True,exist_ok=True)
    if not before.exists():shutil.copy2(target,before)
    target.write_text(text.replace(needle,needle+hook),encoding='utf-8')
else:assert text.count('SitesGameplayTelemetryBridge.Emit(lifeRunState, reason)')==1
rows.append(dict(target=str(target),sha256=hashlib.sha256(target.read_bytes()).hexdigest(),hook='successful local save only'))
(out/'telemetry_install.json').write_text(json.dumps(dict(scope='Owned WebGL clone only; desktop source unchanged',files=rows),indent=2),encoding='utf-8')
print('Installed sanitized consent-gated telemetry adapters and one successful-save hook in the owned WebGL clone.')
