from pathlib import Path
import json,shutil,os,hashlib
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020');A=R/'attempt1_pass_before_build_resource_fix';assert not A.exists();A.mkdir()
def atomic(p,d):
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(d);os.replace(t,p);assert p.read_bytes()==d
q=json.loads((R/'visual_runner_result.json').read_text('utf-8'));assert q['status']=='PASS'
for name in ('visual_runner_result.json','final_verification.json','changes.json','RemainingMapsV42Audit.cs.txt','owned_unity_pid.txt','구현_검수_보고.md'):
 shutil.copy2(R/name,A/name)
shutil.copy2('D:/CodexData/temp/remaining-maps-v42-attempt1.log',A/'unity.log')
rel='Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs';shutil.copy2(P/rel,A/'tested_renderer.cs.txt')
oldPath='Assets/_UDT3/Art/Exploration/WhiteMannequin.shader';newPath='Assets/_UDT3/Resources/Exploration/WhiteMannequin.shader'
for suffix in ('','.meta'):
 src=P/(oldPath+suffix);dst=P/(newPath+suffix);assert src.resolve().is_relative_to(P.resolve()) and src.exists() and not dst.exists();shutil.copy2(src,dst);assert src.read_bytes()==dst.read_bytes();src.unlink()
 s=C/(oldPath+suffix);assert s.resolve().is_relative_to(C.resolve()) and s.exists() and s.read_bytes()==dst.read_bytes();s.unlink();shutil.copy2(dst,C/(newPath+suffix))
text=(P/rel).read_text('utf-8');old='var shader=Shader.Find("UDT3/Exploration/WhiteMannequin");';new='var shader=Resources.Load<Shader>("Exploration/WhiteMannequin") ?? Shader.Find("UDT3/Exploration/WhiteMannequin");';assert text.count(old)==1;atomic(P/rel,text.replace(old,new).encode());shutil.copy2(P/rel,C/rel)
changes=json.loads((R/'changes.json').read_text('utf-8'));changes['newFiles']=[newPath,newPath+'.meta'];atomic(R/'changes.json',(json.dumps(changes,indent=2)+'\n').encode())
owned=Path('C:/Users/미디어사역자/AppData/LocalLow/UDT3_AutomatedAudit/RemainingMapsV4220261022').resolve();save=Path(q['savePath']);assert save.resolve().is_relative_to(owned)
for p in (save,Path(str(save)+'.bak'),Path(str(save)+'.tmp')):
 if p.exists():assert p.resolve().is_relative_to(owned);shutil.copy2(p,A/p.name);p.unlink()
settings=C/'ProjectSettings/ProjectSettings.asset';old=settings.read_bytes();assert old==(R/'baseline/clone_settings.asset').read_bytes();atomic(settings,old.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: RemainingMapsV4220261022',1))
for name in ('RemainingMapsV42Audit','LegacyMapV41','LegacyMapV40'):
 dst=C/('Assets/_UDT3/Scripts/Editor/'+name+'.cs');assert not dst.exists();shutil.copy2(R/(name+'.cs.txt'),dst)
print('First PASS evidence preserved. Shader included via Resources and explicit load; own QA save archived; retry ready.')
