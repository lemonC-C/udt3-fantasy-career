"""Exploration v6 exact map, resource and ordered conditional-combat checks.

Only owns this file and simulation_v6_results.json. No source-rule, map,
Notion or Unity writes. Profiles and battle scripts are conditional inputs,
never inferred combat win probabilities. The map JSON is read as an initial
design proposal, with source hashes and read-only input verification.
"""
from __future__ import annotations

from collections import Counter
from dataclasses import asdict, dataclass, field
from fractions import Fraction
import hashlib
import json
import math
import itertools
from pathlib import Path
import random
import statistics
from typing import Callable, Iterable

HERE = Path(__file__).resolve().parent
SOURCE_RULES = HERE / "source_rules.json"
OUTPUT = HERE / "simulation_v6_results.json"
EPS = 1e-9


@dataclass(frozen=True)
class Profile:
    execution: float
    insight: float
    connection: float

    @property
    def maximum(self) -> int:
        return math.floor((Fraction(str(self.execution)) + Fraction(str(self.insight)) + Fraction(str(self.connection))) / 3)

    @property
    def daily_tiles(self) -> float:
        return 100 + 1.5 * (self.execution - 10)

    @property
    def find_probability(self) -> float:
        return .25 + .006 * (self.insight - 10)

    @property
    def escape_probability(self) -> float:
        return .20 + .006 * (self.connection - 10)

    def validate(self) -> None:
        assert all(10 <= x <= 100 for x in (self.execution, self.insight, self.connection))


@dataclass(frozen=True)
class BattleScenario:
    name: str
    loss_integer: int
    prescribed_outcome: str = "continue"  # continue / retreat / faint
    enemy_offset_k: int = 0

    def validate(self) -> None:
        assert self.loss_integer >= 0
        assert self.prescribed_outcome in {"continue", "retreat", "faint"}
        assert 0 <= self.enemy_offset_k <= 3


@dataclass(frozen=True)
class Resource:
    resource_id: str
    weight: float
    quantity: int


@dataclass(frozen=True)
class Tile:
    tile_id: str
    region_id: str
    direction: str
    resource_pool: tuple[Resource, ...] = ()
    prepared_parcels: tuple[tuple[str, str, int], ...] = ()  # quest,resource,quantity
    chests: tuple[tuple[str, str, int], ...] = ()  # chest,resource,quantity
    encounter_probability: float | None = None
    safe_no_encounter: bool = False


@dataclass(frozen=True)
class Settings:
    duration_hours: int
    camp_hours: float = 6
    max_encounters: int = 1
    ordinary_candidate_probability: float = .05
    battle_hours: float = 1
    escape_attempt_hours: float = .25
    encounter_boundary_hours: float = 1.25
    activity_position_in_half: int | None = None
    ordinary_revisit_policy: str | None = "tile_once"
    loot_vs_encounter_order: str | None = "encounter_first"
    zero_margin_encounter_policy: str | None = "camp_before_check"
    tracked_requirements: dict[str, int] = field(default_factory=dict)
    focus_weight: float = .8

    def validate(self) -> None:
        assert self.duration_hours in (72, 96)
        assert self.camp_hours > 0
        assert self.max_encounters == 1
        assert self.ordinary_revisit_policy == "tile_once"
        assert self.loot_vs_encounter_order == "encounter_first"
        assert self.zero_margin_encounter_policy == "camp_before_check", "Zero-margin arrival/encounter ordering requires an explicit proposal."
        assert self.activity_position_in_half is None or 1 <= self.activity_position_in_half <= 4


@dataclass
class State:
    elapsed_hours: float
    margin_tenths: int
    moved_tiles: int = 0
    camps: int = 0
    encounters: int = 0
    battles: int = 0
    escape_attempts: int = 0
    escape_successes: int = 0
    general_candidates: int = 0
    general_finds: int = 0
    inventory: Counter = field(default_factory=Counter)
    opened_chests: set[str] = field(default_factory=set)
    attempted_chests: set[str] = field(default_factory=set)
    collected_parcels: set[str] = field(default_factory=set)
    seen_ordinary_tiles: set[str] = field(default_factory=set)
    hazard_checked_tiles: set[str] = field(default_factory=set)
    reached_regions: set[str] = field(default_factory=set)
    events: list[dict] = field(default_factory=list)
    end_reason: str = "time_expired"
    calendar_effect: str = "next_activity"


