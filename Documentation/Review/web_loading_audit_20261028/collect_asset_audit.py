from pathlib import Path
import re,json,collections,hashlib
from PIL import Image

ROOT=Path('D:/unity/project/UDT3/UDT3')
OUT=Path(__file__).resolve().parent
LOG=Path('D:/unity/project/UDT3/Review/manuscript_review_v122_20261028/web-build.log')
BUILD=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/WebBuildV122Manuscripts_20261028/Build')
text=LOG.read_text(encoding='utf-8',errors='replace')
assets=[]
pattern=re.compile(r'^\s*([\d.]+)\s+(mb|kb|b)\s+([\d.]+)%\s+((?:Assets|Packages)/.+)$',re.I|re.M)
for m in pattern.finditer(text):
    n=float(m.group(1));unit=m.group(2).lower();path=m.group(4).strip()
    mult={'mb':1024**2,'kb':1024,'b':1}[unit]
    assets.append({'path':path,'log_size':n,'log_unit':unit,'approx_bytes_from_rounded_log':round(n*mult),'build_percent':float(m.group(3))})
def group(p):
    prefixes=[('Assets/_UDT3/Art/BG/','Seasonal and prologue backgrounds'),('Assets/_UDT3/Art/NPC/','NPC and friends portraits'),('Assets/_UDT3/Art/Exploration/','Exploration graphics'),('Assets/_UDT3/Resources/VisitMap/','World map graphics'),('Assets/_UDT3/Resources/ActivityIllustrations/','Activity illustrations'),('Assets/_UDT3/Audio/Bgm/Exploration_v01/','Exploration music'),('Assets/_UDT3/Audio/','Other audio'),('Assets/_UDT3/Resources/ManuscriptReview/','Manuscript review catalog'),('Assets/_UDT3/Resources/MemoryCardArt/','Memory card art'),('Assets/_UDT3/Art/Title/','Title art')]
    return next((name for prefix,name in prefixes if p.startswith(prefix)),'Other')
groups=collections.defaultdict(lambda:{'count':0,'approx_uncompressed_bytes_from_rounded_log':0})
for a in assets:
    g=groups[group(a['path'])];g['count']+=1;g['approx_uncompressed_bytes_from_rounded_log']+=a['approx_bytes_from_rounded_log']
groups=dict(sorted(groups.items(),key=lambda x:-x[1]['approx_uncompressed_bytes_from_rounded_log']))
suffixes=['.data.unityweb','.wasm.unityweb','.framework.js.unityweb','.loader.js']
files=[{'name':p.name,'bytes':p.stat().st_size,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for suffix in suffixes for p in BUILD.glob('*'+suffix)]
for a in assets[:80]:
    p=ROOT/a['path']
    if p.is_file():
        a['source_file_bytes']=p.stat().st_size
        if p.suffix.lower() in ['.png','.jpg','.tga']:
            with Image.open(p) as im:a['source_dimensions']=list(im.size)
meta_examples=[]
for rel in ['Assets/_UDT3/Art/NPC/DemoPastelLine_20261011/Idro/Idro_01_Normal.png','Assets/_UDT3/Art/BG/도서관 여름.png','Assets/_UDT3/Resources/VisitMap/BaseWide.png','Assets/_UDT3/Resources/ActivityIllustrations/Anonymous/ACT_TRAIN_SELF_STAMINA_BASIC.png']:
    t=(ROOT/(rel+'.meta')).read_text(encoding='utf-8')
    platform=[]
    for block in re.split(r'(?=  - serializedVersion: 4\n    buildTarget:)',t):
        target=re.search(r'buildTarget: (.+)',block)
        if target:platform.append({k:re.search(r'\b'+k+r': (.+)',block).group(1) for k in ['buildTarget','maxTextureSize','textureFormat','textureCompression','compressionQuality','overridden'] if re.search(r'\b'+k+r': (.+)',block)})
    meta_examples.append({'path':rel,'platforms':platform})
report={'scope':'Read-only asset audit; no source/build/site modifications','source_project':str(ROOT),'log':str(LOG),'unity':'6000.6.0f1','published_manifest_total_bytes':539730724,'download_files':files,'initial_data_fraction':next(x['bytes'] for x in files if x['name'].endswith('.data.unityweb'))/539730724,'build_log_categories':{'textures_mib_rounded':759.2,'sounds_mib_rounded':127.1,'other_assets_mib_rounded':9.8,'user_total_mib_rounded':897.2,'complete_build_mib_rounded':560.4},'build_flags':{'compression':'Gzip','decompressionFallback':True,'developmentBuild':False,'dataCaching':True,'stripEngineCode':True,'sceneCount':14},'asset_row_count':len(assets),'groups_approximate_uncompressed':groups,'top_assets':assets[:80],'all_log_assets':assets,'texture_importer_examples':meta_examples,'reference_evidence':[{'owner':'Assets/_UDT3/Resources/Prologue/ReturnDayPortraits.asset','behavior':'All NPC portraits, four seasonal backgrounds per NPC, and NPC BGM are direct serialized references in one Resources catalog.'},{'owner':'Assets/_UDT3/Resources/ActivityPresentationMedia.asset','behavior':'Four seasonal sprite references for training and three friend activity backgrounds.'},{'owner':'Assets/_UDT3/Resources/ExplorationMusic.asset','behavior':'Exploration BGM and 12 region battle tracks serialized references; included despite exploration disabled in demo.'},{'owner':'Assets/_UDT3/Resources/Exploration/*Theme.asset','behavior':'Serialized texture/sprite dependencies include terrain, props, traveler frames across exploration maps.'},{'owner':'Assets/_UDT3/Scenes/GameFlow/04_InGame.unity:614','behavior':'NPC portrait also directly referenced by scene.'},{'owner':'ProjectSettings/EditorBuildSettings.asset','behavior':'All14 scenes enabled, including exploration, quests, seasons, returns.'}],'cautions':['Rounded build-log asset sizes are uncompressed build contributions, not exact downloaded-byte savings.','Gzip compression and code stripping are already enabled, so enabling them again is not a fix.','Resources.Load laziness controls runtime use; Assets in Resources and dependencies are still inside initial .data download.','Removing only an exploration scene cannot exclude assets still referenced by Resources catalogs.','Original source PNG sizes do not equal imported serialized runtime texture sizes.','No optimized candidate build or user-visible visual regression was run in this read-only audit.']}
(OUT/'asset-audit.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'download_files':[{k:x[k] for k in ['name','bytes']} for x in files],'groups':groups,'asset_rows':len(assets)},ensure_ascii=True,indent=2))
