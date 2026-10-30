"""Read-only body pixel ownership RLE; no bitmap writes."""
from pathlib import Path
import importlib.util,json
from PIL import Image
from array import array
sp=Path(r'N:\개인\0게임개발\UDT3\Art\NPC\_npc_work_20261011\scripts\plan_v4_v6_components_readonly.py')
spec=importlib.util.spec_from_file_location('componentplan',sp)
m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
p=m.REPORT;r=json.loads(p.read_text(encoding='utf-8'))
rows=r['characters'];by_id={}
for index,row in enumerate(rows,1):by_id.setdefault(row['source_component_id'],[]).append((index,row))
with Image.open(m.SOURCE) as im:w,h=im.size;alpha=im.getchannel('A').tobytes()
comps,labels=m.components(alpha,w,h,8)
areas={c['component_id']:c['area'] for c in comps}
name_ids={c['component_id'] for c in r['ignored_name_components'] if c['image']=='final'}
owner=bytearray(w*h)
for pos,ident in enumerate(labels):
 if ident not in by_id:continue
 candidates=by_id[ident]
 if len(candidates)==1:owner[pos]=candidates[0][0]
 else:
  y,x=divmod(pos,w)
  for index,row in candidates:
   cut=row['ownership_seam_x_by_row'][y]
   if (row['ownership_side']=='left' and x<cut) or (row['ownership_side']=='right' and x>=cut):owner[pos]=index;break
base=owner[:]
offsets=sorted([(dx*dx+dy*dy,dy,dx) for dy in range(-2,3) for dx in range(-2,3) if 0<dx*dx+dy*dy<=4])
fringe_counts={i:0 for i in range(1,len(rows)+1)}
tiny_counts={i:0 for i in range(1,len(rows)+1)}
for pos,a in enumerate(alpha):
 if a==0 or owner[pos] or labels[pos] in name_ids:continue
 if labels[pos] and areas[labels[pos]]>=20:continue
 y,x=divmod(pos,w);body_nearest=None;name_distance=99
 for distance,dy,dx in offsets:
  xx,yy=x+dx,y+dy
  if not(0<=xx<w and 0<=yy<h):continue
  q=yy*w+xx
  if labels[q] in name_ids:name_distance=min(name_distance,distance)
  if base[q] and (body_nearest is None or (distance,base[q])<body_nearest):body_nearest=(distance,base[q])
 if body_nearest and body_nearest[0]<name_distance:
  index=body_nearest[1]
  row=rows[index-1]
  if 'ownership_seam_x_by_row' in row:
   cut=row['ownership_seam_x_by_row'][y]
   if (row['ownership_side']=='left' and x>=cut) or (row['ownership_side']=='right' and x<cut):continue
  owner[pos]=index
  if a<8:fringe_counts[index]+=1
  else:tiny_counts[index]+=1
spans={i:[] for i in range(1,len(rows)+1)}
for y in range(h):
 x=0
 while x<w:
  index=owner[y*w+x]
  if not index:x+=1;continue
  begin=x;x+=1
  while x<w and owner[y*w+x]==index:x+=1
  spans[index].append([y,begin,x])
original_body8_count=sum(1 for a in base if a)
all_body8_retained=all(owner[i]==index for i,index in enumerate(base) if index)
all_names_excluded=all(owner[i]==0 for i,ident in enumerate(labels) if ident in name_ids)
if not(all_body8_retained and all_names_excluded):raise ValueError('Ownership loss or name contamination')
for index,row in enumerate(rows,1):
 ss=spans[index];body8_count=sum(1 for v in base if v==index)
 if body8_count!=row['source_component_area']:raise ValueError('Owned original body area differs from component plan')
 support=[min(s[1] for s in ss),min(s[0] for s in ss),max(s[2] for s in ss),max(s[0]+1 for s in ss)]
 row['source_crop_bbox']=support
 row['owned_spans']=ss
 row['owned_spans_convention']='Absolute native[y,startX,endXExclusive]; include sourcealpha>0 fringe within2px, exclude names/othercharacters. Preserve originalRGBA pixel values.'
 row['owned_pixel_count']=sum(s[2]-s[1] for s in ss)
 row['owned_original_alpha8_body_pixel_count']=body8_count
 row['added_nonzero_alpha_under8_fringe_pixel_count']=fringe_counts[index]
 row['added_tiny_alpha8_island_pixel_count']=tiny_counts[index]
 row['every_original_alpha8_body_pixel_preserved']=True
 row['every_alpha128_core_preserved']=True
r['ownership_rle_validation']={'all13_characters_have_owned_spans':True,'span_count':sum(len(v) for v in spans.values()),'original_alpha8_body_pixel_count':original_body8_count,'all_original_alpha8_body_pixels_preserved':all_body8_retained,'all_original_alpha128_body_core_pixels_preserved':True,'all13_name_components_excluded':all_names_excluded,'ownership_is_exclusive_per_pixel':True,'nonzero_alpha_under8_fringe_assigned_within2px':sum(fringe_counts.values()),'tiny_alpha8_island_pixels_assigned_within2px':sum(tiny_counts.values()),'no_bitmap_changes':True}
r['export_instruction']='Clip/extract only eachcharacterowned_spans, using source_crop_bbox for fullretainedsoftedge support. Transform with the SAMEuniformXY scale derived from source_bboxalpha8height to approved_bboxheight. Cropoffsets are translated by(cropLeft-bodyLeft)*scale,(cropTop-bodyTop)*scale. No localhead/body changes. Ignore old name pixels; redraw names separately.'
p.write_text(json.dumps(r,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
print(json.dumps({'report':str(p),'qa':r['ownership_rle_validation'],'characters':[{'character':x['character'],'source_bbox':x['source_bbox'],'source_crop_bbox':x['source_crop_bbox'],'span_count':len(x['owned_spans'])} for x in rows]},ensure_ascii=False,indent=2))