def half_up_margin(margin_tenths: int) -> int:
    assert margin_tenths > 0
    return max(1, (margin_tenths + 5) // 10)


def restore_margin_after_battle(original_tenths: int, start: int, end: int,
                                maximum: int, faint: bool = False) -> int:
    if faint:
        return 0
    return min(maximum * 10, max(0, original_tenths + 10 * (end - start)))


def camp(state: State, profile: Profile, settings: Settings) -> bool:
    if settings.duration_hours - state.elapsed_hours + EPS < settings.camp_hours:
        return False
    state.elapsed_hours += settings.camp_hours
    state.margin_tenths = profile.maximum * 10
    state.camps += 1
    return True


def grant(state: State, resource_id: str, quantity: int) -> None:
    assert quantity > 0
    state.inventory[resource_id] += quantity


def collect(state: State, tile: Tile, profile: Profile, settings: Settings,
            rng: random.Random, active_quests: set[str]) -> None:
    # Ordinary behavior is a declared scenario input, not assumed regeneration.
    ordinary_eligible = (settings.ordinary_revisit_policy == "every_pass" or
                         tile.tile_id not in state.seen_ordinary_tiles)
    if ordinary_eligible:
        state.seen_ordinary_tiles.add(tile.tile_id)
        if tile.resource_pool and rng.random() < settings.ordinary_candidate_probability:
            state.general_candidates += 1
            if rng.random() < profile.find_probability:
                missing = [r for r in tile.resource_pool if settings.tracked_requirements.get(r.resource_id, 0) > state.inventory[r.resource_id]]
                if missing and rng.random() < settings.focus_weight:
                    item = rng.choice(missing)
                else:
                    item = rng.choices(tile.resource_pool, weights=[r.weight for r in tile.resource_pool], k=1)[0]
                grant(state, item.resource_id, item.quantity)
                state.general_finds += 1
    for quest_id, resource_id, quantity in tile.prepared_parcels:
        if quest_id in active_quests and quest_id not in state.collected_parcels and state.inventory[resource_id] < quantity:
            # Guaranteed prepared delivery remains a separate proposal.
            grant(state, resource_id, quantity)
            state.collected_parcels.add(quest_id)
    for chest_id, resource_id, quantity in tile.chests:
        if chest_id in state.opened_chests or chest_id in state.attempted_chests:
            continue
        state.attempted_chests.add(chest_id)
        if rng.random() < profile.find_probability:
            # Atomic in this numerical state update, no extra elapsed time.
            grant(state, resource_id, quantity)
            state.opened_chests.add(chest_id)


def encounter(state: State, tile: Tile, profile: Profile, settings: Settings,
              battle: BattleScenario, choose: Callable[[State, Tile], str], rng: random.Random) -> bool:
    if state.encounters >= settings.max_encounters:
        return True
    if tile.safe_no_encounter or tile.tile_id in state.hazard_checked_tiles:
        return True
    if settings.duration_hours - state.elapsed_hours + EPS < settings.encounter_boundary_hours:
        return True  # keep moving/finding until time0; no early return
    if tile.encounter_probability is None:
        raise ValueError("Direction/region risk per distance has not been supplied.")
    assert 0 <= tile.encounter_probability <= 1
    if state.margin_tenths == 0:
        # Explicit v6 proposal: restore movement margin before the hazard check.
        if not camp(state, profile, settings):
            return True
        if settings.duration_hours - state.elapsed_hours + EPS < settings.encounter_boundary_hours:
            return True
    state.hazard_checked_tiles.add(tile.tile_id)
    if rng.random() >= tile.encounter_probability:
        return True
    state.encounters += 1
    choice = choose(state, tile)  # evaluated when the encounter menu appears
    assert choice in {"fight", "escape"}
    if choice == "escape":
        state.escape_attempts += 1
        state.elapsed_hours += settings.escape_attempt_hours
        if rng.random() < profile.escape_probability:
            state.escape_successes += 1
            return True
    state.elapsed_hours += settings.battle_hours
    state.battles += 1
    before_tenths = state.margin_tenths
    start = half_up_margin(before_tenths)
    end = max(0, start - battle.loss_integer)
    faint = battle.prescribed_outcome == "faint" or end == 0
    state.margin_tenths = restore_margin_after_battle(before_tenths, start, end, profile.maximum, faint)
    event = {"at_tile": tile.tile_id, "field_before": before_tenths / 10,
             "battle_start": start, "enemy_vigor": profile.maximum + battle.enemy_offset_k,
             "prescribed_loss": battle.loss_integer, "battle_end": end,
             "field_after": state.margin_tenths / 10, "prescribed_outcome": battle.prescribed_outcome,
             "faint_under_conditional_script": faint}
    state.events.append(event)
    if faint:
        state.end_reason = "conditional_faint"
        state.calendar_effect = "skip_remaining_half_activities"
        return False
    if battle.prescribed_outcome == "retreat":
        state.end_reason = "conditional_retreat"
        state.calendar_effect = "next_activity"
        return False
    return True


def simulate_path(profile: Profile, settings: Settings, path: Iterable[Tile],
                  battle: BattleScenario, choose: Callable[[State, Tile], str], seed: int,
                  initial_inventory: dict[str, int] | None = None,
                  opened_chests: set[str] | None = None,
                  active_quests: set[str] | None = None) -> dict:
    profile.validate(); settings.validate(); battle.validate()
    state = State(0, profile.maximum * 10)
    state.inventory.update(initial_inventory or {})
    state.opened_chests.update(opened_chests or set())
    rng = random.Random(seed)
    tile_hours = 24 / profile.daily_tiles
    exhausted_path = True
    for tile in path:
        if state.margin_tenths < 1 and not camp(state, profile, settings):
            exhausted_path = False
            break
        if settings.duration_hours - state.elapsed_hours + EPS < tile_hours:
            exhausted_path = False
            break
        # v6 boundary: resolve a prospective fresh tile's hazard before entry.
        # A return/faint outcome never enters or collects that tile.
        if not encounter(state, tile, profile, settings, battle, choose, rng):
            exhausted_path = False
            break
        if state.margin_tenths < 1 and not camp(state, profile, settings):
            exhausted_path = False
            break
        if settings.duration_hours - state.elapsed_hours + EPS < tile_hours:
            exhausted_path = False
            break
        state.elapsed_hours += tile_hours
        state.margin_tenths -= 1
        state.moved_tiles += 1
        state.reached_regions.add(tile.region_id)
        collect(state, tile, profile, settings, rng, active_quests or set())
    if exhausted_path and state.end_reason == "time_expired":
        state.end_reason = "provided_path_exhausted"
    following_skipped = None
    if state.calendar_effect == "skip_remaining_half_activities" and settings.activity_position_in_half is not None:
        following_skipped = 4 - settings.activity_position_in_half
    return {
        "seed": seed, "profile": asdict(profile), "maximum": profile.maximum,
        "settings": asdict(settings), "battle_script": asdict(battle),
        "moved_tiles": state.moved_tiles, "elapsed_hours": state.elapsed_hours,
        "unused_hours_in_activity": settings.duration_hours - state.elapsed_hours,
        "margin_after": state.margin_tenths / 10, "camps": state.camps,
        "encounters": state.encounters, "battles": state.battles,
        "escape_attempts": state.escape_attempts, "escape_successes": state.escape_successes,
        "general_candidates": state.general_candidates, "general_finds": state.general_finds,
        "inventory_preserved": dict(state.inventory), "opened_chests": sorted(state.opened_chests),
        "collected_prepared_parcels": sorted(state.collected_parcels),
        "reached_regions": sorted(state.reached_regions), "end_reason": state.end_reason,
        "calendar_effect": state.calendar_effect, "following_activities_skipped": following_skipped,
        "combat_events": state.events,
        "interpretation": "Conditional scenario, not an actual battle win/loss probability or a validated half-month life plan.",
    }


def mean_interval(values: list[float]) -> dict:
    assert values
    mean = statistics.mean(values)
    halfwidth = 0 if len(values) < 2 else 1.96 * statistics.stdev(values) / math.sqrt(len(values))
    return {"n": len(values), "mean": mean, "approximate95_normal_interval": [mean - halfwidth, mean + halfwidth]}


def wilson_interval(successes: int, total: int) -> dict:
    assert 0 <= successes <= total and total > 0
    z, p = 1.96, successes / total
    den = 1 + z * z / total
    center = (p + z * z / (2 * total)) / den
    half = z * math.sqrt(p * (1 - p) / total + z * z / (4 * total * total)) / den
    return {"successes": successes, "n": total, "estimate": p, "wilson95_interval": [center - half, center + half]}


def scaffold_checks() -> list[str]:
    assert Profile(70, 10, 10).maximum == 30
    assert Profile(70, 10, 10).daily_tiles == 190
    assert half_up_margin(54) == 5 and half_up_margin(55) == 6
    assert half_up_margin(1) == 1
    assert restore_margin_after_battle(56, 6, 4, 10) == 36
    assert restore_margin_after_battle(44, 4, 0, 10, True) == 0
    assert restore_margin_after_battle(56, 6, 6, 10) == 56
    assert abs(Profile(10, 70, 10).find_probability - .61) < EPS
    assert abs(Profile(10, 10, 70).escape_probability - .56) < EPS
    return ["axis/M/speed arithmetic", "half-up entry and minimum1", "fraction-preserving combat delta", "faint override", "find/escape coefficient"]


def ordered_engine_checks() -> list[dict]:
    """Independent tile-by-tile engine tests for the exact-model event order."""
    cases = [(51, 2, "continue", 245, "time_expired"),
             (95, 2, "continue", 94, "conditional_faint"),
             (51, 0, "retreat", 50, "conditional_retreat"),
             (51, 0, "faint", 50, "conditional_faint")]
    examples = []
    for event_tile, loss, outcome, expected_distance, expected_reason in cases:
        tiles = [Tile(str(j), "CHECK", "E",
                      prepared_parcels=(("obtained", "before", 1),) if j == 20 else
                                       ((("not_entered", "incoming", 1),) if j == event_tile else ()),
                      encounter_probability=float(j == event_tile)) for j in range(1, 501)]
        row = simulate_path(Profile(10, 10, 10), Settings(72, activity_position_in_half=2), tiles,
                            BattleScenario("forced_order_check", loss, outcome),
                            lambda state, tile: "fight", 20261020,
                            initial_inventory={"retained": 7}, active_quests={"obtained", "not_entered"})
        assert row["moved_tiles"] == expected_distance
        assert row["end_reason"] == expected_reason
        assert row["inventory_preserved"]["retained"] == 7
        assert row["inventory_preserved"]["before"] == 1
        if outcome != "continue" or expected_reason == "conditional_faint":
            assert row["inventory_preserved"].get("incoming", 0) == 0
        if expected_reason == "conditional_faint":
            assert row["margin_after"] == 0 and row["following_activities_skipped"] == 2
        examples.append({"incoming_encounter_tile": event_tile, "scripted_loss": loss,
                         "scripted_outcome": outcome, "moved_tiles": row["moved_tiles"],
                         "end_reason": row["end_reason"], "margin_after": row["margin_after"],
                         "inventory_preserved": row["inventory_preserved"],
                         "following_activities_skipped": row["following_activities_skipped"],
                         "combat_events": row["combat_events"]})
    return examples


def write_scaffold_only() -> None:
    source = SOURCE_RULES.read_bytes()
    output = {
        "date": "2026-10-20", "status": "SCAFFOLD_ONLY_WAITING_FOR_MAP_AND_RISK",
        "source_rules_sha256": hashlib.sha256(source).hexdigest(),
        "source_rules_read_as_data_only": True,
        "checks_passed": scaffold_checks(),
        "results": [],
        "pending_inputs": [
            "Root's map lengths,14region route graph and local-stay route definition.",
            "Ordinary resource pools,weights,quantities and revisit/regeneration policy.",
            "Real chest positions,rewards and active prepared-parcel nodes.",
            "Stat-independent risk per tile/region,including repeat-tile exposure policy.",
            "Same-tile loot-vs-encounter ordering and the zero-field-margin arrival encounter boundary.",
            "Conditional battle-loss/outcome scripts and whether any actual combat model can later supply outcomes.",
            "Activity position for faint's remaining-half calendar opportunity cost.",
        ],
        "limits": [
            "No map lengths,14region distances,loot yields,risks or actual win rates were invented.",
            "No Monte Carlo or real-map resource-count claim has been made before the map proposal arrives.",
            "Retreat preserves acquired inventory and moves to the next activity; faint preserves inventory but skips remaining half-month activities.",
            "Changes to exploration energy/fatigue and wages are outside this slot-time engine; old life-plan resource PASS is not inherited.",
            "The scaffold's Settings demand explicit scenario choices for currently unresolved route/revisit/order assumptions.",
        ],
    }
    OUTPUT.write_text(json.dumps(output, ensure_ascii=False, indent=2), encoding="utf-8")
    assert SOURCE_RULES.read_bytes() == source
    assert json.loads(OUTPUT.read_text(encoding="utf-8"))["status"] == "SCAFFOLD_ONLY_WAITING_FOR_MAP_AND_RISK"
    print(json.dumps({"status": output["status"], "checks": output["checks_passed"], "results": 0}))


def profile_record(name: str, p: Profile) -> dict:
    return {"name": name, "E": p.execution, "I": p.insight, "L": p.connection,
            "M": p.maximum, "daily_tiles": p.daily_tiles}


def best_tail(p: Profile, remaining_ticks: int, margin_tenths: int) -> tuple[int, int]:
    """Ticks use 1/Vday seconds: one tile=86400ticks, all inputs exact ints."""
    speed = round(p.daily_tiles)
    assert abs(speed - p.daily_tiles) < EPS
    camp_ticks = 21600 * speed
    best = (0, 0)
    for camps in range(max(0, remaining_ticks) // camp_ticks + 1):
        distance = min((remaining_ticks - camps * camp_ticks) // 86400,
                       margin_tenths + camps * 10 * p.maximum)
        best = max(best, (distance, -camps))
    return best[0], -best[1]


def route_counts(regions: list[dict], target: dict, distance: int) -> dict[str, int]:
    out = {}
    for r in regions:
        if r["direction"] != target["direction"] or r["index"] > target["index"]:
            continue
        limit = r["target_local_unique_path_total_tiles"] if r["id"] == target["id"] else r["through_length"]
        out[r["id"]] = min(limit, max(0, distance - r["entry_distance"]))
    assert sum(out.values()) == distance
    return out


def baseline(p: Profile, hours: int, regions: list[dict], target: dict) -> dict:
    distance, camps = best_tail(p, hours * 3600 * round(p.daily_tiles), 10 * p.maximum)
    counts = route_counts(regions, target, distance)
    return {"hours": hours, "target_region": target["id"], "distance": distance,
            "camps": camps, "target_entry_distance": target["entry_distance"],
            "target_reached": counts[target["id"]] > 0,
            "target_search_tiles": counts[target["id"]], "tiles_by_region": counts}


def binomial_completion(n: int, prob: float, grants: int) -> float:
    if grants <= 0:
        return 1.0
    if n < grants or prob <= 0:
        return 0.0
    term = math.exp(n * math.log1p(-prob))
    fail = term
    for k in range(1, grants):
        term *= (n - k + 1) / k * prob / (1 - prob)
        fail += term
    return min(1.0, max(0.0, 1 - fail))


def mean_outings_one_or_two(n: int, prob: float, grants: int) -> float | None:
    if n <= 0 or prob <= 0:
        return None
    assert grants in (1, 2)
    a = math.exp(n * math.log1p(-prob))
    den = -math.expm1(n * math.log1p(-prob))
    answer = 1 / den
    if grants == 2:
        answer += (n * prob / (1 - prob)) * a / den ** 2
    return answer


def quest_result(q: dict, p: Profile, hours: int, regions: list[dict], focus: float = .8) -> dict:
    target = next(r for r in regions if r["direction"] == q["direction"] and r["theme"] == q["theme"])
    b = baseline(p, hours, regions, target)
    out = {"quest": q["key"], "required_quantity": q["quantity"], "unit": q["unit"],
           "target_region": target["id"], "hours": hours, "distance": b["distance"],
           "target_search_tiles": b["target_search_tiles"], "prepared_parcel": q["prepared_parcel"],
           "initial_stock": 0, "focus_weight": focus}
    if q["prepared_parcel"]:
        node = next(x for x in target["parcels"] if x["quest_key"] == q["key"])
        reachable = b["distance"] >= node["global_distance"]
        out.update({"status": "prepared_node_reachable" if reachable else "unreachable_location_at_fixed_profile",
                    "pickup_distance": node["global_distance"],
                    "completion_probability_by_outing": {str(k): float(reachable) for k in (1, 2, 3)},
                    "expected_outings": 1.0 if reachable else None,
                    "expectation_status": "finite" if reachable else "no_finite_completion_at_unchanged_profile"})
        return out
    item = next(x for x in target["resources"] if x["resource_id"] == q["resource_id"])
    grants = math.ceil(q["quantity"] / item["bundle"])
    probability = .05 * p.find_probability * (focus + (1 - focus) / len(target["resources"]))
    n = b["target_search_tiles"]
    out.update({"status": "random_accumulation_reachable" if n else "unreachable_resource_region_at_fixed_profile",
                "resource_id": q["resource_id"], "bundle_proposal": item["bundle"],
                "minimum_successful_grants": grants,
                "surplus_after_minimum_grants_and_handover": grants * item["bundle"] - q["quantity"],
                "target_success_probability_per_new_target_tile": probability,
                "completion_probability_by_outing": {str(k): binomial_completion(n * k, probability, grants) for k in (1, 2, 3)},
                "expected_outings": mean_outings_one_or_two(n, probability, grants),
                "expectation_status": "finite" if n else "no_finite_completion_at_unchanged_profile"})
    return out


def multiply(a: list[list[float]], b: list[list[float]]) -> list[list[float]]:
    n = len(a)
    out = [[0.0] * n for _ in range(n)]
    for i in range(n):
        for k in range(n):
            if a[i][k]:
                for j in range(n):
                    out[i][j] += a[i][k] * b[k][j]
    return out


def power(a: list[list[float]], exponent: int) -> list[list[float]]:
    n = len(a)
    out = [[float(i == j) for j in range(n)] for i in range(n)]
    while exponent:
        if exponent & 1:
            out = multiply(out, a)
        a = multiply(a, a); exponent //= 2
    return out


def linear_solve(a: list[list[float]], b: list[float]) -> list[float]:
    n = len(a)
    rows = [a[i][:] + [b[i]] for i in range(n)]
    for i in range(n):
        pivot = max(range(i, n), key=lambda j: abs(rows[j][i]))
        rows[i], rows[pivot] = rows[pivot], rows[i]
        assert abs(rows[i][i]) > 1e-14
        z = rows[i][i]
        rows[i] = [x / z for x in rows[i]]
        for j in range(n):
            if j != i:
                z = rows[j][i]
                rows[j] = [rows[j][k] - z * rows[i][k] for k in range(n + 1)]
    return [row[-1] for row in rows]


def group_result(keys: list[str], p: Profile, hours: int, regions: list[dict], quests: list[dict]) -> dict:
    selected = [next(q for q in quests if q["key"] == key) for key in keys]
    target = next(r for r in regions if r["direction"] == selected[0]["direction"] and r["theme"] == selected[0]["theme"])
    b = baseline(p, hours, regions, target)
    out = {"quest_keys": keys, "target_region": target["id"], "hours": hours,
           "target_search_tiles": b["target_search_tiles"], "distance": b["distance"],
           "initial_stock": {}, "focus_rule": "80percent uniformly among distinct missing IDs;20percent full ambient pool"}
    if all(q["prepared_parcel"] for q in selected):
        positions = {q["key"]: next(x["global_distance"] for x in target["parcels"] if x["quest_key"] == q["key"]) for q in selected}
        per_quest = {key: float(b["distance"] >= distance) for key, distance in positions.items()}
        complete = all(per_quest.values())
        out.update({"type": "prepared_nodes", "pickup_distances": positions,
                    "per_quest_one_outing_completion": per_quest,
                    "all_completion_probability_by_outing": {str(k): float(complete) for k in (1, 2, 3)},
                    "expected_outings_all": 1.0 if complete else None,
                    "status": "all_nodes_reachable" if complete else "unreachable_location_at_fixed_profile",
                    "not_a_pickup_cap": "Only these3quests are assumed active in this example; other active prepared parcels on reached nodes would also be collected."})
        return out
    requirements = Counter()
    for q in selected:
        assert not q["prepared_parcel"]
        requirements[q["resource_id"]] += q["quantity"]
    ids = list(requirements)
    bundles = {rid: next(x["bundle"] for x in target["resources"] if x["resource_id"] == rid) for rid in ids}
    needed = [math.ceil(requirements[rid] / bundles[rid]) for rid in ids]
    states = list(itertools.product(*(range(x + 1) for x in needed)))
    index = {s: i for i, s in enumerate(states)}
    absorbing = index[tuple(needed)]
    P = [[0.0] * len(states) for _ in states]
    event_prob = .05 * p.find_probability
    for i, state in enumerate(states):
        missing = [j for j, amount in enumerate(state) if amount < needed[j]]
        increment_sum = 0.0
        for j in missing:
            probability = event_prob * (.8 / len(missing) + .2 / len(target["resources"]))
            nxt = list(state); nxt[j] += 1
            P[i][index[tuple(nxt)]] += probability
            increment_sum += probability
        P[i][i] += 1 - increment_sum
        assert abs(sum(P[i]) - 1) < 1e-12
    N = b["target_search_tiles"]
    outing = power(P, N)
    probabilities, v = {}, [1.0] + [0.0] * (len(states) - 1)
    for k in (1, 2, 3):
        v = [sum(v[i] * outing[i][j] for i in range(len(states))) for j in range(len(states))]
        probabilities[str(k)] = v[absorbing]
        probabilities[str(k)] = min(1.0, max(0.0, probabilities[str(k)]))
    if N:
        transient = [i for i in range(len(states)) if i != absorbing]
        a = [[float(i == j) - outing[i][j] for j in transient] for i in transient]
        expectations = linear_solve(a, [1.0] * len(transient))
        expected = expectations[transient.index(0)]
        # Independent survival-sum identity checks the linear-system mean.
        vv, survival_sum = [1.0] + [0.0] * (len(states) - 1), 0.0
        for _ in range(10000):
            survival = max(0.0, 1 - vv[absorbing])
            if survival < 1e-12:
                break
            survival_sum += survival
            vv = [sum(vv[i] * outing[i][j] for i in range(len(states))) for j in range(len(states))]
        assert abs(survival_sum - expected) < 1e-7 * max(1, expected)
    else:
        expected = None
    out.update({"type": "exact_dynamic_focus_absorbing_chain", "state_count": len(states),
                "requirements_aggregated": dict(requirements), "bundles": bundles,
                "minimum_successful_grants": dict(zip(ids, needed)),
                "surplus_after_minimum_grants_and_all_handovers": {rid: needed[j] * bundles[rid] - requirements[rid] for j, rid in enumerate(ids)},
                "all_completion_probability_by_outing": probabilities,
                "expected_outings_all": expected,
                "status": "finite_random_accumulation" if N else "unreachable_resource_region_at_fixed_profile",
                "inventory_invariant": "Shared requirements are summed before focus allocation. Handing in consumes real stock; needed_remaining-minus-stock equals original_total-minus-total_grants, so no unit is credited twice."})
    return out


def route_tiles(regions: list[dict], target: dict) -> list[dict]:
    tiles = []
    for r in regions:
        if r["direction"] != target["direction"] or r["index"] > target["index"]:
            continue
        limit = r["target_local_unique_path_total_tiles"] if r["id"] == target["id"] else r["through_length"]
        hazard = -math.expm1(math.log1p(-r["encounter_p_per100_new_tiles"]) / 100)
        for offset in range(1, limit + 1):
            tiles.append({"region": r["id"], "offset": offset,
                          "hazard": 0.0 if offset in r["safe_no_encounter_tile_offsets"] else hazard})
    return tiles


def first_encounter_distribution(p: Profile, hours: int, tiles: list[dict]) -> dict:
    speed = round(p.daily_tiles)
    ticks, margin, camps, moved = hours * 3600 * speed, p.maximum * 10, 0, 0
    survival, events = 1.0, []
    for tile in tiles:
        if margin == 0:
            if ticks < 21600 * speed + 86400:
                break
            ticks -= 21600 * speed; margin = p.maximum * 10; camps += 1
        if ticks < 86400:
            break
        if ticks >= 4500 * speed and tile["hazard"]:
            probability = survival * tile["hazard"]
            events.append({"probability": probability, "moved_before": moved,
                           "remaining_ticks": ticks, "margin_tenths": margin,
                           "camps_before": camps, "incoming_region": tile["region"]})
            survival *= 1 - tile["hazard"]
        ticks -= 86400; margin -= 1; moved += 1
    assert abs(survival + sum(x["probability"] for x in events) - 1) < 1e-10
    return {"events": events, "no_encounter_probability": survival,
            "distance_without_encounter": moved, "camps_without_encounter": camps,
            "ending_margin_without_encounter": margin / 10}


def conditional_combat_result(p: Profile, hours: int, target: dict, regions: list[dict],
                              distribution: dict, policy: str, loss: int, outcome: str) -> dict:
    speed = round(p.daily_tiles)
    outcomes = [(distribution["no_encounter_probability"], distribution["distance_without_encounter"],
                 distribution["camps_without_encounter"], "no_encounter", distribution["ending_margin_without_encounter"])]
    escape_probability = p.escape_probability
    for event in distribution["events"]:
        do_escape = policy == "escape" or (policy == "escape_if_margin_below_half" and event["margin_tenths"] <= p.maximum * 5)
        branches = [(escape_probability, .25, False), (1 - escape_probability, 1.25, True)] if do_escape else [(1.0, 1.0, True)]
        for branch_probability, time_cost, battles in branches:
            weight = event["probability"] * branch_probability
            remaining = event["remaining_ticks"] - round(time_cost * 3600) * speed
            margin = event["margin_tenths"]
            reason = "escape_success" if not battles else "battle_continue"
            if battles:
                start = half_up_margin(margin)
                end = max(0, start - loss)
                if outcome == "faint" or end == 0:
                    outcomes.append((weight, event["moved_before"], event["camps_before"], "conditional_faint", 0))
                    continue
                margin = restore_margin_after_battle(margin, start, end, p.maximum)
                if outcome == "retreat":
                    outcomes.append((weight, event["moved_before"], event["camps_before"], "conditional_retreat", margin / 10))
                    continue
            tail, added_camps = best_tail(p, remaining, margin)
            final_margin = margin + added_camps * 10 * p.maximum - tail
            outcomes.append((weight, event["moved_before"] + tail, event["camps_before"] + added_camps, reason, final_margin / 10))
    assert abs(sum(x[0] for x in outcomes) - 1) < 1e-10
    total_mass = math.fsum(x[0] for x in outcomes)
    outcomes = [(w / total_mass, d, c, reason, margin) for w, d, c, reason, margin in outcomes]
    def probability(predicate) -> float:
        return min(1.0, max(0.0, math.fsum(x[0] for x in outcomes if predicate(x))))
    mean_distance = sum(w * d for w, d, _, _, _ in outcomes)
    result = {"policy_callback_at_encounter_menu": policy, "conditional_loss_integer": loss,
              "prescribed_battle_outcome": outcome, "exact_first_encounter_probability": 1 - distribution["no_encounter_probability"],
              "expected_distance": mean_distance,
              "expected_camps": sum(w * c for w, _, c, _, _ in outcomes),
              "script_induced_faint_probability": probability(lambda x: x[3] == "conditional_faint"),
              "prescribed_retreat_probability": probability(lambda x: x[3] == "conditional_retreat"),
              "expected_ending_margin": sum(w * m for w, _, _, _, m in outcomes),
              "target_reach_probability": probability(lambda x: x[1] > target["entry_distance"]),
              "expected_target_search_tiles": sum(w * max(0, d - target["entry_distance"]) for w, d, _, _, _ in outcomes),
              "parcel_node_reach_probability_if_active": {q["quest_key"]: probability(lambda x: x[1] >= q["global_distance"]) for q in target["parcels"]},
              "all_acquired_loot_preserved_on_retreat_or_faint": True}
    expected_general, expected_gold = 0.0, 0.0
    for weight, distance, _, _, _ in outcomes:
        counts = route_counts(regions, target, distance)
        general_tiles = sum(counts[r["id"]] for r in regions if r["id"] in counts and r["resources"])
        expected_general += weight * general_tiles * .05 * p.find_probability
        for r in regions:
            if r["id"] not in counts:
                continue
            for chest in r["chests"]:
                if chest["route"] == "local" and r["id"] != target["id"]:
                    continue
                if counts[r["id"]] >= chest["offset"]:
                    expected_gold += weight * chest["gold"] * p.find_probability
    result["expected_general_find_events_retained"] = expected_general
    result["expected_new_chest_gold_starting_all_unopened"] = expected_gold
    result["faint_following_activities_skipped_by_position"] = {str(pos): (4 - pos) * result["script_induced_faint_probability"] for pos in range(1, 5)}
    return result


def main() -> None:
    paths = [SOURCE_RULES, HERE / "map_plan.json", HERE / "quests_catalog.json"]
    raw = {path.name: path.read_bytes() for path in paths}
    map_plan = json.loads(raw["map_plan.json"].decode("utf-8"))
    catalogue = json.loads(raw["quests_catalog.json"].decode("utf-8"))
    regions, quests = map_plan["regions"], catalogue["quests"]
    assert len(regions) == 14 and len(quests) == 39
    profiles = {f"balanced_{v}": Profile(v, v, v) for v in (10, 20, 30, 50, 70)}
    profiles.update({"execution70": Profile(70, 10, 10), "insight70": Profile(10, 70, 10),
                     "connection70": Profile(10, 10, 70), "execution20_connection70": Profile(20, 10, 70)})
    baseline_rows = []
    for name, p in profiles.items():
        for hours in (72, 96):
            for region in regions:
                baseline_rows.append({"profile": profile_record(name, p), **baseline(p, hours, regions, region)})
    solo_rows = []
    primary = ["balanced_10", "balanced_20", "balanced_30", "balanced_50", "insight70", "execution70"]
    for name in primary:
        for hours in (72, 96):
            for q in quests:
                solo_rows.append({"profile": profile_record(name, profiles[name]), **quest_result(q, profiles[name], hours, regions)})
    groups = {"E2_shared_resin": ["이드로_2", "후람_1", "에단_1"],
              "S3_shared_shells": ["루디아_2", "다비다_2", "로다_2"],
              "W4_prepared_nodes": ["이드로_3", "뵈뵈_3", "바룩_2"]}
    group_rows = []
    for name in primary:
        for hours in (72, 96):
            for group_name, keys in groups.items():
                group_rows.append({"profile": profile_record(name, profiles[name]), "group": group_name,
                                   **group_result(keys, profiles[name], hours, regions, quests)})
    focus_rows = []
    for key in ["이드로_2", "뵈뵈_2", "루디아_2"]:
        q = next(x for x in quests if x["key"] == key)
        focus_rows.append({"quest": key, "without_focus": quest_result(q, profiles["balanced_10"], 96, regions, 0),
                           "with_focus": quest_result(q, profiles["balanced_10"], 96, regions, .8)})
    combat_rows = []
    scenarios = [("fight", 0, "continue"), ("fight", 2, "continue"), ("fight", 5, "continue"),
                 ("escape", 2, "continue"), ("escape_if_margin_below_half", 2, "continue"),
                 ("fight", 0, "retreat"), ("fight", 0, "faint")]
    for name, p in profiles.items():
        for hours in (72, 96):
            for target_id in ["E2", "S3", "W4", "N4"]:
                target = next(r for r in regions if r["id"] == target_id)
                dist = first_encounter_distribution(p, hours, route_tiles(regions, target))
                b = baseline(p, hours, regions, target)
                assert dist["distance_without_encounter"] == b["distance"]
                assert dist["camps_without_encounter"] == b["camps"]
                for policy, loss, outcome in scenarios:
                    combat_rows.append({"profile": profile_record(name, p), "hours": hours, "target_region": target_id,
                                        "distance_without_encounter": b["distance"],
                                        **conditional_combat_result(p, hours, target, regions, dist, policy, loss, outcome)})
    extra_prepared = []
    roda = next(q for q in quests if q["key"] == "로다_3")
    for name in ["connection70", "execution20_connection70"]:
        for hours in (72, 96):
            extra_prepared.append({"profile": profile_record(name, profiles[name]), **quest_result(roda, profiles[name], hours, regions)})
    checks = scaffold_checks()
    for region in regions:
        h = -math.expm1(math.log1p(-region["encounter_p_per100_new_tiles"]) / 100)
        assert abs(1 - (1 - h) ** 100 - region["encounter_p_per100_new_tiles"]) < 1e-12
    for row in solo_rows:
        probs = list(row["completion_probability_by_outing"].values())
        assert all(0 <= x <= 1 for x in probs)
        assert probs == sorted(probs)
    assert next(x for x in baseline_rows if x["profile"]["name"] == "execution20_connection70" and x["hours"] == 96)["distance"] == 431
    output = {"date": "2026-10-20", "status": "v6 INITIAL PROPOSAL conditional exact-model calculations; no runtime implementation",
              "source_sha256": {name: hashlib.sha256(data).hexdigest() for name, data in raw.items()},
              "method": "No Monte Carlo. Exact binomial tails/closed mean, finite absorbing-chain powers and linear solve, first-encounter-position weighted enumeration. Floating evaluation error, no sampling confidence interval.",
              "profiles": [profile_record(name, p) for name, p in profiles.items()],
              "baseline_no_encounter": baseline_rows,
              "solo_quests_no_encounter": solo_rows,
              "three_quest_groups_no_encounter": group_rows,
              "focus_weight_comparison": focus_rows,
              "conditional_ordered_combat": combat_rows,
              "independent_ordered_engine_examples": ordered_engine_checks(),
              "connection_specialist_prepared_reach_comparison": extra_prepared,
              "formulas": {"single_target_per_tile": "q*p_find*(focus+(1-focus)/K)",
                           "completion_after_t_outings": "P(Binomial(t*N,p_target)>=ceil(quantity/bundle))",
                           "one_grant_mean_outings": "1/(1-a), a=(1-p_target)^N",
                           "two_grant_mean_outings": "1/(1-a)+(N*p_target/(1-p_target))*a/(1-a)^2",
                           "dynamic_group": "Per missing distinct ID j, increment probability=q*p_find*(0.8/missing_ID_count+0.2/K); common inventory uses summed requirements. Q=P^N transient matrix; mean=(I-Q)^-1*1.",
                           "hazard": "h=1-(1-P100)^(1/100). First event probability at eligible prospective tilej=survival_before_j*h_j; safe pickup tiles excluded, at most1encounter.",
                           "ticks": "For these integer-axis profiles,1tick=1/Vday seconds; move1tile=86400ticks,camp6h=21600*Vdayticks. Integer margin tenths remove drift."},
              "limits": [
                  "All map lengths,routes,pools,80percent focus,bundle-as-one-find proposal,prepared-node guarantees and hazards are INITIAL PROPOSALS from map_plan, not user-confirmed runtime values.",
                  "Each solo quest assumes its affinity and previous-star conditions already met, only that quest tracked, that region chosen, zero starting inventory, same stats each outing and ordinary regeneration each new outing. This does not prove all39completed in one five-year life plan.",
                  "Affinity60 does not imply stat growth. Balanced10 in the deep S3 three-quest example is a severe low-stat/short-outing bottleneck, especially72h;96h and higher stats materially improve it. Parameters remain unchanged, and these conditional risks are not hidden by an assumed quest-unlock stat floor.",
                  "A fixed-stat location that cannot be reached cannot be solved by repeated departures; previous quantities accumulate but travel location restarts at village. None denotes no finite completion, never JSONInfinity.",
                  "Three-quest examples assume their prerequisites met simultaneously. They are example tracked sets, not a three-item pickup cap. Any other active prepared parcel at a reached node would also be collected.",
                  "Resourcefocus recalculates missing DISTINCT IDs after grants. Shared resin and shells require summed quantities and actual hand-in subtraction. General ambient resources remain collectible after targets complete.",
                  "Lydia2requires5salt per preserved catalogue; two bundles of3yield6and leave1after hand-in. Shell requirements4+6=10require4bundlesof3and leave2.",
                  "Combat outcomes are scripted sensitivities, not actual win/retreat/KO rates. Loss2/5can exhaust rounded entry margin at some encounter locations; those KO probabilities describe only the imposed loss script.",
                  "Policy callbacks are mathematical choices at the actual encounter menu, not an added pre-departure UI. The half-margin escape comparator is an analysis-only conditional policy.",
                  "Encounter is checked before prospective tile entry; retreat/KOdoes not enter or loot that tile. Already obtained inventory remains. Previously checked unentered hazards must be persisted to avoid reroll after camp/save.",
                  "When less than1.25hremains, new encounters are suppressed but movement/automatic loot continue until time0. Ordinary survival hazards are stat-independent per fresh tile, while faster travel increases total exposure.",
                  "Field0needs camping, not KO. Round entry min1half-up; return uses original fractional field margin plus combat integer delta; scripted faint overrides field margin to0.",
                  "Expected chestGoldstarts with all actual chests unopened and their individual same-p_find checks. It must not be multiplied across outings without preserving per-chest opened flags.",
                  "Retreat consumes this activity and advances to next; faint skips remaining activities in the half. Per-position skip counts are reported, not a fabricated uniform-position1.5slot loss.",
                  "The old480activity resource/economy validations are not inherited: new exploration energy/fatigue,combat aftermath,relationship timing and actual battle engine remain unintegrated.",
              ],
              "checks_passed": checks + ["14regions/39quests", "hazard100tileconversion", "probabilityboundsandmonotoniccumulativecompletion", "absorbingchainmeanvsindependentsurvivalsum", "baselinecampdistancevsorderedwalk", "firsteventprobabilitymass", "finiteexpectedoutingorNone", "E20I10L70M33four-day431tiles", "independentorderedengine:preentryhazard,nolootonKOretreat,oldlootpreserved,zeroB1faint"]}
    OUTPUT.write_text(json.dumps(output, ensure_ascii=False, indent=2, allow_nan=False), encoding="utf-8")
    reloaded = json.loads(OUTPUT.read_text(encoding="utf-8"))
    assert len(reloaded["solo_quests_no_encounter"]) == 468
    for path in paths:
        assert path.read_bytes() == raw[path.name], f"Read-only source changed during calculation: {path}"
    print(json.dumps({"baseline_rows": len(baseline_rows), "solo_rows": len(solo_rows),
                      "group_rows": len(group_rows), "combat_rows": len(combat_rows), "checks": "passed"}))
    for row in focus_rows:
        print(json.dumps({"quest": row["quest"], "N": row["with_focus"]["target_search_tiles"],
                          "focus0_p1": row["without_focus"]["completion_probability_by_outing"]["1"],
                          "focus08_p1": row["with_focus"]["completion_probability_by_outing"]["1"],
                          "focus0_mean": row["without_focus"]["expected_outings"],
                          "focus08_mean": row["with_focus"]["expected_outings"]}, ensure_ascii=False))


if __name__ == "__main__":
    main()
