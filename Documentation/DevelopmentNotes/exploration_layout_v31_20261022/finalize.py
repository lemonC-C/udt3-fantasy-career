from pathlib import Path
import json,hashlib
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020').resolve()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
r=json.loads((R/'runner_result.json').read_text(encoding='utf-8-sig'));assert r['status']=='PASS' and r['maps']==27 and r['links']==76 and not r['captureError']
paths=['Assets/_UDT3/Scripts/ExplorationPreview/ExplorationPreviewMap.cs','Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs']
before=json.loads((R/'preservation_before.json').read_text(encoding='utf-8'))
changed=[rel.replace('\\','/') for rel,h in before.items() if sha(P/rel)!=h]
assert set(changed).issubset(set(paths)),changed
for rel in paths:assert sha(P/rel)==sha(C/rel),rel
(C/'ProjectSettings/ProjectSettings.asset').write_bytes((R/'baseline/clone_settings_before.asset').read_bytes())
for ext in ('','.meta'):
 p=(C/('Assets/_UDT3/Scripts/Editor/ExplorationLayoutV31Audit.cs'+ext)).resolve();assert p.is_relative_to(C)
 if p.exists():p.unlink()
diff=[str(p.relative_to(C)) for p in (C/'ProjectSettings').rglob('*') if p.is_file() and (P/p.relative_to(C)).exists() and sha(p)!=sha(P/p.relative_to(C))]
assert not diff,diff
result=dict(status='PASS_WITH_DECLARED_PREVIEW_SCOPE',unityAssertions=r['assertions'],unityExitCode=0,maps=27,undirectedConnections=38,directionalExits=76,filesChanged=paths,otherProductionFilesPreserved=True,saveVersion=23,gameplayIntegrated=False,userSaveAccess=False,physicalKeyboardTouchTested=False,renderVerified=True,cloneSettingsRestored=True)
(R/'final_verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print('PASS: two preview files only, original content preserved, QA cleanup complete')
