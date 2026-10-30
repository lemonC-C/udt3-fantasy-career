"""Read-only v7 balance analysis: faithful seven-turn kernel and explicit inputs.

The ordinary-engine calculation and the proposed exploration adapter are separate.
No enemy tuning, card ownership, cue-reading skill or random play distribution is
invented. Full-information optimization is an explicitly labelled analysis bound.
"""
from __future__ import annotations

from dataclasses import asdict, dataclass
from functools import lru_cache
import hashlib
import itertools
import json
from pathlib import Path
from typing import Callable
import math
from collections import defaultdict
import time

HERE = Path(__file__).resolve().parent
UNITY = Path('D:/unity/project/UDT3/UDT3')
COMBAT_OUTPUT = HERE / 'combat_balance_results.json'
LINK_OUTPUT = HERE / 'exploration_link_results.json'
AXES = ('execution', 'insight', 'connection')
TURN_LIMIT = 7
MAX_CARDS = 8
INT_MAX = 2 ** 31 - 1


@dataclass(frozen=True)
class Card:
    key: str
    values: tuple[int, int, int]


@dataclass(frozen=True)
class Encounter:
    base: tuple[int, int, int]
    enemy: tuple[int, int, int]
    actions: tuple[int, ...]
    initial_composure: int
    initial_vigor: int
    cards: tuple[Card, ...] = ()

    def validate(self) -> None:
        assert len(self.base) == len(self.enemy) == 3
        assert all(type(x) is int and x >= 0 for x in self.base + self.enemy)
        assert sum(self.base) <= INT_MAX and sum(self.enemy) <= INT_MAX
        assert 0 < self.initial_composure <= INT_MAX and 0 < self.initial_vigor <= INT_MAX
        assert len(self.actions) == TURN_LIMIT and all(x in (0, 1, 2) for x in self.actions)
        assert len(self.cards) <= MAX_CARDS
        assert len({c.key for c in self.cards}) == len(self.cards)
        for card in self.cards:
            assert card.key and not any(c.isspace() for c in card.key)
            assert len(card.values) == 3 and all(type(x) is int and x >= 0 for x in card.values)
            assert sum(card.values) <= INT_MAX
            assert all(self.base[a] + card.values[a] <= INT_MAX for a in range(3))


@dataclass(frozen=True)
class Decision:
    axis: int
    card_index: int = -1


@dataclass(frozen=True)
class BattleState:
    turn: int
    composure: int
    enemy_vigor: int
    used_mask: int = 0
    has_lost_composure: bool = False


def outcome(s: BattleState) -> str:
    if s.composure == 0:
        return 'Faint'
    if s.enemy_vigor > 0 and s.turn < TURN_LIMIT:
        return 'Pending'
    if not s.has_lost_composure:
        return 'PerfectResolve'
    if s.enemy_vigor == 0 or s.composure > s.enemy_vigor:
        return 'Resolve'
    return 'Endure' if s.composure == s.enemy_vigor else 'Retreat'


def step(e: Encounter, s: BattleState, decision: Decision) -> tuple[BattleState, dict]:
    """Mirrors MemoryCombatSession.TryDecide/Commit; no hidden-axis inference."""
    assert outcome(s) == 'Pending', 'Cannot decide a finished combat'
    assert decision.axis in (0, 1, 2)
    index = decision.card_index
    assert -1 <= index < len(e.cards)
    assert index < 0 or not (s.used_mask & (1 << index)), 'Card reused'
    enemy_axis = e.actions[s.turn]
    boost = 0 if index < 0 else e.cards[index].values[decision.axis]
    response = e.base[decision.axis] + boost
    effective = response if decision.axis == enemy_axis else 0
    difference = effective - e.enemy[enemy_axis]
    after = BattleState(s.turn + 1,
                        max(0, s.composure + min(0, difference)),
                        max(0, s.enemy_vigor - max(0, difference)),
                        s.used_mask if index < 0 else s.used_mask | (1 << index),
                        s.has_lost_composure or difference < 0)
    receipt = {'turn_index': s.turn, 'enemy_axis': enemy_axis,
               'selected_axis': decision.axis, 'card_index': index,
               'card_key': None if index < 0 else e.cards[index].key,
               'base': e.base[decision.axis], 'boost': boost,
               'response': response, 'effective_response': effective,
               'enemy_axis_value': e.enemy[enemy_axis], 'difference': difference,
               'composure_before': s.composure, 'composure_after': after.composure,
               'enemy_vigor_before': s.enemy_vigor, 'enemy_vigor_after': after.enemy_vigor}
    return after, receipt


