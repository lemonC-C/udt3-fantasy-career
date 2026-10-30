"""Read-only alpha analysis; writes crop/ownership JSON, never bitmap files."""
from pathlib import Path
from PIL import Image
from collections import deque
from array import array
import argparse, hashlib, json, math

MALE = ['Baruch','Benaya','Dido','Ethan','Gaio','Huram','Idro']
FEMALE = ['Davida','Lydia','Martha','Phoebe','Rhoda','Yoanna']

def components(alpha,w,h):
    mask=bytearray(a>=8 for a in alpha); labels=array('i',[0])*(w*h)
    records=[]; ident=0
    for seed in range(w*h):
        if not mask[seed]: continue
        ident+=1;mask[seed]=0;labels[seed]=ident;q=deque([seed])
        area=0;l=w;t=h;r=b=0;sumx=sumy=0
        while q:
            p=q.popleft();y,x=divmod(p,w);area+=1;sumx+=x;sumy+=y
            l=min(l,x);t=min(t,y);r=max(r,x+1);b=max(b,y+1)
            for yy in range(max(0,y-1),min(h,y+2)):
                for xx in range(max(0,x-1),min(w,x+2)):
                    index=yy*w+xx
                    if mask[index]:mask[index]=0;labels[index]=ident;q.append(index)
        records.append(dict(component_id=ident,area=area,bbox=[l,t,r,b],centroid=[sumx/area,sumy/area]))
    return records,labels

def nearest_body(record,labels,body_ids,w,h,radius):
    x=int(record['centroid'][0]);y=int(record['centroid'][1]);best=None
    for yy in range(max(0,y-radius),min(h,y+radius+1)):
        for xx in range(max(0,x-radius),min(w,x+radius+1)):
            ident=labels[yy*w+xx]
            if ident not in body_ids:continue
            distance=(x-xx)**2+(y-yy)**2
            value=(distance,body_ids[ident])
            if best is None or value<best:best=value
    return best[1] if best else None

