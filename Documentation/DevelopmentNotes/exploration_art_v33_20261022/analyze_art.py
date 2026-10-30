from pathlib import Path
import json,shutil,hashlib,struct,zlib
def read_png(path):
 raw=path.read_bytes();assert raw[:8]==b'\x89PNG\r\n\x1a\n';pos=8;compressed=[]
 while pos<len(raw):
  n=struct.unpack('>I',raw[pos:pos+4])[0];kind=raw[pos+4:pos+8];data=raw[pos+8:pos+8+n];pos+=n+12
  if kind==b'IHDR':w,h,depth,color,_,_,interlace=struct.unpack('>IIBBBBB',data)
  if kind==b'IDAT':compressed.append(data)
 assert depth==8 and color in (2,6) and interlace==0,(depth,color,interlace)
 bpp=4 if color==6 else 3;stride=w*bpp;stream=zlib.decompress(b''.join(compressed));prev=bytearray(stride);out=bytearray()
 for y in range(h):
  start=y*(stride+1);f=stream[start];line=bytearray(stream[start+1:start+1+stride])
  for x in range(stride):
   a=line[x-bpp] if x>=bpp else 0;b=prev[x];c=prev[x-bpp] if x>=bpp else 0
   if f==1:line[x]=(line[x]+a)&255
   elif f==2:line[x]=(line[x]+b)&255
   elif f==3:line[x]=(line[x]+((a+b)//2))&255
   elif f==4:
    p=a+b-c;pa,pb,pc=abs(p-a),abs(p-b),abs(p-c);line[x]=(line[x]+(a if pa<=pb and pa<=pc else b if pb<=pc else c))&255
   else:assert f==0
  out.extend(line);prev=line
 return w,h,(out[3::4] if bpp==4 else bytearray([255])*(w*h)),color
R=Path(__file__).resolve().parent
manifest=json.loads((R/'generation_manifest.json').read_text(encoding='utf-8'))
dest=R.parent.parent/'Art/Exploration/EastPasture_v01';dest.mkdir(parents=True,exist_ok=True)
results=[]
for item in manifest['assets']:
 src=Path(item['source']);target=dest/(item['name']+'.png')
 if target.exists():assert target.read_bytes()==src.read_bytes()
 else:shutil.copy2(src,target)
 w,h,alpha,color=read_png(target)
 row=dict(name=item['name'],path=str(target),width=w,height=h,color_type=color,sha256=hashlib.sha256(target.read_bytes()).hexdigest(),transparent_pixels=alpha.count(0),opaque_pixels=alpha.count(255))
 if item['name']=='props':
  mask=bytearray(x>80 for x in alpha);comps=[]
  for index in range(w*h):
   if not mask[index]:continue
   stack=[index];mask[index]=0;count=0;left=right=index%w;top=bottom=index//w
   while stack:
    i=stack.pop();count+=1;x,y=i%w,i//w;left=min(left,x);right=max(right,x);top=min(top,y);bottom=max(bottom,y)
    for j in (i-1 if x else -1,i+1 if x<w-1 else -1,i-w if y else -1,i+w if y<h-1 else -1):
     if j>=0 and mask[j]:mask[j]=0;stack.append(j)
   if count>200:comps.append(dict(pixels=count,bbox_top_origin=[left,top,right+1,bottom+1]))
  row['connected_components']=sorted(comps,key=lambda x:-x['pixels'])[:12]
 if item['name']=='traveler':
  cells=[]
  for y in range(3):
   for x in range(4):
    x0,x1=round(x*w/4),round((x+1)*w/4);y0,y1=round(y*h/3),round((y+1)*h/3)
    occupied=[(xx,yy) for yy in range(y0,y1) for xx in range(x0,x1) if alpha[yy*w+xx]>80]
    cells.append(dict(row=y,col=x,cell_top_origin=[x0,y0,x1,y1],content_bbox_top_origin=[min(p[0] for p in occupied),min(p[1] for p in occupied),max(p[0] for p in occupied)+1,max(p[1] for p in occupied)+1]))
  row['cells']=cells
 results.append(row)
(R/'art_analysis.json').write_text(json.dumps(results,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(results,ensure_ascii=False))
