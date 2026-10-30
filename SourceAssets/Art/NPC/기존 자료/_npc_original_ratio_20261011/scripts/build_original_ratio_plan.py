"""Read original RGBA silhouettes and write the geometric renderer plan; never edit images."""
from __future__ import annotations

import argparse
import hashlib
import json
from pathlib import Path
from PIL import Image

DEFAULT_WORK = Path(r'N:\개인\0게임개발\UDT3\Art\NPC\_npc_original_ratio_20261011')
GROUND = 1968.0
SAFE_WIDTH = 960.0
SAFE_TOP = 48.0


def read_json(path):
    return json.loads(Path(path).read_text(encoding='utf-8-sig'))


class OriginalStats:
    def __init__(self):
        self.alpha_cache = {}
        self.stats_cache = {}
        self.hash_cache = {}

    def analyze(self, item):
        path = str(Path(item['source_path']).resolve())
        crop = tuple(item['crop_rect'])
        key = path, crop
        if path not in self.hash_cache:
            self.hash_cache[path] = hashlib.sha256(Path(path).read_bytes()).hexdigest()
        if self.hash_cache[path] != item['source_sha256'].lower():
            raise ValueError('Original source SHA256 mismatch: ' + path)
        if key in self.stats_cache:
            return self.stats_cache[key]
        if path not in self.alpha_cache:
            with Image.open(path) as image:
                if 'A' not in image.getbands():
                    raise ValueError('Original must have alpha: ' + path)
                self.alpha_cache[path] = image.getchannel('A').copy()
        left, top, width, height = crop
        alpha = self.alpha_cache[path]
        if min(left, top) < 0 or width <= 0 or height <= 0 or left + width > alpha.width or top + height > alpha.height:
            raise ValueError('Invalid crop: ' + item['output_relative'])
        # Geometry threshold only. Source/output alpha pixels are not rewritten.
        mask = alpha.crop((left, top, left + width, top + height)).point([255 if a >= 8 else 0 for a in range(256)])
        bbox = mask.getbbox()
        if bbox is None:
            raise ValueError('Empty original alpha8 silhouette: ' + item['output_relative'])
        data = mask.tobytes()
        rows = []
        for y in range(height):
            row = data[y * width:(y + 1) * width]
            first = row.find(b'\xff')
            rows.append((width, 0) if first < 0 else (first, row.rfind(b'\xff') + 1))
        stats = dict(bbox=list(bbox), rows=rows, width=width, height=height,
                     box_height=bbox[3] - bbox[1], box_center_x=(bbox[0] + bbox[2]) * .5)
        self.stats_cache[key] = stats
        return stats


def horizontal_extents(stats, landmarks, head_scale, body_scale_x):
    center = landmarks['face_center_x']
    a, b = landmarks['head_uniform_end_y'], landmarks['body_blend_end_y']
    left, right = float('inf'), float('-inf')
    for y in range(stats['bbox'][1], stats['bbox'][3]):
        row_left, row_right = stats['rows'][y]
        if row_right <= row_left:
            continue
        sample_y = y + .5
        if sample_y <= a:
            scale = head_scale
        elif sample_y >= b:
            scale = body_scale_x
        else:
            u = (sample_y - a) / (b - a)
            blend = u * u * (3 - 2 * u)
            scale = head_scale + (body_scale_x - head_scale) * blend
        left = min(left, (row_left - center) * scale)
        right = max(right, (row_right - center) * scale)
    return left, right


def solve_normal_body_x(stats, landmarks, head_scale, desired_width):
    def width(scale):
        l, r = horizontal_extents(stats, landmarks, head_scale, scale)
        return r - l
    lo = 1e-9
    minimum_width = width(lo)
    if minimum_width > desired_width + 1e-6:
        raise ValueError(f"Protected normal head/props width {minimum_width:.6f} exceeds target {desired_width:.6f}")
    hi = max(head_scale, desired_width / (stats['bbox'][2] - stats['bbox'][0]))
    while width(hi) < desired_width:
        hi *= 2
        if hi > 100:
            raise ValueError('Could not bracket body X width calibration')
    for _ in range(70):
        mid = (lo + hi) * .5
        if width(mid) < desired_width:
            lo = mid
        else:
            hi = mid
    value = (lo + hi) * .5
    actual = width(value)
    if abs(actual - desired_width) > 1e-5:
        raise AssertionError('Normal width solve failed')
    return value


def explicit_override_index(source):
    result = {}
    # Optional actual measurements supersede bbox-based inference. Safety bounds
    # remain independent; they are never used as measured head lengths.
    for key in ('exact_geometry_overrides', 'actual_geometry_overrides'):
        values = source.get(key, [])
        if isinstance(values, dict):
            values = [dict(v, output_relative=k) for k, v in values.items()]
        for value in values:
            result[value['output_relative']] = value
    return result


