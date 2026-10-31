"""Read-only independent verification of the approved A_refined application.

Reads only enumerated source/content paths and the prior source manifest. It does
not read any player's saves, run Unity, write production content, or migrate data.
The single output is an independent review JSON. Git ea968966 is the immutable
pre-application reference, rather than a copy supplied by the applying process.
"""
from __future__ import annotations

import argparse
import copy
from collections import Counter
from datetime import datetime, timezone
import hashlib
import gzip
import json
from pathlib import Path
import re
import subprocess
import sys

import yaml

sys.dont_write_bytecode = True
PRODUCTION = Path('D:/unity/project/UDT3/UDT3')
REVIEW = Path('D:/unity/project/UDT3/Review/energy_balance_apply_20261031')
MANIFEST = Path('D:/unity/project/UDT3/Review/energy_balance_tuning_20261031/source_manifest.json')
SNAPSHOT = Path('D:/GitHub/udt3-fantasy-career')
BASELINE = 'ea968966a6d37966ecd592c756bcef7a67f003c1'
RESOURCE = 'Assets/_UDT3/Data/System/LifeResources_Prototype.asset'
AUDIT = 'Assets/_UDT3/Scripts/Editor/LifeResourceAudit.cs'
CATALOG = 'Assets/_UDT3/Data/System/ActivityPlanCatalog.asset'
CURRICULUM = 'Assets/_UDT3/Resources/Growth/ProgressionCurriculumV17.json'
AUDIT_REVIEWED_SHA = '68fd3ee7027e48f8ca4aa1a03a2018038365828ac7e727665bf9f81733f7262c'
ALLOWED = {RESOURCE, AUDIT}
MODE_ORDER = ('TRAIN_SELF', 'WORK', 'LEARN', 'VISIT', 'REST_HOME', 'REST_FRIEND', 'EXPLORE', 'REQUEST_WORK')
ENERGY = dict(zip(MODE_ORDER, (22, 28, 30, 12, 0, 12, 38, 30)))
FATIGUE = dict(zip(MODE_ORDER, (5, 0, 8, 2, -40, -15, 12, 8)))
WORK_FATIGUE = {'NPC_HERBALIST': 8, 'NPC_BLACKSMITH': 10, 'NPC_TAILOR': 7, 'NPC_STOREKEEPER': 9,
                'NPC_MERCHANT': 8, 'NPC_INNKEEPER': 8, 'NPC_MUSICIAN': 6, 'NPC_SCRIBE': 6}
AUDIT_METHODS = ('Execute', 'AuditProductionData', 'AuditVisitFoundation', 'AuditTrainingAccess',
                 'AuditCraftHandoff', 'AuditV09CostHandoff')


