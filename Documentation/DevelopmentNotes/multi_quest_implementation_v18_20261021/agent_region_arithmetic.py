"""Independent arithmetic mirror only; this does not execute Unity or prove UI behavior."""
import json
import math
from pathlib import Path

ROUTES = {
    "W1": (0, 3, .04, .04),
    "S1": (0, 3, .05, .05),
    "S2": (80, 2, .05, .08),
    "E2": (70, 2, .04, .05),
}


def trace(run_seed, region, old_w1=False, mean=10, total_hours=96, half=0, slot=0):
    entry, drop, transit, target = ROUTES[region]
    rng = ((run_seed * 397) ^ (half * 31) ^ (slot * 7919) ^ 0x13579BDF) & 0xffffffff
    if rng == 0:
        rng = 161803398

    def draw():
        nonlocal rng
        rng ^= (rng << 13) & 0xffffffff
        rng ^= rng >> 17
        rng ^= (rng << 5) & 0xffffffff
        rng &= 0xffffffff
        return rng / 4294967296.0

    elapsed = 0.
    moved = collected = camps = 0
    margin = mean * 10
    events, pickups = [], []
    for _ in range(10000):
        if margin == 0:
            if total_hours - elapsed < 6:
                elapsed = total_hours
                events.append((rng, elapsed, margin, moved, collected))
                break
            elapsed = min(total_hours, elapsed + 6)
            margin = mean * 10
            camps += 1
            events.append((rng, elapsed, margin, moved, collected))
            continue
        hours = 24 / (100 + 1.5 * (mean - 10))
        if total_hours - elapsed + 1e-9 < hours:
            elapsed = total_hours
            events.append((rng, elapsed, margin, moved, collected))
            break
        hazard = 1 - math.pow(.96, .01) if old_w1 else 1 - math.pow(1 - (transit if moved < entry else target), .01)
        if total_hours - elapsed >= 1.25 and draw() < hazard:
            return {"encounter": True, "encounter_before_tile": moved + 1, "trace": events,
                    "pickups": pickups, "collected": collected}
        elapsed = min(total_hours, elapsed + hours)
        margin -= 1
        moved += 1
        if (old_w1 or moved > entry) and draw() < .05 and draw() < .25 + .006 * (mean - 10):
            collected += 3 if old_w1 else drop
            pickups.append(moved)
        if elapsed >= total_hours - 1e-9:
            elapsed = total_hours
            events.append((rng, elapsed, margin, moved, collected))
            break
        events.append((rng, elapsed, margin, moved, collected))
    return {"encounter": False, "run_seed": run_seed, "region": region, "mean": mean,
            "half_month": half, "slot": slot, "elapsed": elapsed, "moved": moved,
            "collected": collected, "pickups": pickups, "camps": camps, "trace": events}


def main():
    parity = 0
    for mean, hours, seeds in [(10, 96, range(1, 257)), (100, 72, range(1, 33))]:
        for seed in seeds:
            before = trace(seed, "W1", True, mean, hours)
            after = trace(seed, "W1", False, mean, hours)
            assert before == after, (mean, hours, seed)
            parity += 1
    boundaries = 0
    for region in ["S2", "E2"]:
        for seed in range(1, 65):
            result = trace(seed, region)
            assert all(tile > ROUTES[region][0] for tile in result["pickups"])
            assert result["collected"] % ROUTES[region][1] == 0
            boundaries += 1
    examples = {}
    for region in ROUTES:
        for seed in range(1, 1000):
            result = trace(seed, region)
            required = 6 if region == "E2" else 4 if region == "S2" else 3
            if not result["encounter"] and result["collected"] >= required:
                examples[region] = {k: v for k, v in result.items() if k != "trace"}
                break
        assert region in examples
    output = {
        "kind": "independent_arithmetic_mirror_not_Unity",
        "legacy_w1_rng_and_state_prefix_parity_cases": parity,
        "new_target_resource_entry_boundary_cases": boundaries,
        "natural_collection_fixture_candidates": examples,
        "limits": [
            "Stops at first encounter; no fabricated combat result is injected.",
            "Does not execute the production C# session, save migration, reward service, or UI.",
            "Actual Unity replay of these seeds is required before claiming functional verification.",
        ],
    }
    target = Path(__file__).with_suffix(".json")
    target.write_text(json.dumps(output, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(output, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
