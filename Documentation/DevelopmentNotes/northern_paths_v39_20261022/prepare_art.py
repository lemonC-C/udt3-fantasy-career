from pathlib import Path
from PIL import Image
import hashlib,json,shutil,os
R=Path(__file__).resolve().parent;raw=Path('N:/개인/0게임개발/UDT3/Art/Exploration/NorthernPaths_v01')
sources=json.loads((R/'generated_paths.json').read_text('utf-8'))
destinations={'cloud':'cloud.png','nightSky':'night_sky.png','daySky':'day_sky.png','stone':'stone.png','cloudProps':'cloud_props.png','stoneProps':'stone_props.png'}
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def atomic(p,data):
 tmp=p.with_name(p.name+'.stage');assert not tmp.exists();tmp.write_bytes(data);os.replace(tmp,p);assert p.read_bytes()==data
manifest=json.loads((R/'generation_manifest.json').read_text('utf-8'));manifest['generatedPaths']=sources;manifest['savedPaths']={};manifest['hashes']={}
for key,rel in destinations.items():
 src=Path(sources[key]);dst=raw/rel;assert src.exists() and not dst.exists(),str(dst)
 dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst);assert sha(src)==sha(dst)
 manifest['savedPaths'][key]=str(dst);manifest['hashes'][key]=sha(dst)
atomic(R/'generation_manifest.json',(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n').encode('utf-8'))
out={'sourceHashes':manifest['hashes'],'analysis':{}}
names={'cloud':['CloudTower','CloudStars','CloudWisp','CloudSparkles'],'stone':['NorthernRock','NorthernBush','NorthernDeadwood','NorthernPebbles']}
for k in ('cloud','stone'):
 im=Image.open(raw/destinations[k+'Props']).convert('RGBA');w,h=im.size;a=im.getchannel('A');pix=a.load()
 splitY=min(range(int(h*.52),int(h*.64)),key=lambda y:sum(pix[x,y]>20 for x in range(w)))
 cuts=[];analysis=[]
 for row,(top,bottom) in enumerate(((0,splitY),(splitY,h))):
  splitX=min(range(int(w*.47),int(w*.59)),key=lambda x:sum(pix[x,y]>20 for y in range(top,bottom)))
  seam=sum(pix[splitX,y]>20 for y in range(top,bottom));assert seam<5,(k,splitX,seam)
  for col,(left,right) in enumerate(((0,splitX),(splitX,w))):
   alpha=a.crop((left,top,right,bottom));bbox=alpha.point(lambda v:255 if v>=128 else 0).getbbox();assert bbox
   cw=right-left;ch=bottom-top;name=names[k][row*2+col]
   cuts.append(dict(name=name,x=left,y=h-bottom,width=cw,height=ch,pivotX=(bbox[0]+bbox[2])*.5/cw,pivotY=(ch-bbox[3]+3)/ch))
   analysis.append(dict(name=name,opaqueBounds=list(bbox),opaqueWidth=bbox[2]-bbox[0],opaqueHeight=bbox[3]-bbox[1],columnSplit=splitX,seamPixels=seam))
 out[k]=cuts
 out['analysis'][k]=dict(size=[w,h],alphaExtrema=a.getextrema(),transparent=sum(v==0 for v in a.getdata()),splitY=splitY,rowSeamPixels=sum(pix[x,splitY]>20 for x in range(w)),sprites=analysis)
for k in ('cloud','nightSky','daySky','stone'):
 im=Image.open(raw/destinations[k]).convert('RGBA');assert im.width==im.height and im.getchannel('A').getextrema()==(255,255)
 out['analysis'][k+'Terrain']={'size':list(im.size),'alpha':[255,255]}
atomic(R/'atlas_manifest.json',(json.dumps(out,ensure_ascii=False,indent=2)+'\n').encode('utf-8'))
assert json.loads((R/'generation_manifest.json').read_text('utf-8'))==manifest
print(json.dumps(out['analysis'],ensure_ascii=False))

