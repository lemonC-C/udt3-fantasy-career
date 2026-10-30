from pathlib import Path
import hashlib,json,shutil
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
B=R/'baseline';B.mkdir(exist_ok=True)
snap=B/'production_before_first_compile.json'
if not snap.exists():
 snap.write_text(json.dumps({str(p.relative_to(P)).replace('\\','/'):hashlib.sha256(p.read_bytes()).hexdigest() for f in ('Assets','ProjectSettings','Packages') for p in (P/f).rglob('*') if p.is_file()}),encoding='utf-8')
source=['Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ManualExploration.cs','Assets/_UDT3/Scripts/Runtime/ManualExplorationSession.cs','Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs','Assets/_UDT3/Scripts/UI/LifeMenuView.cs']
for s in source:
 for suffix in ('','.meta'):
  src=P/(s+suffix);dst=C/(s+suffix);assert src.exists();shutil.copy2(src,dst)
png=C/'Assets/_UDT3/Art/Exploration/ForestEasy_v01/props.png';png.parent.mkdir(parents=True,exist_ok=True)
assert not png.exists();shutil.copy2(Path('N:/개인/0게임개발/UDT3/Art/Exploration/ForestEasy_v01/props.png'),png)
settings=C/'ProjectSettings/ProjectSettings.asset';before=settings.read_bytes();backup=B/'clone_settings_before.asset'
assert not backup.exists();backup.write_bytes(before)
assert b'  companyName: DefaultCompany' in before and b'  productName: UDT3' in before
settings.write_bytes(before.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: ReturnV3520261022',1))
print('Owned clone prepared; new forest sheet staged non-destructively.')
