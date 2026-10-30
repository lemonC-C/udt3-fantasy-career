from pathlib import Path
import json,shutil,hashlib,os
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020');B=R/'baseline';B.mkdir(exist_ok=True)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def atomic(p,d):
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(d);os.replace(t,p);assert p.read_bytes()==d
assert not (B/'production_before.json').exists()
snapshot={str(p.relative_to(P)).replace('\\','/'):sha(p) for f in ('Assets','ProjectSettings','Packages') for p in (P/f).rglob('*') if p.is_file()};atomic(B/'production_before.json',json.dumps(snapshot).encode())
rel='Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs';p=P/rel;b=B/'source'/rel;b.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,b);s=p.read_text('utf-8')
replacements={
'new Vector3(0,1.02f,0),new Vector3(.31f,.31f,.31f)':'new Vector3(0,.86f,0),new Vector3(.48f,.48f,.48f)',
'new Vector3(0,.84f,0),new Vector3(.09f,.065f,.09f)':'new Vector3(0,.62f,0),new Vector3(.13f,.06f,.12f)',
'new Vector3(0,.64f,0),new Vector3(.19f,.23f,.16f)':'new Vector3(0,.48f,0),new Vector3(.27f,.18f,.22f)',
'new Vector3(-.16f,.78f,0)':'new Vector3(-.12f,.565f,0)',
'new Vector3(.16f,.78f,0)':'new Vector3(.12f,.565f,0)',
'new Vector3(0,-.18f,0),new Vector3(.085f,.22f,.085f)':'new Vector3(0,-.105f,0),new Vector3(.11f,.14f,.11f)',
'new Vector3(-.07f,.45f,0)':'new Vector3(-.075f,.32f,0)',
'new Vector3(.07f,.45f,0)':'new Vector3(.075f,.32f,0)',
'new Vector3(0,-.20f,0),new Vector3(.105f,.22f,.105f)':'new Vector3(0,-.12f,0),new Vector3(.135f,.16f,.14f)',
'float swing=Mathf.Sin(gaitPhase)*28*gaitWeight;':'float swing=Mathf.Sin(gaitPhase)*22*gaitWeight;',
'Mathf.Abs(Mathf.Sin(gaitPhase))*.018f*gaitWeight':'Mathf.Abs(Mathf.Sin(gaitPhase))*.010f*gaitWeight',
'Quaternion.Euler(-swing*.8f,0,-12)':'Quaternion.Euler(-swing*.65f,0,-6)',
'Quaternion.Euler(swing*.8f,0,12)':'Quaternion.Euler(swing*.65f,0,6)'}
for old,new in replacements.items():assert old in s,old;s=s.replace(old,new)
atomic(p,s.encode())
settings=C/'ProjectSettings/ProjectSettings.asset';old=settings.read_bytes();assert b'  companyName: DefaultCompany' in old and b'  productName: UDT3' in old;atomic(B/'clone_settings.asset',old)
for f in ('Assets','ProjectSettings','Packages'):
 for src in (P/f).rglob('*'):
  if not src.is_file():continue
  dst=C/src.relative_to(P)
  if not dst.exists() or sha(src)!=sha(dst):dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst)
atomic(settings,old.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: ChibiPlayerV4320261022',1))
atomic(R/'edit_record.json',(json.dumps({'path':rel,'before':sha(b),'after':sha(p),'changes':replacements},ensure_ascii=False,indent=2)+'\n').encode())
print('Only mannequin proportions/attachment and gait amplitude changed. Clone ready; originals backed up.')
