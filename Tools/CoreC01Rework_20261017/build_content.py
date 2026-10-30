"""Project the approved G1 manuscript without editing any manuscript or old asset.

The shared graph is compared to the independent full_scene_routes text in the
source before writing the isolated prototype resource. No prose is generated.
"""
import argparse
import copy
import hashlib
import json
from pathlib import Path
import sys

PROJECT = Path(__file__).resolve().parents[2]
DEFAULT_SOURCE = Path('N:/개인/0게임개발/UDT3/output/core_event_rework/G1_20261017/C01_review_draft.json')
DEFAULT_OUTPUT = PROJECT / 'Assets/_UDT3/Resources/CoreRework/C01_G1.json'

# Signals describe authored actions/results, never player-visible instructions.
# The visual host owns their rendering; the session owns evidence and save writes.
VISUAL = {
    'O06': ['CART_WAITING', 'HELPED_RESIDENT'],
    'O08': ['CART_WAITING'],
    'A_J01': ['PLAN_SEQUENCE'], 'A_P01': ['ADAPT_SEQUENCE'],
    'A_J02': ['WATER_FLOW'], 'A_P02': ['WATER_FLOW'],
    'A_BASE01': ['BRANCH_MARKED'],
    'A_BASIC01': ['BRANCH_REMOVED'],
    'A_DEEP01': ['BRANCH_REMOVED', 'GATE_WORKING'],
    'B_J01': ['PLAN_SEQUENCE'], 'B_P01': ['ADAPT_SEQUENCE'],
    'B_J02': ['SUPPORT_SET', 'BANK_MARKED'],
    'B_P02': ['SUPPORT_SET', 'BANK_MARKED'],
    'B_BASIC01': ['SUPPORT_STONE'],
    'C_J01': ['PLAN_SEQUENCE'], 'C_P01': ['ADAPT_SEQUENCE', 'CARGO_FIRST_SENT'],
    'C_J02': ['CARGO_SENT'], 'C_P03': ['CARGO_SENT'], 'C_BASE01': ['CARGO_SENT'],
    'D_J01': ['PLAN_SEQUENCE', 'QUEUE_MARKED'],
    'D_J02': ['CART_WAITING'], 'D_P01': ['ADAPT_SEQUENCE', 'CART_WAITING'],
    'D_P02': ['SECOND_CART_ARRIVED'], 'D_P03': ['QUEUE_MARKED'],
    'D_BASE01': ['CART_WAITING', 'QUEUE_MARKED'],
    'H01': ['WATER_FLOW', 'SUPPORT_SET', 'BANK_MARKED', 'CARGO_SENT',
            'QUEUE_MARKED', 'CART_WAITING', 'HELPED_RESIDENT'],
}

WORLD_CONDITIONS = {
    ('A', 'BASE'): 'FOLLOWUP_GATE_REMAINDER_REMOVED',
    ('A', 'BASIC'): 'FOLLOWUP_GATE_INSPECTED',
    ('A', 'DEEP'): 'FOLLOWUP_GATE_USE_CONFIRMED',
    ('B', 'BASE'): 'FOLLOWUP_CART_CARGO_PREPARED',
    ('B', 'BASIC'): 'FOLLOWUP_BANK_STONE_PRESENT',
    ('C', 'BASE'): 'FOLLOWUP_SEED_RECEIPT_CONFIRMED',
    ('D', 'BASE'): 'FOLLOWUP_ROAD_NOTICE_SENT',
}


def project_beat(beat):
    visible = beat['player_visible']
    return {'id': beat['id'], 'mode': visible['mode'], 'speaker': visible['speaker'],
            'text': visible['text'], 'visual': copy.deepcopy(VISUAL.get(beat['id'], []))}


