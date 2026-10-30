from pathlib import Path
from PIL import Image,ImageDraw
import json
N=Path(r'N:\개인\0게임개발\UDT3\Art\NPC');W=N/'_npc_work_20261011';Q=N/'_npc_original_ratio_20261011'/'qa'
plan=json.loads((W/'scripts'/'reference_plan_v3_1024x2048.json').read_text(encoding='utf-8'))
targets={('Huram','Angry'):(110,400,330),('Martha','Sad'):(60,341,300),('Martha','Angry'):(60,341,310),('Baruch','Surprised'):(270,760,340),('Ethan','Happy'):(280,650,390)}
for a in plan:
    k=(a['character'],a['expression'])
    if k not in targets:continue
    im=Image.open(a['source_path']).convert('RGBA')
    if 'crop_rect' in a:
        x,y,w,h=a['crop_rect'];im=im.crop((x,y,x+w,y+h))
    x0,x1,y1=targets[k];im=im.crop((x0,0,x1,y1))
    b=Image.new('RGBA',im.size,(240,240,240,255));b.alpha_composite(im)
    ov=Image.new('RGBA',im.size,(0,0,0,0));d=ImageDraw.Draw(ov)
    for yy in range(0,y1,10):
        d.line((0,yy,im.width-1,yy),fill=(0,110,180,90 if yy%20==0 else 35))
        if yy%20==0:d.text((0,yy),str(yy),fill=(0,45,90,255))
    for xx in range(((x0+19)//20)*20,x1,20):
        d.line((xx-x0,0,xx-x0,y1-1),fill=(0,110,180,45));d.text((xx-x0,0),str(xx),fill=(0,45,90,255))
    b.alpha_composite(ov);b=b.resize((im.width*2,y1*2),Image.Resampling.NEAREST)
    b.convert('RGB').save(Q/(k[0]+'_'+k[1]+'_head_native_grid.jpg'),quality=98)
print('5 outlier native head grids saved')

