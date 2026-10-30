"""Independent integer-arithmetic verifier for the first-year Unity balance ledger.

Reads authoring YAML/current curriculum separately from Unity's report. Never edits
production content, opens Owner saves, or treats a Unity status string as proof.
"""
from __future__ import annotations

import argparse
from collections import Counter
import hashlib
import json
from pathlib import Path
import re
from typing import Any

import yaml

ROOT = Path('D:/unity/project/UDT3/UDT3')
REVIEW = Path('D:/unity/project/UDT3/Review/first_year_balance_20261031')


def digest(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def uid(value: Any) -> str:
    if isinstance(value, dict):
        return str(value.get('value') or '')
    return str(value or '')


def authoring(path: Path) -> dict:
    lines = path.read_text(encoding='utf-8-sig').splitlines()
    return yaml.safe_load('\n'.join(x for x in lines if not x.startswith('%') and not x.startswith('--- !u!')))['MonoBehaviour']


def required(row: dict, *names):
    for name in names:
        if name in row:
            return row[name]
    raise ValueError('Missing required field ' + '/'.join(names))


def profile_from_source(root: Path) -> dict:
    source = (root / 'Assets/_UDT3/Scripts/Runtime/ProgressionProfile.cs').read_text(encoding='utf-8-sig')
    match = re.search(r'Current\s*\{\s*get;\s*\}\s*=\s*new ProgressionProfile\("([^"]+)",\s*(\d+),\s*(\d+)', source)
    if not match:
        raise ValueError('Current progression profile source is not understood')
    return {'id': match[1], 'baseCost': int(match[2]), 'stepSize': int(match[3]), 'start': 10, 'cap': 100}


def load_source(root: Path) -> dict:
    catalog_path = root / 'Assets/_UDT3/Data/System/ActivityPlanCatalog.asset'
    resource_path = root / 'Assets/_UDT3/Data/System/LifeResources_Prototype.asset'
    curriculum_path = root / 'Assets/_UDT3/Resources/Growth/ProgressionCurriculumV17.json'
    catalog, resources = authoring(catalog_path), authoring(resource_path)
    curriculum = json.loads(curriculum_path.read_text(encoding='utf-8-sig'))
    rules_source = (root / 'Assets/_UDT3/Scripts/Runtime/ProgressionActivityRules.cs').read_text(encoding='utf-8-sig')
    payload_hash = re.search(r'PayloadHash\s*=\s*"([0-9a-f]+)"', rules_source)[1]
    if digest(curriculum_path) != payload_hash:
        raise ValueError('Current curriculum bytes differ from the runtime-pinned payload hash')
    mapping = {x['activityId']: x['current'] for x in curriculum['rows']}
    modes = {uid(x['modeId']): x for x in resources['modes']}
    bindings = {uid(x['activityId']): x for x in resources['cards']}
    wages = {uid(x['npcId']): x for x in resources['wages']}
    activities = {}
    for card in catalog['cards']:
        activity_id = uid(card['activityId'])
        mode_id = uid(card['modeId'])
        mode, binding = modes[mode_id], bindings[activity_id]
        is_wage = bool(mode.get('wageFromOwner'))
        if is_wage:
            wage = wages[uid(binding['ownerNpcId'])]
            gold, fatigue = wage['baseWage'], wage['fatigueDelta']
        else:
            gold = binding['goldDelta'] if binding.get('overrideGold') else mode['goldDelta']
            fatigue = mode['fatigueDelta']
        if activity_id.startswith('ACT_REST_FRIEND'):
            grants = []
            if uid(card.get('primaryStatId')):
                grants.append({'statId': uid(card['primaryStatId']), 'xp': card['primaryXp']})
            grants += [{'statId': uid(x['statId']), 'xp': x['xp']} for x in card.get('secondaryXpRewards', [])]
        else:
            grants = mapping[activity_id]
        activities[activity_id] = {'id': activity_id, 'name': card['displayName'], 'mode': mode_id,
            'owner': uid(card.get('ownerNpcId')), 'familiarityGain': int(card.get('familiarityGain', 0)), 'grants': grants,
            'resource': {'goldDeltaBase': gold, 'energyCost': mode['energyCost'], 'fatigueDelta': fatigue,
                         'isWage': is_wage, 'efficiencyStatId': uid(binding.get('efficiencyStatId')),
                         'wageBonusPercent': 0}}
    friend_source = (root / 'Assets/_UDT3/Scripts/Runtime/FriendRestPresentation.cs').read_text(encoding='utf-8-sig')
    constant = lambda key: int(re.search(r'const int ' + key + r'\s*=\s*(\d+)', friend_source)[1])
    for activity_id, activity in activities.items():
        if activity_id.startswith('ACT_REST_FRIEND_'):
            if activity['grants'][0] != {'statId': 'STAT_LEADERSHIP', 'xp': constant('ChoicePrimaryXp')} or len(activity['grants']) != 2 or activity['grants'][1]['xp'] != constant('ChoiceSecondaryXp'):
                raise ValueError('Direct friend XP authoring differs from runtime constants: ' + activity_id)
        elif activity_id == 'ACT_REST_FRIEND' and activity['grants'] != [{'statId': 'STAT_LEADERSHIP', 'xp': constant('PrimaryXp')}]:
            raise ValueError('Legacy friend XP authoring differs from runtime constants')
    return {'profile': profile_from_source(root), 'policy': resources, 'activities': activities,
            'sourceHashes': {str(p.relative_to(root)).replace('\\', '/'): digest(p) for p in
                            [catalog_path, resource_path, curriculum_path,
                             root / 'Assets/_UDT3/Scripts/Runtime/ProgressionProfile.cs',
                             root / 'Assets/_UDT3/Scripts/Runtime/FriendRestPresentation.cs',
                             root / 'Assets/_UDT3/Scripts/Runtime/ProgressionActivityRules.cs',
                             root / 'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.GoldFeedback.cs',
                             root / 'Assets/_UDT3/Scripts/Runtime/ActivityResourceRules.cs',
                             root / 'Assets/_UDT3/Scripts/Runtime/StatGrowthCalculator.cs',
                             root / 'Assets/_UDT3/Scripts/Runtime/StatXpChange.cs']}}


def growth(value: int, progress: int, award: int, profile: dict) -> tuple[int, int, int]:
    start, cap, base, step = profile['start'], profile['cap'], profile['baseCost'], profile['stepSize']
    if not (start <= value <= cap and progress >= 0 and award >= 0):
        raise ValueError('Invalid independent XP state')
    if value < cap and progress >= base + (value - start) // step:
        raise ValueError('Unnormalized independent XP state')
    remaining = progress + award
    while value < cap:
        cost = base + (value - start) // step
        if remaining < cost:
            return value, remaining, 0
        remaining -= cost
        value += 1
    return cap, 0, remaining


def cumulative_state_xp(stats: dict, profile: dict) -> int:
    return sum(sum(profile['baseCost'] + (value - profile['start']) // profile['stepSize']
                   for value in range(profile['start'], progress['value'])) + progress['xp']
               for progress in stats.values())


def energy_budget(fatigue: int, policy: dict) -> int:
    if not policy['fatigueMinimum'] <= fatigue <= policy['fatigueMaximum']:
        raise ValueError('Fatigue outside source bounds')
    level = sum(fatigue >= threshold for threshold in policy['fatigueThresholds'])
    penalty = 0 if level == 0 else policy['fatigueEnergyPenalties'][level - 1]
    return policy['baseEnergyBudget'] - min(policy['maximumEnergyPenalty'], penalty)


def wage(base: int, value: int, year: int, policy: dict, bonus: int = 0) -> tuple[int, int]:
    efficiency = 100 + policy['efficiencyBonusPerTierPercent'] * sum(value >= x for x in policy['efficiencyThresholds'])
    numerator = base * policy['wageYearPercents'][year - 1] * efficiency
    rounded = (numerator + 5000) // 10000
    extra = rounded * bonus // 100
    return rounded, extra


def normalized_state(row: dict) -> dict:
    if isinstance(row, str):
        row = json.loads(row)
    stats = required(row, 'stats', 'Stats')
    if isinstance(stats, list):
        stats = {uid(required(x, 'statId', 'id', 'StatId')):
                 {'value': int(required(x, 'value', 'Value')), 'xp': int(required(x, 'xp', 'Xp'))} for x in stats}
    else:
        stats = {uid(k): {'value': int(required(v, 'value', 'Value')), 'xp': int(required(v, 'xp', 'Xp'))}
                 for k, v in stats.items()}
    result = {'gold': int(required(row, 'gold', 'Gold')), 'energy': int(required(row, 'energy', 'energyBudgetCurrent', 'EnergyBudgetCurrent')),
              'fatigue': int(required(row, 'fatigue', 'Fatigue')), 'stats': stats}
    if 'energyBudget' in row:
        result['energyBudget'] = int(row['energyBudget'])
    if 'relations' in row:
        result['relations'] = {uid(required(x, 'npcId', 'participantId', 'id')):
                               {'familiarity': int(required(x, 'familiarity')), 'stage': int(x.get('stage', 0))}
                               for x in row['relations']}
    if 'inventory' in row or 'inventoryIds' in row:
        result['inventory'] = sorted(uid(x) for x in row.get('inventory', row.get('inventoryIds', [])))
    return result


def canonical_grants(grants: list) -> dict:
    values = Counter()
    for grant in grants:
        values[uid(required(grant, 'statId', 'stat', 'id'))] += int(required(grant, 'xp', 'amount'))
    return dict(values)


class Verifier:
    def __init__(self, source: dict):
        self.source = source
        self.assertions = 0
        self.failures = []
        self.coverage = Counter()
        self.notes = []
        self.visit_counts = Counter()
        self.route_metrics = []

    def check(self, condition: bool, message: str):
        self.assertions += 1
        if not condition:
            self.failures.append(message)

    def catalog(self, exported: list):
        self.check(len(exported) == len(self.source['activities']), 'Exported activity count differs from authoring')
        for activity in exported:
            activity_id = uid(required(activity, 'id', 'activityId'))
            self.check(activity_id in self.source['activities'], 'Unknown exported activity ' + activity_id)
            if activity_id not in self.source['activities']:
                continue
            expected = self.source['activities'][activity_id]
            self.check(canonical_grants(required(activity, 'grants', 'xpGrants')) == canonical_grants(expected['grants']),
                       'Base XP source mismatch ' + activity_id)
            resource = activity.get('resource', activity)
            aliases = {'goldDeltaBase': ('goldDeltaBase', 'gold'), 'energyCost': ('energyCost', 'energy'),
                       'fatigueDelta': ('fatigueDelta', 'fatigue')}
            for field, names in aliases.items():
                self.check(int(required(resource, *names)) == expected['resource'][field], 'Base resource source mismatch ' + activity_id + '/' + field)
            self.coverage['catalogActivities'] += 1

    def row(self, row: dict, where: str):
        kind = required(row, 'kind')
        before, after = normalized_state(row['before']), normalized_state(row['after'])
        expected = json.loads(json.dumps(before))
        profile, policy = self.source['profile'], self.source['policy']
        grants = row.get('grants', [])
        if kind in ('plan_start', 'next_plan'):
            expected['energy'] = energy_budget(before['fatigue'], policy)
            if 'energyBudget' in expected:
                expected['energyBudget'] = expected['energy']
            self.check(after['energy'] == expected['energy'], where + ': next-plan fatigue budget')
        elif kind == 'activity':
            activity_id = uid(required(row, 'activityId'))
            base = self.source['activities'][activity_id]
            resource = row.get('resource', base['resource'])
            for name in ['goldDeltaBase', 'energyCost', 'fatigueDelta', 'isWage', 'efficiencyStatId']:
                value = resource.get(name, base['resource'][name])
                if name == 'efficiencyStatId':
                    value = uid(value)
                self.check(value == base['resource'][name], where + ': activity resource identity ' + name)
            bonus = int(resource.get('wageBonusPercent', 0))
            self.check(bonus in (0, 25), where + ': unsupported wage bonus')
            gold_delta = int(resource['goldDeltaBase'])
            if resource['isWage']:
                efficiency_id = uid(resource['efficiencyStatId'])
                # A prior exploration can lower actual XP after confirmation. The frozen
                # plan projection is exported separately because the promised wage stays.
                efficiency_value = int(row.get('wageProjectionValue', before['stats'][efficiency_id]['value']))
                wage_base, wage_extra = wage(gold_delta, efficiency_value, int(row['year']), policy, bonus)
                gold_delta = wage_base + wage_extra
                if 'baseGoldDelta' in row:
                    self.check(row['baseGoldDelta'] == wage_base, where + ': rounded base wage')
                if 'bonusGoldDelta' in row:
                    self.check(row['bonusGoldDelta'] == wage_extra, where + ': birthday extra wage')
                self.coverage['wageRows'] += 1
            expected['gold'] += gold_delta
            expected['energy'] -= int(resource['energyCost'])
            expected['fatigue'] = max(policy['fatigueMinimum'], min(policy['fatigueMaximum'], before['fatigue'] + int(resource['fatigueDelta'])))
            if 'relations' in expected and base['familiarityGain'] > 0 and base['mode'] in ('WORK', 'LEARN'):
                owner = base['owner']
                delta = 2 if base['mode'] == 'WORK' else 4
                previous_relation = expected['relations'].setdefault(owner, {'familiarity': 0, 'stage': 0})
                previous_relation['familiarity'] = min(100, previous_relation['familiarity'] + delta)
            actual_grants = canonical_grants(grants)
            base_grants = canonical_grants(base['grants'])
            if base['mode'] == 'EXPLORE':
                self.check(sum(actual_grants.values()) <= sum(base_grants.values()), where + ': exploration XP ceiling')
                self.coverage['explorationRows'] += 1
            else:
                bonus_xp = bool(row.get('birthdayXpBonus', False))
                expect_grants = {k: v + (v * 25 // 100 if bonus_xp else 0) for k, v in base_grants.items()}
                self.check(actual_grants == expect_grants, where + ': actual XP differs from source/declared birthday bonus')
            self.coverage['activityRows'] += 1
        elif kind == 'birthday':
            expected['fatigue'] = 0
            if 'relations' in expected:
                fixed_friends = ['FRIEND_URIYA', 'FRIEND_DEBORAH', 'FRIEND_TIMOTHY']
                for npc in fixed_friends:
                    relation = expected['relations'].setdefault(npc, {'familiarity': 0, 'stage': 0})
                    relation['familiarity'] = min(100, relation['familiarity'] + 10)
                changed_guests = 0
                for npc, new_relation in after['relations'].items():
                    old = before['relations'].get(npc, {'familiarity': 0, 'stage': 0})
                    if npc not in fixed_friends and new_relation['familiarity'] != old['familiarity']:
                        changed_guests += 1
                        expected['relations'][npc] = {'familiarity': min(100, old['familiarity'] + 10), 'stage': old['stage']}
                self.check(changed_guests <= 2, where + ': more than two general NPC birthday affinity increases')
                self.coverage['birthdayRelationRows'] += 1
            self.coverage['birthdayRows'] += 1
        elif kind == 'visit':
            activity_id = uid(required(row, 'activityId'))
            card = self.source['activities'][activity_id]
            self.check(card['mode'] == 'VISIT', where + ': conversation owner must be a visit activity')
            if 'relations' in expected:
                owner = card['owner']
                relation = expected['relations'].setdefault(owner, {'familiarity': 0, 'stage': 0})
                relation['familiarity'] = min(100, relation['familiarity'] + 4)
                self.coverage['visitRelationRows'] += 1
            key = (self.current_scenario, int(row['half']), card['owner'])
            self.visit_counts[key] += 1
            self.check(self.visit_counts[key] <= 2, where + ': more than two effective same-NPC conversations per half')
        elif kind == 'purchase':
            price = int(required(row, 'price', 'amount'))
            self.check(price > 0, where + ': invalid purchase price')
            expected['gold'] -= price
            if 'inventory' in expected:
                item_id = uid(required(row, 'itemId', 'note'))
                self.check(item_id not in expected['inventory'], where + ': duplicate unique-item purchase')
                expected['inventory'] = sorted(expected['inventory'] + [item_id])
            self.coverage['purchaseRows'] += 1
        elif kind in ('core', 'event_xp', 'xp'):
            self.coverage['eventXpRows'] += 1
        elif kind == 'gold_reward':
            expected['gold'] += int(required(row, 'goldDelta'))
            self.coverage['goldRewardRows'] += 1
        elif kind in ('no_change', 'visit_unavailable'):
            if kind == 'visit_unavailable':
                self.coverage['unavailableConversationRows'] += 1
        else:
            raise ValueError('Unsupported ledger kind ' + str(kind))
        for stat_id, award in canonical_grants(grants).items():
            self.check(stat_id in expected['stats'], where + ': unknown stat ' + stat_id)
            if stat_id not in expected['stats']:
                continue
            old = expected['stats'][stat_id]
            value, xp, discard = growth(old['value'], old['xp'], award, profile)
            expected['stats'][stat_id] = {'value': value, 'xp': xp}
            if discard:
                self.coverage['discardedXp'] += discard
            self.coverage['grantRows'] += 1
        for name in ['gold', 'energy', 'fatigue']:
            self.check(after[name] == expected[name], where + ': ' + name + ' expected ' + str(expected[name]) + ' got ' + str(after[name]))
        if 'energyBudget' in expected:
            self.check(after['energyBudget'] == expected['energyBudget'], where + ': frozen energy budget')
        self.check(after['stats'] == expected['stats'], where + ': complete stat state differs')
        if 'relations' in expected:
            self.check(after['relations'] == expected['relations'], where + ': complete familiarity/stage state differs')
        if 'inventory' in expected:
            self.check(after['inventory'] == expected['inventory'], where + ': complete inventory differs')
        self.check(after['gold'] >= 0 and after['energy'] >= 0, where + ': negative resource')
        self.coverage['ledgerRows'] += 1

    def scenario(self, scenario: dict):
        name = str(required(scenario, 'id', 'name'))
        self.current_scenario = name
        previous = None
        grouped = {}
        discarded_before = self.coverage['discardedXp']
        rows_all = required(scenario, 'rows', 'ledger')
        self.check(len(rows_all) > 0, name + ': empty scenario ledger')
        initial = normalized_state(required(scenario, 'initial'))
        seed_path = REVIEW / 'actual-tutorial-player.json'
        if seed_path.is_file() and not scenario.get('syntheticInitialReason'):
            seed = normalized_state(json.loads(seed_path.read_text(encoding='utf-8-sig')))
            self.check(all(initial.get(k) == v for k, v in seed.items()), name + ': does not begin from actual UI tutorial player')
            self.coverage['tutorialSeedStates'] += 1
        elif scenario.get('syntheticInitialReason'):
            self.notes.append(name + ': synthetic initial state: ' + scenario['syntheticInitialReason'])
        for index, row in enumerate(rows_all):
            before = normalized_state(row['before'])
            if previous is not None:
                self.check(before == previous, name + '/' + str(index) + ': disconnected before/after sequence')
            elif 'initial' in scenario:
                self.check(before == normalized_state(scenario['initial']), name + ': scenario initial state differs')
            if row.get('kind') == 'activity':
                grouped.setdefault(int(row['half']), []).append(row)
            self.row(row, name + '/' + str(index) + '/' + str(row.get('kind')))
            previous = normalized_state(row['after'])
        for half, rows in grouped.items():
            first = normalized_state(rows[0]['before'])
            costs = [self.source['activities'][uid(x['activityId'])]['resource'] for x in rows]
            reserve_gold = sum(max(0, -x['goldDeltaBase']) for x in costs)
            reserve_energy = sum(x['energyCost'] for x in costs)
            self.check(len(rows) <= 4, name + '/' + str(half) + ': more than four activity slots')
            self.check(reserve_gold <= first['gold'], name + '/' + str(half) + ': UI reserves expenses from carried Gold, not future wages')
            self.check(reserve_energy <= first['energy'], name + '/' + str(half) + ': plan energy reservation exceeds starting energy')
            self.coverage['planReservations'] += 1
        activity_count = sum(row.get('kind') == 'activity' for row in rows_all)
        if 'modeledSlots' in scenario:
            self.check(activity_count == scenario['modeledSlots'], name + ': modeled slot count differs from ledger')
        if 'fullYearSlots' in scenario:
            self.check(activity_count + 8 == scenario['fullYearSlots'], name + ': tutorial8 plus modeled activities differs from full-year count')
        if previous is not None and 'final' in scenario:
            self.check(previous == normalized_state(scenario['final']), name + ': final snapshot differs from final ledger row')
        if 'awardedXp' in scenario:
            self.check(sum(sum(canonical_grants(row.get('grants', [])).values()) for row in rows_all) == scenario['awardedXp'], name + ': awarded XP summary differs from ledger')
        if 'spendingOnBooks' in scenario:
            self.check(sum(int(required(row, 'price', 'amount')) for row in rows_all if row['kind'] == 'purchase') == scenario['spendingOnBooks'], name + ': book spending summary differs from ledger')
        count_fields = {'WORK': 'workCount', 'LEARN': 'lessonCount', 'TRAIN_SELF': 'trainingCount', 'REST_FRIEND': 'friendCount',
                        'VISIT': 'visitCount', 'REST_HOME': 'restCount', 'EXPLORE': 'exploreCount'}
        mode_counts = Counter(self.source['activities'][uid(row['activityId'])]['mode'] for row in rows_all if row['kind'] == 'activity')
        for mode, field in count_fields.items():
            if field in scenario:
                self.check(mode_counts[mode] == scenario[field], name + ': mode-count summary differs for ' + mode)
        if previous is not None:
            actual_awards = sum(sum(canonical_grants(row.get('grants', [])).values()) for row in rows_all)
            retained = cumulative_state_xp(previous['stats'], self.source['profile']) - cumulative_state_xp(initial['stats'], self.source['profile'])
            discarded = self.coverage['discardedXp'] - discarded_before
            self.check(retained + discarded == actual_awards, name + ': total retained/discarded XP does not conserve awards')
            requested_recovery = actual_recovery = birthday_recovery = 0
            activity_energy = 0
            base_wages = extra_wages = bonus_xp = tuition = friend_cost = book_cost = 0
            for row in rows_all:
                if row['kind'] == 'activity':
                    card = self.source['activities'][uid(row['activityId'])]
                    resource = card['resource']
                    activity_energy += resource['energyCost']
                    if resource['isWage']:
                        stat = int(row.get('wageProjectionValue', normalized_state(row['before'])['stats'][resource['efficiencyStatId']]['value']))
                        normal, extra = wage(resource['goldDeltaBase'], stat, int(row['year']), self.source['policy'], int(row['resource'].get('wageBonusPercent', 0)))
                        base_wages += normal
                        extra_wages += extra
                    elif card['mode'] == 'LEARN':
                        tuition -= resource['goldDeltaBase']
                    elif card['mode'] == 'REST_FRIEND':
                        friend_cost -= resource['goldDeltaBase']
                    if row.get('birthdayXpBonus'):
                        bonus_xp += sum(canonical_grants(row['grants']).values()) - sum(canonical_grants(card['grants']).values())
                    if resource['fatigueDelta'] < 0:
                        requested_recovery -= resource['fatigueDelta']
                        actual_recovery += row['before']['fatigue'] - row['after']['fatigue']
                elif row['kind'] == 'birthday':
                    birthday_recovery += row['before']['fatigue'] - row['after']['fatigue']
                elif row['kind'] == 'purchase':
                    book_cost += int(required(row, 'price', 'amount'))
            if 'extraWages' in scenario:
                self.check(extra_wages == scenario['extraWages'], name + ': direct birthday wage summary differs')
            if 'extraXp' in scenario:
                self.check(bonus_xp == scenario['extraXp'], name + ': direct birthday XP summary differs')
            self.route_metrics.append({'id': name, 'name': scenario.get('name'), 'birthdayOffset': scenario.get('birthdayOffset'),
                'explorationXpInput': scenario.get('explorationXp'), 'activityCount': activity_count,
                'awardedXp': actual_awards, 'retainedXp': retained, 'discardedXp': discarded,
                'startingGold': initial['gold'], 'endingGold': previous['gold'], 'netGold': previous['gold'] - initial['gold'],
                'endingFatigue': previous['fatigue'], 'nextPlanEnergy': previous['energy'],
                'energySpent': activity_energy, 'requestedActivityRecovery': requested_recovery,
                'actualActivityRecovery': actual_recovery, 'unusedRecoveryBelowZero': requested_recovery - actual_recovery,
                'birthdayRecovery': birthday_recovery,
                'baseWageIncome': base_wages, 'directBirthdayWageIncome': extra_wages, 'directBirthdayExtraXp': bonus_xp,
                'tuitionPaid': tuition, 'friendRestPaid': friend_cost, 'bookSpending': book_cost,
                'unavailableConversations': sum(row['kind'] == 'visit_unavailable' for row in rows_all),
                'modeCounts': dict(mode_counts)})
        self.coverage['scenarios'] += 1


def arithmetic_boundaries(source: dict) -> dict:
    profile, policy = source['profile'], source['policy']
    cumulative = sum(profile['baseCost'] + (v - 10) // profile['stepSize'] for v in range(10, 100))
    fatigue_points = {f: energy_budget(f, policy) for f in [0, 29, 30, 59, 60, 79, 80, 100]}
    examples = []
    for base in range(11, 15):
        for value in [10, 19, 20, 39, 40, 59, 60, 79, 80, 100]:
            normal, extra = wage(base, value, 1, policy, 25)
            examples.append({'base': base, 'stat': value, 'normal': normal, 'birthdayExtra': extra, 'total': normal + extra})
    # Inverse-free exhaustive whole-XP identity over all reachable progress states.
    assertions = 0
    for value in range(10, 100):
        needed = profile['baseCost'] + (value - 10) // profile['stepSize']
        for progress in range(needed):
            for award in [0, 1, needed - progress - 1, needed - progress, needed - progress + 1, 25, 100]:
                total = sum(profile['baseCost'] + (v - 10) // profile['stepSize'] for v in range(10, value)) + progress + award
                after, remainder, discard = growth(value, progress, award, profile)
                reconstructed = sum(profile['baseCost'] + (v - 10) // profile['stepSize'] for v in range(10, after)) + remainder + discard
                assert reconstructed == total
                assertions += 1
    return {'xpTo100From10': cumulative, 'fatigueBoundaryBudgets': fatigue_points,
            'wageBirthdayExamples': examples, 'independentArithmeticIdentityChecks': assertions}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('ledger', type=Path, nargs='?')
    parser.add_argument('--source-root', type=Path, default=ROOT)
    parser.add_argument('--output', type=Path, default=REVIEW / 'independent_verification.json')
    args = parser.parse_args()
    args.output.parent.mkdir(parents=True, exist_ok=True)
    source = load_source(args.source_root)
    report = {'status': 'SOURCE_ARITHMETIC_ONLY', 'ledgerVerified': False, 'sourceHashes': source['sourceHashes'],
              'profile': source['profile'], 'boundaries': arithmetic_boundaries(source),
              'limits': ['Verifies independent arithmetic and source activity vectors; eligibility and story-depth semantics need their separate source/runtime audit.',
                         'Frozen exploration wage projections must be explicitly exported when they differ from actual slot-before stats.']}
    try:
        if args.ledger:
            data = json.loads(args.ledger.read_text(encoding='utf-8-sig'))
            verifier = Verifier(source)
            verifier.check(data.get('status') in ('PASS', 'Succeeded'), 'Unity export is incomplete or failed; partial ledgers do not establish completion')
            verifier.catalog(required(data, 'activities'))
            scenarios = required(data, 'scenarios')
            verifier.check(len(scenarios) > 0, 'No exported scenarios to verify')
            for scenario in scenarios:
                verifier.scenario(scenario)
            report.update({'status': 'PASS' if not verifier.failures else 'FAIL', 'ledgerVerified': True,
                           'assertions': verifier.assertions, 'coverage': dict(verifier.coverage), 'failures': verifier.failures, 'notes': verifier.notes,
                           'routeMetrics': verifier.route_metrics,
                           'ledgerPath': str(args.ledger), 'ledgerSha256': digest(args.ledger)})
    except Exception as error:
        report.update({'status': 'FAIL', 'failure': str(error)})
    args.output.write_text(json.dumps(report, ensure_ascii=False, indent=2) + '\n', encoding='utf-8', newline='\n')
    print(json.dumps({k: report.get(k) for k in ['status', 'ledgerVerified', 'assertions', 'coverage', 'failure']}, ensure_ascii=False))
    return 1 if report['status'] == 'FAIL' else 0


if __name__ == '__main__':
    raise SystemExit(main())
