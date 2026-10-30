"""Read-only alpha8 connected-component plan; JSON only, no image writes."""
from PIL import Image
from pathlib import Path
from collections import deque
from array import array
import json, math, hashlib

APPROVED=Path(r'D:\CodexData\generated_images\01a128fb-c2c6-7890-a2a7-37f91b961605\exec-0a96d15d-380b-45b9-b1ab-8134d4b64fb3.png')
SOURCE=Path(r'D:\CodexData\generated_images\01a128fb-c2c6-7890-a2a7-37f91b961605\exec-5baa8484-d534-4924-8b97-a81d794cd252.png')
REPORT=Path(r'N:\개인\0게임개발\UDT3\Art\NPC\_npc_work_20261011\qa_original_style_sd_proportions_20261011\approved_v4_final_v6_body_component_plan.json')
MALE=['Baruch','Benaya','Dido','Ethan','Gaio','Huram','Idro']
FEMALE=['Davida','Lydia','Martha','Phoebe','Rhoda','Yoanna']

def components(alpha,w,h,threshold):
    mask=bytearray(v>=threshold for v in alpha)
    labels=array('i',[0])*(w*h)
    records=[]; ident=0
    for seed in range(w*h):
        if not mask[seed]:continue
        ident+=1; mask[seed]=0; labels[seed]=ident; q=deque([seed])
        area=0;l=w;t=h;r=b=0;sumx=sumy=0
        while q:
            p=q.popleft();y,x=divmod(p,w);area+=1;sumx+=x;sumy+=y
            if x<l:l=x
            if y<t:t=y
            if x>=r:r=x+1
            if y>=b:b=y+1
            for yy in range(max(0,y-1),min(h,y+2)):
                base=yy*w
                for xx in range(max(0,x-1),min(w,x+2)):
                    index=base+xx
                    if mask[index]:mask[index]=0;labels[index]=ident;q.append(index)
        records.append({'component_id':ident,'area':area,'bbox':[l,t,r,b],'centroid':[sumx/area,sumy/area]})
    return records,labels

def body_records(records):
    return [r for r in records if r['area']>5000 and r['bbox'][3]-r['bbox'][1]>160]

def rows_order(records):
    top=sorted([r for r in records if r['centroid'][1]<520],key=lambda r:r['centroid'][0])
    bottom=sorted([r for r in records if r['centroid'][1]>=520],key=lambda r:r['centroid'][0])
    return top,bottom

def set_named(records):
    top,bottom=rows_order(records)
    if len(top)!=7 or len(bottom)!=6:raise ValueError('Expected7 top and6 bottom body records')
    return dict(zip(MALE+FEMALE,top+bottom))

def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()

