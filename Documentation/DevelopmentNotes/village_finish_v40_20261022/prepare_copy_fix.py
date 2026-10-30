from pathlib import Path
import hashlib,json,shutil,os
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def atomic(p,data):
 tmp=p.with_name(p.name+'.stage');assert not tmp.exists();tmp.write_bytes(data);os.replace(tmp,p);assert p.read_bytes()==data
qa=json.loads((R/'visual_runner_result.json').read_text('utf-8'));assert qa['status']=='PASS' and qa['assertions']==439
A=R/'attempt2_pass_before_copy_fix';assert not A.exists();A.mkdir()
for name in ('VillageFinishV40Build.cs.txt','VillageFinishV40Audit.cs.txt','visual_runner_result.json','theme_build_result.json','owned_unity_pid.txt'):
 shutil.copy2(R/name,A/name)
shutil.copy2('D:/CodexData/temp/village-finish-v40-attempt2.log',A/'unity.log')
save=Path(qa['savePath']);owned=Path('C:/Users/미디어사역자/AppData/LocalLow/UDT3_AutomatedAudit/VillageFinishV4020261022').resolve()
assert save.resolve().is_relative_to(owned) and save.name=='game_flow_prototype_slot0.json'
settings=(C/'ProjectSettings/ProjectSettings.asset').read_text('utf-8');assert '  companyName: UDT3_AutomatedAudit' in settings and '  productName: VillageFinishV4020261022' in settings
for p in (save,Path(str(save)+'.bak'),Path(str(save)+'.tmp')):
 if p.exists():
  assert p.resolve().is_relative_to(owned);shutil.copy2(p,A/p.name);p.unlink()
rel='Assets/_UDT3/Data/System/ActivityPlanCatalog.asset';src=P/rel;backup=R/'baseline/source'/rel
assert not backup.exists();backup.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,backup)
old='서쪽 초장을 돌아보고 확보한 물품을 보관했다.'.encode('utf-8');new='탐방을 마치고 마을로 돌아왔다.'.encode('utf-8')
data=src.read_bytes();assert data.count(old)==1
atomic(src,data.replace(old,new));assert src.read_bytes().replace(new,old)==backup.read_bytes()
shutil.copy2(src,C/rel);assert sha(src)==sha(C/rel)
atomic(R/'copy_fix.json',(json.dumps({'path':rel,'backup':str(backup),'before':sha(backup),'after':sha(src),'old':old.decode(),'new':new.decode(),'reason':'All exploration regions reuse a legacy exploration activity; location-specific static result incorrectly says WestPasture. Generic result preserves Inspector authoring and avoids invented travel.'},ensure_ascii=False,indent=2)+'\n').encode('utf-8'))
print('Archived attempt2 PASS evidence and exact owned QA save. Replaced one static result sentence; activity IDs and gameplay preserved. Clone ready for audit-only repeat.')
