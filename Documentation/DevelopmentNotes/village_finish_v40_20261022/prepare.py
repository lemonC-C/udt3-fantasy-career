from pathlib import Path
import hashlib,json,shutil,os
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020');B=R/'baseline';B.mkdir(exist_ok=True)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def atomic(p,data):
 tmp=p.with_name(p.name+'.stage');assert not tmp.exists();tmp.write_bytes(data);os.replace(tmp,p);assert p.read_bytes()==data
assert not (B/'production_before_first_compile.json').exists()
snapshot={str(p.relative_to(P)).replace('\\','/'):sha(p) for d in ('Assets','ProjectSettings','Packages') for p in (P/d).rglob('*') if p.is_file()}
atomic(B/'production_before_first_compile.json',json.dumps(snapshot).encode('utf-8'))
changed=[]
for rel,digest in snapshot.items():
 src=P/rel;dst=C/rel
 if not dst.exists() or sha(dst)!=digest:
  dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst);changed.append(rel)
atomic(B/'clone_synced_from_production.json',json.dumps(changed,ensure_ascii=False,indent=2).encode('utf-8'))
raw=Path('N:/개인/0게임개발/UDT3/Art/Exploration/Village_v01')
for name in ('props.png','return_sign.png'):
 dst=C/('Assets/_UDT3/Art/Exploration/Village_v01/'+name);assert not dst.exists();dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(raw/name,dst);assert sha(dst)==sha(raw/name)
settings=C/'ProjectSettings/ProjectSettings.asset';before=settings.read_bytes();backup=B/'clone_settings_before.asset';assert not backup.exists();atomic(backup,before)
assert b'  companyName: DefaultCompany' in before and b'  productName: UDT3' in before
data=before.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: VillageFinishV4020261022',1)
settings.write_bytes(data);assert settings.read_bytes()==data
atomic(B/'clone_ready.json',json.dumps({'ready':True,'snapshotFiles':len(snapshot),'syncedFiles':len(changed),'product':'VillageFinishV4020261022'}).encode('utf-8'))
print(f'Owned clone preparation COMPLETE; {len(changed)} production paths synced; two new PNGs staged; identity read back.')

