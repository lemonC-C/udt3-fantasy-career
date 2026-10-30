from pathlib import Path
from PIL import Image, ImageDraw
import time

work = Path(__file__).resolve().parent.parent
final = work.parent / 'NPC_Consistent_512x1024_20261011'
normals = []
for source in sorted(final.glob('*/*_01_Normal.png')):
    if time.time() - source.stat().st_mtime < 2:
        continue
    try:
        sprite = Image.open(source).convert('RGBA')
        sprite.load()
    except Exception:
        continue
    normals.append((source, sprite))
for label, background in [('light', (230, 229, 226)), ('dark', (36, 40, 48))]:
    rows = (len(normals) + 3) // 4
    sheet = Image.new('RGB', (1024, rows * 536), background)
    upper = Image.new('RGB', (1024, rows * 344), background)
    draw, upper_draw = ImageDraw.Draw(sheet), ImageDraw.Draw(upper)
    fill = (20, 20, 20) if label == 'light' else (240, 240, 240)
    for index, (source, sprite) in enumerate(normals):
        x, y = index % 4 * 256, index // 4 * 536
        draw.text((x + 8, y + 6), source.name, fill=fill)
        thumbnail = sprite.resize((256, 512), Image.Resampling.LANCZOS)
        sheet.paste(thumbnail, (x, y + 24), thumbnail)
        ux, uy = index % 4 * 256, index // 4 * 344
        upper_draw.text((ux + 8, uy + 6), source.parent.name, fill=fill)
        crop = sprite.crop((128, 40, 384, 360))
        upper.paste(crop, (ux, uy + 24), crop)
    if rows:
        sheet.save(work / 'inspection' / f'conformed_normals_{label}_qa.jpg', quality=95)
        upper.save(work / 'inspection' / f'conformed_upper_{label}_qa.jpg', quality=95)

gestures = [('Baruch', '04_Surprised'), ('Ethan', '04_Surprised'), ('Yoanna', '04_Surprised')]
for label, background in [('light', (230, 229, 226)), ('dark', (36, 40, 48))]:
    sheet = Image.new('RGB', (1536, 1060), background)
    draw = ImageDraw.Draw(sheet)
    fill = (20, 20, 20) if label == 'light' else (240, 240, 240)
    count = 0
    for index, (name, expression) in enumerate(gestures):
        final_source = final / name / f'{name}_{expression}.png'
        raw_source = work / 'generated' / name / f'{name}_{expression}.png'
        if not final_source.exists() or time.time() - final_source.stat().st_mtime < 2:
            continue
        for column, source in enumerate([raw_source, final_source]):
            sprite = Image.open(source).convert('RGBA')
            sprite.load()
            sprite.thumbnail((256, 1024), Image.Resampling.LANCZOS)
            x = index * 512 + column * 256
            draw.text((x + 8, 6), name + (' raw' if column == 0 else ' final'), fill=fill)
            sheet.paste(sprite, (x + (256 - sprite.width) // 2, 28), sprite)
        count += 1
    sheet.save(work / 'inspection' / f'conformed_gestures_{label}_qa.jpg', quality=95)
print('Normals inspected:', len(normals), [source.parent.name for source, _ in normals])
print('Gestures present:', count)
