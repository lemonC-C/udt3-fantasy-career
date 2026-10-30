"""Read-only measurements of the user-adjusted comparison PNG. Writes JSON only."""
from pathlib import Path
from PIL import Image
import json

WORK = Path(r'N:\개인\0게임개발\UDT3\Art\NPC\_npc_work_20261011')
OLD = WORK.parent / 'NPC_UniformScale_1024x2048_v2_20261011'
REFERENCE = WORK.parent / 'All_Normal_Light.png'
REPORT = WORK / 'qa_reference_v3' / 'target_bbox_measurements.json'
NAMES = ['Baruch','Benaya','Dido','Ethan','Gaio','Huram','Idro','Davida','Lydia','Martha','Phoebe','Rhoda','Yoanna']
PREVIEW_SCALE = 260 / 1024

def bbox(image, threshold):
    return image.getchannel('A').point(lambda a: 255 if a >= threshold else 0).getbbox()

def main():
    manifest = json.loads((OLD / 'uniform_geometry_manifest.json').read_text(encoding='utf-8-sig'))
    normals = {r['character']: r for r in manifest['images'] if r['expression']=='Normal' and '/Instrument/' not in r['output_relative']}
    records=[]
    with Image.open(REFERENCE) as reference:
        for i, name in enumerate(NAMES):
            row = 0 if i < 7 else 1
            col = i if i < 7 else i-7
            cellx, celly = col*260, row*556
            # Alpha128 ignores guide lines (observed alpha13..31) and removes labels
            # by excluding the title region. Cross-threshold measures quantify AA.
            sample_rect = [cellx, celly+40, cellx+260, celly+548]
            region = reference.crop(tuple(sample_rect))
            target_bboxes={}
            old_bboxes={}
            source_bboxes={}
            old_record=normals[name]
            crop=old_record['crop_rect_xywh']
            cx,cy,cw,ch=crop
            with Image.open(old_record['output_path']) as old, Image.open(old_record['source_path']) as native:
                native_region=native.crop((cx,cy,cx+cw,cy+ch))
                for threshold in (64,128,200):
                    b=bbox(region,threshold)
                    target_bboxes[str(threshold)]=[b[0]+sample_rect[0],b[1]+sample_rect[1],b[2]+sample_rect[0],b[3]+sample_rect[1]]
                    b=bbox(old,threshold)
                    old_bboxes[str(threshold)]=[cellx+b[0]*PREVIEW_SCALE,celly+28+b[1]*PREVIEW_SCALE,cellx+b[2]*PREVIEW_SCALE,celly+28+b[3]*PREVIEW_SCALE]
                    b=bbox(native_region,threshold)
                    source_bboxes[str(threshold)]=[b[0]+cx,b[1]+cy,b[2]+cx,b[3]+cy]
            t=target_bboxes['128']; o=old_bboxes['128']; s=source_bboxes['128']
            tw,th=t[2]-t[0],t[3]-t[1]
            ow,oh=o[2]-o[0],o[3]-o[1]
            wr,hr=tw/ow,th/oh
            height_ratios=[(target_bboxes[k][3]-target_bboxes[k][1])/(old_bboxes[k][3]-old_bboxes[k][1]) for k in ('64','128','200')]
            width_ratios=[(target_bboxes[k][2]-target_bboxes[k][0])/(old_bboxes[k][2]-old_bboxes[k][0]) for k in ('64','128','200')]
            if abs(wr-1)<0.011 and abs(hr-1)>0.02 and abs(hr-wr)>0.018:
                interpretation='height change with near-unchanged width; likely nonuniform height-only edit'
            elif abs(hr-1)<0.01:
                interpretation='height effectively unchanged; small width differences may be background-selection/antialias effects'
            elif abs(hr-wr)<0.025:
                interpretation='consistent with approximately uniform resizing within screenshot/edge uncertainty'
            else:
                interpretation='different width/height factors; nonuniform editing or mask uncertainty requires care'
            direct_uniform_scale=th/(PREVIEW_SCALE*(s[3]-s[1]))
            preserve_uniform_scale=float(old_record['scale_x'])*hr
            records.append({
                'character':name,'row':row,'column':col,'source_path':old_record['source_path'],'source_crop_rect_xywh':crop,
                'old_output_normal':old_record['output_path'],'measurement_region_global_xyxy':sample_rect,
                'target_bbox_global_xyxy':t,'target_width_preview_px':tw,'target_height_preview_px':th,'target_foot_baseline_preview_y':t[3],
                'old_bbox_projected_global_xyxy':o,'old_width_preview_px':ow,'old_height_preview_px':oh,'old_foot_baseline_preview_y':o[3],
                'original_source_bbox_global_xyxy':s,'height_factor_vs_old':hr,'width_factor_vs_old':wr,'height_width_factor_difference':hr-wr,
                'target_height_equivalent_full_canvas_px':th/PREVIEW_SCALE,'target_width_equivalent_full_canvas_px':tw/PREVIEW_SCALE,
                'target_foot_baseline_equivalent_canvas_y':(t[3]-celly-28)/PREVIEW_SCALE,
                'old_uniform_scalar':old_record['scale_x'],'recommended_uniform_scalar_height_matched':preserve_uniform_scale,
                'direct_source_uniform_scalar_height_matched':direct_uniform_scale,
                'predicted_uniform_width_preview_px_using_old_geometry':ow*hr,
                'reference_width_minus_preserved_uniform_width_preview_px':tw-ow*hr,
                'interpretation':interpretation,
                'uncertainty':{'alpha_thresholds_tested':[64,128,200],'height_factor_range': [min(height_ratios),max(height_ratios)],'width_factor_range':[min(width_ratios),max(width_ratios)],'height_preview_px_practical_estimate':2,'width_preview_px_practical_estimate':3,'note':'Reference was extracted from a flattened JPEG and edited; edge/white garment deletion can move alpha extents. Ratios are screenshot estimates, not evidence of exact editor settings.'},
                'target_bboxes_by_alpha_threshold':target_bboxes,'old_projected_bboxes_by_alpha_threshold':old_bboxes,'original_source_bboxes_by_alpha_threshold':source_bboxes
            })
        report={'reference':str(REFERENCE),'reference_size':list(reference.size),'reference_mode':reference.mode,'reference_alpha_extrema':list(reference.getchannel('A').getextrema()),
            'old_preview':str(OLD/'Previews'/'All_Normal_Light.jpg'),'preview_coefficient':PREVIEW_SCALE,'cell_size':[260,556],'title_height':28,
            'primary_alpha_threshold':128,'method':'Read-only alpha foreground bbox within each known comparison cell; title rows excluded. Primary alpha128 avoids guide lines with low alpha. Independent old bboxes project old individualNormalRGBA at exact260/1024;64/128/200 thresholds quantify edge uncertainty.',
            'prior_proportion_rule':'Original anatomy must be preserved unless user explicitly selects nonuniform X/Y scaling. Height-matched uniform XY will differ from reference width where the guide uses height-only editing.',
            'clear_nonuniform_examples':['Idro','Baruch'],'new_reference_overrides_previous_male_8_percent_calibration':True,'characters':records}
    REPORT.parent.mkdir(parents=True,exist_ok=True)
    REPORT.write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
    for r in records:
        print(f"{r['character']:7} target{r['target_width_preview_px']:3.0f}x{r['target_height_preview_px']:3.0f} Hfactor{r['height_factor_vs_old']:.6f} Wfactor{r['width_factor_vs_old']:.6f} scalar{r['recommended_uniform_scalar_height_matched']:.8f} ground{r['target_foot_baseline_preview_y']}")
    print('JSON:',REPORT)

if __name__=='__main__':
    main()
