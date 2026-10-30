"""Read scoped project sources/settings only. Never open user save directories."""
from pathlib import Path
import datetime
import hashlib
import json

OUT = Path(__file__).resolve().parent
PROD = Path(r'D:\unity\project\UDT3\UDT3')
CLONE = Path(r'D:\Temp\UDT3TrustQuestAudit_20261020')

def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def main():
    target = OUT / 'validation/root_final_source_settings_preservation.json'
    if target.exists():
        raise RuntimeError('Refuse to overwrite a preservation receipt')
    base = json.loads((OUT / 'baseline/preservation_manifest.json').read_text(encoding='utf-8-sig'))
    expected = {
        'Assets/_UDT3/Scripts/Runtime/ExplorationSlotSession.cs': '8b55a136e78f6e8388860626740bad4022f31660cfe8df134072b485a47e8aff',
        'Assets/_UDT3/Scripts/State/ExplorationProgressState.cs': 'ece60f00b64164ab9055dfeeabadc670e8f63866a595093aa88ea8d4d33dfcd7',
        'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.MultiQuests.cs': 'a3b2fb4ab841ba1fbd0d5c47cf01f52908ca82bfa81f4671e1d49641cd49dc42',
        'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.TrustQuests.cs': '2f29c494b8df22652869c4d38bf782b5e2e065c5873bd1e8b385334441b5b92a',
    }
    same, changed, missing, bad_sync = [], [], [], []
    baseline_paths = set()
    for row in base['sourceFiles']:
        rel = row['path'].replace('\\', '/')
        baseline_paths.add(rel)
        path = PROD / rel
        if not path.is_file():
            missing.append(rel)
            continue
        after = digest(path)
        if after == row['sha256']:
            same.append(rel)
        else:
            changed.append({'path': rel, 'before': row['sha256'], 'after': after,
                            'expected': expected.get(rel) == after})
        if rel in expected:
            clone = CLONE / rel
            if not clone.is_file() or digest(clone) != expected[rel]:
                bad_sync.append(rel)
    current_paths = {p.relative_to(PROD).as_posix()
                     for name in ('Assets', 'Packages', 'ProjectSettings')
                     for p in (PROD / name).rglob('*') if p.is_file()}
    extra = sorted(current_paths - baseline_paths)
    settings = []
    for row in base['settings']:
        rel = row['path']
        settings.append({'path': rel, 'expectedCloneHash': row['cloneSha'],
                         'cloneHash': digest(CLONE / rel),
                         'sourceHash': digest(PROD / rel)})
    settings_ok = all(x['cloneHash'] == x['expectedCloneHash'] and
                      x['sourceHash'] == x['expectedCloneHash'] for x in settings)
    correct_changes = {x['path'] for x in changed} == set(expected) and all(x['expected'] for x in changed)
    result = {
        'utc': datetime.datetime.now(datetime.timezone.utc).isoformat(),
        'state': 'PRESERVED_EXPECTED_FOUR_SOURCES' if
            correct_changes and not missing and not extra and not bad_sync and settings_ok else 'REQUIRES_REVIEW',
        'baselineCount': len(base['sourceFiles']), 'sameCount': len(same),
        'changed': changed, 'missing': missing, 'extra': extra,
        'cloneSourceSyncMismatches': bad_sync, 'settings': settings,
        'settingsByteEqualToBaseline': settings_ok,
        'sourceManifest': str(OUT / 'baseline/preservation_manifest.json'),
        'userSavePathsOpened': False, 'editorOperations': False,
        'limits': 'Hashes verify scoped project files/settings only, not user save bytes or rendered behavior.'
    }
    target.write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
    print(json.dumps({k: result[k] for k in ('state', 'baselineCount', 'sameCount', 'changed', 'missing', 'extra', 'cloneSourceSyncMismatches', 'settingsByteEqualToBaseline')}, ensure_ascii=False))

if __name__ == '__main__':
    main()
