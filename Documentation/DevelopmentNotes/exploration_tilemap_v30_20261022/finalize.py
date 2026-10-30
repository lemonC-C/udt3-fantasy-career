from pathlib import Path
import hashlib,json
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020').resolve()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
report=json.loads((R/'runner_result.json').read_text(encoding='utf-8-sig'));assert report['status']=='PASS' and not report['captureError']
scene='Assets/_UDT3/Scenes/ExplorationTilemapReview.unity'
for rel in (scene,scene+'.meta'):
 assert not (P/rel).exists(),'Refusing to replace an existing scene'
 (P/rel).write_bytes((C/rel).read_bytes())
baseline=json.loads((R/'preservation_before.json').read_text(encoding='utf-8'))
changed=[rel.replace('\\','/') for rel,h in baseline.items() if sha(P/rel)!=h]
allowed={'Assets/_UDT3/Scripts/ExplorationPreview/ExplorationPreviewMap.cs.meta','Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs','Assets/_UDT3/Scripts/Editor/ExplorationTilemapReviewEditor.cs'}
assert set(changed).issubset(allowed),changed
baseNew='Assets/_UDT3/Scripts/ExplorationPreview/'
paths=[str(p.relative_to(P)).replace('\\','/') for p in (P/baseNew).iterdir() if p.is_file()]+['Assets/_UDT3/Scripts/ExplorationPreview.meta','Assets/_UDT3/Scripts/Editor/ExplorationTilemapReviewEditor.cs','Assets/_UDT3/Scripts/Editor/ExplorationTilemapReviewEditor.cs.meta',scene,scene+'.meta']
assert len(paths)==13,len(paths)
for rel in paths:
 assert (C/rel).exists() and sha(P/rel)==sha(C/rel),rel
(C/'ProjectSettings/ProjectSettings.asset').write_bytes((R/'clone_settings_before.asset').read_bytes())
for ext in ('','.meta'):
 p=(C/('Assets/_UDT3/Scripts/Editor/ExplorationTilemapV30Audit.cs'+ext)).resolve();assert p.is_relative_to(C)
 if p.exists():p.unlink()
settings=[str(f.relative_to(C)) for f in (C/'ProjectSettings').rglob('*') if f.is_file() and (P/f.relative_to(C)).exists() and sha(f)!=sha(P/f.relative_to(C))]
assert not settings,settings
result=dict(status='PASS_WITH_DECLARED_PROTOTYPE_SCOPE',unityAssertions=report['assertions'],maps=5,reciprocalExits=10,scene=scene,filesAdded=paths,existingProductionPreserved=True,previewOnly=True,gameSaveAccess=False,gameplayIntegrated=False,renderVerified=True,physicalKeyboardOrTouchTested=False,companySettingsRestored=True)
(R/'final_verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print('PASS: scene installed; thirteen new files only; settings restored; QA runner removed')
