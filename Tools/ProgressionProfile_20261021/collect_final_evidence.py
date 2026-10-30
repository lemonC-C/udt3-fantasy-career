"""Collect owned audit artifacts and verify the closed clone against the production snapshot."""
from pathlib import Path
import json, hashlib, shutil, subprocess
SOURCE=Path('D:/unity/project/UDT3/UDT3')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
OUT=Path('N:/개인/0게임개발/UDT3/output/growth_profile_implementation_v17_20261021')
V=OUT/'validation'; V.mkdir(exist_ok=True)
def digest(data): return hashlib.sha256(data).hexdigest()
def write(path,value): path.write_text(json.dumps(value,ensure_ascii=False,indent=2),encoding='utf-8')
processes=subprocess.run(['powershell','-NoProfile','-Command',"$p=Get-CimInstance Win32_Process -Filter \"Name = 'Unity.exe'\" | Where-Object {$_.CommandLine -like '*-projectPath*D:/Temp/UDT3TrustQuestAudit_20261020*'}; @($p | Select-Object -ExpandProperty ProcessId) | ConvertTo-Json -Compress"],capture_output=True,text=True,encoding='utf-8',errors='replace',check=True).stdout.strip()
owned=json.loads(processes) if processes else []
if not isinstance(owned,list):owned=[owned]
assert not owned, f'Owned clone Editor is still open: {owned}'
assert not (CLONE/'Temp/UnityLockfile').exists()
manifest=json.loads((OUT/'source_sync_manifest_final.json').read_text(encoding='utf-8-sig'))
# Restore only the closed disposable clone. Production settings are never written.
restored=[]
for record in manifest['source_files']:
    if not record['path'].startswith('ProjectSettings/'): continue
    source=SOURCE/record['path'];data=source.read_bytes()
    assert digest(data)==record['sha256'], 'Production settings changed since the final sync.'
    target=CLONE/record['path'];target.write_bytes(data)
    restored.append(dict(path=record['path'],sha256=digest(data)))
backup=OUT/'clone_project_settings_before_namespace.bin'
assert (CLONE/'ProjectSettings/ProjectSettings.asset').read_bytes()==backup.read_bytes()
write(V/'clone_settings_restored.json',dict(status='PASS',clone=str(CLONE),closed=True,ownedEditorPids=owned,
    baselineSha256=digest(backup.read_bytes()),restoredSha256=digest((CLONE/'ProjectSettings/ProjectSettings.asset').read_bytes()),
    restored=restored,productionSettingsWritten=False,
    note='The clone is closed. Future tests must establish a dedicated company/product before entering Play; it was never launched after this restoration.'))

for rel in ['ProgressionProfileEvidence/progression-profile-audit.json','ExplorationCombatAdapterEvidence/adapter-audit.json']:
    shutil.copyfile(CLONE/rel,V/Path(rel).name)
logs=V/'logs';logs.mkdir(exist_ok=True)
for file in Path('D:/CodexData/temp/UDT3-ProgressionProfile-20261021').glob('*.log'): shutil.copyfile(file,logs/file.name)
oldStart=V/'final_execution_start.json'
if oldStart.exists():
    prior=json.loads(oldStart.read_text(encoding='utf-8-sig'))
    if prior.get('pid')==39040:
        history=V/'first_run'/'execution_start_before_ui_fix.json';history.parent.mkdir(exist_ok=True)
        if not history.exists(): shutil.copyfile(oldStart,history)
    write(oldStart,dict(pid=86000,startedUtc=None,startedUtcEvidence='Not captured; not inferred.',
        log='D:/CodexData/temp/UDT3-ProgressionProfile-20261021/unity-profile-ui-fix-final.log',
        scope='Final production source after activity token line-wrap correction',matchingExitReceipt='final_execution_exit.json'))

# Exact production code/data identity excludes test-only Editor audit adaptations.
entries=[]; bad=[]
for record in manifest['source_files']:
    rel=record['path']; source=SOURCE/rel; target=CLONE/rel
    if rel.startswith('Tools/'): continue
    content=source.read_bytes(); expected=content
    if rel=='Assets/_UDT3/Scripts/Editor/TrustQuestAudit.cs':
        text=content.decode('utf-8-sig').replace('\r\n','\n')
        for change in manifest['clone_only_audit_adaptations']:
            assert text.count(change['old'])==change['count']
            text=text.replace(change['old'],change['new'])
        expected=text.replace('\n','\r\n').encode('utf-8')
    match=target.exists() and target.read_bytes()==expected
    item=dict(path=rel,sourceSha256=digest(content),cloneSha256=digest(target.read_bytes()) if target.exists() else None,
        expectedMatch=match,cloneOnlyAuditAdaptation=rel=='Assets/_UDT3/Scripts/Editor/TrustQuestAudit.cs')
    entries.append(item)
    if not match:bad.append(item)
