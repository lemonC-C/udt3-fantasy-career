"""Read-only source/ownership/affine/raster QA. Writes JSON metadata only."""
from pathlib import Path
from PIL import Image
import json, hashlib, math, statistics

ROOT=Path(r'N:\개인\0게임개발\UDT3\Art\NPC\NPC_PastelLine_Concept_20261011')
OUT=ROOT/'NormalPNGs'
PLAN=ROOT/'Metadata'/'final_concept_crop_ownership_plan.json'
MANIFEST=OUT/'Metadata'/'formatting_geometry_manifest.json'
REPORT=ROOT/'Metadata'/'final_concept_export_validation.json'

def sha(path):return hashlib.sha256(Path(path).read_bytes()).hexdigest()
def bbox(im):return im.getchannel('A').point(lambda a:255 if a>=8 else 0).getbbox()

def expected(pixels,owner,w,h,k,tx,ty,x,y):
    sa=0.;rgb=[0.,0.,0.]
    for dy in (.25,.75):
        for dx in (.25,.75):
            sx=(x+dx-tx)/k-.5;sy=(y+dy-ty)/k-.5
            ix=math.floor(sx);iy=math.floor(sy);fx=sx-ix;fy=sy-iy
            for xx,wx in ((ix,1-fx),(ix+1,fx)):
                for yy,wy in ((iy,1-fy),(iy+1,fy)):
                    if not(0<=xx<w and 0<=yy<h) or not owner[yy*w+xx]:continue
                    p=pixels[xx,yy];aw=p[3]/255*wx*wy;sa+=aw
                    for c in range(3):rgb[c]+=p[c]*aw
    a=round(sa*255/4)
    return tuple(round(v/sa) for v in rgb)+(a,) if sa>0 and a>0 else (0,0,0,0)

def error(actual,target):
    return max([abs(actual[3]-target[3])]+[abs(actual[c]*actual[3]/255-target[c]*target[3]/255) for c in range(3)])

