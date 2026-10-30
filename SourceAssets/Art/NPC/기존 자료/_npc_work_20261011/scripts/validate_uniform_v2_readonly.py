"""Read-only independent source/affine/raster validation; writes JSON only."""
from pathlib import Path
from collections import Counter, defaultdict
from PIL import Image
import json, math, hashlib, statistics, sys

WORK = Path(r'N:\개인\0게임개발\UDT3\Art\NPC\_npc_work_20261011')
OUTPUT = WORK.parent / 'NPC_UniformScale_1024x2048_v2_20261011'
MANIFEST = OUTPUT / 'uniform_geometry_manifest.json'
REPORT = WORK / 'qa_original_uniform_v2' / 'independent_affine_validation.json'

def normpath(value):
    return str(value).replace('/', '\\').casefold()

def read_json(path):
    return json.loads(Path(path).read_text(encoding='utf-8-sig'))

def sha256(path):
    h = hashlib.sha256()
    with Path(path).open('rb') as f:
        for block in iter(lambda: f.read(1024 * 1024), b''):
            h.update(block)
    return h.hexdigest()

def alpha_bbox(image, threshold):
    return image.getchannel('A').point(lambda a: 255 if a >= threshold else 0).getbbox()

def expected_pixel(src_pixels, crop, scale, tx, ty, out_x, out_y, supersample):
    # Independent inverse affine, bilinear alpha-premultiplied samples.
    cx, cy, cw, ch = crop
    sums = [0.0, 0.0, 0.0, 0.0]
    for sy in range(supersample):
        y = (out_y + (sy + 0.5) / supersample - ty) / scale - 0.5
        iy = math.floor(y)
        fy = y - iy
        for sx in range(supersample):
            x = (out_x + (sx + 0.5) / supersample - tx) / scale - 0.5
            ix = math.floor(x)
            fx = x - ix
            for dy in (0, 1):
                for dx in (0, 1):
                    px, py = ix + dx, iy + dy
                    if not (0 <= px < cw and 0 <= py < ch):
                        continue
                    weight = (1 - fx if dx == 0 else fx) * (1 - fy if dy == 0 else fy)
                    rgba = src_pixels[cx + px, cy + py]
                    a = rgba[3] * weight / 255.0
                    sums[3] += a
                    for channel in range(3):
                        sums[channel] += rgba[channel] * a
    alpha = max(0, min(255, round(sums[3] * 255 / (supersample * supersample))))
    if alpha == 0 or sums[3] <= 0:
        return (0, 0, 0, 0)
    return tuple(max(0, min(255, round(v / sums[3]))) for v in sums[:3]) + (alpha,)

