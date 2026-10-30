"""Read production definitions and produce a review-only contract; never write Unity or saves."""
from __future__ import annotations

import bisect
import hashlib
import json
import math
from collections import Counter
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parent
PLAN = ROOT.parent.parent
UNITY = Path('D:/unity/project/UDT3/UDT3')
CATALOG = UNITY / 'Assets/_UDT3/Data/System/ActivityPlanCatalog.asset'
RESOURCES = UNITY / 'Assets/_UDT3/Data/System/LifeResources_Prototype.asset'
PROPOSAL = PLAN / 'output/lesson_curriculum_v9_20261020/curriculum_proposal.json'
STAT_NAMES = {'STA': '체력', 'AGI': '기민', 'DEX': '재주', 'KNOW': '지식',
              'OBS': '관찰', 'PRED': '예측', 'EMP': '공감', 'LEAD': '통솔', 'CREA': '창의'}


def dump(name, data):
    (ROOT / name).write_text(json.dumps(data, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')


def load_asset(path):
    text = path.read_text(encoding='utf-8-sig')
    clean = '\n'.join(line for line in text.splitlines() if not line.startswith(('%', '---')))
    return yaml.safe_load(clean)['MonoBehaviour']


def source_manifest():
    paths = [CATALOG, RESOURCES, PROPOSAL]
    rels = [
        'Scripts/Runtime/StatGrowthCalculator.cs', 'Scripts/Runtime/StatXpChange.cs',
        'Scripts/Runtime/PlanGrowthPreview.cs', 'Scripts/Runtime/PlanXpSettlement.cs',
        'Scripts/Runtime/RunStateFileStore.cs', 'Scripts/Runtime/TrustQuestService.cs',
        'Scripts/Runtime/TrustQuestSaveEnvelope.cs', 'Scripts/Runtime/CombatStatConverter.cs',
        'Scripts/State/StatStateEntry.cs', 'Scripts/State/PlayerState.cs',
        'Scripts/State/LifeProgressState.cs', 'Scripts/State/TrustQuestState.cs',
        'Scripts/Debug/HalfMonthPlanPlayTest.cs',
        'Scripts/Debug/HalfMonthPlanPlayTest.ChiefGuide.cs',
        'Scripts/Debug/HalfMonthPlanPlayTest.EconomyGuide.cs',
        'Scripts/Debug/HalfMonthPlanPlayTest.ChiefOnboarding.cs',
        'Resources/Combat/OwnerStatConversionV1.json', 'Resources/Combat/DemoFlow.json',
        'Scripts/UI/DemoCombatFlow.cs',
    ]
    paths += [UNITY / 'Assets/_UDT3' / rel for rel in rels]
    return {str(path): {'sha256': hashlib.sha256(path.read_bytes()).hexdigest(), 'bytes': path.stat().st_size}
            for path in paths}


def curve(profile, value):
    if not 10 <= value < 100:
        raise ValueError('value must be 10..99')
    return (8 + (value - 10) // 2) if profile == 'legacy_v14' else (6 + (value - 10) // 5)


def thresholds(profile):
    values = [0]
    for value in range(10, 100):
        values.append(values[-1] + curve(profile, value))
    return values


def evaluate(profile, total):
    if total < 0:
        raise ValueError('negative XP')
    value = 10
    remain = total
    while value < 100 and remain >= curve(profile, value):
        remain -= curve(profile, value)
        value += 1
    return {'value': value, 'xp': remain if value < 100 else 0,
            'beyond_cap': remain if value == 100 else 0}


def main():
    before = source_manifest()
    catalog = load_asset(CATALOG)
    resources = load_asset(RESOURCES)
    proposal = json.loads(PROPOSAL.read_text(encoding='utf-8-sig'))
    cards = catalog['cards']
    mapping = proposal['stat_id_map']
    proposed = {row['activity_id']: row for row in proposal['options'] if row.get('activity_id')}
    modes = {row['modeId']['value']: row for row in resources['modes']}
    bindings = {row['activityId']['value']: row for row in resources['cards']}
    wages = {row['npcId']['value']: row for row in resources['wages']}
    rows = []
    for card in cards:
        aid = card['activityId']['value']
        mode = card['modeId']['value']
        vector = {}
        primary = (card.get('primaryStatId') or {}).get('value')
        if primary and card.get('primaryXp', 0):
            vector[mapping[primary]] = card['primaryXp']
        for part in card.get('secondaryXpRewards') or []:
            code = mapping[part['statId']['value']]
            vector[code] = vector.get(code, 0) + part['xp']
        bind = bindings[aid]
        rule = modes[mode]
        owner = (bind.get('ownerNpcId') or {}).get('value')
        wage = wages.get(owner) if rule['wageFromOwner'] else None
        gold = wage['baseWage'] if wage else (bind['goldDelta'] if bind['overrideGold'] else rule['goldDelta'])
        new = proposed.get(aid)
        rows.append({
            'activity_id': aid, 'title': card['displayName'], 'mode': mode,
            'owner_npc_id': (card.get('ownerNpcId') or {}).get('value'),
            'implemented_xp': vector, 'implemented_total': sum(vector.values()),
            'candidate_xp': new['reward_parts'] if new else None,
            'candidate_status': 'RECOMMENDED_NOT_APPLIED' if new else 'PRESERVE_CURRENT_NO_NEW_REWARD_ASSIGNED',
            'resources_preserved': {'gold_delta_base': gold, 'is_wage': bool(wage),
                                    'energy': rule['energyCost'],
                                    'fatigue': wage['fatigueDelta'] if wage else rule['fatigueDelta']},
            'current_gate': {key: value for key, value in card.items() if
                             key.startswith('required') or key in ['requirementKind', 'lockReason', 'unlockHint']},
            'serialized_familiarity_gain': card.get('familiarityGain', 0),
            'effective_normal_familiarity_gain': 4 if mode == 'VISIT' else card.get('familiarityGain', 0),
            'familiarity_scope': 'Successful normal visit service reward; absence0 and onboarding/recovery1 are separate.' if mode == 'VISIT'
                                 else 'Card field used by the normal completed activity; not a synthetic event grant.',
        })
    counts = dict(Counter(row['mode'] for row in rows))
    assert len(cards) == len({row['activity_id'] for row in rows}) == 42
    assert counts == {'EXPLORE': 1, 'WORK': 8, 'TRAIN_SELF': 7, 'REST_HOME': 1, 'VISIT': 13, 'LEARN': 12}
    assert len(proposed) == 27
    for row in rows:
        if row['candidate_xp']:
            expected = {'WORK': 14, 'LEARN': 40, 'TRAIN_SELF': 16}[row['mode']]
            assert sum(row['candidate_xp'].values()) == expected
        if row['mode'] == 'TRAIN_SELF':
            assert {k: v * 2 for k, v in row['implemented_xp'].items()} == row['candidate_xp']

    profiles = {
        'legacy_v14': {
            'status': 'OBSERVED_RUNTIME_BASELINE_NOT_A_SINGLE_HISTORICAL_CATALOG',
            'curve': {'base': 8, 'step': 2, 'start': 10, 'cap': 100, 'total_to_cap': 2700},
            'reward_rule': 'New unconfirmed actions use observed v14 catalog. Existing frozen plans use exact saved rewards, including historical 20XP Gaius plans.',
            'observed_overflow': 'RequireDecision',
            'overflow_limit': 'Exact cap is valid. Any positive overflow rejects preflight; do not call this Discard.',
            'recommended_compatibility': 'Keep old curve/progress/receipts. Never silently convert to candidate.',
            'future_overflow_recommendation': 'On adopting this proposal, use Discard only for plans newly confirmed after activation. Keep every existing frozen plan/receipt overflow policy unchanged and whitelist that historical policy during migration. This recommendation is not yet implemented or approved.'
        },
        'candidate_v16': {
            'status': 'RECOMMENDATION_FOR_NEW_RUNS_NOT_OWNER_FINALIZED_OR_REGISTERED',
            'curve': {'base': 6, 'step': 5, 'start': 10, 'cap': 100, 'total_to_cap': 1305},
            'base_reward_totals': {'TRAIN_SELF': 16, 'WORK': 14, 'LEARN': 40},
            'lesson_gate': 'Dido basic: zero stars and no prior visit. Other eleven basic lessons: actual first trust quest completion. No legacy Stage2 == two-star conversion.',
            'planning_gate': 'Access is validated at whole-plan confirmation; in-plan future star acquisition cannot unlock another slot in the same frozen plan.',
            'overflow_recommendation': 'Discard with explicit discarded-XP receipt; no transfer to another stat.',
            'source_vector_map': '27 mapped existing activities use v9 task-aligned vectors. Two new trainings/four cooperative actions remain separate unregistered content recommendations.',
            'resources': 'Preserve 60G tuition, mode energy/fatigue, owner wages, wage year/efficiency rules. Do not silently change them with XP.'
        }
    }
    cooperative = json.loads(json.dumps(proposal['cooperative_options_optional'], ensure_ascii=False))
    for entry in cooperative:
        historic = entry.pop('current_related_basic_card_affinity_gain', None)
        if historic is not None:
            entry['historical_related_basic_card_affinity_gain_at_v9'] = historic
        entry['current_related_basic_card_affinity_gain_at_v14'] = 2 if entry['mode'] == 'work' else 4
    contract = {
        'date': '2026-10-21', 'status': 'REVIEW_READY_NO_UNITY_IMPLEMENTATION',
        'identifier_note': 'Profile keys here are document-local comparison labels, not registered Stable IDs.',
        'authority': {'requested': 'Build an application baseline and compatibility specification',
                      'not_implied': ['Final approval of all v9 candidate balance values', 'Unity rollout', 'Automatic old-save migration']},
        'stat_names': STAT_NAMES, 'profiles': profiles, 'activity_counts': counts,
        'activities': rows,
        'unregistered_training_recommendations': [r for r in proposal['options'] if not r.get('activity_id')],
        'optional_cooperative_recommendations': cooperative,
        'adoption_boundaries': [
            'When eventually implemented, choose a profile at new-run creation and freeze it; never from the global current catalog during load.',
            'A validated existing save with no profile uses explicit legacy rules. Unknown/future profiles are refused without overwrite.',
            'A future save schema must include curve/reward/overflow versions and reference them in pending plans/receipts. Do not insert extra fields into strict Save21 today.',
            'Progression capabilities may expand without converting legacy dialogue Stage2 into new trust stars. Preserve independently verified previously acquired lesson access.',
            'Pending Gaius quests, shared inventory, NPC100 claims, last dialogue and guide receipts must survive eventual envelope migration.',
            'Separate the numerical progression profile from DemoC01 versus full-campaign-development content scope; preserve the approved demo endpoint.',
            'Do not release the faster profile in the demo until first-guide, C01 combat and equipped/unequipped first-card cases are recalculated and played.'
        ],
        'guides': {
            'first_half': 'Home guide -> schedule -> first selected visit/train route -> opposite second route; first two selected slots locked, remaining two free.',
            'second_half': 'At offset>=1 in an editable plan and only after an actual work option is available: work first, learn second. If the needed prior visit was absent/unsuccessful and no work is available, defer the guide; do not fabricate access. Dido remains relation-independent. Grant60G once upon entering the actual learning-detail menu, before confirmation.',
            'grant_ack_completion_are_separate': True,
            'legacy_dido_xp': 20, 'candidate_dido_xp': 40, 'tuition': 60,
            'profile_switch_on_resume': False,
            'new_run_initial_gold': 0,
            'initial_stats': 'Nine stats each10 with0progress; no synthetic event XP or initial model grants.',
        },
        'model_only_not_credited': ['930 event XP', '270 conditional XP', 'Synthetic scene affinity',
                                   'Unimplemented one-time chests', 'Unregistered friend-rest reward vectors',
                                   'Two proposed new trainings and four cooperative activities before actual registration'],
        'rollout_acceptance': [
            'Legacy Gaius20XP frozen plan restores unchanged while new legacy selection resolves observed40XP.',
            'Validate three resume combinations separately: historical legacy frozen RequireDecision; legacy new confirmation Discard after adoption; candidate new confirmation Discard. The host must pass the saved plan policy, not a global hardcoded value.',
            'Legacy value30/progress17 and historic receipts restore byte-for-byte logically; candidate does not reinterpret them.',
            'Both first-guide route orders and second-half work/learn/Dido remain completable after save/resume.',
            'A60G grant never repeats on closing/reentering the menu, plan cancel, save failure or process restart.',
            'Earlier work earnings can finance later tuition; later earnings cannot finance earlier tuition; confirmation never overdraws energy.',
            'A new first-star grant only affects the next editable plan, not the rest of a frozen one.',
            'Candidate cap crossing continues without redirecting overflow. The recommended legacy compatibility also uses Discard for new confirmations only; existing frozen policy remains unchanged.',
            'Keep current first-card and first-battle outcome rules; redo representative C01 paths under the chosen new profile.',
            'Unknown profile, unsupported save schema and corrupt receipts do not trigger reset or overwrite.',
            'Real first-year study records actual first-guide expenses/grants/gates and0 synthetic rewards before five-year conclusions.'
        ]
    }
    dump('baseline_contract.json', contract)
    dump('activity_comparison.json', rows)

    checks = []
    for profile, expected in [('legacy_v14', 2700), ('candidate_v16', 1305)]:
        limits = thresholds(profile)
        assert limits[-1] == expected
        probes = sorted({max(0, t + d) for t in limits for d in (-1, 0, 1)} | {expected + 9999})
        for xp in probes:
            got = evaluate(profile, xp)
            idx = min(90, bisect.bisect_right(limits, xp) - 1)
            assert got['value'] == idx + 10
            assert got['xp'] == (xp - limits[idx] if idx < 90 else 0)
            assert got['beyond_cap'] == (xp - limits[-1] if idx == 90 else 0)
        checks.append({'profile': profile, 'threshold_boundary_cases': len(probes),
                       'total_to_100': expected, 'reference': 'Independent prefix-sum/bisect versus iterative evaluator'})
    invalid = sum(1 for v in range(10, 100) for xp in range(curve('legacy_v14', v))
                  if xp >= curve('candidate_v16', v))
    assert invalid == 1395
    legacy_total = thresholds('legacy_v14')[20] + 17
    assert legacy_total == 267
    converted = evaluate('candidate_v16', legacy_total)
    assert converted['value'] == 41 and converted['xp'] == 0
    fixed20 = evaluate('legacy_v14', 20)
    current28 = evaluate('legacy_v14', 28)
    assert fixed20 != current28
    examples = []
    for mode, amount_old, amount_new in [('training_primary', 4, 8), ('basic_work_primary', 10, 10),
                                         ('Dido_or_other_old_primary_lesson', 20, 28), ('Gaius_current_primary_lesson', 28, 28)]:
        examples.append({'isolated_primary': mode, 'legacy_award': amount_old, 'candidate_award': amount_new,
                         'legacy_count_to_reach_mathematical_cap': math.ceil(2700 / amount_old),
                         'candidate_count_to_reach_mathematical_cap': math.ceil(1305 / amount_new)})
    validation = {
        'status': 'OFFLINE_SPEC_ARITHMETIC_CHECK_PASSED_NOT_UNITY_TEST', 'curve_checks': checks,
        'catalog': {'current_cards': 42, 'mapped_existing_proposals': 27,
                    'new_training_proposals_not_registered': 2, 'optional_cooperative_not_registered': 4},
        'raw_legacy_pairs_invalid_if_new_curve_substituted': {'invalid': invalid, 'all_below_cap_pairs': 2700},
        'migration_counterexample': {'legacy': {'value': 30, 'progress': 17, 'reconstructed_total': 267},
                                    'automatic_total_conversion_candidate': converted,
                                    'recommendation': 'Keep old curve. Never perform this conversion silently.'},
        'frozen_reward_counterexample': {'saved20_legacy': fixed20, 'current28_legacy': current28},
        'isolated_primary_examples': examples,
        'limits': ['Not a legal96/480-slot route or budget proof', 'Not a Unity C# or save-load execution test',
                   'No real user save or Editor used', 'No full C01 new-profile combat balance proof']
    }
    after = source_manifest()
    assert before == after
    validation['reference_files_unchanged'] = len(before)
    dump('arithmetic_verification.json', validation)
    dump('source_reference_manifest.json', {'before': before, 'after': after, 'equal': True})
    print(json.dumps({'status': validation['status'], 'cards': len(rows), 'mapped': len(proposed),
                      'boundary_cases': sum(x['threshold_boundary_cases'] for x in checks),
                      'raw_pairs_invalid': invalid, 'source_files_unchanged': len(before)}, ensure_ascii=False))


if __name__ == '__main__':
    main()
