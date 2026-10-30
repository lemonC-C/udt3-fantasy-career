# Read-only upper-body variant contacts with native crop-local coordinate grid.
from pathlib import Path
from PIL import Image,ImageDraw
import json
NPC=Path(r'N:\개인\0게임개발\UDT3\Art\NPC');WORK=NPC/'_npc_work_20261011';QA=NPC/'_npc_original_ratio_20261011'/'qa'
records=json.loads((WORK/'qa_original_uniform_v2'/'manual_face_landmarks.json').read_text(encoding='utf-8'))['characters']
plan=json.loads((WORK/'scripts'/'reference_plan_v3_1024x2048.json').read_text(encoding='utf-8'))
for c in records:
    parts=[p for p in plan if p['character']==c['character']]
    out=Image.new('RGB',(1050,((len(parts)+2)//3)*420),(240,240,240));od=ImageDraw.Draw(out)
    for i,p in enumerate(parts):
        im=Image.open(p['source_path']).convert('RGBA')
        if 'crop_rect' in p:
            x,y,w,h=p['crop_rect'];im=im.crop((x,y,x+w,y+h))
        center=c['facecenterx'];radius=c['full_head_height_px']*1.4
        x0=max(0,int(center-radius));x1=min(im.width,int(center+radius))
        yy=min(im.height,int(c['neck_transition_y']+100))
        top=im.crop((x0,0,x1,yy));bg=Image.new('RGBA',top.size,(238,238,238,255));bg.alpha_composite(top)
        ov=Image.new('RGBA',top.size,(0,0,0,0));d=ImageDraw.Draw(ov)
        step=50 if yy<500 else 100
        for yline in range(0,yy,step):
            d.line((0,yline,top.width-1,yline),fill=(0,125,165,90));d.text((1,yline+1),str(yline),fill=(0,65,100,255))
        bg.alpha_composite(ov)
        factor=min(350/bg.width,390/bg.height)
        bg=bg.resize((round(bg.width*factor),round(bg.height*factor)),Image.Resampling.LANCZOS).convert('RGB')
        xx=(i%3)*350;y=(i//3)*420;out.paste(bg,(xx,y+22));od.text((xx+3,y+4),p['output_relative'],fill=(0,0,0))
    out.save(QA/(c['character']+'_variant_head_safety.jpg'),quality=96)
print('13 source upper-body variant sheets saved')

