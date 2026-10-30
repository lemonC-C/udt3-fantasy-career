"""Read only project sources/settings and N:v20 evidence. Never open save directories."""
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
        'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs': '9f7f696d482b4b5aae0cdd5052b3c25a8b8db08ed6b1f0bd2d36fb6362fa38e4',
        'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.Combat.cs': '8564f475bc5352f471b978ff18051a4a55d8839091b32f31f039d1f8f0128ebc',
        'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.TrustQuests.cs': '38c11cc5f72f659e12dde8e27c8a17dfb4825b218b2a6629fac212a27fc34795',
        'Assets/_UDT3/Scripts/UI/DemoCombatFlow.cs': '4d0bb4ab77dca6f650b3593ec69a1dbf25293f32cfe314934557a1620b30aea0',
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
        settings.append({'path': rel, 'expectedCloneHash': row['cloneHash'],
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
