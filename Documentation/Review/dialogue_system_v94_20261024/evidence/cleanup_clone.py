from pathlib import Path
import shutil,json,hashlib
clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020').resolve();e=Path('D:/Temp/UDT3DialogueV94Evidence');assert str(clone)=='D:\\Temp\\UDT3TrustQuestAudit_20261020'
for p in (e/'release_smoke_before').rglob('*.cs'):shutil.copyfile(p,clone/p.relative_to(e/'release_smoke_before'))
for p in (e/'clone_settings_before').iterdir():
 if p.is_file():shutil.copyfile(p,clone/'ProjectSettings'/p.name)
removed=[]
for name in ['WindowsV94Build.cs','WindowsV94ReleaseBuild.cs','WindowsV94ApprovedBuild.cs']:
 p=clone/'Assets/_UDT3/Scripts/Editor'/name
 for q in [p,p.with_suffix('.cs.meta')]:
  if q.exists():assert q.resolve().is_relative_to(clone);q.unlink();removed.append(str(q))
r=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts');changed=json.loads((e/'changed_files.json').read_text());same=all((r/p).read_bytes()==(clone/'Assets/_UDT3/Scripts'/p).read_bytes()for p in changed)
assert same
result=dict(settingsRestored=True,cloneSmokeSourcesRestored=True,temporaryBuildersRemoved=removed,productionAndCloneSourcesMatch=same,sourceCount=len(changed));(e/'cleanup_source_receipt.json').write_text(json.dumps(result,indent=2),encoding='utf-8');print(result)

