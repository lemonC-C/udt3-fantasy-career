"""Read-only scalar replica of the current W1 pre-encounter RNG; not a Unity test."""
import json
import math

seed = 77
half = 1
slot = 0
bits = ((seed * 397) ^ (half * 31) ^ (slot * 7919) ^ 0x13579BDF) & 0xFFFFFFFF
probability = 1 - math.pow(.96, .01)

def draw():
    global bits
    bits ^= (bits << 13) & 0xFFFFFFFF
    bits ^= bits >> 17
    bits ^= (bits << 5) & 0xFFFFFFFF
    bits &= 0xFFFFFFFF
    return bits / 4294967296

grass = 0
for tile in range(100):
    if draw() < probability:
        print(json.dumps({
            'oracle_only': True,
            'actual_engine_executed': False,
            'initial_run_seed': seed,
            'half_month': half,
            'slot': slot,
            'first_encounter_after_moved_tiles': tile,
            'grass_before_encounter': grass,
            'expected_elapsed_hours': tile * .24,
            'expected_margin': 10 - tile * .1,
            'conditions': 'All means10, no manual camp before encounter; validate with live engine and saved receipts.',
        }, ensure_ascii=False, indent=2))
        break
    if draw() < .05 and draw() < .25:
        grass += 3
else:
    raise SystemExit('Selected seed did not reach the expected first-100-tile encounter.')