def main():
    if not MANIFEST.exists():
        print('Manifest not ready. Validation prepared; no waiting or image modification.')
        return 2
    manifest = read_json(MANIFEST)
    images = manifest['images']
    inventory = read_json(WORK / 'source_manifest.json')
    originals = [e for e in inventory['entries'] if str(e['extracted_path']).lower().endswith('.png')]
    hashes = []
    failures = []
    for entry in originals:
        actual = sha256(entry['extracted_path'])
        passed = actual == entry['sha256']
        hashes.append({'source': entry['extracted_path'], 'expected_sha256': entry['sha256'], 'actual_sha256': actual, 'unchanged': passed})
        if not passed:
            failures.append('Original source SHA256 mismatch: ' + entry['extracted_path'])
    original_paths = {normpath(e['extracted_path']) for e in originals}
    if len(originals) != 69:
        failures.append(f'Expected69 original PNGs, found{len(originals)}')
    if len(images) != 84:
        failures.append(f'Expected84 output records, found{len(images)}')
    if manifest.get('canvas') != [1024, 2048]:
        failures.append('Manifest canvas is not1024x2048')

    sheets = read_json(WORK / 'inspection' / 'source_sheet_crop_recommendations.json')
    expected_cells = {}
    for sheet in sheets['sheets']:
        sheet_path = WORK / 'source' / sheet['source']
        for cell in sheet['rectangles']:
            x0, y0, x1, y1 = cell['rect']
            expression = cell['expression'].split('_', 1)[1]
            expected_cells[(normpath(sheet_path), expression)] = [x0, y0, x1 - x0, y1 - y0]
    landmarks = {r['character']: r for r in read_json(WORK / 'qa_original_uniform_v2' / 'manual_face_landmarks.json')['characters']}
    character_scales = defaultdict(set)
    counts = Counter()
    image_reports = []
    landmark_reports = []
    all_pixel_errors = []
    supersample = int(manifest['supersample'])

    for record in images:
        item_failures = []
        item_notes = []
        source_path = Path(record['source_path'])
        output_path = Path(record['output_path'])
        character = record['character']
        counts[character] += 1
        sx, sy = float(record['scale_x']), float(record['scale_y'])
        character_scales[character].add(sx)
        if not (sx > 0 and math.isclose(sx, sy, rel_tol=0, abs_tol=1e-12)):
            item_failures.append('X/Y scalar differs or is invalid')
        if normpath(source_path) not in original_paths:
            item_failures.append('Source is not an original extracted PNG')
        crop = record['crop_rect_xywh']
        if len(crop) != 4 or any(int(v) != v for v in crop):
            item_failures.append('Invalid integer XYWH crop')
        crop = list(map(int, crop))
        cx, cy, cw, ch = crop
        with Image.open(source_path) as source, Image.open(output_path) as output:
            if source.mode != 'RGBA':
                item_failures.append('Original source is notRGBA')
            if output.mode != 'RGBA' or output.size != (1024, 2048):
                item_failures.append('Output is not exact1024x2048RGBA')
            if not (0 <= cx < source.width and 0 <= cy < source.height and cw > 0 and ch > 0 and cx + cw <= source.width and cy + ch <= source.height):
                item_failures.append('Crop goes outside original source')
            key = (normpath(source_path), record['expression'])
            if character in ('Martha', 'Rhoda'):
                if expected_cells.get(key) != crop:
                    item_failures.append('Sheet crop differs from the reviewed native cell rectangle')
            elif crop != [0, 0, source.width, source.height]:
                item_failures.append('Individual original sprite was cropped')
            source_bbox = source.getchannel('A').crop((cx, cy, cx + cw, cy + ch)).point(lambda a: 255 if a >= 8 else 0).getbbox()
            if list(source_bbox) != record['source_bbox_in_crop']:
                item_failures.append('Native alpha8 bbox differs from manifest')
            tx, ty = map(float, record['translation_in_crop_coordinates'])
            anchor = float(record['anchor_x_original'])
            expected_tx = 512 - (anchor - cx) * sx
            expected_ty = float(record['ground_y']) - source_bbox[3] * sx
            if not (abs(tx - expected_tx) < 1e-6 and abs(ty - expected_ty) < 1e-6):
                item_failures.append('Affine translation does not match original crop/anchor/ground')
            mapped = [tx + source_bbox[0] * sx, ty + source_bbox[1] * sx, tx + source_bbox[2] * sx, ty + source_bbox[3] * sx]
            if not (mapped[0] >= 32 - 1e-6 and mapped[2] <= 992 + 1e-6 and mapped[1] >= 48 - 1e-6 and mapped[3] <= 2000 + 1e-6):
                item_failures.append('Mapped alpha8 bounds do not fit safe canvas')
            output_bbox = alpha_bbox(output, 8)
            if not (output_bbox[0] >= 31 and output_bbox[2] <= 993 and output_bbox[1] >= 47 and output_bbox[3] <= 2001):
                item_failures.append('Actual output alpha8 bounds do not fit the one-pixel filter tolerance')
            extrema = output.getchannel('A').getextrema()
            if extrema[0] != 0 or extrema[1] <= 0:
                item_failures.append('Output has no real transparency or is empty')
            predicted_bbox_error = max(abs(a - b) for a, b in zip(mapped, output_bbox))
            if predicted_bbox_error > 2.0:
                item_notes.append('Alpha8 threshold bbox moves slightly during antialias filtering; direct independent raster samples and safe-bounds checks determine conformance.')

            # Probe real output pixels across the original head, torso and lower body.
            # Transparent samples are included too; they detect unexpected remnants.
            src_pixels, out_pixels = source.load(), output.load()
            band_errors = defaultdict(list)
            band_counts = Counter()
            solid_band_counts = Counter()
            for iy in range(60):
                v = (iy + 0.5) / 60
                oy = int(math.floor(mapped[1] + v * (mapped[3] - mapped[1])))
                band = 'head' if v < 0.25 else 'torso' if v < 0.55 else 'lower_body'
                for ix in range(25):
                    u = (ix + 0.5) / 25
                    ox = int(math.floor(mapped[0] + u * (mapped[2] - mapped[0])))
                    expected = expected_pixel(src_pixels, crop, sx, tx, ty, ox, oy, supersample)
                    actual = out_pixels[ox, oy]
                    # Premultiplied color comparisons ignore invisible RGB atalpha0.
                    errors = [abs(actual[3] - expected[3])]
                    errors.extend(abs(actual[c] * actual[3] / 255 - expected[c] * expected[3] / 255) for c in range(3))
                    error = max(errors)
                    band_errors[band].append(error)
                    band_counts[band] += 1
                    if expected[3] >= 128:
                        solid_band_counts[band] += 1
            band_stats = {name: {'samples': band_counts[name], 'solid_samples': solid_band_counts[name], 'mean_premultiplied_rgba_error': statistics.mean(errors), 'maximum_premultiplied_rgba_error': max(errors)} for name, errors in band_errors.items()}
            errors = [v for values in band_errors.values() for v in values]
            all_pixel_errors.extend(errors)
            # GDI straight/premultiplied decode can quantize original edge colors by1-2.
            if max(errors) > 3.0:
                item_failures.append('Actual pixels do not match independent uniform resampling (error>3/255)')
            if any(solid_band_counts[b] < 3 for b in ('head', 'torso', 'lower_body')):
                item_failures.append('Too few actual subject samples in a body band')
            if record['expression'] == 'Normal' and '/Instrument/' not in record['output_relative']:
                lm = landmarks[character]
                crown = (lm['crown_y'] - cy) * sx + ty
                chin = (lm['chin_y'] - cy) * sx + ty
                feet = (lm['feet_baseline_y'] - cy) * sx + ty
                original_ratio = (lm['feet_baseline_y'] - lm['crown_y']) / (lm['chin_y'] - lm['crown_y'])
                rendered_ratio = (feet - crown) / (chin - crown)
                if not math.isclose(original_ratio, rendered_ratio, rel_tol=1e-12):
                    item_failures.append('Native head/body landmark ratio changed')
                landmark_reports.append({'character': character, 'source_stature_to_head_ratio': original_ratio, 'mapped_stature_to_head_ratio': rendered_ratio, 'ratio_unchanged': math.isclose(original_ratio, rendered_ratio, rel_tol=1e-12), 'reference_face_width_output': lm['facewidth_skin'] * sx, 'mapped_crown_chin_feet_y': [crown, chin, feet], 'raster_uniform_resampling_verified': max(errors) <= 3.0})
            image_reports.append({'output_relative': record['output_relative'], 'source_path': str(source_path), 'actual_output_size': list(output.size), 'actual_mode': output.mode, 'alpha_extrema': list(extrema), 'crop_rect_xywh': crop, 'equal_xy_scale': sx == sy, 'uniform_scalar': sx, 'mapped_bounds': mapped, 'actual_alpha8_bbox': list(output_bbox), 'bbox_maximum_difference_px': predicted_bbox_error, 'pixel_probe_bands': band_stats, 'raster_probes_pass': max(errors) <= 3.0, 'pass': not item_failures, 'failures': item_failures, 'notes': item_notes})
        failures.extend(record['output_relative'] + ': ' + f for f in item_failures)

    for character, count in counts.items():
        if count != (12 if character == 'Rhoda' else 6):
            failures.append(f'{character} has unexpected expression/variant count{count}')
        if len(character_scales[character]) != 1:
            failures.append(f'{character} has different scalars across expressions/variants')
    if len(counts) != 13:
        failures.append(f'Expected13 characters, found{len(counts)}')
    male_faces = [r['reference_face_width_output'] for r in landmark_reports if landmarks[r['character']]['sex'] == 'M']
    female_faces = [r['reference_face_width_output'] for r in landmark_reports if landmarks[r['character']]['sex'] == 'F']
    reference_ratio = statistics.mean(male_faces) / statistics.mean(female_faces)
    if not math.isclose(reference_ratio, 1.08, rel_tol=1e-10):
        failures.append('Male/female reference face ratio is not1.08')
    report = {'method': 'Independent read-only Pillow inspection plus separate inverse-affine premultiplied bilinear pixel calculations; no PNG mutations or re-rendered image outputs.', 'manifest': str(MANIFEST), 'pass': not failures, 'failures': failures, 'original_source_count': len(originals), 'original_source_hashes_all_unchanged': all(r['unchanged'] for r in hashes), 'final_sprite_count': len(images), 'character_counts': dict(counts), 'character_uniform_scalars': {k: sorted(v) for k, v in character_scales.items()}, 'canvas': [1024, 2048], 'male_to_female_reference_face_ratio': reference_ratio, 'face_ratio_limitation': 'Reference widths use manual projected Normal-face estimates; preserve pose/perspective rather than frontalizing each expression.', 'pixel_probe_total': len(all_pixel_errors), 'pixel_probe_maximum_error_255': max(all_pixel_errors), 'pixel_probe_mean_error_255': statistics.mean(all_pixel_errors), 'pixel_probe_tolerance_255': 3.0, 'landmark_ratios': landmark_reports, 'source_hashes': hashes, 'images': image_reports}
    REPORT.parent.mkdir(parents=True, exist_ok=True)
    REPORT.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding='utf-8')
    print(json.dumps({'report': str(REPORT), 'pass': report['pass'], 'source_count': len(originals), 'sprite_count': len(images), 'probes': len(all_pixel_errors), 'max_error_255': report['pixel_probe_maximum_error_255'], 'mean_error_255': report['pixel_probe_mean_error_255'], 'reference_face_ratio': reference_ratio, 'failures': failures}, ensure_ascii=False, indent=2))
    return 0 if report['pass'] else 1

if __name__ == '__main__':
    sys.exit(main())
