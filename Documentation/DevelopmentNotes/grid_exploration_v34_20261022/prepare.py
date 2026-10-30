from pathlib import Path
import json,hashlib,uuid,shutil
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
baseline=R/'baseline';baseline.mkdir(parents=True,exist_ok=True)
manifest=baseline/'production_before_first_compile.json'
if not manifest.exists():
 data={str(p.relative_to(P)).replace('\\','/'):hashlib.sha256(p.read_bytes()).hexdigest() for f in ('Assets','ProjectSettings','Packages') for p in (P/f).rglob('*') if p.is_file()}
 manifest.write_text(json.dumps(data),encoding='utf-8')
scene='Assets/_UDT3/Scenes/ExplorationTilemapReview.unity';old=P/scene;backup=baseline/'source'/scene;backup.parent.mkdir(parents=True,exist_ok=True)
if not backup.exists():backup.write_bytes(old.read_bytes())
raw=old.read_bytes()
if b'  walkingSpeed: 4' in raw:old.write_bytes(raw.replace(b'  walkingSpeed: 4',b'  walkingSpeed: 5',1))
paths=['Assets/_UDT3/Scripts/UI/ManualExplorationMapView.cs',scene]
paths += [str(p.relative_to(P)).replace('\\','/') for p in (P/'Assets/_UDT3/Scripts/ExplorationPreview').glob('*.cs')]
for rel in paths:
 p=P/rel;meta=Path(str(p)+'.meta')
 if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
 target=C/rel;target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,target);shutil.copy2(meta,Path(str(target)+'.meta'))
settings=C/'ProjectSettings/ProjectSettings.asset';raw=settings.read_bytes();backup=baseline/'clone_settings_before.asset'
if not backup.exists():backup.write_bytes(raw)
assert b'  companyName: DefaultCompany' in raw and b'  productName: UDT3' in raw
settings.write_bytes(raw.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: GridExplorationV3420261022',1))
print('Prepared isolated source sync and tile-review scene timing.')
