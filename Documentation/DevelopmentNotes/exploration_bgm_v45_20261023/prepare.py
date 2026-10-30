from pathlib import Path
import json,hashlib,shutil,uuid,os
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020');B=R/'baseline';B.mkdir(exist_ok=True)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def atomic(p,d):
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(d);os.replace(t,p);assert p.read_bytes()==d
assert not (B/'production_before.json').exists();snapshot={str(p.relative_to(P)).replace('\\','/'):sha(p) for f in ('Assets','ProjectSettings','Packages') for p in (P/f).rglob('*') if p.is_file()};atomic(B/'production_before.json',json.dumps(snapshot).encode())
sources=['Assets/_UDT3/Scripts/UI/FlowScenePresentation.cs','Assets/_UDT3/Scripts/UI/DemoCombatFlow.cs']
for rel in sources:
 b=B/'source'/rel;b.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(P/rel,b)
rel=sources[0];s=(P/rel).read_text('utf-8');anchor='            var combat=flow.GetComponentInChildren<DemoCombatFlow>(true);';assert s.count(anchor)==1
s=s.replace(anchor,'            var explorationMusic=Resources.Load<ExplorationMusicPalette>("ExplorationMusic");\n            if(!coreActive && explorationActive && explorationMusic!=null && explorationMusic.TryForExploration(activeLife.LifeRunState?.ExplorationProgress,out var outingClip,out float outingVolume)){clip=outingClip;volume=outingVolume;}\n'+anchor);atomic(P/rel,s.encode())
rel=sources[1];s=(P/rel).read_text('utf-8');old='clip=demoAudio.battle;return true;';assert s.count(old)==1;s=s.replace(old,'var palette=Resources.Load<ExplorationMusicPalette>("ExplorationMusic");clip=palette!=null?palette.pastureBattle:demoAudio.battle;return true;');atomic(P/rel,s.encode())
settings=C/'ProjectSettings/ProjectSettings.asset';old=settings.read_bytes();assert b'  companyName: DefaultCompany' in old and b'  productName: UDT3' in old;atomic(B/'clone_settings.asset',old)
for f in ('Assets','ProjectSettings','Packages'):
 for src in (P/f).rglob('*'):
  if not src.is_file():continue
  dst=C/src.relative_to(P)
  if not dst.exists() or sha(src)!=sha(dst):dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst)
atomic(settings,old.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: ExplorationBgmV4520261023',1))
folder=C/'Assets/_UDT3/Audio/Bgm/Exploration_v01';assert not folder.exists();folder.mkdir()
def guidmeta(p,folder=False):
 text='fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n'
 if folder:text+='folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n'
 atomic(Path(str(p)+'.meta'),text.encode())
guidmeta(folder,True);manifest=[]
paths=list(Path('N:/개인/0게임개발/UDT3/Sound/Battle/Bgm').glob('*.mp3'))+[Path('N:/개인/0게임개발/UDT3/Sound/탐험-미지의 세계 탐방.mp3')];assert len(paths)==11
for src in paths:
 assert src.is_file();dst=folder/src.name;shutil.copy2(src,dst);guidmeta(dst);assert sha(src)==sha(dst);manifest.append({'source':str(src),'path':str(dst.relative_to(C)).replace('\\','/'),'sha256':sha(dst)})
atomic(R/'audio_sources.json',(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n').encode());atomic(R/'changed_sources.json',json.dumps(sources).encode())
print('Two existing sources backed up;11original MP3 staged byte-identically in owned clone;QA identity verified.')