def project(source_path):
    raw = source_path.read_bytes()
    source = json.loads(raw.decode('utf-8-sig'))
    by_id = {}

    def register(beats):
        result = [project_beat(beat) for beat in beats]
        for beat in result:
            if beat['id'] in by_id:
                assert by_id[beat['id']] == beat, 'Conflicting source beat: ' + beat['id']
            by_id[beat['id']] = beat
        return result

    name_by_id = {variant['id']: variant for variant in source['name_variants']}
    result = {
        'version': source['full_scene_routes'][0]['record_on_scene_completion']['event_version'],
        'sourceSha256': hashlib.sha256(raw).hexdigest(),
        'responsibilityPrompt': source['responsibility_choice']['prompt'],
        'opening': register(source['opening']), 'roles': [],
        'handoff': register(source['world_handoff']),
        'knownName': register(name_by_id['KNOWN']['beats']),
        'askName': register(name_by_id['ASK']['beats']),
        'closing': register(source['closing']),
        # UNKNOWN_NOW is visual-only and has no text: it adds no reading input.
        'namePrefix': register([source['life_return_name_prefix']['KNOWN_NOW']]),
        'callbacks': [], 'goldenRoutes': [],
    }
    assert source['life_return_name_prefix']['UNKNOWN_NOW']['player_visible']['text'] == ''
    buttons = {option['id']: option for option in source['responsibility_choice']['options']}
    first_performance = source['route_contract']['first_performance_beats']
    source_callbacks = {callback['id']: callback for callback in source['life_returns']}
    for role in source['responsibilities']:
        role_id = role['id']
        target = {'id': role_id, 'jobId': role['job'], 'button': buttons[role_id]['text'],
                  'methodPrompt': role['method_choice']['prompt'], 'setup': register(role['setup']),
                  'methods': [], 'outcomes': []}
        options = {option['pole']: option['text'] for option in role['method_choice']['options']}
        for method in role['methods']:
            side = method['pole']
            target['methods'].append({'id': role_id + '_' + side, 'side': side,
                                      'button': options[side],
                                      'firstPerformanceBeatId': first_performance[role_id + '_' + side],
                                      'beats': register(method['beats'])})
        for outcome in role['outcomes']:
            condition = outcome['stat_condition'] or {}
            callbacks = [c for c in source_callbacks.values()
                         if c['responsibility'] == role_id and c['actual_depth'] == outcome['level']]
            assert len(callbacks) == 1
            threshold = condition.get('min') or 0
            target['outcomes'].append({'depth': outcome['level'],
                                       'craftMin': threshold if condition.get('stat') == 'CRAFT' else 0,
                                       'staminaMin': threshold if condition.get('stat') == 'STAMINA' else 0,
                                       'beats': register(outcome['beats']),
                                       'actualActions': copy.deepcopy(outcome['performed_actions']),
                                       'callbackId': callbacks[0]['id']})
        result['roles'].append(target)

    for callback in source['life_returns']:
        result['callbacks'].append({'id': callback['id'], 'roleId': callback['responsibility'],
                                    'depth': callback['actual_depth'],
                                    'confirmed': register(callback['beats']),
                                    'fallback': register([callback['if_followup_not_confirmed']]),
                                    'worldCondition': WORLD_CONDITIONS[(callback['responsibility'], callback['actual_depth'])]})

    for route in source['full_scene_routes']:
        # This text comes from the source's complete route snapshot, not from our
        # graph composition. It detects assigning a correct beat to a wrong branch.
        ids = route['sequence_beat_ids']
        expected = route['player_visible_sequence']
        assert len(ids) == len(expected), route['id']
        golden_beats = []
        for beat_id, visible in zip(ids, expected):
            golden = {'id': beat_id, 'mode': visible['mode'], 'speaker': visible['speaker'],
                      'text': visible['text'], 'visual': copy.deepcopy(VISUAL.get(beat_id, []))}
            assert golden == by_id[beat_id], 'Route/graph source conflict: ' + route['id'] + '/' + beat_id
            golden_beats.append(golden)
        role = next(r for r in result['roles'] if r['id'] == route['responsibility'])
        method = next(m for m in role['methods'] if m['side'] == route['pole'])
        outcome = next(o for o in role['outcomes'] if o['depth'] == route['actual_depth'])
        composed = (result['opening'] + role['setup'] + method['beats'] + outcome['beats'] +
                    result['handoff'] + result['knownName' if route['name_variant'] == 'KNOWN' else 'askName'] + result['closing'])
        assert golden_beats == composed, 'Projection route mismatch: ' + route['id']
        assert len(golden_beats) == route['reading_units']
        result['goldenRoutes'].append({'id': route['id'], 'roleId': route['responsibility'],
                                       'side': route['pole'], 'depth': route['actual_depth'],
                                       'nameKnown': route['name_variant'] == 'KNOWN', 'beats': golden_beats})
    assert len(result['goldenRoutes']) == 28
    assert len(result['callbacks']) == 7
    assert {r['id'] for r in result['roles']} == {'A', 'B', 'C', 'D'}
    assert len(result['opening']) == 8
    assert len({(r['roleId'], r['side'], r['depth']) for r in result['goldenRoutes']}) == 14
    assert len({r['id'] for r in result['goldenRoutes']}) == 28
    return result


def main():
    sys.stdout.reconfigure(encoding='utf-8')
    parser = argparse.ArgumentParser()
    parser.add_argument('--source', type=Path, default=DEFAULT_SOURCE)
    parser.add_argument('--output', type=Path, default=DEFAULT_OUTPUT)
    parser.add_argument('--check', action='store_true', help='Verify committed resource without writing it')
    args = parser.parse_args()
    content = project(args.source)
    serialized = json.dumps(content, ensure_ascii=False, indent=2) + '\n'
    if args.check:
        assert args.output.read_text(encoding='utf-8') == serialized, 'Generated resource is stale'
    else:
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_text(serialized, encoding='utf-8', newline='\n')
    print(json.dumps({'output': str(args.output), 'sourceSha256': content['sourceSha256'],
                      'roles': len(content['roles']), 'goldenRoutes': len(content['goldenRoutes']),
                      'callbacks': len(content['callbacks']),
                      'visualSignals': sorted({v for route in content['goldenRoutes'] for beat in route['beats'] for v in beat['visual']}),
                      'checkOnly': args.check}, ensure_ascii=False))


if __name__ == '__main__':
    main()
