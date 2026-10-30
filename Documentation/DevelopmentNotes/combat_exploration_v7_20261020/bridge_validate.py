"""v7 ordinary-combat outcomes at v6's actual first-encounter positions.

Owns only this file and bridge_results.json. Imports the v6 travel helpers and
the separate v7 pure combat kernel without executing either module's main.
All weighted results are predictions conditional on the new map/enemy proposal,
declared current-cue reading and visible-information card policy, not play rates.
"""
from __future__ import annotations

from collections import Counter, defaultdict
from dataclasses import asdict
from functools import lru_cache
import hashlib
import importlib.util
import json
import math
from pathlib import Path
import sys
import time

sys.dont_write_bytecode = True
HERE = Path(__file__).resolve().parent
V6_PATH = HERE.parent / 'exploration_v6_20261020' / 'simulation_v6.py'
KERNEL_PATH = HERE / 'combat_balance_calculate.py'
PROPOSAL_PATH = HERE / 'balance_proposal.json'
MAP_PATH = V6_PATH.with_name('map_plan.json')
QUEST_PATH = V6_PATH.with_name('quests_catalog.json')
OUTPUT = HERE / 'bridge_results.json'
CONTINUE = {'PerfectResolve', 'Resolve', 'Endure'}
OUTCOMES = ('PerfectResolve', 'Resolve', 'Endure', 'Retreat', 'Faint')


def import_readonly(name: str, path: Path):
    spec = importlib.util.spec_from_file_location(name, path)
    module = importlib.util.module_from_spec(spec)
    sys.modules[name] = module
    spec.loader.exec_module(module)
    return module


def normalized_weighted(values, weights):
    assert len(values) == len(weights) and weights and min(weights) >= 0
    total = math.fsum(weights)
    assert total > 0
    return tuple((value, weight / total) for value, weight in zip(values, weights) if weight)


def weighted_quantile(histogram: dict[int, float], quantile: float) -> int:
    mass = 0.0
    for value, probability in sorted(histogram.items()):
        mass += probability
        if mass + 1e-12 >= quantile:
            return value
    return max(histogram)


def clean_probability(value: float) -> float:
    if abs(value - 1) < 1e-12:
        return 1.0
    if abs(value) < 1e-15:
        return 0.0
    return min(1.0, max(0.0, value))


def forced_event_parity_checks(v6, combat, proposal, map_plan):
    """Force five test encounters, derive actual loss, replay v6's full walk.

    These are transition checks, not estimated encounter probabilities. They
    independently verify that retreat/KO stop before the incoming loot node.
    """
    cases = [('balanced20', 'E3', 72, 51, 'none'),
             ('balanced30', 'W4', 72, 250, 'none'),
             ('balanced30', 'W4', 72, 295, 'return1'),
             ('three_caps_spread', 'N4', 96, 250, 'return1'),
             ('three_caps_spread', 'N4', 96, 400, 'none')]
    records = []
    for profile_id, target_id, hours, incoming, deck_id in cases:
        source = next(x for x in proposal['profiles'] if x['id'] == profile_id)
        stats = tuple(source['raw_stats'])
        profile = v6.Profile(*source['domain_means'])
        target = next(x for x in map_plan['regions'] if x['id'] == target_id)
        tiles = v6.route_tiles(map_plan['regions'], target)
        for i, tile in enumerate(tiles):
            tile['hazard'] = float(i + 1 == incoming)
        event = v6.first_encounter_distribution(profile, hours, tiles)['events'][0]
        region = next(x for x in proposal['regions'] if x['region_id'] == event['incoming_region'])
        deck = next(x for x in proposal['decks'] if x['id'] == deck_id)
        cards = tuple(combat.Card(x['id'], tuple(x['axes'])) for x in deck['cards'])
        entry = combat.field_entry(event['margin_tenths'])
        replay = combat.visible_policy_replay(combat.Encounter(
            combat.raw_stats_to_combat_axes(stats), tuple(region['hidden_pool'][0]['axes']),
            combat.cycle_action_orders()[0], entry,
            profile.maximum + region['vigor_bonus_values'][0], cards), 'visible_estimate')
        kind = 'faint' if replay['outcome'] == 'Faint' else 'retreat' if replay['outcome'] == 'Retreat' else 'continue'
        walk_tiles = [v6.Tile(str(i + 1), tile['region'], target['direction'],
                             prepared_parcels=((('before', 'retained', 2),) if i + 1 == 10 else
                                              ((('incoming', 'incoming', 3),) if i + 1 == incoming else ())),
                             encounter_probability=float(i + 1 == incoming))
                      for i, tile in enumerate(tiles)]
        walk = v6.simulate_path(
            profile, v6.Settings(hours, activity_position_in_half=2), walk_tiles,
            v6.BattleScenario('derived_from_current_actual_seven_turn_replay', replay['composure_lost'], kind),
            lambda state, tile: 'fight', 20261020,
            initial_inventory={'old': 7}, active_quests={'before', 'incoming'})
        margin = combat.field_after_battle(event['margin_tenths'], entry,
                                          replay['ending_composure'], profile.maximum, replay['outcome'])
        tail, _ = v6.best_tail(profile, event['remaining_ticks'] - 3600 * round(profile.daily_tiles), margin)
        expected = event['moved_before'] if kind != 'continue' else event['moved_before'] + tail
        assert walk['moved_tiles'] == expected
        assert walk['inventory_preserved']['old'] == 7 and walk['inventory_preserved']['retained'] == 2
        assert walk['inventory_preserved'].get('incoming', 0) == (3 if kind == 'continue' else 0)
        if kind == 'faint':
            assert walk['margin_after'] == 0 and walk['following_activities_skipped'] == 2
        records.append({'profile_id': profile_id, 'incoming_tile': incoming,
                        'incoming_region': event['incoming_region'], 'field_R_before': event['margin_tenths'] / 10,
                        'entry_B0': entry, 'actual_engine_outcome': replay['outcome'],
                        'actual_engine_composure_lost': replay['composure_lost'],
                        'independent_v6_walk_distance': walk['moved_tiles'], 'bridge_distance': expected,
                        'previous_inventory_retained': True, 'incoming_tile_loot_only_on_continuation': True})
    return records


