"""Independent offline model of v21 proposal; does not load any player save or call Unity.

The `ideal_no_damage` rows deliberately replace combat resolution with a continuing,
one-hour battle. They measure the encounter scheduler, NOT novice playability.
Other rows use the exact seven-turn acting-axis comparison and outcome precedence.
"""
from __future__ import annotations
import collections, hashlib, json, math, pathlib, statistics, sys, time

ROOT = pathlib.Path(__file__).resolve().parent
REGIONS = {"W1": (0, 4, 4), "S1": (0, 4, 4), "S2": (80, 4, 5), "E2": (70, 3, 4)}

class Random:
    __slots__ = ("state",)
    def __init__(self, seed): self.state = seed & 0xFFFFFFFF or 161803398
    def draw(self):
        v = self.state
        v ^= (v << 13) & 0xFFFFFFFF
        v ^= v >> 17
        v ^= (v << 5) & 0xFFFFFFFF
        self.state = v
        return v / 4294967296.0

def one(seed, hours, stat, region, mode, camp_safe=False):
    entry_distance, transit_threat, target_threat = REGIONS[region]
    rng = Random((seed * 397) ^ 0x13579BDF)
    dt = 24.0 / (100 + 1.5 * (stat - 10))
    p = dt / (4 + dt)
    discovery = .25 + .006 * (stat - 10)
    escape_probability = .20 + .006 * (stat - 10)
    base = int(math.floor(stat / 10 + .5))
    elapsed, margin, moved, encounters, camps, collected, battles, escaped = 0., stat * 10, 0, 0, 0, 0, 0, 0
    outcome = "TimedReturn"
    for _ in range(10000):
        remaining = hours - elapsed
        if remaining < 1e-9: break
        if margin == 0 or (camp_safe and margin < 5):
            if remaining < 6: elapsed = float(hours); break
            elapsed = min(hours, elapsed + 6); margin = stat * 10; camps += 1
            continue
        if remaining + 1e-9 < dt: elapsed = float(hours); break
        if remaining >= 1.25 and rng.draw() < p:
            encounters += 1
            escape_failed = False
            if mode == "escape_first":
                if rng.draw() < escape_probability:
                    escaped += 1; elapsed = min(hours, elapsed + .25); continue
                escape_failed = True
            entry = (margin + 5) // 10
            battles += 1
            if entry == 0 and mode != "ideal_no_damage":
                elapsed = min(hours, elapsed + 1 + (.25 if escape_failed else 0))
                margin = 0; outcome = "FaintAtEntry"; break
            axis_roll = rng.draw()
            dominant = 0 if axis_roll < .5 else 1 if axis_roll < .75 else 2
            threat = transit_threat if moved < entry_distance else target_threat
            values = [threat // 3] * 3
            for n in range(threat % 3): values[(dominant + n) % 3] += 1
            vigor = stat + (0 if rng.draw() < .5 else 1)
            start = int(rng.draw() * 3)
            for _n in range(7): rng.draw()  # freeze all seven action variants even if fight ends early
            elapsed = min(hours, elapsed + 1 + (.25 if escape_failed else 0))
            if mode == "ideal_no_damage": continue
            health, lost = entry, False
            for turn in range(7):
                axis = (start + turn) % 3
                bonus = 2 if mode == "first_turn_222" and turn == 0 else 0
                difference = base + bonus - values[axis]
                if difference < 0: health = max(0, health + difference); lost = True
                elif difference > 0: vigor = max(0, vigor - difference)
                if health == 0 or vigor == 0: break
            if health == 0: outcome = "Faint"
            elif not lost: outcome = "PerfectResolve"
            elif vigor == 0 or health > vigor: outcome = "Resolve"
            elif health == vigor: outcome = "Endure"
            else: outcome = "Retreat"
            margin = max(0, min(stat * 10, margin + 10 * (health - entry)))
            if outcome in ("Faint", "Retreat"): break
            outcome = "TimedReturn"
            continue
        elapsed = min(hours, elapsed + dt); moved += 1; margin -= 1
        if moved > entry_distance and rng.draw() < .05 and rng.draw() < discovery: collected += 1
    else:
        raise RuntimeError("Bound exceeded")
    return encounters, elapsed, moved, camps, collected, battles, escaped, outcome

def sample(n, hours, stat, region, mode, camp_safe=False):
    rows = [one(seed, hours, stat, region, mode, camp_safe) for seed in range(1, n + 1)]
    counts = collections.Counter(row[7] for row in rows)
    encounter_mean = statistics.fmean(r[0] for r in rows)
    sd = statistics.stdev(r[0] for r in rows)
    elapsed_mean = statistics.fmean(r[1] for r in rows)
    faint = sum(counts.get(s, 0) for s in ("Faint", "FaintAtEntry"))
    return dict(seed_count=n, seeds_inclusive=[1, n], planned_hours=hours,
        all_nine_stats=stat, region=region, policy=mode, camp_before_rounding_to_zero=camp_safe,
        encounter_probability_per_attempt=(24/(100+1.5*(stat-10)))/(4+24/(100+1.5*(stat-10))),
        mean_encounters=encounter_mean, encounters_per_planned_24h=24*encounter_mean/hours,
        encounters_per_actual_24h_ratio_of_sums=24*encounter_mean/elapsed_mean,
        mean_encounters_95ci_normal=[encounter_mean-1.96*sd/math.sqrt(n),encounter_mean+1.96*sd/math.sqrt(n)],
        mean_elapsed_hours=elapsed_mean, mean_tiles=statistics.fmean(r[2] for r in rows),
        mean_camps=statistics.fmean(r[3] for r in rows), mean_units_found=statistics.fmean(r[4] for r in rows),
        mean_battles=statistics.fmean(r[5] for r in rows),mean_successful_escapes=statistics.fmean(r[6] for r in rows),
        faint_fraction=faint/n, early_retreat_fraction=counts.get("Retreat",0)/n,
        encounter_min=min(r[0] for r in rows),encounter_max=max(r[0] for r in rows),outcomes=dict(counts),
        limitation="Independent Python reference; not Unity execution, not natural-growth reachability. Ideal rows suppress both turn damage and zero-entry faint solely to isolate the scheduler. first_turn_222 is a fresh use in each battle, because card use resets per encounter.")

def main():
    sys.stdout.reconfigure(encoding="utf-8")
    count = int(sys.argv[1]) if len(sys.argv)>1 else 20000
    target = ROOT / "balance_model_measurement_001.json"
    if target.exists(): raise SystemExit("Refusing to overwrite old evidence")
    started = time.time(); cases=[]
    specs=[]
    for hours in (72,96):
        specs += [(hours,10,"W1","ideal_no_damage",False), (hours,10,"W1","match_no_card",False),
                  (hours,10,"W1","escape_first",False),(hours,10,"W1","first_turn_222",False),
                  (hours,10,"E2","match_no_card",False),(hours,10,"S2","match_no_card",False),
                  (hours,20,"W1","match_no_card",False),(hours,20,"W1","match_no_card",True),
                  (hours,100,"W1","match_no_card",False)]
    for args in specs:
        result=sample(count,*args);cases.append(result)
        print(json.dumps({k:result[k] for k in ("planned_hours","all_nine_stats","region","policy","camp_before_rounding_to_zero","encounters_per_planned_24h","faint_fraction","early_retreat_fraction")},ensure_ascii=False),flush=True)
    source=pathlib.Path("D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts")
    hashes={str(p.relative_to(source)):hashlib.sha256(p.read_bytes()).hexdigest() for p in
            (source/"Runtime/ExplorationSlotSession.cs",source/"State/ExplorationProgressState.cs",source/"Runtime/MemoryCombatSession.cs")}
    report=dict(status="OFFLINE_MODEL_MEASURED_NOT_UNITY_TEST",seconds=time.time()-started,
        source_sha256=hashes,model_sha256=hashlib.sha256(pathlib.Path(__file__).read_bytes()).hexdigest(),
        seed_contract="runSeed1..N, half0, slot0, rng=(runSeed*397)^0x13579BDF; xorshift32 as source",
        durations_include="Walking dt, six-hour camps, battle1h, successful escape0.25h, failed escape1.25h, final1.25h encounter reserve and partial-final-tile/camp closure.",
        exclusions="No quest inventory/host rendering/actual growth/UI save validation. Ideal scheduler rows explicitly suppress combat damage; no claim that novice all10 survives.",cases=cases)
    target.write_text(json.dumps(report,ensure_ascii=False,indent=2)+"\n",encoding="utf-8")
    print(str(target),flush=True)

if __name__=="__main__": main()
