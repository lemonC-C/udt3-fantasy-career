from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json

base=Path(r'N:\개인\0게임개발\UDT3\Art\NPC\_npc_work_20261011')
out=base/'qa_original_uniform_v2'
out.mkdir(exist_ok=True)
meta=[]
font=ImageFont.truetype('C:/Windows/Fonts/arial.ttf',12)
for p in sorted((base/'source').glob('*/*_01_*.png')):
    im=Image.open(p).convert('RGBA');w,h=im.size
    sheet=p.parent.name in ['Martha','Rhoda']
    normalrect=(0,0,341,780 if p.parent.name=='Rhoda' else 768) if sheet else (0,0,w,h)
    single=im.crop(normalrect)
    if sheet:
        gridrect=(0,0,341,400)
    elif w>700:
        gridrect=(max(0,w//2-325),0,min(w,w//2+325),min(650,h))
    else:
        gridrect=(0,0,w,min(400,h))
    crop=im.crop(gridrect)
    bg=Image.new('RGBA',crop.size,(235,236,238,255));bg.alpha_composite(crop)
    draw=ImageDraw.Draw(bg);x0,y0,x1,y1=gridrect
    step=25 if w>700 and not sheet else 20
    for x in range(((x0+step-1)//step)*step,x1,step):
        draw.line((x-x0,0,x-x0,y1),fill=(50,120,210,85),width=1)
        if (x//step)%2==0:
            draw.rectangle((x-x0,0,x-x0+29,16),fill=(255,255,255,220));draw.text((x-x0,0),str(x),font=font,fill=(20,40,80))
    for y in range(step,y1,step):
        draw.line((0,y,x1-x0,y),fill=(50,120,210,85),width=1)
        if (y//step)%2==0:
            draw.rectangle((0,y,30,y+16),fill=(255,255,255,220));draw.text((0,y),str(y),font=font,fill=(20,40,80))
    if crop.width<=512: bg=bg.resize((bg.width*2,bg.height*2))
    dest=out/(p.parent.name+'_original_grid.png');bg.convert('RGB').save(dest)
    a=single.getchannel('A');bbox=a.point(lambda x:255 if x>=128 else 0).getbbox()
    meta.append(dict(character=p.parent.name,source=str(p),source_size=[w,h],normal_rect=list(normalrect),alpha128_bbox_in_normal_rect=bbox,inspection=str(dest),grid_rect=list(gridrect)))
(out/'metadata.json').write_text(json.dumps(meta,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(meta,ensure_ascii=True,indent=2))