assert not bad,bad
production=[e for e in entries if e['path'].endswith('.cs') and '/Scripts/Editor/' not in e['path'] or e['path'].startswith('Assets/_UDT3/Resources/Growth/')]
assert all(e['sourceSha256']==e['cloneSha256'] for e in production)
write(V/'post_ui_source_manifest.json',dict(status='PASS',source=str(SOURCE),clone=str(CLONE),files=entries,
    productionCodeAndGrowthDefinitionFiles=len(production),productionCodeAndGrowthDefinitionExactMatch=True,
    explicitCloneAuditAdaptations=manifest['clone_only_audit_adaptations'],cloneAuditNewlineNormalization='LF to CRLF in TrustQuestAudit.cs only',
    cloneOnlyVisualHelper='Assets/_UDT3/Scripts/Editor/ProgressionProfileVisualControl.cs',
    helperSha256=digest((CLONE/'Assets/_UDT3/Scripts/Editor/ProgressionProfileVisualControl.cs').read_bytes()),
    originalEditorControlled=False,userSaveAccess=False))

selected={
 'current':['101_current_nextxp_1280.png','301_current_training16_fixed_1280.png','304_current_dido40_fixed_1280.png'],
 'legacy':['201_legacy_nextxp_1280.png','302_legacy_training8_fixed_1280.png','303_legacy_dido20_fixed_1280.png']}
captures=[];historical=[]
for variant in ['current','legacy']:
    folder=Path('D:/CodexData/temp/UDT3-ProgressionProfileVisual-20261021-'+variant)
    destination=V/'native_ui'/variant; (destination/'screenshots').mkdir(parents=True,exist_ok=True)
    for file in (folder/'screenshots').glob('*.png'):
        shutil.copyfile(file,destination/'screenshots'/file.name)
        item=dict(variant=variant,name=file.name,original=str(file),copy=str(destination/'screenshots'/file.name),sha256=digest(file.read_bytes()),
            receipt=str(destination/file.with_suffix('.json').name))
        if file.name in selected[variant]:captures.append(item)
        else:
            item['scope']='Transition capture excluded from final review' if file.name.startswith('103_') else 'Historical before one-line correction; not a final display PASS'
            historical.append(item)
    shutil.copyfile(folder/'fixture_receipt.json',destination/'fixture_receipt.json')
    shutil.copyfile(folder/'initial_fixture_save.json',destination/'initial_fixture_save.json')
    shutil.copyfile(folder/'executed-command-ids.txt',destination/'executed-command-ids.txt')

snapshot=json.loads((V/'native_ui/current/305_training_local_rect_diagnostic.json').read_text(encoding='utf-8-sig'))
tokens=[t for t in snapshot['texts'] if t['visible'] and '/DrawGrowthActivityCards/' in t['path'] and
    (' XP' in t['text'] or t['text'].startswith('기력 ') or t['text'].startswith('피로 '))]
geometry=[{k:t[k] for k in ['path','text','fontSize','rectTransformRect','canvasScaleFactor','preferredWidth','preferredHeight','screenRect','textGeometryRect','preferredHeightFits','textGeometryFits','horizontalOverflow','hasRectMask']}
    for t in tokens if not t['textGeometryFits']]
write(V/'native_ui_review.json',dict(status='PASS_PROFILE_VALUES_AND_LIMITED_NATIVE_MENU_REVIEW',viewport='1280x720',finalCaptures=captures,
    historicalCaptures=historical,activityCardTextFits=snapshot['activityCardTextFits'],currentTrainingTokens=len(tokens),
    currentTrainingPreferredHeightPass=sum(t['preferredHeightFits'] for t in tokens),currentTrainingGeometryNonPass=geometry,
    geometryWholePassClaimed=False,pixelClippingOrRowOverlapObservedInFinalCaptures=False,
    fieldUnits='rectTransformRect/preferredWidth/textGeometryRect are measured Canvas/local values; screenRect is pixels. Native TextGeometry tolerance=2 local units.',
    scope='Explicit profile-bound initial fixtures, Gold200 and guide-complete tags; actual in-game menu rendering and EventSystem pointer clicks. Not a natural new-game tutorial, combat, full campaign, or continuous-motion playthrough.',
    userSaveAccess=False,productionEditorControlled=False))
print(json.dumps(dict(status='PASS',apiReport=str(V/'progression-profile-audit.json'),postUiManifest=str(V/'post_ui_source_manifest.json'),finalPngCount=len(captures),historicalPngCount=len(historical),productionMatches=len(production),ownedEditors=owned),ensure_ascii=False))
