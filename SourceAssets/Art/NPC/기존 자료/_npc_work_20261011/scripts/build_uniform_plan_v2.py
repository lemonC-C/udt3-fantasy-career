"""Read original image geometry and write a uniform-scaling plan; no image edits."""
import json
from pathlib import Path
from PIL import Image

WORK = Path(r'N:\개인\0게임개발\UDT3\Art\NPC\_npc_work_20261011')
SOURCE = WORK / 'source'
MEASUREMENTS = WORK / 'qa_original_uniform_v2' / 'manual_face_landmarks.json'
SHEETS = WORK / 'inspection' / 'source_sheet_crop_recommendations.json'
MALE = {'Baruch','Benaya','Dido','Ethan','Gaio','Huram','Idro'}
EXPRESSIONS = ['Normal','Happy','Sad','Surprised','Worried','Angry']

def bbox(path, rect=None):
    with Image.open(path) as im:
        size = list(im.size)
        if rect:
            im = im.crop(rect)
        a = im.getchannel('A')
        return list(a.point(lambda p: 255 if p >= 8 else 0).getbbox()), size

def main():
    raw = json.loads(MEASUREMENTS.read_text(encoding='utf-8-sig'))
    # The landmark schema is intentionally inspected before selecting its list.
    records = raw if isinstance(raw, list) else raw['characters']
    by_character = {r['character']:r for r in records}
    items = []
    for folder in sorted(SOURCE.iterdir()):
        if not folder.is_dir() or folder.name.startswith('_') or folder.name in ('Martha','Rhoda'):
            continue
        for path in sorted(folder.glob('*.png')):
            index = int(path.stem.split('_')[1])
            expression = 'Content' if folder.name == 'Phoebe' and index == 6 else EXPRESSIONS[index-1]
            b, size = bbox(path)
            items.append(dict(source_path=str(path), character=folder.name,
                expression=expression, output_relative=f'{folder.name}/{folder.name}_{index:02d}_{expression}.png',
                source_bbox_in_crop=b, source_size=size))
    sheetdata = json.loads(SHEETS.read_text(encoding='utf-8-sig'))
    for sheet in sheetdata['sheets']:
        path = SOURCE / sheet['source']
        character = path.parent.name
        variant = sheet.get('variant','Base')
        for cell in sheet['rectangles']:
            rect = cell['rect']
            b, size = bbox(path,rect)
            expr = cell['expression']
            relative = f'{character}/{character}_{expr}.png' if variant == 'Base' else f'{character}/{variant}/{character}_{variant}_{expr}.png'
            items.append(dict(source_path=str(path), character=character,
                expression=expr.split('_',1)[1], variant=variant, output_relative=relative,
                crop_rect=[rect[0],rect[1],rect[2]-rect[0],rect[3]-rect[1]],
                source_bbox_in_crop=b, source_size=size))
    # A common facial width reference, with male whole-sprite scale giving108%.
    constraints = []
    for item in items:
        record = by_character[item['character']]
        fw = record['facewidth_skin']
        gender_factor = 1.08 if item['character'] in MALE else 1.0
        b = item['source_bbox_in_crop']
        max_face_width = min(960/(b[2]-b[0]),1920/(b[3]-b[1]))*fw/gender_factor
        constraints.append((max_face_width,item['output_relative']))
    limiting = min(constraints)
    female_face_target = int(limiting[0]//2)*2
    if female_face_target < 80:
        raise RuntimeError(f'Unexpected fit constraint; review before rendering: {limiting}')
    character_summary = []
    for character, record in by_character.items():
        target = female_face_target*(1.08 if character in MALE else 1)
        scalar = target/record['facewidth_skin']
        character_summary.append(dict(character=character, sex='male' if character in MALE else 'female',
            source_face_width_px=record['facewidth_skin'], output_reference_face_width_px=target,
            uniform_scale=scalar))
        for item in items:
            if item['character'] == character:
                item['scale'] = scalar
                item['ground_y'] = 1968
    assert len(items) == 84
    plan = WORK / 'scripts' / 'uniform_plan_v2_1024x2048.json'
    plan.write_text(json.dumps(items,ensure_ascii=False,indent=2),encoding='utf-8')
    summary = dict(canvas=[1024,2048], female_reference_face_width_px=female_face_target,
        male_reference_face_width_px=female_face_target*1.08, male_to_female_reference_face_ratio=1.08,
        maximum_female_reference_face_width_px=limiting[0], limiting_sprite=limiting[1],
        policy='All original pixels within each sprite receive the same scalar in X and Y. Same scalar across all expressions and variants of each character.',
        characters=character_summary)
    (WORK/'scripts'/'uniform_scale_summary_v2_1024x2048.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(summary,ensure_ascii=False,indent=2))
    print(f'Plan: {plan}; images={len(items)}')

if __name__ == '__main__':
    main()
