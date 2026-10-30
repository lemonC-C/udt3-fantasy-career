from pathlib import Path
import json,shutil,hashlib,os
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020');B=R/'baseline';B.mkdir(exist_ok=True)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def atomic(p,d):
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(d);os.replace(t,p);assert p.read_bytes()==d
assert not (B/'production_before.json').exists()
snapshot={str(p.relative_to(P)).replace('\\','/'):sha(p) for f in ('Assets','ProjectSettings','Packages') for p in (P/f).rglob('*') if p.is_file()};atomic(B/'production_before.json',json.dumps(snapshot).encode())
rel='Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs';p=P/rel;b=B/'source'/rel;b.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,b);s=p.read_text('utf-8')
changes={
'new Vector3(0,.86f,0),new Vector3(.48f,.48f,.48f)':'new Vector3(0,.776f,0),new Vector3(.48f,.48f,.48f)',
'new Vector3(0,.62f,0),new Vector3(.13f,.06f,.12f)':'new Vector3(0,.536f,0),new Vector3(.13f,.06f,.12f)',
'new Vector3(0,.48f,0),new Vector3(.27f,.18f,.22f)':'new Vector3(0,.396f,0),new Vector3(.27f,.18f,.22f)',
'new Vector3(-.12f,.565f,0)':'new Vector3(-.12f,.481f,0)',
'new Vector3(.12f,.565f,0)':'new Vector3(.12f,.481f,0)',
'new Vector3(-.075f,.32f,0)':'new Vector3(-.075f,.236f,0)',
'new Vector3(.075f,.32f,0)':'new Vector3(.075f,.236f,0)',
'new Vector3(0,-.12f,0),new Vector3(.135f,.16f,.14f)':'new Vector3(0,-.084f,0),new Vector3(.135f,.112f,.14f)'}
for old,new in changes.items():assert old in s,old;s=s.replace(old,new)
atomic(p,s.encode());atomic(R/'edit_record.json',(json.dumps({'path':rel,'before':sha(b),'after':sha(p),'changes':changes,'legLengthBefore':.32,'legLengthAfter':.224,'ratio':.7,'footHeightUnchanged':.04},ensure_ascii=False,indent=2)+'\n').encode())
settings=C/'ProjectSettings/ProjectSettings.asset';old=settings.read_bytes();assert b'  companyName: DefaultCompany' in old and b'  productName: UDT3' in old;atomic(B/'clone_settings.asset',old)
for f in ('Assets','ProjectSettings','Packages'):
 for src in (P/f).rglob('*'):
  if not src.is_file():continue
  dst=C/src.relative_to(P)
  if not dst.exists() or sha(src)!=sha(dst):dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst)
atomic(settings,old.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: ShortLegsV4420261023',1))
qa=(R.parent/'chibi_player_v43_20261022/ChibiPlayerV43Audit.cs.txt').read_text('utf-8').replace('ChibiPlayerV43','ShortLegsV44').replace('ShortLegsV4420261022','ShortLegsV4420261023').replace('chibi_player_v43_20261022','short_legs_v44_20261023')
atomic(R/'ShortLegsV44Audit.cs.txt',qa.encode());dst=C/'Assets/_UDT3/Scripts/Editor/ShortLegsV44Audit.cs';assert not dst.exists();shutil.copy2(R/'ShortLegsV44Audit.cs.txt',dst)
print('Legs exactly70%;upper body lowered to preserve feet and attachments. Owned clone ready.')
