# Source-only inspection crops, grid overlays and light composites. Never edits source/deliverable art.
from pathlib import Path
from PIL import Image,ImageDraw
import json
NPC=Path(r'N:\개인\0게임개발\UDT3\Art\NPC');QA=NPC/'_npc_original_ratio_20261011'/'qa';QA.mkdir(parents=True,exist_ok=True)
old=json.loads((NPC/'_npc_work_20261011'/'qa_original_uniform_v2'/'manual_face_landmarks.json').read_text(encoding='utf-8'))
for c in old['characters']:
    x,y,w,h=c['normal_crop_rect_in_source']
    raw=Image.open(c['source']).convert('RGBA').crop((x,y,x+w,y+h))
    b=Image.new('RGBA',raw.size,(238,238,238,255));b.alpha_composite(raw)
    overlay=Image.new('RGBA',raw.size,(0,0,0,0));d=ImageDraw.Draw(overlay)
    step=100 if h>1300 else 50
    for yy in range(0,h,step):
        d.line((0,yy,w-1,yy),fill=(0,125,165,65),width=1)
        d.rectangle((0,yy,w*.105,yy+14),fill=(255,255,255,240));d.text((1,yy+1),str(yy+y),fill=(0,65,90,255))
    for xx in range(0,w,step):
        d.line((xx,0,xx,h-1),fill=(0,125,165,40),width=1)
    b.alpha_composite(overlay)
    factor=min(1100/h,700/w)
    b=b.resize((round(w*factor),round(h*factor)),Image.Resampling.LANCZOS).convert('RGB')
    b.save(QA/(c['character']+'_original_body_grid.jpg'),quality=97)
print('13 original inspection grid images saved.')

