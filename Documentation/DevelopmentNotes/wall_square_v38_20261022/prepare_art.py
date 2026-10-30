from pathlib import Path
from PIL import Image
import hashlib,json,shutil
R=Path(__file__).resolve().parent
sources=json.loads((R/'generated_paths.json').read_text('utf-8'))
raw=Path('N:/개인/0게임개발/UDT3/Art/Exploration')
destinations={'wallGround':'Wall_v01/ground.png','wallProps':'Wall_v01/props.png','squareGround':'CastleSquare_v01/ground.png','squareProps':'CastleSquare_v01/props.png'}
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
manifest=json.loads((R/'generation_manifest.json').read_text('utf-8'));manifest['generatedPaths']=sources;manifest['savedPaths']={};manifest['hashes']={}
for key,rel in destinations.items():
 src=Path(sources[key]);dst=raw/rel;assert src.exists() and not dst.exists(),str(dst)
 dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst)
 assert sha(src)==sha(dst)
 manifest['savedPaths'][key]=str(dst);manifest['hashes'][key]=sha(dst)
(R/'generation_manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
out={'sourceHashes':manifest['hashes'],'analysis':{}}
names={'wall':['WallSegment','WallBush','WallRubble','WallPebbles'],'square':['SquareMonument','SquarePlanter','SquareCrates','SquareFlowers']}
for k in ('wall','square'):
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
for k in ('wallGround','squareGround'):
 im=Image.open(raw/destinations[k]).convert('RGBA')
 assert im.width==im.height and im.getchannel('A').getextrema()==(255,255)
 out['analysis'][k]={'size':list(im.size),'alpha':[255,255]}
(R/'atlas_manifest.json').write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(out['analysis'],ensure_ascii=False))