def build_bridge(v6, combat, proposal: dict, map_plan: dict, catalogue: dict) -> dict:
    regions = map_plan['regions']
    enemy_regions = {x['region_id']: x for x in proposal['regions']}
    profiles = {x['id']: x for x in proposal['profiles']}
    decks = {x['id']: x for x in proposal['decks']}
    orders = combat.cycle_action_orders()
    assert len(orders) == 3
    scenarios = [
        ('balanced20', 'E3', 72), ('balanced20', 'E3', 96),
        ('balanced30', 'W4', 72), ('balanced30', 'W4', 96),
        ('three_caps_spread', 'N4', 96),
    ]
    primary_decks = ('none', 'return1')
    cache_calls = Counter()

    @lru_cache(None)
    def battle_distribution(profile_id: str, deck_id: str, region_id: str, entry: int):
        profile = profiles[profile_id]
        raw_stats = tuple(profile['raw_stats'])
        maximum = combat.raw_stats_maximum(raw_stats)
        base = combat.raw_stats_to_combat_axes(raw_stats)
        cards = tuple(combat.Card(x['id'], tuple(x['axes'])) for x in decks[deck_id]['cards'])
        region = enemy_regions[region_id]
        pool = normalized_weighted(
            [tuple(x['axes']) for x in region['hidden_pool']],
            [x['weight'] for x in region['hidden_pool']])
        bonuses = normalized_weighted(region['vigor_bonus_values'], region['vigor_bonus_weights'])
        result = Counter()
        for enemy, pool_weight in pool:
            for bonus, bonus_weight in bonuses:
                for actions in orders:
                    encounter = combat.Encounter(base, enemy, actions, entry, maximum + bonus, cards)
                    row = combat.visible_policy_replay(encounter, 'visible_estimate')
                    assert row['outcome'] in OUTCOMES
                    key = (row['outcome'], row['ending_composure'], row['ending_enemy_vigor'],
                           row['completed_turns'], row['cards_used'], bonus)
                    result[key] += pool_weight * bonus_weight / len(orders)
                    cache_calls['seven_turn_replays'] += 1
        assert abs(math.fsum(result.values()) - 1) < 1e-12
        return tuple(result.items())

    def loot_metrics(profile, target, distance_hist):
        # Loot is independent of the one encounter after conditioning on the
        # reached prefix. No loss/retreat branch deletes earlier prefix loot.
        general = gold = 0.0
        expected_ambient_items = Counter()
        chest_probabilities = Counter()
        parcel_probabilities = Counter()
        natural_quest_completion = Counter()
        target_quests = [x for x in catalogue['quests']
                         if x['key'] in target['quest_keys'] and not x['prepared_parcel']]
        for distance, probability in distance_hist.items():
            counts = v6.route_counts(regions, target, distance)
            for region in regions:
                if region['id'] not in counts:
                    continue
                count = counts[region['id']]
                finds = count * .05 * profile.find_probability if region['resources'] else 0.0
                general += probability * finds
                # This is the ambient/no-tracked-quest inventory expectation.
                # Single-tracked quest probabilities are computed separately.
                total_weight = math.fsum(x['ambient_weight'] for x in region['resources'])
                for item in region['resources']:
                    expected_ambient_items[item['resource_id']] += (
                        probability * finds * item['ambient_weight'] / total_weight * item['bundle'])
                for chest in region['chests']:
                    if chest['route'] == 'local' and region['id'] != target['id']:
                        continue
                    if count >= chest['offset']:
                        open_probability = probability * profile.find_probability
                        chest_probabilities[chest['id']] += open_probability
                        gold += open_probability * chest['gold']
                for parcel in region['parcels']:
                    if distance >= parcel['global_distance']:
                        parcel_probabilities[parcel['quest_key']] += probability
            for quest in target_quests:
                resource = next(x for x in target['resources'] if x['resource_id'] == quest['resource_id'])
                required_grants = math.ceil(quest['quantity'] / resource['bundle'])
                chance = .05 * profile.find_probability * (.8 + .2 / len(target['resources']))
                natural_quest_completion[quest['key']] += probability * v6.binomial_completion(
                    counts[target['id']], chance, required_grants)
        return {
            'expected_general_find_events_retained': general,
            'expected_ambient_item_quantities_retained_no_tracked_quest': dict(expected_ambient_items),
            'expected_new_chest_gold_all_initially_unopened': gold,
            'per_chest_open_probability_all_initially_unopened': dict(chest_probabilities),
            'prepared_parcel_reach_probability_if_that_quest_is_active': dict(parcel_probabilities),
            'target_natural_quest_one_outing_completion_if_singly_tracked': dict(natural_quest_completion),
            'loot_conditions': 'Zero initial stock; no lost acquired loot on return/KO. Ambient item means assume no tracked resource quest. Each natural quest probability is a separate single-tracked case with v6 80percent missing-item focus, not simultaneous completion of all listed quests. Prepared-node probabilities each assume that quest active; no claim of more than3 simultaneous tracked quests. Chest gold assumes those actual chests initially unopened and cannot be repeated each outing.',
        }

    def summarize(profile_id, target, hours, deck_id, menu_policy, distribution):
        raw_stats = tuple(profiles[profile_id]['raw_stats'])
        maximum = combat.raw_stats_maximum(raw_stats)
        domains = tuple(sum(raw_stats[i:i + 3]) / 3 for i in (0, 3, 6))
        profile = v6.Profile(*domains)
        speed = round(profile.daily_tiles)
        distance_hist = Counter()
        ending_reason = Counter()
        engine_outcomes = Counter()
        by_region = defaultdict(Counter)
        mean_camps = mean_margin = mean_time = 0.0
        battle_loss = battle_turns = cards_used = 0.0
        battle_probability = escape_probability = 0.0
        field_loss = 0.0
        battle_entries = Counter()

        def add_branch(weight, moved, camps, reason, field_after, remaining_ticks):
            nonlocal mean_camps, mean_margin, mean_time
            if weight == 0:
                return
            if reason in ('Retreat', 'Faint'):
                distance, final_camps, final_margin = moved, camps, field_after
                elapsed = hours - remaining_ticks / (3600 * speed)
            else:
                tail, added_camps = v6.best_tail(profile, remaining_ticks, field_after)
                distance, final_camps = moved + tail, camps + added_camps
                final_margin = field_after + added_camps * maximum * 10 - tail
                spent_ticks = tail * 86400 + added_camps * 21600 * speed
                elapsed = hours - (remaining_ticks - spent_ticks) / (3600 * speed)
            assert 0 <= final_margin <= maximum * 10
            assert 0 <= elapsed <= hours + 1e-9
            distance_hist[distance] += weight
            ending_reason[reason] += weight
            mean_camps += weight * final_camps
            mean_margin += weight * final_margin / 10
            mean_time += weight * elapsed

        # The no-encounter path follows v6's own completed prefix, not a rounded
        # expectation of travel or an average encounter placed on that prefix.
        no_weight = distribution['no_encounter_probability']
        no_distance = distribution['distance_without_encounter']
        distance_hist[no_distance] += no_weight
        ending_reason['NoEncounter'] += no_weight
        mean_camps += no_weight * distribution['camps_without_encounter']
        mean_margin += no_weight * distribution['ending_margin_without_encounter']
        mean_time += no_weight * (no_distance * 24 / profile.daily_tiles +
                                  distribution['camps_without_encounter'] * 6)

        for event in distribution['events']:
            event_weight = event['probability']
            region_id, margin = event['incoming_region'], event['margin_tenths']
            entry = combat.field_entry(margin)
            by_region[region_id]['encounter_probability'] += event_weight
            battle_entries[(region_id, entry)] += event_weight
            remaining = event['remaining_ticks']
            if menu_policy == 'always_escape_when_encountered':
                success_weight = event_weight * profile.escape_probability
                escape_probability += success_weight
                by_region[region_id]['escape_success_probability'] += success_weight
                add_branch(success_weight, event['moved_before'], event['camps_before'],
                           'EscapeSuccess', margin, remaining - 900 * speed)
                event_weight *= 1 - profile.escape_probability
                time_cost_ticks = 4500 * speed
            else:
                time_cost_ticks = 3600 * speed
            battle_probability += event_weight
            by_region[region_id]['battle_probability'] += event_weight
            for (result, ending, enemy_ending, turns, used, bonus), combat_weight in battle_distribution(
                    profile_id, deck_id, region_id, entry):
                weight = event_weight * combat_weight
                returned_margin = combat.field_after_battle(margin, entry, ending, maximum, result)
                assert returned_margin == v6.restore_margin_after_battle(
                    margin, entry, ending, maximum, result == 'Faint')
                engine_outcomes[result] += weight
                by_region[region_id][result] += weight
                battle_loss += weight * (entry - ending)
                field_loss += weight * (margin - returned_margin) / 10
                battle_turns += weight * turns
                cards_used += weight * used
                add_branch(weight, event['moved_before'], event['camps_before'], result,
                           returned_margin, remaining - time_cost_ticks)
        mass = math.fsum(distance_hist.values())
        assert abs(mass - 1) < 1e-10
        assert abs(math.fsum(engine_outcomes.values()) - battle_probability) < 1e-10
        expected_distance = math.fsum(d * w for d, w in distance_hist.items())
        row = {
            'profile_id': profile_id, 'raw_stats': list(raw_stats),
            'domain_means': list(domains), 'base_combat_axes': list(combat.raw_stats_to_combat_axes(raw_stats)),
            'maximum_margin_M': maximum, 'target_region': target['id'], 'target_theme': target['theme'],
            'hours': hours, 'deck_id': deck_id, 'deck_availability': decks[deck_id]['availability_status'],
            'menu_choice_callback_at_actual_encounter': menu_policy,
            'battle_card_policy': 'visible_estimate',
            'probability_mass': mass,
            'no_encounter_probability': no_weight,
            'encounter_probability': 1 - no_weight,
            'escape_success_probability_per_outing': escape_probability,
            'battle_probability_per_outing': battle_probability,
            'engine_outcome_probability_per_outing': {k: engine_outcomes[k] for k in OUTCOMES},
            'engine_outcome_probability_given_battle': {k: engine_outcomes[k] / battle_probability if battle_probability else None for k in OUTCOMES},
            'retreat_probability_per_outing': engine_outcomes['Retreat'],
            'faint_probability_per_outing': engine_outcomes['Faint'],
            'expected_distance': expected_distance,
            'distance_without_encounter': no_distance,
            'expected_distance_change_vs_no_encounter': expected_distance - no_distance,
            'distance_quantiles': {str(q): weighted_quantile(distance_hist, q) for q in (.05, .5, .95)},
            'target_reach_probability': clean_probability(math.fsum(w for d, w in distance_hist.items() if d > target['entry_distance'])),
            'expected_target_search_tiles': math.fsum(w * max(0, d - target['entry_distance']) for d, w in distance_hist.items()),
            'expected_camps': mean_camps, 'expected_ending_field_margin': mean_margin,
            'expected_elapsed_hours_before_stop': mean_time,
            'expected_integer_combat_composure_lost_per_outing': battle_loss,
            'expected_integer_combat_composure_lost_given_battle': battle_loss / battle_probability if battle_probability else None,
            'expected_actual_field_margin_lost_to_combat_per_outing': field_loss,
            'expected_turns_given_battle': battle_turns / battle_probability if battle_probability else None,
            'expected_cards_used_given_battle': cards_used / battle_probability if battle_probability else None,
            'faint_expected_following_activities_skipped_by_activity_position': {
                str(pos): (4 - pos) * engine_outcomes['Faint'] for pos in range(1, 5)},
            'incoming_region_joint_probabilities': {rid: dict(counts) for rid, counts in by_region.items()},
            'entry_composure_given_encounter_by_region': {
                rid: {str(b): w / by_region[rid]['encounter_probability']
                      for (r, b), w in sorted(battle_entries.items()) if r == rid}
                for rid in by_region},
            'ending_reason_probability': dict(ending_reason),
            'distance_probability_distribution': {str(d): w for d, w in sorted(distance_hist.items())},
            'all_acquired_loot_preserved_on_retreat_or_faint': True,
        }
        row.update(loot_metrics(profile, target, distance_hist))
        return row

    rows, positions = [], []
    for profile_id, target_id, hours in scenarios:
        profile_record = profiles[profile_id]
        raw_stats = tuple(profile_record['raw_stats'])
        domains = tuple(sum(raw_stats[i:i + 3]) / 3 for i in (0, 3, 6))
        p = v6.Profile(*domains)
        target = next(x for x in regions if x['id'] == target_id)
        distribution = v6.first_encounter_distribution(p, hours, v6.route_tiles(regions, target))
        b = v6.baseline(p, hours, regions, target)
        assert distribution['distance_without_encounter'] == b['distance']
        assert distribution['camps_without_encounter'] == b['camps']
        positions.append({
            'profile_id': profile_id, 'target_region': target_id, 'hours': hours,
            'first_encounter_eligible_position_count': len(distribution['events']),
            'no_encounter_probability': distribution['no_encounter_probability'],
            'events': [{**event, 'battle_entry_B0': combat.field_entry(event['margin_tenths']),
                        'incoming_tile_number': event['moved_before'] + 1}
                       for event in distribution['events']],
        })
        for deck_id in primary_decks:
            for menu_policy in ('always_fight_when_encountered', 'always_escape_when_encountered'):
                rows.append(summarize(profile_id, target, hours, deck_id, menu_policy, distribution))

    # Independent checks of resource conversion and the no-loss travel path.
    checks = list(v6.scaffold_checks())
    for maximum in (20, 30, 40):
        for margin in range(1, maximum * 10 + 1):
            entry = combat.field_entry(margin)
            assert entry == v6.half_up_margin(margin)
            for loss in (0, 1, entry):
                ending = max(0, entry - loss)
                kind = 'Faint' if ending == 0 else 'Resolve'
                assert combat.field_after_battle(margin, entry, ending, maximum, kind) == v6.restore_margin_after_battle(
                    margin, entry, ending, maximum, kind == 'Faint')
    checks.extend(['900 positive-margin entry and carryback boundary values',
                   'all20 weighted rows have total mass1',
                   'first encounter positions use unchanged v6 hazards, safe nodes and timing',
                   'three cycle orders with exact declared pool/k weights; no scripted losses',
                   'no-encounter distance/camps agree with v6 baseline',
                   'engine outcome sum equals actual battle probability after escape filtering',
                   'retreat/faint do not enter prospective tile; prefix loot retained'])
    forced_checks = forced_event_parity_checks(v6, combat, proposal, map_plan)
    checks.append('five derived-combat transitions equal independent v6 full tile walk; old loot retained; incoming loot absent on retreat/KO; KO skips correct remaining activities')
    return {
        'date': '2026-10-20',
        'status': 'COMPLETED_CONDITIONAL_V7_TO_V6_BRIDGE_REFERENCE_THREE_CYCLE_ORDERS',
        'interpretation': 'Predictions conditional on newly proposed enemy/map weights and declared current-cue interpretation/card/menu policies; not measured player win rates or Unity gameplay results.',
        'method': 'Enumerate actual first-encounter position before tile entry with unchanged v6 per-new-tile hazard and safe nodes. At each region/current R, enumerate declared hidden pool/k and3cyclic orders equally. Invoke current v7 pure combat visible policy, return exact integer loss to original field tenths, then reuse v6 optimal camp/travel tail. At most one encounter. Numerical floating evaluation, no Monte Carlo or confidence interval.',
        'scope': {'scenarios': len(scenarios), 'rows': len(rows), 'decks': list(primary_decks),
                  'action_orders': len(orders), 'action_sequence_weighting': 'Three cyclic reference orders equally; not expanded weighted1218 model.',
                  'menu_choices': 'Fight/escape are policy callbacks on the real encounter menu, not new departure UI.',
                  'kernel_api': 'visible_policy_replay(Encounter(...),visible_estimate)',
                  'unity_executed': False, 'fixture_deck_used': False},
        'battle_cache': {'unique_B0_profile_deck_region_combinations': battle_distribution.cache_info().currsize,
                         'cache_hits': battle_distribution.cache_info().hits, **dict(cache_calls)},
        'rows': rows, 'first_encounter_position_inputs': positions,
        'independent_forced_event_transition_checks': forced_checks,
        'checks_passed': checks,
        'limits': [
            'No all1218sequence enumeration in this bridge. It uses3equal cyclic reference orders; regional action-weight bias is not represented here.',
            'Enemy hidden-pool and bonus weights are new tuning assumptions, not approved historical rates. Results do not establish general player win probability.',
            'Correct reading of each current action cue is assumed; no human inference error, hidden-vector peeking or future-axis optimization is used for card choice.',
            'Only current production0cards/Return Day222 are primary; capture and pre-equipping of Return Day is conditional. No NPC100 acquisition or fixture ownership assumed.',
            'Profiles are mathematical nine-stat inputs; life XP, money, affinity, quest prerequisites, fatigue and availability of3/4day exploration slots are not validated.',
            'All map lengths, pools, bundles, focus, hazard,6hour camping, minimum1entry and fractional carryback remain initial planning/operational proposals.',
            'v6 tail chooses the maximum feasible distance with fewest camps, allowing camps at appropriate positions. This is an efficient travel policy, not measured player navigation.',
            'Each listed parcel probability is conditional on that particular quest being active; lists are not simultaneous grants beyond the3tracked-quest limit.',
            'No full39quest or five-year persistent inventory integration. Chest means assume initially unopened chests and cannot be multiplied across outings.',
            'After retreat continue with next activity; after faint skip remaining half-month activities. Expected skipped activities are conditioned on positions1..4, not an invented uniform life distribution.',
            'New exploration adapter P0=rounded currentR and enemyV=M+k is modeled numerically only; current Unity Blueprint.Resolve still shares one composure parameter.',
            'Ordinary action descriptions are used only for the declared correct-cue assumption. Actor Special effects such as recovery/card locks/number hiding/hand shuffles/two-card responses/Field modifiers are not executed.',
        ],
    }


