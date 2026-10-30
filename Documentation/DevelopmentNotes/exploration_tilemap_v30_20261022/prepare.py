from pathlib import Path
import hashlib,json,uuid
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
new=['Assets/_UDT3/Scripts/ExplorationPreview/ExplorationPreviewJoystick.cs','Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs','Assets/_UDT3/Scripts/ExplorationPreview/ExplorationPreviewMap.cs','Assets/_UDT3/Scripts/ExplorationPreview/ExplorationPreviewTheme.cs','Assets/_UDT3/Scripts/Editor/ExplorationTilemapReviewEditor.cs']
for rel in new:
 assert (P/rel).exists(),rel
 meta=P/(rel+'.meta')
 if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
folder=P/'Assets/_UDT3/Scripts/ExplorationPreview';meta=folder.with_name(folder.name+'.meta')
if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n',encoding='utf-8')
baseline={str(f.relative_to(P)):hashlib.sha256(f.read_bytes()).hexdigest() for name in ('Assets','ProjectSettings','Packages') for f in (P/name).rglob('*') if f.is_file()}
(R/'preservation_before.json').write_text(json.dumps(baseline),encoding='utf-8')
for rel in new+[x+'.meta' for x in new]+['Assets/_UDT3/Scripts/ExplorationPreview.meta','Assets/_UDT3/Scripts/State/ExplorationProgressState.cs','Assets/_UDT3/Scripts/Editor/TrustQuestAudit.cs']:
 target=C/rel;target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes((P/rel).read_bytes())
s=C/'ProjectSettings/ProjectSettings.asset';raw=s.read_bytes();assert b'  companyName: DefaultCompany' in raw and b'  productName: UDT3' in raw
(R/'clone_settings_before.asset').write_bytes(raw)
s.write_bytes(raw.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: ExplorationTilemapV3020261022',1))
print('Prepared isolated preview clone')