def main():
    with Image.open(APPROVED) as im:
        w,h=im.size;approved_alpha=im.getchannel('A').tobytes()
    with Image.open(SOURCE) as im:
        if im.size!=(w,h):raise ValueError('Canvas sizes differ')
        final_alpha=im.getchannel('A').tobytes()
    approved_all,approved_labels=components(approved_alpha,w,h,8)
    approved=set_named(body_records(approved_all))
    final_all,final_labels=components(final_alpha,w,h,8)
    final_bodies=body_records(final_all)
    top,bottom=rows_order(final_bodies)
    diagnostic=None;seam=None
    if len(top)==7 and len(bottom)==6:
        final=set_named(final_bodies)
    elif len(top)==6 and len(bottom)==6:
        # The final two top-row bodies touch only via low-alpha antialias support.
        combined=top[-1]
        core_all,core_labels=components(final_alpha,w,h,128)
        core_top,core_bottom=rows_order(body_records(core_all))
        if len(core_top)!=7 or len(core_bottom)!=6:raise ValueError('Opaque-core split did not reveal all13 identities')
        core_h,core_i=core_top[-2:]
        if final_labels[int(core_h['centroid'][1])*w+int(core_h['centroid'][0])] != combined['component_id']:
            # Core centroid can fall in a transparent clothing gap: inspect its first core pixel.
            core_member=next(p for p,v in enumerate(core_labels) if v==core_h['component_id'])
            if final_labels[core_member]!=combined['component_id']:raise ValueError('Huram core is outside the expected joined component')
        y0,y1=combined['bbox'][1],combined['bbox'][3]
        nominal=(core_h['bbox'][2]+core_i['bbox'][0])/2
        xmin=int(math.floor(nominal-30));xmax=int(math.ceil(nominal+30))
        allowed=[];core_bounds=[]
        for y in range(y0,y1):
            xs_h=[x for x in range(combined['bbox'][0],combined['bbox'][2]) if core_labels[y*w+x]==core_h['component_id']]
            xs_i=[x for x in range(combined['bbox'][0],combined['bbox'][2]) if core_labels[y*w+x]==core_i['component_id']]
            low=max(xmin,max(xs_h)+1 if xs_h else xmin)
            high=min(xmax,min(xs_i) if xs_i else xmax)
            if low>high:raise ValueError('Opaque cores overlap horizontally; no lossless vertical seam exists')
            allowed.append(range(low,high+1));core_bounds.append([max(xs_h)+1 if xs_h else None,min(xs_i) if xs_i else None])
        # Minimum-alpha path with small horizontal curvature; no alpha128 body core may cross it.
        dp={};back=[]
        for row,y in enumerate(range(y0,y1)):
            ndp={};parents={}
            for x in allowed[row]:
                a0=final_alpha[y*w+x-1];a1=final_alpha[y*w+x]
                cost=(a0*a0+a1*a1)+0.02*(x-nominal)**2
                if row==0:ndp[x]=cost;parents[x]=None
                else:
                    options=[(value+0.8*(x-oldx)**2,oldx) for oldx,value in dp.items() if abs(x-oldx)<=3]
                    if not options:continue
                    value,oldx=min(options);ndp[x]=cost+value;parents[x]=oldx
            if not ndp:raise ValueError('No smooth safe gutter path')
            dp=ndp;back.append(parents)
        x=min(dp,key=dp.get);split=[0]*(y1-y0)
        for row in range(len(split)-1,-1,-1):
            split[row]=x;x=back[row][x]
        assigned={name:{'component_id':combined['component_id'],'area':0,'bbox':[w,h,0,0],'sumx':0,'sumy':0} for name in ('Huram','Idro')}
        core_crossings=0;seam_crossings=[]
        for y in range(y0,y1):
            boundary=split[y-y0]
            for x in range(combined['bbox'][0],combined['bbox'][2]):
                p=y*w+x
                if final_labels[p]!=combined['component_id']:continue
                name='Huram' if x<boundary else 'Idro';r=assigned[name]
                r['area']+=1;r['sumx']+=x;r['sumy']+=y
                r['bbox'][0]=min(r['bbox'][0],x);r['bbox'][1]=min(r['bbox'][1],y)
                r['bbox'][2]=max(r['bbox'][2],x+1);r['bbox'][3]=max(r['bbox'][3],y+1)
                core=core_labels[p]
                if (core==core_h['component_id'] and name!='Huram') or (core==core_i['component_id'] and name!='Idro'):core_crossings+=1
            if final_labels[y*w+boundary-1]==combined['component_id'] and final_labels[y*w+boundary]==combined['component_id']:
                seam_crossings.append({'y':y,'split_x':boundary,'alpha_left':final_alpha[y*w+boundary-1],'alpha_right':final_alpha[y*w+boundary]})
        for r in assigned.values():r['centroid']=[r.pop('sumx')/r['area'],r.pop('sumy')/r['area']]
        if core_crossings:raise ValueError('Safe seam would misassign opaque/detail core pixels')
        final=dict(zip(MALE[:5],top[:5]));final.update(assigned);final.update(zip(FEMALE,bottom))
        if sum(r['area'] for r in assigned.values())!=combined['area']:raise ValueError('Joined support was not conserved')
        seam={'axis':'x','y_start':y0,'y_end_exclusive':y1,'split_x_by_row':split,
              'rule':'For each global native rowy, Huram owns x<split_x; Idro owns x>=split_x. Apply only to the joinedbody component/itslocal ROI; never to labels or otherfigures.',
              'preserves_alpha128_core_pixels':True,'core_pixels_misassigned':core_crossings}
        bridge_bbox=None
        if seam_crossings:bridge_bbox=[min(r['split_x']-1 for r in seam_crossings),min(r['y'] for r in seam_crossings),max(r['split_x']+1 for r in seam_crossings),max(r['y']+1 for r in seam_crossings)]
        diagnostic={'characters':['Huram','Idro'],'alpha8_joined_component':combined,
                    'alpha128_core_components':{'Huram':core_h,'Idro':core_i},
                    'safe_ownership_seam_crosses_support_rows':len(seam_crossings),'seam_contact_bbox':bridge_bbox,
                    'maximum_alpha_on_seam_contact_pixels':max((max(r['alpha_left'],r['alpha_right']) for r in seam_crossings),default=0),
                    'minimum_alpha_on_seam_contact_pixels':min((min(r['alpha_left'],r['alpha_right']) for r in seam_crossings),default=0),
                    'every_alpha128_core_preserved':core_crossings==0,
                    'seam_contact_rows':seam_crossings,'retained_alpha8_area_total':sum(r['area'] for r in assigned.values()),
                    'props_note':'High-alpha hammer/glove/robe cores remain completely in their correctownership. Only softedge contact is partitioned; no pixel edits or warps are proposed.'}
    else:raise ValueError('Unexpected body-count layout; cannot assign identities safely')
    # There are13 compact isolated word components. Everything else >=20 is inspected for disconnectedprops.
    ids_approved={r['component_id'] for r in approved.values()}
    ids_final={r['component_id'] for r in final.values()}
    secondary=[];ignored_names=[];tiny=[]
    for label,records,ids in [('approved',approved_all,ids_approved),('final',final_all,ids_final)]:
        for r in records:
            if r['component_id'] in ids:continue
            if r['area']<20:tiny.append({'image':label,**r});continue
            bw=r['bbox'][2]-r['bbox'][0];bh=r['bbox'][3]-r['bbox'][1]
            if bh<=32 and bw<=105 and r['area']<=2000:
                ignored_names.append({'image':label,**r})
            else:secondary.append({'image':label,**r})
    if secondary:raise ValueError('Unexpected isolated support needs manual prop assignment')
    rows=[]
    for name in MALE+FEMALE:
        src=final[name];ap=approved[name];sb=src['bbox'];ab=ap['bbox']
        sw=sb[2]-sb[0];sh=sb[3]-sb[1];aw=ab[2]-ab[0];ah=ab[3]-ab[1];scale=ah/sh
        row={'character':name,'source_bbox':sb,'approved_bbox':ab,'source_component_area':src['area'],
             'approved_component_area':ap['area'],'source_component_id':src['component_id'],'approved_component_id':ap['component_id'],
             'source_width':sw,'source_height':sh,'approved_width':aw,'approved_height':ah,
             'separate_prop_components':[],'restore_uniform_xy_scale':scale,
             'restore_translate_x':(ab[0]+ab[2])/2-(sb[0]+sb[2])/2*scale,
             'restore_translate_y':ab[3]-sb[3]*scale,
             'uniform_restore_width_difference_px':sw*scale-aw}
        if seam and name in ('Huram','Idro'):
            row['optional_ownership_bounds_or_seam']={'type':'rowwise_vertical_seam','shared_seam_key':'Huram_Idro','side':'left' if name=='Huram' else 'right','joined_component_id':src['component_id']}
            row['ownership_side']='left' if name=='Huram' else 'right'
            global_split=[int(round(nominal))]*h
            global_split[y0:y1]=split
            row['ownership_seam_x_by_row']=global_split
            row['every_alpha128_core_preserved']=True
        neighbor_ids={};name_ids={}
        for y in range(sb[1],sb[3]):
            for x in range(sb[0],sb[2]):
                ident=final_labels[y*w+x]
                if not ident:continue
                if ident==src['component_id']:
                    if seam and name in ('Huram','Idro'):
                        other=(name=='Huram' and x>=split[y-y0]) or (name=='Idro' and x<split[y-y0])
                        if other:neighbor_ids[ident]=neighbor_ids.get(ident,0)+1
                    continue
                if ident in ids_final:neighbor_ids[ident]=neighbor_ids.get(ident,0)+1
                else:name_ids[ident]=name_ids.get(ident,0)+1
        row['neighbor_body_alpha8_pixels_inside_bbox']=sum(neighbor_ids.values())
        row['isolated_name_or_minor_alpha8_pixels_inside_bbox']=sum(name_ids.values())
        row['foreign_component_pixels_inside_bbox']={str(k):v for k,v in {**neighbor_ids,**name_ids}.items()}
        rows.append(row)
    report={'source_image':str(SOURCE),'approved_image':str(APPROVED),'source_sha256':sha(SOURCE),'approved_sha256':sha(APPROVED),
            'width':w,'height':h,'alpha_threshold':8,'connectivity':8,'bbox_convention':'Native half-open[left,top,right,bottom]',
            'method':'Read-only alpha components; ignore isolatedEnglishnames; Huram/Idro low-alpha join partitions with a smooth minimum-alpha seam constrained to retain everyalpha128 corepixel.',
            'characters':rows,'ownership_seams':{'Huram_Idro':seam} if seam else {},'touching_diagnosis':diagnostic,
            'disjoint_prop_components_found':secondary,'ignored_name_components':ignored_names,
            'tiny_components_under20px':tiny,
            'geometry_policy':'Whole-figure identicalXY scale to approvedheight, translate to approvedbboxcenterX and bottomY only. No head/bodylocalwarps. This JSON is an analysis plan; no bitmap edits performed.'}
    REPORT.write_text(json.dumps(report,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
    print(json.dumps({'report':str(REPORT),'character_count':len(rows),'touching':({k:v for k,v in diagnostic.items() if k!='seam_contact_rows'} if diagnostic else None),'source_boxes':{r['character']:r['source_bbox'] for r in rows},'tiny_count':len(tiny),'ignored_name_count':len(ignored_names),'foreign_crop_support':{r['character']:{'body':r['neighbor_body_alpha8_pixels_inside_bbox'],'name_minor':r['isolated_name_or_minor_alpha8_pixels_inside_bbox']} for r in rows if r['neighbor_body_alpha8_pixels_inside_bbox'] or r['isolated_name_or_minor_alpha8_pixels_inside_bbox']}},ensure_ascii=False,indent=2))

if __name__=='__main__':main()
