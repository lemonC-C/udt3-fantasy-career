"""Owned-clone sync after root GO. No production edits and no user-save access."""
from pathlib import Path
import hashlib,json,re,shutil
SOURCE=Path('D:/unity/project/UDT3/UDT3');CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
OUT=Path('N:/개인/0게임개발/UDT3/output/multi_quest_implementation_v18_20261021')
assert SOURCE.resolve()!=CLONE.resolve() and not (CLONE/'Temp/UnityLockfile').exists()
def h(data):return hashlib.sha256(data).hexdigest()
manifest=[];changed=[]
for folder in ['Assets','Packages','ProjectSettings']:
 for source in sorted((SOURCE/folder).rglob('*')):
  if not source.is_file():continue
  rel=source.relative_to(SOURCE);data=source.read_bytes();target=CLONE/rel
  manifest.append(dict(path=rel.as_posix(),sha256=h(data),bytes=len(data)))
  if not target.exists() or target.read_bytes()!=data:
   target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(data);changed.append(rel.as_posix())
settings=CLONE/'ProjectSettings/ProjectSettings.asset';backup=OUT/'baseline/clone_settings_before_v18_namespace.bin'
if not backup.exists():backup.write_bytes(settings.read_bytes())
text=settings.read_text(encoding='utf-8-sig');text=re.sub(r'(?m)^  companyName:.*$','  companyName: UDT3_AutomatedAudit',text);text=re.sub(r'(?m)^  productName:.*$','  productName: MultiTrustQuest20261021',text);settings.write_bytes(text.encode('utf-8'))
prior=json.loads(Path('N:/개인/0게임개발/UDT3/output/growth_profile_implementation_v17_20261021/source_sync_manifest.json').read_text(encoding='utf-8-sig'))
adaptations=[]
path=CLONE/'Assets/_UDT3/Scripts/Editor/TrustQuestAudit.cs';content=path.read_text(encoding='utf-8-sig')
for entry in prior['clone_only_audit_adaptations']:
 new=entry['new'].replace('RunState.CurrentSaveVersion == 22','RunState.CurrentSaveVersion == 23')
 assert content.count(entry['old'])==entry['count'];content=content.replace(entry['old'],new)
 adaptations.append(dict(path='Assets/_UDT3/Scripts/Editor/TrustQuestAudit.cs',old=entry['old'],new=new,count=entry['count'],scope='Only wrapper expectation or adversarial current-version fixture; genuine20/21 inputs untouched'))
path.write_bytes(content.encode('utf-8'))
# The existing reflection fixture creates a CURRENT exploration state. Its old internal
# collectedGrassTotal slot is legacy-only in schema2; use the new current slot, preserving the public assertion.
old='Field(s, "collectedGrassTotal", 3)';new='Field(s, "collectedQuantity", 3)'
assert content.count(old)==1;content=content.replace(old,new)
adaptations.append(dict(path='Assets/_UDT3/Scripts/Editor/TrustQuestAudit.cs',old=old,new=new,count=1,scope='Current synthetic schema2 boundary fixture only; legitimate old schema1 fixtures untouched'))
path.write_bytes(content.encode('utf-8'))
path=CLONE/'Assets/_UDT3/Scripts/Editor/ProgressionProfileAudit.cs';content=path.read_text(encoding='utf-8-sig')
for old,new,count in [('RunState.CurrentSaveVersion==22','RunState.CurrentSaveVersion==23',1),('loaded.SaveVersion==22','loaded.SaveVersion==23',1),('s*22','s*23',2)]:
 assert content.count(old)==count,(old,content.count(old));content=content.replace(old,new);adaptations.append(dict(path='Assets/_UDT3/Scripts/Editor/ProgressionProfileAudit.cs',old=old,new=new,count=count,scope='Current schema expectation or adversarial downgrade pattern only'))
path.write_bytes(content.encode('utf-8'))
fixtures=CLONE/'Tools/MultiTrustQuest_20261021/fixtures';fixtures.mkdir(parents=True,exist_ok=True)
for source in (OUT/'fixtures').glob('genuine*.json'):
 target=fixtures/source.name
 if target.exists():assert target.read_bytes()==source.read_bytes(),'Preserve immutable fixture'
 else:target.write_bytes(source.read_bytes())
old=CLONE/'Tools/ProgressionProfile_20261021/fixtures';old.mkdir(parents=True,exist_ok=True)
for name in ['genuine-save20-v12.json','genuine-save21-v14.json']:
 data=(OUT/'fixtures'/name).read_bytes();target=old/name
 if target.exists():assert target.read_bytes()==data
 else:target.write_bytes(data)
record=dict(status='SYNCED_AFTER_ROOT_GO_PRE_COMPILE',source=str(SOURCE),clone=str(CLONE),files=manifest,copied=changed,cloneOnlyAuditAdaptations=adaptations,productionEdited=False,userSaveAccess=False)
destination=OUT/'testing/source_sync_manifest.json'
if destination.exists():
 history=OUT/'testing/sync_history';history.mkdir(exist_ok=True);destination.rename(history/f'sync_{len(list(history.glob("*.json")))+1:02}.json')
destination.write_text(json.dumps(record,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(dict(synced=len(manifest),copied=len(changed),auditAdaptations=len(adaptations),fixtureFiles=len(list(fixtures.glob('genuine*.json')))),ensure_ascii=False))