def infer_landmarks(item, stats, normal_stats, character, safety, explicit):
    normal = character['normal']
    native_scale = stats['box_height'] / normal_stats['box_height']
    is_normal = item['expression'] == 'Normal' and item.get('variant', 'Base') == 'Base'
    if is_normal:
        native_scale = 1.0
        crown = float(normal['crown_y'])
        chin = float(normal['visible_chin_or_beard_bottom_y'])
        neck = float(normal['neck_transition_y'])
        center = float(normal['facecenterx'])
        method = 'manual_original_normal_crown_chin_neck_facecenter'
    else:
        crown = stats['bbox'][1] + (normal['crown_y'] - normal_stats['bbox'][1]) * native_scale
        chin = stats['bbox'][1] + (normal['visible_chin_or_beard_bottom_y'] - normal_stats['bbox'][1]) * native_scale
        neck = stats['bbox'][1] + (normal['neck_transition_y'] - normal_stats['bbox'][1]) * native_scale
        center = stats['box_center_x'] + (normal['facecenterx'] - normal_stats['box_center_x']) * native_scale
        method = 'normal_geometry_inferred_from_native_alpha8_bbox_height_and_offsets_with_manual_face_safety_guard'
    if explicit:
        crown = float(explicit.get('crown_y', crown))
        chin = float(explicit.get('chin_y', explicit.get('visible_chin_or_beard_bottom_y', chin)))
        neck = float(explicit.get('neck_y', explicit.get('neck_transition_y', neck)))
        center = float(explicit.get('face_center_x', explicit.get('facecenterx', center)))
        native_scale = float(explicit.get('native_relative_scale', native_scale))
        method += '+manual_actual_geometry_override'
    bound = safety.get('manual_visible_chin_or_beard_y_upper_bound', chin)
    a = max(chin, float(bound)) + 2.0
    normal_band = min(80.0, max(20.0, normal['neck_transition_y'] - normal['visible_chin_or_beard_bottom_y']))
    b = max(a + normal_band * native_scale, neck)
    if not (0 <= center < stats['width'] and crown < chin <= a < b < stats['bbox'][3] and native_scale > 0):
        raise ValueError('Invalid inferred original landmarks: ' + item['output_relative'])
    return dict(face_center_x=center, crown_y=crown, chin_y=chin, neck_y=neck,
                head_uniform_end_y=a, body_blend_end_y=b, native_relative_scale=native_scale,
                landmark_method=method, observed_face_safety_upper_bound=float(bound))


