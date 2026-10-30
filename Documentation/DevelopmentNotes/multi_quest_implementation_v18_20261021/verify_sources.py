from pathlib import Path
import hashlib
import json

folder = Path(__file__).resolve().parent
source = Path('D:/unity/project/UDT3/UDT3')
baseline = json.loads((folder / 'source_before.json').read_text(encoding='utf-8-sig'))
allowed = { 'Assets/_UDT3/Scripts/' + path for path in [
    'Core/TrustQuestDialogueDefinition.cs',
    'Debug/HalfMonthPlanPlayTest.cs', 'Debug/HalfMonthPlanPlayTest.TrustQuests.cs',
    'Debug/HalfMonthPlanPlayTest.Home.cs',
    'State/RunState.cs', 'State/TrustQuestState.cs', 'State/ExplorationProgressState.cs',
    'Runtime/TrustQuestService.cs', 'Runtime/TrustQuestSaveEnvelope.cs',
    'Runtime/ActivityAccessEvaluator.cs', 'Runtime/RunStateJsonSerializer.cs',
    'Runtime/ExplorationSlotSession.cs', 'Runtime/ExplorationSaveEnvelope.cs'] }
modified, missing = [], []
for relative, info in baseline['files'].items():
    path = source / relative
    if not path.is_file(): missing.append(relative)
    elif hashlib.sha256(path.read_bytes()).hexdigest() != info['sha256']: modified.append(relative)
unexpected = sorted(set(modified) - allowed)
result = {'status': 'PASS' if not missing and not unexpected else 'FAIL',
          'referenceFiles': len(baseline['files']), 'modified': modified,
          'unchanged': len(baseline['files']) - len(modified) - len(missing),
          'missing': missing, 'unexpected': unexpected, 'allowedExisting': sorted(allowed),
          'previousDataResourcesScenesSettingsUnchanged': not any(
              not path.startswith('Assets/_UDT3/Scripts/') for path in modified),
          'growthProfileAndXpDefinitionsUnchanged': not any(
              'Progression' in path or '/Growth/' in path for path in modified),
          'userSaveAccess': False, 'productionEditorControlled': False}
(folder / 'source_preservation.json').write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({k: v for k, v in result.items() if k not in ['modified', 'allowedExisting']}, ensure_ascii=True))
if result['status'] != 'PASS': raise SystemExit(1)
