from pathlib import Path, PurePosixPath
from collections import defaultdict
from PIL import Image, ImageDraw, ImageFont
import io, json, re, zipfile, hashlib

ROOT = Path(r'N:\개인\0게임개발\UDT3\Art\NPC\_npc_work_20261011')
ARCHIVE = ROOT.parent / 'NPC.zip'
SOURCE = ROOT / 'source'
INSPECTION = ROOT / 'inspection'
SOURCE.mkdir(parents=True, exist_ok=False)
INSPECTION.mkdir(parents=True, exist_ok=False)

def runs(values):
    result = []
    start = None
    for i, value in enumerate(values + [0]):
        if value and start is None:
            start = i
        elif not value and start is not None:
            result.append([start, i])
            start = None
    return result

manifest = {'archive': str(ARCHIVE), 'entries': [], 'images': [], 'counts': {}}
by_character = defaultdict(list)
image_indices = defaultdict(int)
with zipfile.ZipFile(ARCHIVE) as z:
    for entry in z.infolist():
        if entry.is_dir():
            continue
        original = entry.filename
        parts = PurePosixPath(original.replace('\\', '/')).parts
        if any(p in ('..', '.') for p in parts) or PurePosixPath(original).is_absolute():
            raise ValueError('Unsafe source archive member: ' + repr(original))
        character = parts[0].split('_6_Expressions_Transparent_PNG')[0]
        if not re.fullmatch('[A-Za-z0-9_]+', character):
            raise ValueError('Unexpected character folder: ' + repr(character))
        data = z.read(entry)
        extension = PurePosixPath(parts[-1]).suffix.lower()
        if extension == '.png':
            image_indices[character] += 1
            idx = image_indices[character]
            original_base = PurePosixPath(parts[-1]).name
            if re.fullmatch(r'[A-Za-z0-9_\-]+\.png', original_base):
                base = original_base
            else:
                suffix = re.search(r'-(\d+)\.png$', original_base)
                ordinal = int(suffix.group(1)) if suffix else idx
                role = 'Sheet' if character in ('Martha', 'Rhoda') else 'Source'
                base = f'{character}_{ordinal:02d}_{role}.png'
            path = SOURCE / character / base
        else:
            if not re.fullmatch(r'[A-Za-z0-9_\-.]+', parts[-1]):
                raise ValueError('Unexpected metadata name')
            path = SOURCE / '_metadata' / character / parts[-1]
        path.parent.mkdir(parents=True, exist_ok=True)
        with path.open('xb') as f:
            f.write(data)
        record = {'source_zip_name': original, 'extracted_path': str(path), 'character': character, 'sha256': hashlib.sha256(data).hexdigest(), 'bytes': len(data)}
        manifest['entries'].append(record)
        if extension != '.png':
            continue
        with Image.open(io.BytesIO(data)) as im:
            rgba = im.convert('RGBA')
            alpha = rgba.getchannel('A')
            record = dict(record, width=im.width, height=im.height, mode=im.mode, frames=getattr(im, 'n_frames', 1), alpha_minmax=list(alpha.getextrema()), alpha_bbox=list(alpha.getbbox()) if alpha.getbbox() else None)
            record['alpha_bboxes'] = {}
            for threshold in (1, 16, 64, 128, 200):
                mask = alpha.point(lambda a, t=threshold: 255 if a >= t else 0)
                b = mask.getbbox()
                record['alpha_bboxes'][str(threshold)] = list(b) if b else None
                if threshold == 128:
                    xp, yp = mask.getprojection()
                    record['occupied_column_runs_alpha128'] = runs(xp)
                    record['occupied_row_runs_alpha128'] = runs(yp)
            manifest['images'].append(record)
            by_character[character].append(record)

def tile(record, width=300, height=420):
    tile = Image.new('RGB', (width, height), '#ece8e1')
    draw = ImageDraw.Draw(tile)
    draw.text((9, 8), Path(record['extracted_path']).name, fill='#171717')
    draw.text((9, 24), f"{record['width']} x {record['height']} {record['mode']}", fill='#171717')
    with Image.open(record['extracted_path']) as im:
        rgba = im.convert('RGBA')
        rgba.thumbnail((width - 20, height - 78), Image.Resampling.LANCZOS)
        x = (width - rgba.width) // 2
        y = 44 + (height - 78 - rgba.height) // 2
        tile.paste(rgba, (x, y), rgba)
    draw.text((9, height - 26), f"alpha bbox {record['alpha_bbox']}", fill='#333333')
    return tile

for character, items in by_character.items():
    cols = min(3, len(items))
    rows = (len(items) + cols - 1) // cols
    sheet = Image.new('RGB', (cols * 300, rows * 420), '#ece8e1')
    for n, record in enumerate(items):
        sheet.paste(tile(record), ((n % cols) * 300, (n // cols) * 420))
    sheet.save(INSPECTION / f'{character}_contact_sheet.jpg', quality=92)

normals = [items[0] for items in by_character.values()]
cols = 5
rows = (len(normals) + cols - 1) // cols
sheet = Image.new('RGB', (cols * 300, rows * 420), '#ece8e1')
for n, record in enumerate(normals):
    sheet.paste(tile(record), ((n % cols) * 300, (n // cols) * 420))
sheet.save(INSPECTION / 'all_characters_original_contact_sheet.jpg', quality=94)
manifest['counts'] = {'characters': len(by_character), 'png_files': len(manifest['images']), 'metadata_files': len(manifest['entries']) - len(manifest['images'])}
manifest_path = ROOT / 'source_manifest.json'
with manifest_path.open('x', encoding='utf-8') as f:
    json.dump(manifest, f, ensure_ascii=False, indent=2)
print(json.dumps({'counts': manifest['counts'], 'manifest': str(manifest_path), 'inspection': str(INSPECTION)}, ensure_ascii=False))
for character, items in by_character.items():
    sizes = sorted(set((r['width'], r['height'], r['mode'], r['frames']) for r in items))
    print(character, len(items), sizes)