def main():
    plan=json.loads(PLAN.read_text(encoding='utf-8'));records=json.loads(MANIFEST.read_text(encoding='utf-8-sig'))
    index={r['character']:r for r in records};failures=[];images=[];allerrors=[]
    source=Path(plan['source_image']);sourcehash=sha(source)
    if sourcehash!=plan['source_sha256']:failures.append('Final concept source SHA256 changed')
    if 'Draft' in source.name:failures.append('Draft source was exported')
    expected_files={c['output_relative'] for c in plan['characters']}
    actual_files={str(p.relative_to(OUT)).replace('\\','/') for c in plan['characters'] for p in (OUT/c['character']).glob('*.png')}
    if len(records)!=13 or len(expected_files)!=13 or expected_files!=actual_files:failures.append('Expected exactly13 Normal game PNGs')
    with Image.open(source) as src:
        if src.mode!='RGBA' or src.size!=(1536,1024):failures.append('Source is not1536x1024RGBA')
        w,h=src.size;alpha=src.getchannel('A').tobytes();pixels=src.load();combined=bytearray(w*h)
        for c in plan['characters']:
            issues=[];name=c['character'];record=index[name];path=OUT/c['output_relative'];k=float(c['uniform_scale_xy']);tx,ty=c['translation_xy'];owner=bytearray(w*h)
            for y,start,end in c['owned_spans']:
                for x in range(start,end):
                    p=y*w+x
                    if combined[p]:issues.append('Owned pixels overlap another figure')
                    combined[p]=1;owner[p]=1
            area8=sum(1 for p,o in enumerate(owner) if o and alpha[p]>=8)
            core=sum(1 for p,o in enumerate(owner) if o and alpha[p]>=128)
            if area8!=c['owned_alpha8_area'] or core!=c['owned_alpha128_area']:issues.append('Ownership alpha area differs from crop plan')
            l,t,r,b=c['source_bbox_alpha8'];mapped=[tx+l*k,ty+t*k,tx+r*k,ty+b*k]
            if record['scale_x']!=record['scale_y'] or record['scale_x']!=plan['common_uniform_scale_xy'] or k!=plan['common_uniform_scale_xy']:issues.append('Scale is not the same common uniformXY pair')
            if abs(mapped[3]-1968)>1e-8 or abs((mapped[0]+mapped[2])/2-512)>1e-8:issues.append('Body center/feet mapping is incorrect')
            with Image.open(path) as out:
                if out.mode!='RGBA' or out.size!=(1024,2048):issues.append('Output is not1024x2048RGBA')
                extrema=out.getchannel('A').getextrema();ob=bbox(out)
                if extrema[0]!=0 or extrema[1]<128:issues.append('Output lacks genuine transparency or subject')
                if not(ob and ob[0]>0 and ob[1]>0 and ob[2]<1024 and ob[3]<2048):issues.append('Visible support touches canvas edge')
                errors=[];bands={};op=out.load();visited=set()
                for yi in range(64):
                    sy=min(b-1,int(t+(yi+.5)*(b-t)/64))
                    band='head' if yi<16 else 'torso' if yi<38 else 'lower_body'
                    for xi in range(23):
                        sx=min(r-1,int(l+(xi+.5)*(r-l)/23))
                        if not owner[sy*w+sx] or pixels[sx,sy][3]<128:continue
                        ox=math.floor(tx+(sx+.5)*k);oy=math.floor(ty+(sy+.5)*k)
                        if (ox,oy) in visited:continue
                        visited.add((ox,oy));e=error(op[ox,oy],expected(pixels,owner,w,h,k,tx,ty,ox,oy));errors.append(e);bands.setdefault(band,[]).append(e)
                for oy in (8,40,2010,2040):
                    for ox in (8,40,512,984,1016):errors.append(error(op[ox,oy],expected(pixels,owner,w,h,k,tx,ty,ox,oy)))
                if max(errors,default=math.inf)>4:issues.append('Actual pixels differ from source ownership/uniform resampling contract')
                if any(len(bands.get(band,[]))<8 for band in ('head','torso','lower_body')):issues.append('Insufficient actual source-pixel coverage in anatomy band')
                allerrors.extend(errors)
                images.append(dict(character=name,kind=c['kind'],expression='Normal',output_relative=c['output_relative'],output_sha256=sha(path),
                    canvas=list(out.size),mode=out.mode,alpha_extrema=list(extrema),source_alpha8_bbox=c['source_bbox_alpha8'],actual_alpha8_bbox=list(ob),
                    mapped_alpha8_bbox=mapped,common_uniform_scale_xy=k,samples=len(errors),maximum_premultiplied_rgba_error=max(errors),
                    mean_premultiplied_rgba_error=statistics.mean(errors),body_band_sample_counts={key:len(value) for key,value in bands.items()},passed=not issues,failures=issues))
                failures.extend(name+': '+issue for issue in issues)
        original_support=sum(a>=8 for a in alpha)
        retained_support=sum(c['owned_alpha8_area'] for c in plan['characters'])
        excluded_name_support=sum(r['area'] for r in plan['excluded_name_components'])
        ignored_tiny_support=sum(r['area'] for r in plan['ignored_unassigned_tiny_components'])
        if original_support!=retained_support+excluded_name_support+ignored_tiny_support:failures.append('Whole-sheet alpha8 support is not conserved between figures and excluded names')
    previews=[ROOT/(source.stem+'_White.jpg'),ROOT/(source.stem+'_Dark.jpg'),OUT/'Previews'/'All_Normal_White.jpg',OUT/'Previews'/'All_Normal_Dark.jpg']
    preview_records=[]
    for path in previews:
        with Image.open(path) as im:
            preview_records.append(dict(path=str(path),size=list(im.size),mode=im.mode))
            if im.mode!='RGB':failures.append('JPEG preview is notRGB: '+str(path))
    report=dict(status='complete',passed=not failures,failures=failures,bitmap_validation_read_only=True,source_sheet=str(source),source_sha256=sourcehash,
        source_sheet_unchanged=sourcehash==plan['source_sha256'],source_native_size=[1536,1024],derived_game_png_count=13,
        common_uniform_scale_xy=plan['common_uniform_scale_xy'],additional_vertical_stretch=False,local_head_body_warp=False,
        all_character_heights_preserved_by_one_common_uniform_scale=True,original_alpha8_support=original_support,
        retained_figure_alpha8_support=retained_support,excluded_name_alpha8_support=excluded_name_support,ignored_tiny_alpha8_support=ignored_tiny_support,
        label_support_in_game_masks=plan['qa']['label_alpha8_pixels_in_owned_spans'],
        resolution_disclosure=plan['resolution_disclosure'],pixel_sample_count=len(allerrors),
        pixel_error_mean_out_of255=statistics.mean(allerrors),pixel_error_maximum_out_of255=max(allerrors),images=images,previews=preview_records,
        source_art_generation_scope='New-style13Normal concept sheet only; no84expression batch in this export.',
        generation_ratio_note='AI redraw requested slightly longer body; exact5percent is not claimed. Native export applies no additional anatomy adjustment.')
    REPORT.write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps({key:report[key] for key in ('status','passed','derived_game_png_count','common_uniform_scale_xy','pixel_sample_count','pixel_error_mean_out_of255','pixel_error_maximum_out_of255','failures')},ensure_ascii=False,indent=2))
    print(REPORT)
    return 0 if report['passed'] else 1

if __name__=='__main__':raise SystemExit(main())
