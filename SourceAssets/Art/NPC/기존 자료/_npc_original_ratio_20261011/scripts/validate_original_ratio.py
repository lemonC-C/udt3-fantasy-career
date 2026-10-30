"""Independent read-only validation of the original-pixel NPC proportion export.

Only the JSON report is written. Source/output PNGs and the ZIP are never changed.
The raster audit selects native source patches, maps them forward, then compares
the corresponding real output pixels against independently evaluated inverse
geometry and the documented premultiplied-alpha sampling contract.
"""
from __future__ import annotations

import argparse
from collections import Counter, defaultdict
from datetime import datetime, timezone
import hashlib
import json
import math
from pathlib import Path
import statistics
import sys

from PIL import Image


DEFAULT_WORK = Path(r"N:\개인\0게임개발\UDT3\Art\NPC\_npc_original_ratio_20261011")
DEFAULT_OUTPUT = DEFAULT_WORK.parent / "NPC_OriginalArt_FinalRatio_1024x2048_20261011"
CANVAS = (1024, 2048)
PIXEL_TOLERANCE = 4.0  # Out of 255; includes Windows GDI straight-alpha decode rounding.


def read_json(path):
    return json.loads(Path(path).read_text(encoding="utf-8-sig"))


def sha256(path):
    digest = hashlib.sha256()
    with Path(path).open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest()


def normalized_path(path):
    return str(Path(path).resolve()).replace("/", "\\").casefold()


def normalized_relative(path):
    return str(path).replace("\\", "/").casefold()


def alpha_bbox(image, threshold=8):
    return image.getchannel("A").point(lambda value: 255 if value >= threshold else 0).getbbox()


def close(a, b, tolerance=1e-7):
    return math.isclose(float(a), float(b), rel_tol=0, abs_tol=tolerance)


def finite_positive(value):
    return math.isfinite(float(value)) and float(value) > 0


class Geometry:
    """Contract geometry; derive slopes from the approved plan, not C# metadata.

    The collar integrates a cubic smoothstep derivative. Inversion uses a
    safeguarded Newton solve in unit coordinates, rather than the renderer's
    fixed-iteration source-coordinate bisection.
    """

    def __init__(self, plan, bbox):
        self.bbox = bbox
        self.crown = float(plan["crown_y"])
        self.chin = float(plan["chin_y"])
        self.neck = float(plan["neck_y"])
        self.guard = float(plan["head_uniform_end_y"])
        self.blend_end = float(plan["body_blend_end_y"])
        self.center = float(plan["face_center_x"])
        self.head_height = float(plan["target_head_height"])
        self.stature = float(plan["target_stature"])
        self.head = self.head_height / (self.chin - self.crown)
        self.body_x = float(plan["body_scale_x"])
        self.ground = float(plan.get("ground_y", 1968))
        self.band = self.blend_end - self.guard
        self.top = self.ground - self.stature + (bbox[1] - self.crown) * self.head
        self.guard_out = self.ground - self.stature + (self.guard - self.crown) * self.head
        remaining = bbox[3] - self.blend_end + self.band / 2
        self.body_y = (self.ground - self.guard_out - self.head * self.band / 2) / remaining
        self.blend_out = self.guard_out + self.band * (self.head + self.body_y) / 2
        self.x_offset = None

    def y(self, native_y):
        if native_y <= self.guard:
            return self.guard_out + (native_y - self.guard) * self.head
        if native_y >= self.blend_end:
            return self.blend_out + (native_y - self.blend_end) * self.body_y
        u = (native_y - self.guard) / self.band
        integral = u**3 * (1 - u / 2)
        return self.guard_out + self.band * (self.head * u + (self.body_y - self.head) * integral)

    def derivative(self, u):
        return self.head + (self.body_y - self.head) * (3 * u * u - 2 * u * u * u)

    def inverse_y(self, output_y):
        if output_y <= self.guard_out:
            return self.guard + (output_y - self.guard_out) / self.head
        if output_y >= self.blend_out:
            return self.blend_end + (output_y - self.blend_out) / self.body_y
        goal = (output_y - self.guard_out) / self.band
        lo, hi, u = 0.0, 1.0, (output_y - self.guard_out) / (self.blend_out - self.guard_out)
        for _ in range(35):
            current = self.head * u + (self.body_y - self.head) * u**3 * (1 - u / 2)
            residual = current - goal
            if abs(residual) < 1e-12:
                break
            if residual > 0:
                hi = u
            else:
                lo = u
            proposed = u - residual / self.derivative(u)
            u = proposed if lo < proposed < hi else (lo + hi) / 2
        return self.guard + self.band * u

    def x_scale(self, native_y):
        if native_y <= self.guard:
            return self.head
        if native_y >= self.blend_end:
            return self.body_x
        u = (native_y - self.guard) / self.band
        return self.head + (self.body_x - self.head) * u * u * (3 - 2 * u)

    def x(self, native_x, native_y):
        return self.x_offset + (native_x - self.center) * self.x_scale(native_y)

    def inverse(self, output_x, output_y):
        native_y = self.inverse_y(output_y)
        native_x = self.center + (output_x - self.x_offset) / self.x_scale(native_y)
        return native_x, native_y


