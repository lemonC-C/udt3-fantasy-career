from pathlib import Path
from PIL import Image,ImageDraw
import json
root=Path(r'N:\개인\0게임개발\UDT3\Art\NPC\_npc_work_20261011')
records=json.loads((root/'generated/sheet_group_log.json').read_text(encoding='utf-8'))['records']
qa=[]
for character,variant in [('Martha','Base'),('Rhoda','Base'),('Rhoda','Instrument')]:
 items=[r for r in records if r['character']==character and r.get('variant','Base')==variant]
 canvas=Image.new('RGB',(6*256,2*540),'#252c37')
 draw=ImageDraw.Draw(canvas)
 for i,r in enumerate(items):
  im=Image.open(r['raw_path']).convert('RGBA')
  a=im.getchannel('A');h=a.histogram()
  qa.append({'file':r['raw_path'],'size':list(im.size),'mode':im.mode,'alpha_minmax':list(a.getextrema()),'alpha128_bbox':list(a.point(lambda v:255 if v>=128 else 0).getbbox()),'fully_transparent_pixels':h[0],'fully_opaque_pixels':h[255],'alpha1_to15_pixels':sum(h[1:16]),'alpha16_to127_pixels':sum(h[16:128])})
  im.thumbnail((236,500),Image.Resampling.LANCZOS)
  for row,bg in [(0,'#ece8e1'),(1,'#252c37')]:
   tile=Image.new('RGBA',(256,540),bg)
   tile.alpha_composite(im,((256-im.width)//2,30+(500-im.height)//2))
   canvas.paste(tile.convert('RGB'),(i*256,row*540))
   draw.text((i*256+8,row*540+8),f'{character} {variant} {r["expression"]}',fill='#111111' if row==0 else '#ffffff')
 canvas.save(root/'inspection'/f'{character}_{variant}_generated_QA.jpg',quality=95)
(root/'generated/sheet_group_qa.json').write_text(json.dumps(qa,indent=2),encoding='utf-8')
print('Inspected',len(qa),'generated images')
for r in qa: print(Path(r['file']).name, r['size'], r['alpha_minmax'], r['alpha128_bbox'])