def sha(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()


def text(data: bytes) -> str:
    return data.decode('utf-8-sig').replace('\r\n', '\n')


def authored(data: bytes) -> dict:
    return yaml.safe_load('\n'.join(line for line in text(data).splitlines()
                                    if not line.startswith('%') and not line.startswith('--- !u!')))['MonoBehaviour']


def identity(value) -> str:
    return str((value.get('value') if isinstance(value, dict) else value) or '')


def git_bytes(path: str) -> bytes:
    return subprocess.check_output(['git', 'show', f'{BASELINE}:{path}'], cwd=SNAPSHOT)


def changed_leaves(old, new, prefix='') -> list[dict]:
    if type(old) is not type(new):
        return [{'path': prefix, 'before': old, 'after': new}]
    if isinstance(old, dict) and old.keys() == new.keys():
        return [row for key in old for row in changed_leaves(old[key], new[key], f'{prefix}/{key}')]
    if isinstance(old, list) and len(old) == len(new):
        return [row for i in range(len(old)) for row in changed_leaves(old[i], new[i], f'{prefix}/{i}')]
    return [] if old == new else [{'path': prefix, 'before': old, 'after': new}]


def budget(fatigue: int, policy: dict) -> int:
    level = sum(fatigue >= threshold for threshold in policy['fatigueThresholds'])
    penalty = 0 if level == 0 else policy['fatigueEnergyPenalties'][level - 1]
    return policy['baseEnergyBudget'] - min(policy['maximumEnergyPenalty'], penalty)


def effective(cards: list, policy: dict) -> dict:
    """Resolve every catalog binding directly from source YAML, including wages."""
    modes = {identity(row['modeId']): row for row in policy['modes']}
    bindings = {identity(row['activityId']): row for row in policy['cards']}
    wages = {identity(row['npcId']): row for row in policy['wages']}
    result = {}
    for card in cards:
        cid, mode_id = identity(card['activityId']), identity(card['modeId'])
        mode, binding = modes[mode_id], bindings[cid]
        owner = identity(binding['ownerNpcId'])
        if mode['wageFromOwner']:
            gold, fatigue = wages[owner]['baseWage'], wages[owner]['fatigueDelta']
        else:
            gold = binding['goldDelta'] if binding['overrideGold'] else mode['goldDelta']
            fatigue = mode['fatigueDelta']
        result[cid] = {'mode': mode_id, 'owner': owner, 'energy': mode['energyCost'], 'fatigue': fatigue,
                       'goldBase': gold, 'isWage': bool(mode['wageFromOwner']),
                       'efficiencyStatId': identity(binding['efficiencyStatId'])}
    return result


def mask_method(source: str, name: str) -> tuple[str, str]:
    """Mask a reviewed C# method; lexical masking keeps braces in strings inert."""
    lexical = re.sub(r'//[^\n]*|/\*[\s\S]*?\*/|@"(?:[^"]|"")*"|"(?:\\.|[^"\\])*"|\'(?:\\.|[^\'\\])*\'',
                     lambda m: ''.join('\n' if char == '\n' else ' ' for char in m[0]), source)
    match = re.search(r'(?m)^\s*(?:public|private|internal)\s+static\s+[\w<>\[\]]+\s+' + re.escape(name) + r'\s*\(', lexical)
    if not match:
        raise ValueError('Missing reviewed method ' + name)
    start, brace = match.start(), lexical.index('{', match.end())
    level, end = 1, brace + 1
    while level:
        if lexical[end] == '{': level += 1
        elif lexical[end] == '}': level -= 1
        end += 1
    return source[:start] + '\n@@REVIEWED_' + name + '@@\n' + source[end:], source[start:end]


class Audit:
    def __init__(self):
        self.assertions, self.failures = 0, []

    def check(self, condition, description):
        self.assertions += 1
        if not condition:
            self.failures.append(description)


def run(root: Path) -> dict:
    audit = Audit()
    manifest_bytes = MANIFEST.read_bytes()
    manifest = json.loads(manifest_bytes)
    audit.check(len(manifest['files']) == 559, 'Expected exactly 559 audited source files')
    resolved = subprocess.check_output(['git', 'rev-parse', BASELINE], cwd=SNAPSHOT).decode().strip()
    audit.check(resolved == BASELINE, 'Pre-application Git commit identity changed')
    inventory, changed = [], []
    for row in manifest['files']:
        path = row['path']
        audit.check(path.startswith('Assets/_UDT3/') and '..' not in Path(path).parts,
                    'Manifest escaped source/content scope: ' + path)
        original, current = git_bytes(path), (root / path).read_bytes()
        # Git stores LF; the frozen authoring had CRLF and mixed line endings.
        # Bridge to its raw manifest using unchanged production bytes or the two
        # explicitly enumerated before copies. This remains rerunnable after the
        # Git working tree advances to a later application commit.
        if sha(current) == row['sha256']:
            snapshot_bytes, raw_reference = current, 'unchanged production source'
        elif path in ALLOWED:
            backup_path = PRODUCTION / 'Tools/EnergyBalanceApply_20261031/before' / Path(path).name
            compressed_backup = Path(str(backup_path) + '.gz')
            snapshot_bytes = gzip.decompress(compressed_backup.read_bytes()) if compressed_backup.exists() else backup_path.read_bytes()
            raw_reference = str(compressed_backup if compressed_backup.exists() else backup_path)
        else:
            snapshot_bytes, raw_reference = (SNAPSHOT / path).read_bytes(), 'Git snapshot working copy fallback'
        original_sha, current_sha = sha(original), sha(current)
        audit.check(sha(snapshot_bytes) == row['sha256'], 'Original raw source bytes differ from prior manifest: ' + path)
        audit.check(text(original) == text(snapshot_bytes), 'Git commit content differs from pinned original bytes: ' + path)
        did_change = current_sha != row['sha256']
        audit.check(not did_change or path in ALLOWED, 'Unapproved source/content file changed: ' + path)
        inventory.append({'path': path, 'beforeSha256': row['sha256'], 'gitBlobSha256': original_sha,
                          'originalRawReference': raw_reference,
                          'gitLineEndingEquivalent': text(original) == text(snapshot_bytes), 'currentSha256': current_sha,
                          'changed': did_change, 'allowed': path in ALLOWED})
        if did_change: changed.append(path)
    audit.check(set(changed) == ALLOWED, 'Application must change exactly the two approved source files')

    before, actual = authored(git_bytes(RESOURCE)), authored((root / RESOURCE).read_bytes())
    expected = copy.deepcopy(before)
    audit.check([identity(x['modeId']) for x in before['modes']] == list(MODE_ORDER), 'Baseline mode order differs')
    audit.check([identity(x['modeId']) for x in actual['modes']] == list(MODE_ORDER), 'Mode identities/order changed')
    for mode in expected['modes']:
        mid = identity(mode['modeId'])
        mode['energyCost'], mode['fatigueDelta'] = ENERGY[mid], FATIGUE[mid]
    audit.check(len(before['wages']) == len(WORK_FATIGUE) == 8, 'Baseline wage-owner count differs')
    for wage in expected['wages']:
        owner = identity(wage['npcId'])
        audit.check(wage['fatigueDelta'] + 2 == WORK_FATIGUE[owner], 'Pinned +2 differs from source baseline: ' + owner)
        wage['fatigueDelta'] += 2
    audit.check(isinstance(actual.get('tuningNote'), str) and 'A_refined' in actual['tuningNote'], 'Approved tuning note missing')
    expected['tuningNote'] = actual['tuningNote']
    audit.check(actual == expected, 'Resource content changed outside the approved cost/fatigue/note scalars')
    resource_changes = changed_leaves(before, actual)
    catalog = authored((root / CATALOG).read_bytes())
    audit.check(len(actual['cards']) == len(before['cards']) == len(catalog['cards']) == 46,
                'Expected all 46 source activity bindings')
    audit.check(actual['cards'] == before['cards'], 'A per-card binding or gold override changed')
    expected_effective, actual_effective = effective(catalog['cards'], expected), effective(catalog['cards'], actual)
    audit.check(actual_effective == expected_effective, 'A resolved per-card resource input differs from A_refined')
    effective_before = effective(catalog['cards'], before)
    for cid, row in actual_effective.items():
        old = effective_before[cid]
        audit.check(row['energy'] == ENERGY[row['mode']], 'Wrong resolved energy: ' + cid)
        audit.check(row['fatigue'] == (WORK_FATIGUE[row['owner']] if row['isWage'] else FATIGUE[row['mode']]),
                    'Wrong resolved fatigue: ' + cid)
        for key in ('goldBase', 'isWage', 'efficiencyStatId', 'owner', 'mode'):
            audit.check(row[key] == old[key], 'Protected per-card resource field changed: ' + cid + '/' + key)
    audit.check([budget(x, actual) for x in range(101)] == [100 if x < 30 else 80 if x < 60 else 50 if x < 80 else 20 for x in range(101)],
                'Fatigue budgets must remain 100/80/50/20 for every value 0..100')

    baseline_audit, actual_audit = text(git_bytes(AUDIT)), text((root / AUDIT).read_bytes())
    audit.check(sha((root / AUDIT).read_bytes()) == AUDIT_REVIEWED_SHA, 'Editor audit differs from independently reviewed application diff')
    masked_before, masked_actual, changed_methods = baseline_audit, actual_audit, []
    for method in AUDIT_METHODS:
        masked_before, old = mask_method(masked_before, method)
        masked_actual, new = mask_method(masked_actual, method)
        if old != new: changed_methods.append(method)
    audit.check(masked_before == masked_actual, 'Editor audit changed outside six reviewed authoring/handoff functions')
    marker = '        private static void AuditBudgetAndWholePlanValidation()'
    audit.check(baseline_audit[baseline_audit.index(marker):] == actual_audit[actual_audit.index(marker):],
                'Legacy/virtual test suffix changed')

    # Runtime files are byte-identical to the old manifest; these source checks
    # document why existing confirmations remain frozen. They are not runtime tests.
    evidence = []
    def source_evidence(relative, label, patterns):
        source = (root / relative).read_text(encoding='utf-8-sig')
        matches = []
        for pattern in patterns:
            match = re.search(pattern, source)
            audit.check(match is not None, label + ': missing source contract ' + pattern)
            if match:
                matches.append({'line': source[:match.start()].count('\n') + 1, 'text': match[0]})
        evidence.append({'path': relative, 'sha256': sha((root / relative).read_bytes()), 'claim': label, 'matches': matches})
    source_evidence('Assets/_UDT3/Scripts/Runtime/PlanXpSettlement.cs', 'Confirmation resolves and serializes immutable resource inputs',
                    [r'resource = resolveResources\(step.ActivityId\);', r'resourceEntries\[i\] = resource;',
                     r'resources\[i\] = new LifeResourceInputState\(resourceInputs\[i\]\);',
                     r'LifeResourceInputState r = saved.ResourceInputs\[i\];', r'resourceEntries\[i\] = r.ToInput\(\);'])
    source_evidence('Assets/_UDT3/Scripts/Runtime/HalfMonthXpProgression.cs', 'Restore retains saved policy; next plan uses configured policy; edits resolve current inputs',
                    [r'restored.activeResourcePolicy = saved.Resources.ToPolicy\(\);',
                     r'restored.ResourceBudgetLimit = saved.Resources.EnergyBudgetLimit;',
                     r'nextBudget = configuredResourcePolicy.GetEnergyBudget\(Player.Fatigue\);',
                     r'activeResourcePolicy = configuredResourcePolicy;',
                     r'Settlement = null;'])
    source_evidence('Assets/_UDT3/Scripts/State/RunState.cs', 'Save format remains version 24', [r'public const int CurrentSaveVersion = 24;'])
    source_evidence('Assets/_UDT3/Scripts/State/LifeResourceState.cs', 'Saved input preserves cost and fatigue',
                    [r'energyCost = input.EnergyCost; fatigueDelta = input.FatigueDelta;',
                     r'new ActivityResourceInput\(activityId, goldDeltaBase, energyCost, fatigueDelta, isWage, efficiencyStatId, wageBonusPercent\)'])
    curriculum = json.loads((root / CURRICULUM).read_text(encoding='utf-8-sig'))
    grants = {row['activityId']: row['current'] for row in curriculum['rows']}
    mode_xp_totals = {mode: sorted({sum(int(grant['xp']) for grant in grants.get(identity(card['activityId']), []))
                                  for card in catalog['cards'] if identity(card['modeId']) == mode
                                  and not identity(card['activityId']).startswith('ACT_REST_FRIEND')})
                      for mode in MODE_ORDER if mode != 'REST_FRIEND'}
    friends = {identity(card['activityId']): {'primary': card['primaryXp'], 'secondary': card.get('secondaryXpRewards', [])}
               for card in catalog['cards'] if identity(card['activityId']).startswith('ACT_REST_FRIEND')}
    return {'status': 'PASS' if not audit.failures else 'FAIL', 'timestampUtc': datetime.now(timezone.utc).isoformat(),
            'scope': 'Independent authoring, source preservation and source-level save contract; no engine rerun',
            'root': str(root), 'baselineCommit': BASELINE, 'manifestSha256': sha(manifest_bytes),
            'assertions': audit.assertions, 'failures': audit.failures, 'allowedChanges': sorted(ALLOWED), 'changedFiles': changed,
            'approvedModes': [{'id': mode, 'energy': ENERGY[mode], 'fatigue': FATIGUE[mode]} for mode in MODE_ORDER],
            'workOwnerFatigue': WORK_FATIGUE, 'resolvedActivityCount': len(actual_effective),
            'resolvedActivities': actual_effective, 'bindingCount': len(actual['cards']),
            'resourceScalarChanges': resource_changes, 'fatigueBoundaryBudgets': {str(x): budget(x, actual) for x in (0,29,30,59,60,79,80,100)},
            'protected': {'sourceFileCount': len(inventory), 'unchangedFileCount': len(inventory)-len(changed),
                          'xpGrants': 'Catalog and pinned curriculum bytes unchanged', 'xpTotalsByMode': mode_xp_totals,
                          'friendXpAuthoring': friends, 'wagesTuitionGoldUnlocks': 'Unchanged, including every per-card binding',
                          'saveVersion': 24, 'runtimeSourceChanged': False},
            'editorAudit': {'reviewedSha256': AUDIT_REVIEWED_SHA, 'changedMethods': changed_methods,
                            'legacyVirtualSuffixUnchanged': baseline_audit[baseline_audit.index(marker):] == actual_audit[actual_audit.index(marker):]},
            'applicationSemantics': {'newDraftAndNewConfirmation': 'Current resolver charges A_refined after this content update is loaded',
                                     'existingConfirmationOrInProgress': 'Frozen saved cost/fatigue inputs and receipts retained; no retroactive rebalance',
                                     'reopenUnissuedConfirmation': 'Existing budget preserved; reconfirm resolves current activity inputs',
                                     'nextHalfMonth': 'Configured fatigue policy calculates new budget once',
                                     'migration': 'No Save24 schema migration added; existing legacy migrations remain byte-identical',
                                     'runningProcess': 'A process already holding an older loaded asset must reload/relaunch to see updated authoring'},
            'sourceContractEvidence': evidence, 'sourceInventory': inventory,
            'productionWrittenByVerifier': False, 'ownerSaveRead': False, 'publicPublished': False}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--root', type=Path, default=PRODUCTION)
    parser.add_argument('--output', type=Path, default=REVIEW / 'independent_applied_verification.json')
    args = parser.parse_args()
    report = run(args.root)
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(report, ensure_ascii=False, indent=2) + '\n', encoding='utf-8', newline='\n')
    print(json.dumps({'status': report['status'], 'assertions': report['assertions'], 'failureCount': len(report['failures']),
                      'failures': report['failures'], 'changedFiles': report['changedFiles'], 'output': str(args.output)}, ensure_ascii=False))
    raise SystemExit(0 if report['status'] == 'PASS' else 1)


if __name__ == '__main__':
    main()
