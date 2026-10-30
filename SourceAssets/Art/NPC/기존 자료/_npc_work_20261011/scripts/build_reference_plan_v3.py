"""Write a whole-sprite affine plan matching approved reference X/Y sizes; no image edits."""
import copy
import hashlib
import json
from pathlib import Path

WORK = Path(r'N:\개인\0게임개발\UDT3\Art\NPC\_npc_work_20261011')
REFERENCE = WORK.parent/'All_Normal_Light.png'
OUTPUT = WORK.parent/'NPC_ReferenceMatched_1024x2048_v3_20261011'

def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))

def main():
    previous_plan = read(WORK/'scripts'/'uniform_plan_v2_1024x2048.json')
    geometry = read(WORK.parent/'NPC_UniformScale_1024x2048_v2_20261011'/'uniform_geometry_manifest.json')
    registration = read(WORK/'qa_reference_v3'/'reference_registration.json')
    matches = {r['character']:r for r in registration['results']}
    summaries = []
    for character, match in matches.items():
        previous_scalar = next(p['scale'] for p in previous_plan if p['character']==character)
        fitted = match['actual_old_preview_crosscheck']
        multiplier_x = fitted['scale_x']
        multiplier_y = fitted['scale_y']
        scalar_x = previous_scalar*multiplier_x
        scalar_y = previous_scalar*multiplier_y
        normal = next(i for i in geometry['images'] if i['character']==character and i['expression']=='Normal' and '/Instrument/' not in i['output_relative'])
        b = normal['source_bbox_in_crop']
        summaries.append(dict(character=character, previous_uniform_scale=previous_scalar,
            reference_height_multiplier=multiplier_y, reference_width_multiplier=multiplier_x,
            output_scale_x=scalar_x, output_scale_y=scalar_y,
            height_change_percent=(multiplier_y-1)*100, width_change_percent=(multiplier_x-1)*100,
            reference_measured_axis_scale_x=multiplier_x,
            reference_measured_axis_scale_y=multiplier_y,
            reference_axis_ratio_deviation_percent=(multiplier_x/multiplier_y-1)*100,
            reference_bbox_in_cell=match['reference_character_alpha_bbox_preview'],
            reference_cell=match['cell_xywh'],
            projected_normal_visible_width_px=(b[2]-b[0])*scalar_x,
            projected_normal_visible_height_px=(b[3]-b[1])*scalar_y,
            projected_normal_width_in_comparison_px=(b[2]-b[0])*scalar_x*260/1024,
            projected_normal_height_in_comparison_px=(b[3]-b[1])*scalar_y*260/1024,
            feature_inliers=match['axis_inliers'],
            registration_residual_p95_px=match['axis_residual']['p95_px']))
    by_character={r['character']:r for r in summaries}
    plan=copy.deepcopy(previous_plan)
    fit=[]
    for p in plan:
        p.pop('scale',None)
        p['scale_x']=by_character[p['character']]['output_scale_x']
        p['scale_y']=by_character[p['character']]['output_scale_y']
        p['ground_y']=1968
        b=p['source_bbox_in_crop']
        width=(b[2]-b[0])*p['scale_x']
        height=(b[3]-b[1])*p['scale_y']
        assert width<=960 and height<=1920, (p['output_relative'],width,height)
        fit.append(dict(output_relative=p['output_relative'],width=width,height=height))
    summary=dict(reference_file=str(REFERENCE),reference_sha256=hashlib.sha256(REFERENCE.read_bytes()).hexdigest(),
        reference_size=registration['reference_size'],canvas=[1024,2048],output_root=str(OUTPUT),
        policy='Match user-approved reference WIDTH AND HEIGHT using separately fitted X and Y scalars across each entire original sprite. Apply each axis scalar to every head/body/clothing/prop pixel, with the same pair for all expressions and Rhoda instrument variants.',
        user_choice='Explicit user reply: reproduce both comparison width and height; different X/Y scales allowed for some characters.',
        reference_policy='User-edited size comparison replaces previous male/female face-width targets. Reference panel positions are ignored; all outputs retain centered placement and shared ground y1968.',
        reference_nonuniform_edits=['Baruch','Idro'],characters=summaries,
        all_84_significant_silhouettes_fit=True,maximum_width_px=max(r['width'] for r in fit),maximum_height_px=max(r['height'] for r in fit),
        full_pose_fit=fit)
    plan_path=WORK/'scripts'/'reference_plan_v3_1024x2048.json'
    summary_path=WORK/'qa_reference_v3'/'reference_size_summary_v3.json'
    plan_path.write_text(json.dumps(plan,ensure_ascii=False,indent=2),encoding='utf-8')
    summary_path.write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps({k:v for k,v in summary.items() if k not in ('full_pose_fit','characters')},ensure_ascii=False,indent=2))
    print(json.dumps([{'character':r['character'],'height_change_percent':round(r['height_change_percent'],2),'width_change_percent':round(r['width_change_percent'],2),'output_scale_x':r['output_scale_x'],'output_scale_y':r['output_scale_y']} for r in summaries],ensure_ascii=False,indent=2))
    print(f'Plan count: {len(plan)}')

if __name__=='__main__':
    main()
