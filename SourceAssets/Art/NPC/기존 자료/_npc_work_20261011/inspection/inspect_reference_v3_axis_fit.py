"""Read-only original geometry audit for the approved reference width/height policy."""
import json
from pathlib import Path

ART = Path(r'N:\개인\0게임개발\UDT3\Art\NPC')
WORK = ART / '_npc_work_20261011'

def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))

def main():
    registration = read(WORK / 'qa_reference_v3' / 'reference_registration.json')
    old = read(ART / 'NPC_UniformScale_1024x2048_v2_20261011' / 'uniform_geometry_manifest.json')
    scales = {r['character']: r['actual_old_preview_crosscheck'] for r in registration['results']}
    records = []
    for image in old['images']:
        c = scales[image['character']]
        sx = image['scale_x'] * c['scale_x']
        sy = image['scale_y'] * c['scale_y']
        l, t, r, b = image['source_bbox_in_crop']
        anchor_crop = image['anchor_x_original'] - image['crop_rect_xywh'][0]
        tx = 512 - anchor_crop * sx
        ty = 1968 - b * sy
        bounds = [l*sx+tx, t*sy+ty, r*sx+tx, b*sy+ty]
        fits = bounds[0] >= 32 and bounds[1] >= 48 and bounds[2] <= 992 and bounds[3] <= 2000
        records.append(dict(character=image['character'], expression=image['expression'],
            output_relative=image['output_relative'], scale_x=sx, scale_y=sy,
            mapped_significant_alpha8_bounds=bounds, width=(r-l)*sx, height=(b-t)*sy,
            fits_safe_rectangle=fits))
    chars = []
    for reg in registration['results']:
        name = reg['character']
        c = scales[name]
        poses = [r for r in records if r['character'] == name]
        chars.append(dict(character=name, x_multiplier_relative_to_v2=c['scale_x'],
            y_multiplier_relative_to_v2=c['scale_y'], registration_p95_residual_preview_px=c['p95_residual_px'],
            maximum_pose_width=max(r['width'] for r in poses),
            maximum_pose_height=max(r['height'] for r in poses),
            all_poses_fit=all(r['fits_safe_rectangle'] for r in poses)))
    result = dict(reference=registration['reference'],
        policy='User approved matching both reference width and height using separate whole-sprite X/Y scales. No head/body/limb-local changes. Same two character scales across every expression and Rhoda instrument variant.',
        scale_method='actual_old_preview_crosscheck axis-affine multipliers from reference_registration.json',
        canvas=[1024,2048], shared_ground_y=1968, safe_rectangle=[32,48,992,2000],
        source_threshold_for_bounds_only=8, canvas_preview=[260,520],
        uncertainty='Registration residual p95 is under 0.6 preview pixels. Allow about +/- 2 preview pixels for visible-edge alpha/rasterization comparison. Reference matte-removal particularly changes Rhoda highlights; retain original source art alpha.',
        maximum_all_pose_width=max(r['width'] for r in records),
        maximum_all_pose_height=max(r['height'] for r in records),
        all_84_fit=all(r['fits_safe_rectangle'] for r in records),
        characters=chars, pose_fit=records,
        postrender_qa_notes=[
            'Use common 260/1024 physical preview scale for complete 1024x2048 canvases. Keep shared ground line y1968.',
            'Compare both normal character width and height, excluding reference titles and dashed guides. Ignore reference per-panel position jitter.',
            'Idro preserves reference vertical compression and near-original width; Baruch preserves roughly 3 percent relative horizontal enlargement. These are approved whole-sprite axis transforms.',
            'Check all six expressions retain the same character scale X and same character scale Y; Rhoda Instrument uses the same two values as Base.',
            'Visually inspect Baruch Surprised, Ethan Worried/Surprised, and Rhoda Instrument Surprised for widest/tallest pose margins.',
            'Retain Martha elderly rounded identity and all source costume, props, poses, expressions, colors, and actual alpha. Do not reproduce reference white-highlight knockout.'
        ])
    out = WORK / 'inspection' / 'reference_v3_axis_fit_independent.json'
    out.write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
    print('all_84_fit', result['all_84_fit'], 'max_width', round(result['maximum_all_pose_width'],2), 'max_height', round(result['maximum_all_pose_height'],2))
    for r in chars:
        print(r['character'], round(r['x_multiplier_relative_to_v2'],6), round(r['y_multiplier_relative_to_v2'],6), 'max', round(r['maximum_pose_width'],1), round(r['maximum_pose_height'],1), r['all_poses_fit'])
    print(out)

if __name__ == '__main__':
    main()