def unit_geometry(stats, landmarks, target, body_scale_x):
    head_scale = target['head_length_px'] / (landmarks['chin_y'] - landmarks['crown_y'])
    a, b = landmarks['head_uniform_end_y'], landmarks['body_blend_end_y']
    band = b - a
    body_y = (target['stature_px'] - head_scale * (a - landmarks['crown_y'] + band * .5)) / (stats['bbox'][3] - b + band * .5)
    if body_y <= 0:
        raise ValueError('Nonpositive geometric body Y scale')
    l, r = horizontal_extents(stats, landmarks, head_scale, body_scale_x)
    coverage_above_feet = target['stature_px'] + (landmarks['crown_y'] - stats['bbox'][1]) * head_scale
    return dict(head_scale=head_scale, body_scale_y=body_y, body_scale_x=body_scale_x,
                extent_left=l, extent_right=r, width=r-l, crown_to_feet=target['stature_px'],
                coverage_above_feet=coverage_above_feet)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--work', type=Path, default=DEFAULT_WORK)
    parser.add_argument('--max-reference-scale', type=float, default=4.0)
    args = parser.parse_args()
    work = args.work.resolve()
    inputs = read_json(work / 'original_sprite_input_plan.json')
    target_document = read_json(work / 'qa' / 'target_ratio_landmarks.json')
    source_document = read_json(work / 'qa' / 'source_proportion_landmarks.json')
    targets = {r['character']: r for r in target_document['characters']}
    source_characters = {r['character']: r for r in source_document['characters']}
    safety = {r['output_relative']: r for r in source_document['variant_overrides']}
    explicit = explicit_override_index(source_document)
    normals = {r['character']: r for r in inputs if r['expression'] == 'Normal' and r.get('variant', 'Base') == 'Base'}
    if len(inputs) != 84 or len(normals) != 13 or len({r['output_relative'] for r in inputs}) != 84:
        raise ValueError('Expected84 unique sprites and13 Base normals')
    stats_reader = OriginalStats()
    normal_stats = {name: stats_reader.analyze(item) for name, item in normals.items()}
    all_stats = {r['output_relative']: stats_reader.analyze(r) for r in inputs}
    landmarks = {r['output_relative']: infer_landmarks(r, all_stats[r['output_relative']], normal_stats[r['character']],
                    source_characters[r['character']], safety.get(r['output_relative'], {}), explicit.get(r['output_relative'], {})) for r in inputs}
    canonical_body_x = {}
    for name, item in normals.items():
        lm = landmarks[item['output_relative']]
        hs = targets[name]['head_length_px'] / (lm['chin_y'] - lm['crown_y'])
        canonical_body_x[name] = solve_normal_body_x(normal_stats[name], lm, hs, targets[name]['fullbody_width_px'])
    units = {}
    for item in inputs:
        rel = item['output_relative']; lm = landmarks[rel]
        bx = canonical_body_x[item['character']] / lm['native_relative_scale']
        units[rel] = unit_geometry(all_stats[rel], lm, targets[item['character']], bx)
    widest = max(units, key=lambda rel: units[rel]['width'])
    highest = max(units, key=lambda rel: units[rel]['coverage_above_feet'])
    width_limit = SAFE_WIDTH / units[widest]['width']
    height_limit = (GROUND - SAFE_TOP) / units[highest]['coverage_above_feet']
    common_k = .995 * min(args.max_reference_scale, width_limit, height_limit)
    if common_k <= 0:
        raise ValueError('Invalid global reference scale')
    plan, fit = [], []
    for item in inputs:
        rel = item['output_relative']; name = item['character']; lm = landmarks[rel]; unit = units[rel]
        record = {k: item[k] for k in ('source_path', 'crop_rect', 'source_sha256', 'character', 'expression', 'variant', 'output_relative')}
        record.update({k: lm[k] for k in ('face_center_x', 'crown_y', 'chin_y', 'neck_y', 'head_uniform_end_y', 'body_blend_end_y', 'native_relative_scale', 'landmark_method')})
        record.update(target_head_height=targets[name]['head_length_px'] * common_k,
                      target_stature=targets[name]['stature_px'] * common_k,
                      body_scale_x=unit['body_scale_x'] * common_k)
        plan.append(record)
        width = unit['width'] * common_k
        top = GROUND - unit['coverage_above_feet'] * common_k
        mapped = [512-width*.5, top, 512+width*.5, GROUND]
        safe = mapped[0] >= 32 and mapped[1] >= 48 and mapped[2] <= 992 and mapped[3] <= 2000
        if not safe:
            raise AssertionError('All-pose global fit failed: ' + rel)
        fit.append(dict(output_relative=rel, source_bbox_alpha8=all_stats[rel]['bbox'],
                        unit_width=unit['width'], unit_coverage_above_feet=unit['coverage_above_feet'],
                        mapped_alpha8_bounds=mapped, safe=safe,
                        head_scale=unit['head_scale']*common_k, body_scale_x=unit['body_scale_x']*common_k,
                        body_scale_y=unit['body_scale_y']*common_k,
                        crown_to_feet=targets[name]['stature_px']*common_k,
                        measured_head_height=targets[name]['head_length_px']*common_k,
                        face_safety_upper_bound=lm['observed_face_safety_upper_bound'],
                        head_uniform_end_y=lm['head_uniform_end_y'], body_blend_end_y=lm['body_blend_end_y']))
    summary = dict(canvas=[1024,2048], ground_y=GROUND, safe_rectangle=[32,48,992,2000],
        global_reference_scale=common_k, global_scale_cap=args.max_reference_scale, margin_factor=.995,
        width_limit=width_limit, height_limit=height_limit, limiting_width_output=widest, limiting_height_output=highest,
        count=len(plan), original_sha256_verified_count=len(stats_reader.hash_cache),
        source_inputs=str(work/'original_sprite_input_plan.json'), source_landmarks=str(work/'qa/source_proportion_landmarks.json'),
        target_landmarks=str(work/'qa/target_ratio_landmarks.json'),
        target_reference_sha256=target_document['reference_sha256'],
        policy='Original ZIP source pixels only. Uniform XY head scale, separate guarded head end, smoothstep collar/body X blend and integrated smoothstep body Y mapping. Target head/stature ratio and normal total width measured from approved corrected V1 reference. One global K fits84 poses; no individual character/variant shrinking.',
        inference_limit='Non-normal source head location/scale inferred from native alpha8 bbox height and offsets except explicitly measured overrides. Full pose bounding boxes can vary with expressions/props; conservative manual face guard ensures actual face pixels remain above the uniform-region end. This is metadata inference, not exact facial registration.',
        canonical_body_scale_x_at_K1=canonical_body_x, all_84_fit=all(r['safe'] for r in fit),
        maximum_output_width=max(r['mapped_alpha8_bounds'][2]-r['mapped_alpha8_bounds'][0] for r in fit),
        minimum_output_top=min(r['mapped_alpha8_bounds'][1] for r in fit), poses=fit)
    scripts = work/'scripts'; scripts.mkdir(parents=True, exist_ok=True)
    plan_path = scripts/'original_ratio_plan.json'
    summary_path = work/'qa'/'original_ratio_plan_summary.json'
    plan_path.write_text(json.dumps(plan,ensure_ascii=False,indent=2),encoding='utf-8')
    summary_path.write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps({k:summary[k] for k in ('count','global_reference_scale','width_limit','height_limit','limiting_width_output','limiting_height_output','all_84_fit','maximum_output_width','minimum_output_top')},indent=2))
    print(plan_path)
    print(summary_path)


if __name__ == '__main__':
    main()
