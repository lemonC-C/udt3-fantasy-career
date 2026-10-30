from pathlib import Path
import json,hashlib,uuid
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
existing=['State/ExplorationProgressState.cs','Runtime/ExplorationSaveEnvelope.cs','Runtime/ExplorationSlotSession.cs','Core/TrustQuestDefinition.cs','Debug/HalfMonthPlanPlayTest.TrustQuests.cs','Debug/HalfMonthPlanPlayTest.cs','ExplorationPreview/ExplorationTilemapPreview.cs']
added=['State/ExplorationMapState.cs','Runtime/ManualExplorationSession.cs','UI/ManualExplorationMapView.cs','Debug/HalfMonthPlanPlayTest.ManualExploration.cs']
rows=[]
for n in existing+added:
 rel='Assets/_UDT3/Scripts/'+n;p=P/rel;target=C/rel
 if n in existing:
  backup=R/'baseline/old'/n;backup.parent.mkdir(parents=True,exist_ok=True)
  if not backup.exists():backup.write_bytes(target.read_bytes())
 else:
  meta=p.with_name(p.name+'.meta')
  if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
  assert len(meta.read_text(encoding='utf-8-sig').split('guid: ')[1].splitlines()[0])==32
  (C/(rel+'.meta')).write_bytes(meta.read_bytes())
 target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(p.read_bytes());rows.append(rel)
(R/'installed_sources.json').write_text(json.dumps(dict(existing=existing,added=added,paths=rows),indent=2),encoding='utf-8')
before={str(p.relative_to(P)):hashlib.sha256(p.read_bytes()).hexdigest() for folder in ('Assets','ProjectSettings','Packages') for p in (P/folder).rglob('*') if p.is_file()}
(R/'production_manifest_at_first_compile.json').write_text(json.dumps(before),encoding='utf-8')
settings=C/'ProjectSettings/ProjectSettings.asset';raw=settings.read_bytes();assert b'  companyName: DefaultCompany' in raw and b'  productName: UDT3' in raw
settings.write_bytes(raw.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: ManualExplorationV3220261022',1))
print('Prepared source sync and isolated identity')