def source_row_extents(alpha_bytes, width, bbox):
    rows = []
    for y in range(bbox[1], bbox[3]):
        offset = y * width
        left = next((x for x in range(bbox[0], bbox[2]) if alpha_bytes[offset + x] >= 8), None)
        if left is None:
            continue
        right = next(x + 1 for x in range(bbox[2] - 1, left - 1, -1) if alpha_bytes[offset + x] >= 8)
        rows.append((y, left, right))
    return rows


def choose_patches(source, crop, bbox, geometry, rows):
    """Select original pixels before consulting output; cover all anatomy bands."""
    cx, cy, _, _ = crop
    pixels = source.load()
    lower_length = bbox[3] - geometry.blend_end
    bands = [
        ("head", bbox[1], geometry.guard),
        ("collar", geometry.guard, geometry.blend_end),
        ("torso", geometry.blend_end, geometry.blend_end + lower_length * 0.46),
        ("lower_body", geometry.blend_end + lower_length * 0.46, bbox[3]),
    ]
    probes = []
    for name, top, bottom in bands:
        candidates = []
        for yi in range(25):
            y = min(bbox[3] - 1, max(bbox[1], int(top + (yi + 0.5) * (bottom - top) / 25)))
            for xi in range(31):
                x = min(bbox[2] - 1, int(bbox[0] + (xi + 0.5) * (bbox[2] - bbox[0]) / 31))
                if pixels[cx + x, cy + y][3] >= 128:
                    candidates.append((name, x + 0.5, y + 0.5))
        candidates = list(dict.fromkeys(candidates))
        if len(candidates) > 100:
            candidates = [candidates[int(i * len(candidates) / 100)] for i in range(100)]
        probes.extend(candidates)
    # Include original fine alpha edges/hair/props on both sides throughout the sprite.
    step = max(1, len(rows) // 90)
    for y, left, right in rows[::step]:
        probes.append(("silhouette_edge", left + 0.5, y + 0.5))
        probes.append(("silhouette_edge", right - 0.5, y + 0.5))
    return probes


def expected_pixel(source_pixels, crop, geometry, output_x, output_y):
    """Evaluate only selected output pixels, using the published 2x2 filter."""
    cx, cy, width, height = crop
    alpha_sum = 0.0
    premult = [0.0, 0.0, 0.0]
    for oy in (0.25, 0.75):
        for ox in (0.25, 0.75):
            x, y = geometry.inverse(output_x + ox, output_y + oy)
            x, y = x - 0.5, y - 0.5
            ix, iy = math.floor(x), math.floor(y)
            fx, fy = x - ix, y - iy
            for dx, wx in ((0, 1 - fx), (1, fx)):
                for dy, wy in ((0, 1 - fy), (1, fy)):
                    px, py = ix + dx, iy + dy
                    if not (0 <= px < width and 0 <= py < height):
                        continue
                    pixel = source_pixels[cx + px, cy + py]
                    aw = pixel[3] / 255 * wx * wy
                    alpha_sum += aw
                    for c in range(3):
                        premult[c] += pixel[c] * aw
    alpha = min(255, max(0, round(alpha_sum * 255 / 4)))
    if alpha == 0 or alpha_sum <= 0:
        return (0, 0, 0, 0)
    return tuple(min(255, max(0, round(v / alpha_sum))) for v in premult) + (alpha,)


def pixel_error(actual, expected):
    errors = [abs(actual[3] - expected[3])]
    errors.extend(abs(actual[c] * actual[3] / 255 - expected[c] * expected[3] / 255) for c in range(3))
    return max(errors)


def summarize_errors(values):
    ordered = sorted(values)
    return {
        "samples": len(values),
        "mean_premultiplied_rgba_error": statistics.mean(values) if values else None,
        "p95_premultiplied_rgba_error": ordered[min(len(ordered) - 1, int(len(ordered) * 0.95))] if values else None,
        "maximum_premultiplied_rgba_error": max(values) if values else None,
    }


def validate(args):
    work, output_root = args.work.resolve(), args.output_root.resolve()
    source_manifest = read_json(work / "original_source_manifest.json")
    native_plan = read_json(work / "original_sprite_input_plan.json")
    originals = [e for e in source_manifest["entries"] if str(e["extracted_path"]).lower().endswith(".png")]
    failures, notes = [], []
    expected_outputs = {normalized_relative(e["output_relative"]): e for e in native_plan}
    source_index = {normalized_path(e["extracted_path"]): e for e in originals}
    archive_hash = sha256(source_manifest["archive"])
    archive_unchanged = archive_hash == source_manifest["archive_sha256"]
    if not archive_unchanged:
        failures.append("Original NPC.zip SHA256 changed")
    hashes = []
    for entry in originals:
        actual = sha256(entry["extracted_path"])
        unchanged = actual == entry["sha256"]
        hashes.append({"source": entry["extracted_path"], "expected_sha256": entry["sha256"], "actual_sha256": actual, "unchanged": unchanged})
        if not unchanged:
            failures.append("Original PNG SHA256 changed: " + entry["extracted_path"])
    if len(originals) != 69 or len(native_plan) != 84 or len(expected_outputs) != 84:
        failures.append("Original inventory does not contain69 PNGs /84 unique sprite records")
    report = {
        "validator": "independent-original-pixel-ratio-v1",
        "checked_utc": datetime.now(timezone.utc).isoformat(),
        "read_only_bitmap_validation": True,
        "archive": source_manifest["archive"], "archive_sha256": archive_hash,
        "archive_unchanged": archive_unchanged, "source_png_count": len(originals),
        "all_original_png_hashes_unchanged": all(h["unchanged"] for h in hashes),
        "source_hashes": hashes, "output_root": str(output_root),
        "plan_path": str(args.plan), "geometry_manifest": str(args.geometry_manifest),
        "canvas": list(CANVAS), "expected_sprite_count": 84,
        "pixel_audit_method": "Source-selected head/collar/torso/lower/edge patches, independent forward registration and safeguarded Newton inverse of documented geometry; selected real output pixels compared with2x2 premultiplied-alpha bilinear contract. No image rendering or bitmap writes.",
        "pixel_tolerance_out_of255": PIXEL_TOLERANCE,
        "old_male8percent_and_v3_height_policies_applied": False,
    }
    if not args.plan.exists() or not args.geometry_manifest.exists():
        report.update(status="not_ready", passed=False, failures=failures, notes=["Final plan or completed geometry manifest is not ready; no output pass claimed."])
        return report, 2
    plans = read_json(args.plan)
    records = read_json(args.geometry_manifest)
    if not isinstance(plans, list) or not isinstance(records, list):
        raise ValueError("Plan and geometry manifest must be JSON arrays")
    planned = {normalized_relative(e["output_relative"]): e for e in plans}
    recorded = {normalized_relative(e["output_relative"]): e for e in records}
    target_document = read_json(work / "qa" / "target_ratio_landmarks.json")
    target_index = {e["character"]: e for e in target_document["characters"]}
    size_summary = read_json(work / "qa" / "original_ratio_plan_summary.json")
    common_reference_scale = float(size_summary["global_reference_scale"])
    reference_hash = sha256(target_document["reference_file"])
    reference_unchanged = reference_hash == target_document["reference_sha256"]
    if not reference_unchanged:
        failures.append("Approved geometry-only reference SHA256 changed")
    source_landmarks = read_json(work / "qa" / "source_proportion_landmarks.json")
    face_safety = {normalized_relative(e["output_relative"]): e for e in source_landmarks["variant_overrides"]}
    if len(plans) != 84 or len(planned) != 84 or set(planned) != set(expected_outputs):
        failures.append("Geometry plan does not exactly match all84 original sprite destinations")
    if len(records) != 84 or len(recorded) != 84 or set(recorded) != set(expected_outputs):
        failures.append("Geometry manifest does not exactly match all84 original sprite destinations")
    characters = source_manifest["characters"]
    actual_outputs = {}
    for character in characters:
        folder = output_root / character
        if folder.exists():
            for path in folder.rglob("*.png"):
                actual_outputs[normalized_relative(path.relative_to(output_root))] = path
    if set(actual_outputs) != set(expected_outputs):
        failures.append("Actual character-folder PNG inventory differs from the84 approved names")
    counts = Counter(e["character"] for e in native_plan)
    expected_counts = {c: (12 if c == "Rhoda" else 6) for c in characters}
    if dict(counts) != expected_counts:
        failures.append("Per-character expression counts differ from12 Rhoda /6 others")
    phoebe = [e for e in native_plan if e["character"] == "Phoebe"]
    phoebe_content = any(e["expression"] == "Content" and str(e["output_relative"]).endswith("Phoebe_06_Content.png") for e in phoebe)
    rhoda_instrument = [e for e in native_plan if e["character"] == "Rhoda" and e["variant"] == "Instrument"]
    if not phoebe_content or len(rhoda_instrument) != 6:
        failures.append("Phoebe Content or six Rhoda Instrument sprites are missing")
    image_reports, all_errors = [], []
    for key, original in expected_outputs.items():
        if key not in planned or key not in recorded or key not in actual_outputs:
            continue
        plan, record, output_path = planned[key], recorded[key], actual_outputs[key]
        target = target_index[original["character"]]
        item_failures, item_notes = [], []
        source_path = Path(original["source_path"])
        crop = list(map(int, original["crop_rect"]))
        cx, cy, cw, ch = crop
        for item, label in ((plan, "plan"), (record, "manifest")):
            if normalized_path(item["source_path"]) != normalized_path(source_path):
                item_failures.append(label + " source is not the reviewed original PNG")
            if list(item["crop_rect"]) != crop:
                item_failures.append(label + " native cell/full-image crop differs from original inventory")
        if normalized_path(source_path) not in source_index:
            item_failures.append("Source is outside the69 original ZIP PNGs")
        if plan.get("source_sha256") != original["source_sha256"]:
            item_failures.append("Plan original source SHA256 differs from fresh ZIP inventory")
        if not close(plan["target_head_height"], target["head_length_px"] * common_reference_scale) or not close(plan["target_stature"], target["stature_px"] * common_reference_scale):
            item_failures.append("Plan head/stature does not follow the locked reference with one common scale")
        safe_chin = face_safety.get(key, {}).get("manual_visible_chin_or_beard_y_upper_bound")
        if safe_chin is not None and float(plan["head_uniform_end_y"]) < float(safe_chin):
            item_failures.append("Uniform head region ends above the independently inspected actual chin/beard")
        if record.get("creative_generation") is not False:
            item_failures.append("Manifest original-pixel/no-generation declaration missing")
        with Image.open(source_path) as source, Image.open(output_path) as output:
            if source.mode != "RGBA" or output.mode != "RGBA" or output.size != CANVAS:
                item_failures.append("Source/output mode or exact1024x2048RGBA canvas is invalid")
            if not (0 <= cx < source.width and 0 <= cy < source.height and cw > 0 and ch > 0 and cx + cw <= source.width and cy + ch <= source.height):
                raise ValueError("Original native crop outside PNG: " + str(source_path))
            alpha = source.getchannel("A").crop((cx, cy, cx + cw, cy + ch))
            bbox = alpha.point(lambda a: 255 if a >= 8 else 0).getbbox()
            if list(bbox) != original["source_bbox_in_crop"] or list(bbox) != list(record["source_bbox"]):
                item_failures.append("Actual original alpha8 bbox differs from recorded native geometry")
            if not (0 <= float(plan["crown_y"]) < float(plan["chin_y"]) < float(plan["neck_y"]) < bbox[3]):
                item_failures.append("Invalid ordered native head/collar landmarks")
            if not (float(plan["chin_y"]) <= float(plan["head_uniform_end_y"]) < float(plan["body_blend_end_y"]) < bbox[3]):
                item_failures.append("Head guard does not preserve the complete measured head before blending")
            geometry = Geometry(plan, bbox)
            if not all(finite_positive(v) for v in (geometry.head, geometry.body_x, geometry.body_y)):
                raise ValueError("Nonpositive geometry scale: " + key)
            rows = source_row_extents(alpha.tobytes(), cw, bbox)
            left = min((l - geometry.center) * geometry.x_scale(y + 0.5) for y, l, r in rows)
            right = max((r - geometry.center) * geometry.x_scale(y + 0.5) for y, l, r in rows)
            geometry.x_offset = 512 - (left + right) / 2
            mapped_bbox = [geometry.x_offset + left, geometry.y(bbox[1]), geometry.x_offset + right, geometry.y(bbox[3])]
            normal_width_error = None
            if original["expression"] == "Normal" and original["variant"] == "Base":
                normal_width_error = (right - left) - target["fullbody_width_px"] * common_reference_scale
                if abs(normal_width_error) > 1e-5:
                    item_failures.append("Normal fullbody width does not follow the locked geometry reference")
            expected_fields = {
                "crown_y": geometry.crown, "chin_y": geometry.chin, "neck_y": geometry.neck,
                "head_uniform_end_y": geometry.guard, "body_blend_end_y": geometry.blend_end,
                "face_center_x": geometry.center, "head_scale": geometry.head,
                "body_scale_x": geometry.body_x, "body_scale_y": geometry.body_y,
                "target_top": geometry.top, "x_offset": geometry.x_offset,
                "target_stature": geometry.stature, "target_head_height": geometry.head_height,
                "target_crown_y": geometry.y(geometry.crown), "target_chin_y": geometry.y(geometry.chin),
            }
            for field, expected in expected_fields.items():
                if not close(record[field], expected):
                    item_failures.append("Manifest geometry differs from independently derived plan: " + field)
            if any(not close(a, b) for a, b in zip(record["target_bbox"], mapped_bbox)):
                item_failures.append("Manifest mapped original support bbox differs from independent row measurements")
            if not (mapped_bbox[0] >= 31 - 1e-7 and mapped_bbox[2] <= 993 + 1e-7 and mapped_bbox[1] >= 47 - 1e-7 and mapped_bbox[3] <= 2000 + 1e-7):
                item_failures.append("Mapped original visible support leaves the renderer's safe canvas")
            alpha_extrema = output.getchannel("A").getextrema()
            output_bbox = alpha_bbox(output, 8)
            core_bbox = alpha_bbox(output, 128)
            if alpha_extrema[0] != 0 or alpha_extrema[1] < 128 or output_bbox is None:
                item_failures.append("Output is empty or lacks real transparency")
            elif not (0 < output_bbox[0] < output_bbox[2] < CANVAS[0] and 0 < output_bbox[1] < output_bbox[3] < CANVAS[1]):
                item_failures.append("Visible alpha8 silhouette touches canvas edge: possible clipping")
            probes = choose_patches(source, crop, bbox, geometry, rows)
            source_pixels, output_pixels = source.load(), output.load()
            band_errors, solid_counts = defaultdict(list), Counter()
            visited = set()
            worst = []
            for band, sx, sy in probes:
                ox, oy = math.floor(geometry.x(sx, sy)), math.floor(geometry.y(sy))
                if not (0 <= ox < output.width and 0 <= oy < output.height):
                    item_failures.append("Forward-mapped source patch falls outside canvas")
                    continue
                if (band, ox, oy) in visited:
                    continue
                visited.add((band, ox, oy))
                expected = expected_pixel(source_pixels, crop, geometry, ox, oy)
                actual = output_pixels[ox, oy]
                error = pixel_error(actual, expected)
                band_errors[band].append(error)
                if expected[3] >= 128:
                    solid_counts[band] += 1
                if error > PIXEL_TOLERANCE and len(worst) < 8:
                    worst.append({"band": band, "output_xy": [ox, oy], "source_patch_center_xy_in_crop": [sx, sy], "expected_rgba": list(expected), "actual_rgba": list(actual), "error": error})
            # Native alpha0 areas and blank canvas independently detect added imagery.
            for oy in (8, 28, 2020, 2040):
                for ox in (8, 28, 128, 384, 512, 640, 896, 996, 1016):
                    expected = expected_pixel(source_pixels, crop, geometry, ox, oy)
                    error = pixel_error(output_pixels[ox, oy], expected)
                    band_errors["canvas_background"].append(error)
                    if error > PIXEL_TOLERANCE and len(worst) < 8:
                        worst.append({"band": "canvas_background", "output_xy": [ox, oy], "error": error})
            stats = {name: {**summarize_errors(values), "solid_samples": solid_counts[name]} for name, values in band_errors.items()}
            item_errors = [e for values in band_errors.values() for e in values]
            all_errors.extend(item_errors)
            if max(item_errors, default=math.inf) > PIXEL_TOLERANCE:
                item_failures.append("Real output patches do not match original-pixel resampling contract")
            for band in ("head", "torso", "lower_body"):
                if solid_counts[band] < 8:
                    item_failures.append("Too few original subject pixels sampled in " + band)
            if output_bbox is not None and max(abs(a - b) for a, b in zip(output_bbox, mapped_bbox)) > 2:
                item_notes.append("Measured alpha8 bbox differs from mapped support by more than2px; retain reported threshold/resampling effect without altering original edges.")
            image_reports.append({
                "output_relative": original["output_relative"], "character": original["character"],
                "expression": original["expression"], "variant": original["variant"],
                "source_path": str(source_path), "source_sha256": original["source_sha256"],
                "output_sha256": sha256(output_path), "size": list(output.size), "mode": output.mode,
                "alpha_extrema": list(alpha_extrema), "source_crop_rect_xywh": crop,
                "source_alpha8_bbox_in_crop": list(bbox), "actual_alpha8_bbox": list(output_bbox) if output_bbox else None,
                "actual_alpha128_bbox": list(core_bbox) if core_bbox else None,
                "mapped_original_support_bbox": mapped_bbox,
                "head_scale_xy": geometry.head, "body_scale_x": geometry.body_x, "body_scale_y": geometry.body_y,
                "target_head_to_stature_ratio": geometry.head_height / geometry.stature,
                "approved_reference_head_to_stature_ratio": target["head_length_px"] / target["stature_px"],
                "normal_width_error_against_common_scaled_reference_px": normal_width_error,
                "manual_face_safety_upper_bound_in_crop": safe_chin,
                "face_guard_preserves_uniform_xy_original_head": safe_chin is None or geometry.guard >= float(safe_chin),
                "native_patch_pixel_checks": stats, "first_failed_probes": worst,
                "passed": not item_failures, "failures": item_failures, "notes": item_notes,
            })
            failures.extend(original["output_relative"] + ": " + failure for failure in item_failures)
    report.update({
        "status": "complete", "passed": not failures, "failures": failures, "notes": notes,
        "actual_character_folder_png_count": len(actual_outputs), "checked_sprite_count": len(image_reports),
        "character_counts": dict(counts), "phoebe06_content_present": phoebe_content,
        "rhoda_instrument_count": len(rhoda_instrument),
        "geometry_only_reference_sha256": reference_hash,
        "geometry_only_reference_unchanged": reference_unchanged,
        "common_geometry_reference_scale": common_reference_scale,
        "source_geometry_only_no_generated_asset_paths": all(normalized_path(p["source_path"]) in source_index for p in plans),
        "pixel_audit_summary": summarize_errors(all_errors), "images": image_reports,
    })
    return report, 0 if report["passed"] else 1


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--work", type=Path, default=DEFAULT_WORK)
    parser.add_argument("--output-root", type=Path, default=DEFAULT_OUTPUT)
    parser.add_argument("--plan", type=Path)
    parser.add_argument("--geometry-manifest", type=Path)
    parser.add_argument("--report", type=Path)
    args = parser.parse_args()
    args.plan = args.plan or args.work / "scripts" / "original_ratio_plan.json"
    args.geometry_manifest = args.geometry_manifest or args.output_root / "Metadata" / "geometry_manifest.json"
    args.report = args.report or args.work / "qa" / "independent_original_ratio_validation.json"
    # A metadata report must stay outside art output/source, so no PNG mutation is possible.
    report_path = args.report.resolve()
    for protected in (args.output_root.resolve(), (args.work / "source").resolve()):
        if report_path == protected or protected in report_path.parents:
            raise ValueError("QA JSON report must be outside source/deliverable roots")
    report, exit_code = validate(args)
    args.report.parent.mkdir(parents=True, exist_ok=True)
    args.report.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    print(json.dumps({"status": report["status"], "passed": report["passed"], "checked_sprite_count": report.get("checked_sprite_count", 0), "failure_count": len(report["failures"]), "report": str(args.report)}, ensure_ascii=False))
    return exit_code


if __name__ == "__main__":
    sys.exit(main())
