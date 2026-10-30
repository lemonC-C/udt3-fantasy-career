from pathlib import Path
import hashlib,json,shutil
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
B=R/'baseline';B.mkdir(exist_ok=True)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
assert not (B/'production_before_first_compile.json').exists()
snapshot={str(p.relative_to(P)).replace('\\','/'):sha(p) for d in ('Assets','ProjectSettings','Packages') for p in (P/d).rglob('*') if p.is_file()}
(B/'production_before_first_compile.json').write_text(json.dumps(snapshot),encoding='utf-8')
changed=[]
for rel,digest in snapshot.items():
 src=P/rel;dst=C/rel
 if not dst.exists() or sha(dst)!=digest:
  dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst);changed.append(rel)
(B/'clone_synced_from_production.json').write_text(json.dumps(changed,ensure_ascii=False,indent=2),encoding='utf-8')
raw=Path('N:/개인/0게임개발/UDT3/Art/Exploration')
for rel in ('Wilderness_v01/ground.png','Wilderness_v01/props.png','DividedSea_v01/water.png','DividedSea_v01/props.png'):
 dst=C/('Assets/_UDT3/Art/Exploration/'+rel);assert not dst.exists();dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(raw/rel,dst)
settings=C/'ProjectSettings/ProjectSettings.asset';before=settings.read_bytes();backup=B/'clone_settings_before.asset';assert not backup.exists();backup.write_bytes(before)
assert b'  companyName: DefaultCompany' in before and b'  productName: UDT3' in before
settings.write_bytes(before.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: WildernessSeaV3720261022',1))
print(f'Owned clone prepared; {len(changed)} changed production paths synced;4newPNGs staged.')
