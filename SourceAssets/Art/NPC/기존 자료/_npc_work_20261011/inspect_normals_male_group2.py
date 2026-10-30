from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json

base=Path(r'N:\개인\0게임개발\UDT3\Art\NPC\_npc_work_20261011')
out=base/'qa_normal_inspection'
out.mkdir(exist_ok=True)
meta=[]
font=ImageFont.truetype('C:/Windows/Fonts/arial.ttf',14)
for p in sorted((base/'generated').glob('*/*_01_Normal.png')):
    im=Image.open(p).convert('RGBA')
    w,h=im.size
    x0=max(0,w//2-350); x1=min(w,w//2+350); y0=0; y1=min(650,h)
    crop=im.crop((x0,y0,x1,y1))
    bg=Image.new('RGBA',crop.size,(234,235,237,255))
    bg.alpha_composite(crop)
    draw=ImageDraw.Draw(bg)
    for x in range(((x0+49)//50)*50,x1,50):
        draw.line((x-x0,0,x-x0,y1),fill=(50,120,210,85),width=1)
        draw.rectangle((x-x0,0,x-x0+29,18),fill=(255,255,255,220))
        draw.text((x-x0,0),str(x),font=font,fill=(20,40,80))
    for y in range(50,y1,50):
        draw.line((0,y,x1-x0,y),fill=(50,120,210,85),width=1)
        draw.rectangle((0,y,30,y+18),fill=(255,255,255,220))
        draw.text((0,y),str(y),font=font,fill=(20,40,80))
    dest=out/(p.parent.name+'_normal_grid.png')
    bg.convert('RGB').save(dest)
    a=im.getchannel('A'); bbox=a.point(lambda x:255 if x>=128 else 0).getbbox()
    meta.append(dict(character=p.parent.name,source=str(p),size=list(im.size),alpha128_bbox=bbox,crop_bounds=[x0,y0,x1,y1],inspection=str(dest)))
(out/'metadata.json').write_text(json.dumps(meta,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(meta,ensure_ascii=False,indent=2))