def main():
    started = time.perf_counter()
    paths = (V6_PATH, KERNEL_PATH, PROPOSAL_PATH, MAP_PATH, QUEST_PATH)
    before = {p: p.read_bytes() for p in paths}
    v6 = import_readonly('udt3_bridge_v6', V6_PATH)
    combat = import_readonly('udt3_bridge_combat', KERNEL_PATH)
    proposal = json.loads(before[PROPOSAL_PATH].decode('utf-8-sig'))
    map_plan = json.loads(before[MAP_PATH].decode('utf-8-sig'))
    catalogue = json.loads(before[QUEST_PATH].decode('utf-8-sig'))
    result = build_bridge(v6, combat, proposal, map_plan, catalogue)
    for path, data in before.items():
        assert path.read_bytes() == data, f'Read-only input changed during computation: {path}'
    result['source_sha256'] = {str(p): hashlib.sha256(data).hexdigest() for p, data in before.items()}
    result['bridge_source_sha256'] = hashlib.sha256(Path(__file__).read_bytes()).hexdigest()
    result['source_preservation'] = {'read_only_inputs_checked_before_and_after': len(before),
                                     'all_unchanged': True, 'unity_or_notion_modified': False}
    result['wall_seconds'] = time.perf_counter() - started
    OUTPUT.write_text(json.dumps(result, ensure_ascii=False, indent=2, allow_nan=False) + '\n', encoding='utf-8')
    assert json.loads(OUTPUT.read_text(encoding='utf-8'))['scope']['rows'] == 20
    print(json.dumps({'status': result['status'], 'rows': len(result['rows']),
                      'wall_seconds': result['wall_seconds'], 'cache': result['battle_cache']}))
    for row in result['rows']:
        print(json.dumps({k: row[k] for k in ('profile_id', 'target_region', 'hours', 'deck_id',
              'menu_choice_callback_at_actual_encounter', 'expected_distance', 'target_reach_probability',
              'retreat_probability_per_outing', 'faint_probability_per_outing')}, ensure_ascii=False))


if __name__ == '__main__':
    main()