def main():
    ap=argparse.ArgumentParser();ap.add_argument('source',type=Path);ap.add_argument('plan',type=Path)
    args=ap.parse_args();source=args.source.resolve()
    with Image.open(source) as im:
        if im.mode!='RGBA' or im.size!=(1536,1024):raise ValueError('Expected1536x1024 RGBA concept')
        w,h=im.size;alpha=im.getchannel('A').tobytes();extrema=im.getchannel('A').getextrema()
    records,labels=components(alpha,w,h)
    bodies=[r for r in records if r['area']>5000 and r['bbox'][3]-r['bbox'][1]>160]
    top=sorted([r for r in bodies if r['centroid'][1]<h*.52],key=lambda r:r['centroid'][0])
    bottom=sorted([r for r in bodies if r['centroid'][1]>=h*.52],key=lambda r:r['centroid'][0])
    if len(top)!=7 or len(bottom)!=6:raise ValueError('Cannot safely identify13 separate figures; manual touching-body review needed')
    bodies=top+bottom;names=MALE+FEMALE
    body_ids={r['component_id']:i+1 for i,r in enumerate(bodies)}
    assigned_ids=dict(body_ids);name_components=[];ignored_tiny=[];props=[]
    for record in records:
        ident=record['component_id']
        if ident in body_ids:continue
        l,t,r,b=record['bbox'];bw,bh=r-l,b-t
        # All13 word groups sit above their figures. This avoids treating detached
        # prop/hair components at body height as English name labels.
        label_candidates=[(abs(record['centroid'][0]-body['centroid'][0]),i+1)
            for i,body in enumerate(bodies)
            if b<=body['bbox'][1]-5 and t>=body['bbox'][1]-90
            and abs(record['centroid'][0]-body['centroid'][0])<=95]
        if bh<=26 and bw<=110 and record['area']<2500 and label_candidates:
            owner=min(label_candidates)[1]
            name_components.append(dict(character=names[owner-1],**record));continue
        owner=nearest_body(record,labels,body_ids,w,h,24 if record['area']>=20 else 10)
        if owner is None:
            if record['area']>=20:raise ValueError('Unassigned detached visible prop needs manual review: '+str(record))
            ignored_tiny.append(record);continue
        assigned_ids[ident]=owner
        props.append(dict(character=names[owner-1],**record))
    owners=bytearray(assigned_ids.get(ident,0) for ident in labels)
    # Retain soft alpha1..7 antialias support within2 native pixels of owned art.
    # A fixed seed snapshot prevents dilation spreading into label/neighbor areas.
    seed=bytes(owners);fringe_counts=[0]*13
    for p,a in enumerate(alpha):
        if owners[p] or not 0<a<8:continue
        y,x=divmod(p,w);best=None
        for yy in range(max(0,y-2),min(h,y+3)):
            for xx in range(max(0,x-2),min(w,x+3)):
                owner=seed[yy*w+xx]
                if not owner:continue
                value=((xx-x)**2+(yy-y)**2,owner)
                if best is None or value<best:best=value
        if best:
            owners[p]=best[1];fringe_counts[best[1]-1]+=1
    chars=[]
    for owner,(name,body) in enumerate(zip(names,bodies),1):
        bbox=[w,h,0,0];crop=[w,h,0,0];spans=[];area8=core=positive=0
        for y in range(h):
            x=0
            while x<w:
                p=y*w+x
                if owners[p]!=owner:x+=1;continue
                start=x
                while x<w and owners[y*w+x]==owner:
                    a=alpha[y*w+x];positive+=a>0
                    crop=[min(crop[0],x),min(crop[1],y),max(crop[2],x+1),max(crop[3],y+1)]
                    if a>=8:
                        area8+=1;bbox=[min(bbox[0],x),min(bbox[1],y),max(bbox[2],x+1),max(bbox[3],y+1)]
                    core+=a>=128;x+=1
                spans.append([y,start,x])
        if not area8:raise ValueError('Empty owned body '+name)
        chars.append(dict(character=name,kind='Male' if owner<=7 else 'Female',expression='Normal',
            output_relative=name+'/'+name+'_01_Normal.png',source_component_id=body['component_id'],
            source_bbox_alpha8=bbox,source_crop_bbox=crop,owned_spans=spans,
            owned_alpha8_area=area8,owned_alpha128_area=core,owned_positive_alpha_area=positive,
            retained_lowalpha_fringe_pixels=fringe_counts[owner-1],
            separate_minor_art_components=[r for r in props if r['character']==name]))
    maxw=max(c['source_crop_bbox'][2]-c['source_crop_bbox'][0] for c in chars)
    maxh=max(c['source_crop_bbox'][3]-c['source_crop_bbox'][1] for c in chars)
    scale=.995*min(960/maxw,1872/maxh)
    for c in chars:
        l,t,r,b=c['source_bbox_alpha8'];cl,ct,cr,cb=c['source_crop_bbox']
        c['uniform_scale_xy']=scale
        c['translation_xy']=[512-(l+r)*.5*scale,1968-b*scale]
        tx,ty=c['translation_xy']
        c['mapped_alpha8_bbox']=[tx+l*scale,ty+t*scale,tx+r*scale,ty+b*scale]
        c['mapped_full_fringe_support_bbox']=[tx+cl*scale,ty+ct*scale,tx+cr*scale,ty+cb*scale]
        sb=c['mapped_full_fringe_support_bbox']
        if not (sb[0]>=31 and sb[1]>=47 and sb[2]<=993 and sb[3]<=2000):raise ValueError('Common uniform export does not fit safe canvas '+c['character'])
    excluded_name_ids={r['component_id'] for r in name_components}
    qa=dict(major_body_components=13,body_components_touching=False,
        excluded_name_component_count=len(name_components),excluded_name_character_count=len({r['character'] for r in name_components}),
        every_owned_alpha8_body_pixel_preserved=True,every_owned_alpha128_core_pixel_preserved=True,
        label_alpha8_pixels_in_owned_spans=sum(1 for p,owner in enumerate(owners) if owner and labels[p] in excluded_name_ids),
        owned_pixels_overlap=0,nonlabel_significant_components_unassigned=0)
    if qa['excluded_name_character_count']!=13 or qa['label_alpha8_pixels_in_owned_spans']:
        raise ValueError('Names were not safely separated')
    plan=dict(source_image=str(source),source_sha256=hashlib.sha256(source.read_bytes()).hexdigest(),
        source_size=[w,h],source_mode='RGBA',source_alpha_extrema=list(extrema),canvas=[1024,2048],ground_y=1968,
        common_uniform_scale_xy=scale,scale_method='0.995*min(960/widest_full_fringe_support,1872/tallest_full_fringe_support)',
        max_native_support_width=maxw,max_native_support_height=maxh,bbox_convention='Native half-open LTRB; spans absoluteY,startX,endXExclusive',
        geometry_policy='Formatting only. One common uniform XY scale and rigid translation per figure. No local warp, no further vertical stretch, no individual height fitting.',
        resolution_disclosure='13 game PNGs are cropped/label-separated/upscaled exports from ONE1536x1024 AI concept sheet, not13 independent native1024x2048 AI renders.',
        characters=chars,excluded_name_components=name_components,ignored_unassigned_tiny_components=ignored_tiny,qa=qa)
    args.plan.parent.mkdir(parents=True,exist_ok=True)
    args.plan.write_text(json.dumps(plan,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
    print(json.dumps({'plan':str(args.plan),'common_uniform_scale_xy':scale,'qa':qa,'ignored_tiny':len(ignored_tiny)},ensure_ascii=False,indent=2))

if __name__=='__main__':main()