def replay(e: Encounter, decisions: tuple[Decision, ...] | list[Decision]) -> dict:
    e.validate()
    state = BattleState(0, e.initial_composure, e.initial_vigor)
    receipts = []
    for decision in decisions:
        if outcome(state) != 'Pending':
            break
        state, receipt = step(e, state, decision)
        receipts.append(receipt)
    return {'outcome': outcome(state), 'ending_composure': state.composure,
            'ending_enemy_vigor': state.enemy_vigor,
            'composure_lost': e.initial_composure - state.composure,
            'completed_turns': state.turn, 'cards_used': state.used_mask.bit_count(),
            'used_mask': state.used_mask, 'receipts': receipts}


def raw_stats_to_combat_axes(stats: tuple[int, ...]) -> tuple[int, int, int]:
    """Single half-up conversion of three raw sums/30; no intermediate rounding."""
    assert len(stats) == 9 and all(10 <= x <= 100 for x in stats)
    return tuple((sum(stats[i:i + 3]) + 15) // 30 for i in (0, 3, 6))


def valid_action_orders() -> tuple[tuple[int, ...], ...]:
    orders = tuple(xs for xs in itertools.product(range(3), repeat=7)
                   if len(set(xs)) == 3 and all(not (xs[j] == xs[j + 1] == xs[j + 2]) for j in range(5)))
    assert len(orders) == 1218
    return orders


def cycle_action_orders() -> tuple[tuple[int, ...], ...]:
    return tuple(tuple((start + j) % 3 for j in range(7)) for start in range(3))


def visible_card_choice(selected_axis: int, own_value: int, estimated_enemy: int,
                        cards: tuple[Card, ...], used_mask: int,
                        rescue_required_boost: int = 0) -> int:
    """Uses current selected axis, public initial estimate and observed bars only.

    Cover estimated deficit with the smallest adequate unused boost. If none can
    cover it, use the largest positive boost. Ties use original fixed deck order.
    Does not receive enemy vector, current hidden action axis or future order.
    """
    deficit = max(estimated_enemy - own_value, rescue_required_boost)
    if deficit <= 0:
        return -1
    available = [(i, c.values[selected_axis]) for i, c in enumerate(cards)
                 if not (used_mask & (1 << i)) and c.values[selected_axis] > 0]
    adequate = [(i, boost) for i, boost in available if boost >= deficit]
    if adequate:
        return min(adequate, key=lambda x: (x[1], x[0]))[0]
    return min(available, key=lambda x: (-x[1], x[0]))[0] if available else -1


def visible_policy_replay(e: Encounter, policy: str,
                          error_turn: int | None = None, wrong_axis_offset: int = 1,
                          include_receipts: bool = True, validate_encounter: bool = True) -> dict:
    """Assumes correct interpretation of each current action's authored cue.

    No current enemy numerical axis or future order enters card selection. A
    stress case overrides one selected response axis; this is not a human error
    rate. If early termination precedes that position, no error gets injected.
    """
    assert policy in ('no_cards', 'visible_estimate')
    assert error_turn is None or 0 <= error_turn < 7
    assert wrong_axis_offset in (1, 2)
    if validate_encounter:
        e.validate()
    state = BattleState(0, e.initial_composure, e.initial_vigor)
    estimates = [math.ceil(sum(e.enemy) / 3)] * 3  # only the public total
    receipts, injected = [], False
    while outcome(state) == 'Pending':
        # Cue interpretation is the declared correct-axis assumption, not a
        # claimed measured player skill or a free numerical enemy reveal.
        cue_axis = e.actions[state.turn]
        selected = cue_axis
        if state.turn == error_turn:
            selected = (cue_axis + wrong_axis_offset) % 3
            injected = True
        rescue_required = 0
        if state.has_lost_composure and state.composure <= state.enemy_vigor:
            rescue_required = max(0, state.enemy_vigor - state.composure + 1
                                  - (e.base[selected] - estimates[selected]))
        index = -1 if policy == 'no_cards' else visible_card_choice(
            selected, e.base[selected], estimates[selected], e.cards, state.used_mask,
            rescue_required)
        estimates_before = estimates.copy() if include_receipts else None
        child, receipt = step(e, state, Decision(selected, index))
        own_loss = state.composure - child.composure
        enemy_loss = state.enemy_vigor - child.enemy_vigor
        # A capped terminal bar cannot distinguish all excess damage. No later
        # decision exists, so no estimate is updated from that censored value.
        if outcome(child) == 'Pending':
            if selected != cue_axis:
                estimates[cue_axis] = own_loss
            elif own_loss:
                estimates[cue_axis] = receipt['response'] + own_loss
            elif enemy_loss:
                estimates[cue_axis] = receipt['response'] - enemy_loss
            else:
                estimates[cue_axis] = receipt['response']
        if include_receipts:
            receipt['visible_estimates_before'] = estimates_before
            receipt['visible_estimates_after'] = estimates.copy()
            receipts.append(receipt)
        state = child
    return {'policy': policy, 'outcome': outcome(state), 'ending_composure': state.composure,
            'ending_enemy_vigor': state.enemy_vigor,
            'composure_lost': e.initial_composure - state.composure,
            'completed_turns': state.turn, 'cards_used': state.used_mask.bit_count(),
            'error_turn_requested': error_turn, 'wrong_axis_offset': wrong_axis_offset if error_turn is not None else None,
            'stress_error_actually_injected': injected, 'receipts': receipts}


def raw_stats_maximum(stats: tuple[int, ...]) -> int:
    assert len(stats) == 9
    return sum(stats) // 9


def field_entry(margin_tenths: int) -> int:
    assert margin_tenths > 0, 'Zero field margin requires camp before encounter'
    return max(1, (margin_tenths + 5) // 10)


def field_after_battle(margin_tenths: int, entry: int, ending: int, maximum: int,
                       combat_outcome: str) -> int:
    if combat_outcome == 'Faint' or ending == 0:
        return 0
    return max(0, min(maximum * 10, margin_tenths + 10 * (ending - entry)))


def full_information_card_upper_bound(e: Encounter) -> dict:
    """Known entire enemy-axis order and vector; never a claimed player win rate.

    Correct axis dominates a wrong axis for these nonnegative rules, so only
    optional card scheduling needs search. Enemy axes/vector are hidden in play.
    Objective: ranked engine outcome, then ending composure, then lower enemy
    vigor, then fewer cards. An analysis objective, not a specified player policy.
    """
    e.validate()
    rank = {'Faint': 0, 'Retreat': 1, 'Endure': 2, 'Resolve': 3, 'PerfectResolve': 4}

    @lru_cache(None)
    def solve(s: BattleState) -> tuple[tuple[int, ...], tuple[Decision, ...]]:
        result = outcome(s)
        if result != 'Pending':
            return (rank[result], s.composure, -s.enemy_vigor, -s.used_mask.bit_count()), ()
        best = None
        for index in [-1] + [i for i in range(len(e.cards)) if not (s.used_mask & (1 << i))]:
            decision = Decision(e.actions[s.turn], index)
            child, _ = step(e, s, decision)
            score, following = solve(child)
            candidate = score, (decision,) + following
            if best is None or candidate[0] > best[0]:
                best = candidate
        return best

    score, decisions = solve(BattleState(0, e.initial_composure, e.initial_vigor))
    return {'label': 'FULL_INFORMATION_OFFLINE_CARD_SCHEDULING_BOUND_NOT_PLAY_WIN_RATE',
            'objective': list(score), 'states_visited': solve.cache_info().currsize,
            'decisions': [asdict(x) for x in decisions], **replay(e, decisions)}


def fixture_cards(fixture: dict) -> tuple[Card, ...]:
    return tuple(Card(x['key'], tuple(x['values'][axis] for axis in AXES)) for x in fixture['cards'])


def kernel_checks(cards: tuple[Card, ...]) -> dict:
    cases = 0
    # Same input matrix as Unity's current FourMenuRuleAudit, oracle written
    # independently as expected resource differences rather than calling step.
    for legacy_policy in (0, 1):
        for own, enemy, selected, acting, count in itertools.product(range(5), range(5), range(3), range(3), (0, 1, 8)):
            bases, enemies = (own, own + 1, own + 2), (enemy, enemy + 1, enemy + 2)
            e = Encounter(bases, enemies, (acting,) * 7, 30, 30, cards[:count])
            index = -1 if count == 0 else 0
            decision = Decision(selected, index)
            r = replay(e, [decision])
            boost = 0 if index < 0 else cards[index].values[selected]
            difference = (bases[selected] + boost if selected == acting else 0) - enemies[acting]
            assert r['ending_composure'] == 30 - max(0, -difference)
            assert r['ending_enemy_vigor'] == 30 - max(0, difference)
            assert r['receipts'][0]['difference'] == difference
            cases += 1
    expected = ('PerfectResolve', 'Resolve', 'Endure', 'Retreat', 'Faint')
    outcome_cases = []
    for kind, (comp, vigor) in enumerate(((10, 20), (20, 10), (17, 10), (16, 10), (1, 10))):
        e = Encounter((4, 4, 4) if kind == 0 else (2, 2, 2), (3, 1, 3), (0,) * 7, comp, vigor)
        r = replay(e, [Decision(0)] * 7)
        assert r['outcome'] == expected[kind]
        outcome_cases.append({'expected': expected[kind], 'actual': r['outcome'], 'turns': r['completed_turns']})
    regression = replay(Encounter((2, 90, 90), (3, 1, 7), (1,) * 7, 30, 30), [Decision(0)])
    assert regression['receipts'][0]['response'] == 2
    assert regression['receipts'][0]['effective_response'] == 0
    assert regression['receipts'][0]['difference'] == -1
    tie = replay(Encounter((3, 3, 3), (3, 3, 3), (0,) * 7, 10, 13), [Decision(0)] * 7)
    assert tie['outcome'] == 'PerfectResolve' and tie['ending_enemy_vigor'] == 13
    early = replay(Encounter((4, 4, 4), (3, 1, 3), (0,) * 7, 10, 1), [Decision(0)] * 7)
    assert early['outcome'] == 'PerfectResolve' and early['completed_turns'] == 1
    for value in range(10, 101):
        assert raw_stats_to_combat_axes((value,) * 9) == ((value + 5) // 10,) * 3
    assert raw_stats_maximum((10,) * 9) == 10
    assert field_entry(54) == 5 and field_entry(55) == 6 and field_entry(1) == 1
    assert field_after_battle(56, 6, 4, 10, 'Resolve') == 36
    assert field_after_battle(6, 1, 0, 10, 'Faint') == 0
    # Test optimizer against all legal single-card schedules on a fixed fixture.
    small = Encounter((2, 2, 2), (3, 1, 3), (0, 1, 2, 0, 1, 2, 0), 10, 10, cards[:1])
    candidates = []
    ranks = {'Faint': 0, 'Retreat': 1, 'Endure': 2, 'Resolve': 3, 'PerfectResolve': 4}
    for use_turn in range(-1, 7):
        r = replay(small, [Decision(axis, 0 if j == use_turn else -1) for j, axis in enumerate(small.actions)])
        candidates.append((ranks[r['outcome']], r['ending_composure'], -r['ending_enemy_vigor'], -r['cards_used']))
    assert tuple(full_information_card_upper_bound(small)['objective']) == max(candidates)
    assert len(valid_action_orders()) == 1218
    # First response is identical for different hidden vectors with equal public
    # sum and current cue, and for different future sequences.
    blind_a = Encounter((2, 2, 2), (3, 1, 5), (0, 1, 2, 0, 1, 2, 0), 30, 30, cards)
    blind_b = Encounter((2, 2, 2), (7, 2, 0), (0, 2, 1, 2, 0, 1, 2), 30, 30, cards)
    ra, rb = [visible_policy_replay(x, 'visible_estimate')['receipts'][0] for x in (blind_a, blind_b)]
    assert (ra['selected_axis'], ra['card_index']) == (rb['selected_axis'], rb['card_index'])
    rescue = Encounter((1, 1, 1), (1, 1, 1), cycle_action_orders()[0], 10, 10,
                       (Card('return_test', (2, 2, 2)),))
    stress = [visible_policy_replay(rescue, 'visible_estimate', j, wrong)
              for j, wrong in itertools.product(range(7), (1, 2))]
    assert sum(r['outcome'] in ('PerfectResolve', 'Resolve') for r in stress) == 12
    assert all(r['cards_used'] == (0 if r['error_turn_requested'] == 6 else 1) for r in stress)
    return {'axis_matrix_cases': cases, 'five_outcomes': outcome_cases,
            'wrong_axis_zero_response_regression': 'PASS',
            'no_loss_with_enemy_surviving_is_PerfectResolve': 'PASS',
            'early_enemy_zero_stop': 'PASS', 'card_bound_vs_exhaustive_single_card': 'PASS',
            'raw9stat_conversion_and_margin_carry': 'PASS',
            'valid_action_orders': 1218, 'visible_policy_no_hidden_vector_or_future_peek_first_turn': 'PASS',
            'visible_rescue_E1_baseline10_full_Return222_one_error': '12of14Resolve,lastturn2Retreat',
            'scope': 'Python port checked against source-derived independent numeric oracles; does not execute Unity or invent enemy balance.'}


def source_manifest(paths: list[Path]) -> tuple[dict, dict[Path, bytes]]:
    raw = {p: p.read_bytes() for p in paths}
    return {str(p): hashlib.sha256(data).hexdigest() for p, data in raw.items()}, raw


def proposed_cards(deck: dict) -> tuple[Card, ...]:
    return tuple(Card(c['id'], tuple(c['axes'])) for c in deck['cards'])


def proposed_margin_tenths(profile: dict, margin_id: str) -> int:
    return {'full': profile['M'] * 10, 'half': profile['M'] * 5, 'low5': 50}[margin_id]


def weighted_action_orders(region: dict, expanded: bool) -> list[tuple[tuple[int, ...], float]]:
    if not expanded:
        return [(xs, 1 / 3) for xs in cycle_action_orders()]
    weights = region['ordinary_axis_weights']
    choices = [(xs, math.prod(weights[a] for a in xs)) for xs in valid_action_orders()]
    mass = math.fsum(p for _, p in choices)
    assert mass > 0
    return [(xs, p / mass) for xs, p in choices]


class WeightedResults:
    def __init__(self, margin: int, maximum: int):
        self.margin, self.maximum = margin, maximum
        self.mass = 0.0
        self.count = 0
        self.outcomes = defaultdict(float)
        self.distribution = defaultdict(float)
        self.sums = defaultdict(float)

    def add(self, r: dict, weight: float) -> None:
        self.count += 1
        self.mass += weight
        self.outcomes[r['outcome']] += weight
        self.distribution[(r['outcome'], r['composure_lost'])] += weight
        for key in ('ending_composure', 'ending_enemy_vigor', 'composure_lost', 'completed_turns', 'cards_used'):
            self.sums[key] += weight * r[key]
        self.sums['field_margin_after'] += weight * field_after_battle(
            self.margin, field_entry(self.margin), r['ending_composure'], self.maximum, r['outcome']) / 10
        self.sums['stress_error_actually_injected'] += weight * r['stress_error_actually_injected']

    def final(self) -> dict:
        assert abs(self.mass - 1) < 1e-9, self.mass
        probabilities = {key: value / self.mass for key, value in self.outcomes.items()}
        keep = ('PerfectResolve', 'Resolve', 'Endure')
        solved = ('PerfectResolve', 'Resolve')
        return {'outcome_probabilities': {key: probabilities.get(key, 0.0) for key in ('PerfectResolve', 'Resolve', 'Endure', 'Retreat', 'Faint')},
                'continue_probability': min(1.0, math.fsum(probabilities.get(key, 0) for key in keep)),
                'resolve_probability': min(1.0, math.fsum(probabilities.get(key, 0) for key in solved)),
                'expected': {key: value / self.mass for key, value in self.sums.items()},
                'terminal_loss_distribution': [{'outcome': out, 'loss': loss, 'probability': weight / self.mass}
                                               for (out, loss), weight in sorted(self.distribution.items())],
                'evaluated_scripted_battles': self.count}


def evaluate_proposed_scenario(profile: dict, region: dict, deck: dict,
                               margin_id: str, expanded: bool = False,
                               with_stress: bool = True) -> dict:
    base = raw_stats_to_combat_axes(tuple(profile['raw_stats']))
    maximum = raw_stats_maximum(tuple(profile['raw_stats']))
    assert base == tuple(profile['combat_axes']) and maximum == profile['M']
    margin = proposed_margin_tenths(profile, margin_id)
    cards = proposed_cards(deck)
    policy = 'no_cards' if not cards else 'visible_estimate'
    normal, stress = WeightedResults(margin, maximum), WeightedResults(margin, maximum)
    for actions, action_weight in weighted_action_orders(region, expanded):
        for hidden in region['hidden_pool']:
            assert sum(hidden['axes']) == region['public_threat']
            for bonus, bonus_weight in zip(region['vigor_bonus_values'], region['vigor_bonus_weights']):
                weight = action_weight * hidden['weight'] * bonus_weight
                e = Encounter(base, tuple(hidden['axes']), actions, field_entry(margin), maximum + bonus, cards)
                e.validate()
                result = visible_policy_replay(e, policy, include_receipts=False, validate_encounter=False)
                normal.add(result, weight)
                if with_stress:
                    for error_turn, wrong in itertools.product(range(7), (1, 2)):
                        result = visible_policy_replay(e, policy, error_turn, wrong,
                                                       include_receipts=False, validate_encounter=False)
                        stress.add(result, weight / 14)
    return {'profile_id': profile['id'], 'region_id': region['region_id'], 'deck_id': deck['id'],
            'deck_availability': deck['availability_status'], 'margin_id': margin_id,
            'raw_margin_before': margin / 10, 'entry_composure': field_entry(margin),
            'M': maximum, 'combat_axes': list(base), 'policy': policy,
            'sequence_model': '1218_legal_orders_conditional_product_weight' if expanded else '3_cyclic_orders_equal_weight',
            'no_error': normal.final(), 'one_error_stress': stress.final() if with_stress else None}


def calculate_proposal(proposal: dict) -> dict:
    start = time.perf_counter()
    profiles, regions, decks = proposal['profiles'], proposal['regions'], proposal['decks']
    rows = []
    for index, profile in enumerate(profiles):
        for region, deck, margin in itertools.product(regions, decks, ('full', 'half', 'low5')):
            rows.append(evaluate_proposed_scenario(profile, region, deck, margin))
        print(json.dumps({'phase': 'cyclic3_and_14_errors', 'profiles_done': index + 1,
                          'profiles_total': len(profiles), 'seconds': round(time.perf_counter() - start, 2)}), flush=True)
    # Explicit fixed subset, chosen for baseline/rounding boundary/growth and
    # concentrated-vs-spread comparison. No selection based on favourable results.
    expanded_profiles = ('baseline10', 'early15', 'balanced30', 'three_caps_execution', 'three_caps_spread', 'six_caps')
    expanded_regions = ('E2', 'S3', 'N4')
    expanded_decks = ('none', 'return1')
    expanded = []
    for profile in profiles:
        if profile['id'] not in expanded_profiles:
            continue
        for region, deck, margin in itertools.product(
                [r for r in regions if r['region_id'] in expanded_regions],
                [d for d in decks if d['id'] in expanded_decks], ('full', 'half', 'low5')):
            expanded.append(evaluate_proposed_scenario(profile, region, deck, margin, True, False))
        print(json.dumps({'phase': '1218_weighted_subset', 'profile_done': profile['id'],
                          'seconds': round(time.perf_counter() - start, 2)}), flush=True)
    oracle_examples = []
    for profile_id, region_id, deck_id, margin_id in [
            ('baseline10', 'E2', 'return1', 'full'), ('baseline10', 'S3', 'standard3_benchmark', 'full'),
            ('balanced30', 'S3', 'return1', 'half'), ('balanced30', 'N4', 'fixture8_benchmark', 'full')]:
        profile = next(p for p in profiles if p['id'] == profile_id)
        region = next(r for r in regions if r['region_id'] == region_id)
        deck = next(d for d in decks if d['id'] == deck_id)
        margin = proposed_margin_tenths(profile, margin_id)
        e = Encounter(tuple(profile['combat_axes']), tuple(region['representative_axes']),
                      cycle_action_orders()[0], field_entry(margin), profile['M'] + max(region['vigor_bonus_values']),
                      proposed_cards(deck))
        oracle_examples.append({'profile_id': profile_id, 'region_id': region_id, 'deck_id': deck_id,
                                'margin_id': margin_id, 'enemy_axes': list(e.enemy),
                                'enemy_vigor': e.initial_vigor, 'actions': list(e.actions),
                                'visible_policy': visible_policy_replay(e, 'visible_estimate'),
                                'oracle_bound': full_information_card_upper_bound(e)})
    return {'cyclic_reference': rows, 'expanded_1218_subset': expanded,
            'expanded_scope': {'profiles': expanded_profiles, 'regions': expanded_regions,
                               'decks': expanded_decks, 'margins': ['full', 'half', 'low5'], 'one_error_stress': False},
            'oracle_examples_not_primary': oracle_examples,
            'elapsed_calculation_seconds': time.perf_counter() - start}


def verify_calculation_rows(output: dict) -> dict:
    checked, scripted = 0, 0
    for key in ('cyclic_reference', 'expanded_1218_subset'):
        for row in output[key]:
            for mode in ('no_error', 'one_error_stress'):
                result = row[mode]
                if result is None:
                    continue
                values = result['outcome_probabilities']
                assert all(0 <= p <= 1 + 1e-10 for p in values.values())
                assert abs(math.fsum(values.values()) - 1) < 1e-10
                assert abs(result['continue_probability'] - math.fsum(values[k] for k in ('PerfectResolve', 'Resolve', 'Endure'))) < 1e-10
                assert abs(result['resolve_probability'] - values['PerfectResolve'] - values['Resolve']) < 1e-10
                distribution = result['terminal_loss_distribution']
                assert abs(math.fsum(x['probability'] for x in distribution) - 1) < 1e-10
                loss = math.fsum(x['loss'] * x['probability'] for x in distribution)
                assert abs(loss - result['expected']['composure_lost']) < 1e-9
                assert abs(row['entry_composure'] - loss - result['expected']['ending_composure']) < 1e-9
                expected_field = math.fsum(x['probability'] * (0 if x['outcome'] == 'Faint' else
                    max(0, min(row['M'], row['raw_margin_before'] - x['loss']))) for x in distribution)
                assert abs(expected_field - result['expected']['field_margin_after']) < 1e-9
                assert all(x['loss'] == row['entry_composure'] for x in distribution if x['outcome'] == 'Faint')
                assert 0 <= result['expected']['stress_error_actually_injected'] <= 1 + 1e-10
                checked += 1
                scripted += result['evaluated_scripted_battles']
    assert len(output['cyclic_reference']) == 2688 and len(output['expanded_1218_subset']) == 108
    return {'weighted_metric_sets_checked': checked, 'scripted_battles_evaluated': scripted,
            'outcome_mass_and_continue_resolve_sums': 'PASS', 'terminal_loss_mass_and_resource_conservation': 'PASS',
            'fractional_field_carry_and_zero_end_faint': 'PASS', 'primary_and_expanded_row_counts': 'PASS',
            'floating_evaluation_tolerance': '1e-9resource/1e-10probability; no MonteCarlo sampling error'}


def main() -> None:
    fixture_path = UNITY / 'Assets/_UDT3/Resources/CombatTests/PrototypeV05.json'
    kernel_path = UNITY / 'Assets/_UDT3/Scripts/Runtime/MemoryCombatSession.cs'
    blueprint_path = UNITY / 'Assets/_UDT3/Scripts/Core/OrdinaryCombatBlueprint.cs'
    definition_path = UNITY / 'Assets/_UDT3/Scripts/Core/CombatEncounterDefinition.cs'
    paths = [fixture_path, kernel_path, blueprint_path, definition_path]
    proposal_path = HERE / 'balance_proposal.json'
    if proposal_path.exists():
        paths += [proposal_path, HERE / 'engine_contract.json', HERE / 'actors_catalog.json',
                  UNITY / 'Assets/_UDT3/Resources/MemoryCards/ReturnDay.json']
    hashes, raw = source_manifest(paths)
    cards = fixture_cards(json.loads(raw[fixture_path].decode('utf-8-sig')))
    checks = kernel_checks(cards)
    output = {'date': '2026-10-20', 'status': 'KERNEL_VERIFIED_WAITING_FOR_V7_INPUT_CONTRACT_AND_TUNING',
              'source_sha256': hashes, 'checks': checks,
              'reusable_kernel': ['Encounter', 'BattleState', 'Decision', 'step', 'replay',
                                  'raw_stats_to_combat_axes', 'raw_stats_maximum', 'field_entry',
                                  'field_after_battle', 'full_information_card_upper_bound'],
              'pending_inputs': ['engine_contract.json', 'actors_catalog.json', 'authored_enemy_vectors_and_7actions',
                                 'owned_and_equippable_card_scenarios', 'current_margin_scenarios',
                                 'observable_information_and_explicit_player_policies'],
              'policy_definitions': {
                  'no_cards': 'Correct interpretation of each current action cue, matching-axis response, no memory cards. Conditional cue interpretation assumption, not measured human accuracy.',
                  'visible_estimate': 'Same current-cue assumption. Initial each-axis estimate=ceil(public threat total/3); after a nonterminal turn infer acting-axis value only from own response and visible bar changes. Use smallest adequate unused card boost for estimated deficit, else largest positive boost; fixed deck-order tie break. No hidden vector or future order passed to card selection.',
                  'one_wrong_response_stress': 'For each action order, force each of7positions to each of2wrong axes:14equally weighted sensitivity cases. Error position beyond an early end is reported as not injected. Not an estimated human error distribution. This overrides the selected response axis at that position before choosing any optional card; the underlying current-cue interpretation assumption remains explicit. Bars, own response and chosen axis are the only numeric learning inputs.',
                  'action_order_comparison': 'Three cyclic orders first; all1218orders containing all3axes and excluding same-axis three-in-a-row can be compared uniformly as a declared synthetic sequence distribution, not a measured authored actor distribution.',
                  'oracle': 'Full hidden vector and future order, globally optimal card scheduling; labelled analysis bound only.'},
              'implementation_vs_proposal': {
                  'current_blueprint_enemy_initial_vigor': 'current integer entry composure B0 + k',
                  'exploration_v7_proposed_enemy_initial_vigor': 'maximum field margin M + k',
                  'kernel_design': 'Initial player composure and enemy vigor are independent inputs; neither formula is silently substituted.'},
              'limits': ['No enemy balance or player win probability has been calculated before tuning inputs are supplied.',
                         'Prototype fixture cards are numerical test fixtures, not assumed player ownership.',
                         'Full-information card search observes hidden vector and future axes; it is an upper-bound analysis only.',
                         'Raw three-field averages10..100 and converted combat axes1..10 are different quantities.',
                         'Current no-loss PerfectResolve also applies when enemy vigor remains positive; do not relabel as enemy KO.']}
    output['limits'].append('A Python step includes receipt acceptance and turn advance. AwaitingAdvance, stale/duplicate input rejection, UI reservation and the legacy TryPlayCard path are outside this numeric port; Unity has separate audits. An independent read-only source comparison found agreement on normal axis-selection inputs.')
    output['policy_definitions']['visible_estimate'] += ' Rescue: only after actual margin loss and when own visible P<=visible enemyV, also require boost>=(V-P)+1-(base-estimate); take maximum with loss-avoidance deficit. No speculative spend just because enemy survives a no-loss battle.'
    link = {'date': '2026-10-20', 'status': 'ADAPTER_PREPARED_WAITING_FOR_COMBAT_BALANCE',
            'v6_reference': '../exploration_v6_20261020/simulation_v6.py',
            'inputs': {'field_margin': 'fractional current margin, integer tenths in the v6 analysis',
                       'entry_composure': 'max(1, half_up(current_margin))',
                       'player_combat_axes': 'half_up(sum(each raw-stat triad)/30)',
                       'maximum_margin': 'floor(sum(raw9stats)/9)',
                       'enemy_vigor_proposed': 'maximum_margin+k, separate from rounded current entry'},
            'margin_return': 'Faint ->0; otherwise clamp(original fractional margin + (B1-B0),0,M). No rounding energy gain.',
            'required_outcome_mapping': 'Confirm PerfectResolve/Resolve/Endure continuation versus Retreat/Faint return/calendar handling in engine_contract.',
            'encounter_order': 'v6 prospective tile hazard before entry; outcome first, then tile movement and automatic collection if allowed.',
            'limits': ['No v6 expected travel or quest probabilities have been recomputed yet.',
                       'Encounter menu fight/escape is chosen on site, not an added departure UI.',
                       'Actual engine outcomes will replace fixed-loss0/2/5 sensitivities; actual legal owned cards must be supplied.']}
    if proposal_path.exists():
        proposal = json.loads(raw[proposal_path].decode('utf-8-sig'))
        production_card_path = UNITY / 'Assets/_UDT3/Resources/MemoryCards/ReturnDay.json'
        production = json.loads(raw[production_card_path].decode('utf-8-sig'))
        production_axes = tuple(production['routes'][0][axis] for axis in AXES)
        assert production_axes == (2, 2, 2)
        assert proposed_cards(next(d for d in proposal['decks'] if d['id'] == 'return1'))[0].values == production_axes
        output['status'] = 'v7_INITIAL_PROPOSAL_EXACT_WEIGHTED_CONDITIONAL_COMPARISON_NOT_MEASURED_WIN_RATES'
        output['pending_inputs'] = []
        output.update(calculate_proposal(proposal))
        output['calculation_checks'] = verify_calculation_rows(output)
        output['input_scope'] = {'region_count': len(proposal['regions']), 'profile_count': len(proposal['profiles']),
                                 'deck_catalog': proposal['decks'], 'margin_cases': proposal['margin_cases'],
                                 'tuning_status': proposal['status'], 'actual_defined_production_cards_count': 1}
        output['limits'][0] = 'All enemy pools, regional k weights, action-sequence weights and benchmark profiles are initial tuning assumptions. Results are exact conditional model comparisons, never measured player win rates.'
        output['limits'].extend(['Current production-defined card is ReturnDay222 only, conditional on already acquired and equipped. Fixture3/8 cards are test-only benchmarks, not a claimed reachable loadout.',
                                 'All current-action descriptions are interpreted correctly except each deliberately forced one-response stress. Actual player cue-reading accuracy is unmeasured.',
                                 'Special effects remain REVIEW references and are not executed. No healing, card lock, dual card action, field modifier or extra effect was invented.',
                                 'Continue includes PerfectResolve,Resolve,Endure; resolve excludes Endure. Outcome probability and field-composure cost must both be read.',
                                 'The small3cyclic orders are equally weighted benchmarks. The1218subset uses per-region product weights conditioned on all3axes occurring and no three consecutive identical axes; this is a new proposed generator distribution.'])
        output['limits'].append('Trace receipts include hidden-axis numeric diagnostics for verification; the visible card chooser never receives those diagnostics. It receives only selected axis, own base, public-total/bar-derived estimate, available cards and visible-state-derived rescue need.')
        link['status'] = 'KERNEL_AVAILABLE_SEPARATE_BRIDGE_VALIDATION_OWNS_EXPLORATION_RECALCULATION'
        link['required_outcome_mapping'] = {'continue': ['PerfectResolve', 'Resolve', 'Endure'],
                                          'return_next_activity': ['Retreat'], 'skip_remaining_half': ['Faint']}
        link['kernel_api'] = {'path': 'combat_balance_calculate.py', 'types': ['Card', 'Encounter'],
                              'functions': ['visible_policy_replay', 'field_entry', 'field_after_battle',
                                            'weighted_action_orders', 'proposed_cards', 'proposed_margin_tenths']}
    for path, data in ((COMBAT_OUTPUT, output), (LINK_OUTPUT, link)):
        path.write_text(json.dumps(data, ensure_ascii=False, indent=2, allow_nan=False), encoding='utf-8')
        json.loads(path.read_text(encoding='utf-8'))
    for path, data in raw.items():
        assert path.read_bytes() == data, f'Read-only source changed: {path}'
    print(json.dumps({'status': output['status'], 'axis_matrix_cases': checks['axis_matrix_cases'],
                      'outcomes': len(checks['five_outcomes']), 'source_files_unchanged': len(raw)}))


if __name__ == '__main__':
    main()
