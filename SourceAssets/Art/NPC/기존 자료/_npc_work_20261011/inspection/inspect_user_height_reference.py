from pathlib import Path
from PIL import Image
import json

art = Path(__file__).resolve().parent.parent.parent
old_root = art / 'NPC_UniformScale_1024x2048_v2_20261011'
reference = Image.open(art / 'All_Normal_Light.png').convert('RGBA')
manifest = json.loads((old_root / 'uniform_geometry_manifest.json').read_text(encoding='utf-8-sig'))
groups = [['Baruch','Benaya','Dido','Ethan','Gaio','Huram','Idro'], ['Davida','Lydia','Martha','Phoebe','Rhoda','Yoanna']]
k = 260 / 1024
records = []
for row, names in enumerate(groups):
    for column, name in enumerate(names):
        cell = (column * 260, row * 556 + 28, (column + 1) * 260, row * 556 + 556)
        a = reference.crop(cell).getchannel('A')
        bbox = a.point(lambda value: 255 if value >= 128 else 0).getbbox()
        old_image = Image.open(old_root / name / (name + '_01_Normal.png')).convert('RGBA')
        old_bbox = old_image.getchannel('A').point(lambda value: 255 if value >= 128 else 0).getbbox()
        reference_width, reference_height = bbox[2] - bbox[0], bbox[3] - bbox[1]
        old_width, old_height = (old_bbox[2] - old_bbox[0]) * k, (old_bbox[3] - old_bbox[1]) * k
        width_ratio, height_ratio = reference_width / old_width, reference_height / old_height
        entries = [entry for entry in manifest['images'] if entry['character'] == name]
        scale = entries[0]['scale_x'] * height_ratio
        max_width = max((entry['source_bbox_in_crop'][2]-entry['source_bbox_in_crop'][0])*scale for entry in entries)
        max_height = max((entry['source_bbox_in_crop'][3]-entry['source_bbox_in_crop'][1])*scale for entry in entries)
        records.append(dict(character=name, reference_bbox_in_cell=bbox,
            reference_visible_width=reference_width, reference_visible_height=reference_height,
            old_preview_visible_width=old_width, old_preview_visible_height=old_height,
            apparent_width_multiplier=width_ratio, apparent_height_multiplier=height_ratio,
            apparent_xy_ratio=width_ratio/height_ratio,
            predicted_uniform_whole_sprite_scale=scale,
            predicted_max_all_expression_width=max_width, predicted_max_all_expression_height=max_height,
            fits_safe_960x1920=max_width<=960 and max_height<=1920))
report = dict(reference=str(art/'All_Normal_Light.png'), threshold_for_analysis_only=128,
    policy='Read-only bounds inspection. Title/guide excluded; exact source proportions require same scalar XY despite reference edits.',
    records=records)
(art/'_npc_work_20261011'/'inspection'/'user_height_reference_inspection.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
for record in records:
    print(record['character'], 'refWH=',record['reference_visible_width'],record['reference_visible_height'],
          'oldWH=',round(record['old_preview_visible_width'],1),round(record['old_preview_visible_height'],1),
          'XYmult=',round(record['apparent_width_multiplier'],4),round(record['apparent_height_multiplier'],4),
          'XYratio=',round(record['apparent_xy_ratio'],4),
          'maxFinalWH=',round(record['predicted_max_all_expression_width'],1),round(record['predicted_max_all_expression_height'],1),
          'safeFit=',record['fits_safe_960x1920'])
