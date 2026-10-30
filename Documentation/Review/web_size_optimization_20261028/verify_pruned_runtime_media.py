"""Read-only source/clone inspection; writes only its Review JSON report."""
from collections import Counter, deque
from pathlib import Path
import hashlib
import json
import re
import yaml

SOURCE = Path('D:/unity/project/UDT3/UDT3')
CLONE = Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/Project')
REVIEW = Path('D:/unity/project/UDT3/Review/web_size_optimization_20261028')
receipt = json.loads((REVIEW / 'media-prune-report.json').read_text(encoding='utf-8-sig'))
report = {'scope': 'Independent read-only inspection of pruned clone during build; no Unity execution or project writes.',
          'prunerStatus': receipt['status'], 'checks': [], 'risks': [], 'notes': []}


def read(path):
    return path.read_text(encoding='utf-8-sig')


def check(name, ok, evidence):
    report['checks'].append({'name': name, 'passed': bool(ok), 'evidence': evidence})


def guid(path):
    return re.search(r'^guid: ([0-9a-f]{32})$', read(Path(str(path) + '.meta')), re.M).group(1)


def docs(path):
    text = read(path)
    text = re.sub(r'^%[^\n]*\n', '', text, flags=re.M)
    text = re.sub(r'^--- !u!\d+ &-?\d+.*$', '---', text, flags=re.M)
    return list(yaml.safe_load_all(text))


def fields_diff(a, b, path=''):
    if isinstance(a, dict) and isinstance(b, dict):
        for k in sorted(set(a) | set(b)):
            if k not in a or k not in b:
                yield path + '.' + str(k)
            else:
                yield from fields_diff(a[k], b[k], path + '.' + str(k))
    elif isinstance(a, list) and isinstance(b, list):
        if len(a) != len(b):
            yield path + '.length'
        else:
            for i, (x, y) in enumerate(zip(a, b)):
                yield from fields_diff(x, y, path + '[' + str(i) + ']')
    elif a != b:
        yield path


guid_to_path = {}
for meta in (CLONE / 'Assets').rglob('*.meta'):
    m = re.search(r'^guid: ([0-9a-f]{32})$', read(meta), re.M)
    if m:
        guid_to_path[m.group(1)] = meta.with_suffix('')

build_docs = docs(CLONE / 'ProjectSettings/EditorBuildSettings.asset')[0]
scenes = [s['path'] for s in build_docs['EditorBuildSettings']['m_Scenes'] if s['enabled']]
check('All fourteen scenes retained', len(scenes) == 14 and all((CLONE / p).exists() for p in scenes), scenes)
check('Receipt protection checks', all(receipt[k] for k in ['keepSummer', 'manuscriptsUnchanged',
      'stableCatalogReferencesUnchanged', 'allNpcPortraitsPreserved', 'activitySpringBackgroundsPreserved',
      'pastureBattlePreserved', 'buildScenesUnchanged']), {k: v for k, v in receipt.items() if isinstance(v, bool)})

def group(p):
    if '/Art/BG/' in p:
        return 'autumn_or_winter_life_background'
    if '/Art/Exploration/' in p or '/ExplorationPreview/' in p or '/Resources/Exploration/' in p:
        return 'disabled_exploration_visual_or_theme'
    if '/Audio/Bgm/Exploration_v01/' in p:
        return 'disabled_exploration_music'
    if p.endswith('NpcCatalog.json'):
        return 'authoring_review_catalog'
    if 'npc소망의 길-' in p:
        return 'autumn_or_winter_life_music'
    return 'unclassified'

removed = receipt['removedDependencies']
report['removedDependencyGroups'] = dict(Counter(group(p) for p in removed))
report['removedDependencyCount'] = len(removed)
report['remainingExplorationDependencies'] = receipt['remainingExplorationDependencies']
check('No unexpected removed dependency category', all(group(p) != 'unclassified' for p in removed),
      [p for p in removed if group(p) == 'unclassified'])

resources = {}
for path in (CLONE / 'Assets').rglob('*'):
    if path.is_file() and path.suffix != '.meta' and '/Resources/' in path.as_posix():
        key = path.as_posix().split('/Resources/', 1)[1]
        key = str(Path(key).with_suffix('')).replace('\\', '/')
        resources[key] = path

required = ['Prologue/ReturnDayContent', 'Prologue/ReturnDayPortraits', 'ActivityPresentationMedia',
            'ExplorationMusic', 'EncounterPresentationMedia', 'Combat/DemoFlow', 'Combat/DemoCombatAudio',
            'Combat/BattleGuide', 'CombatTests/SproutV05', 'CombatTests/PrototypeV05',
            'Combat/ExplorationSproutActions', 'CoreEvents/C01_SequentialV3', 'DialogueAdvanceAudio']
demo_flow = json.loads(read(resources['Combat/DemoFlow']))
required += [demo_flow['blueprintResource'], demo_flow['statRulesResource']]
check('All explicitly checked demo resource paths exist', all(k in resources for k in required), required)

policy = json.loads(read(resources['Demo/ExperiencePolicy']))
check('Exploration unavailable in demo', policy.get('demo') is True and policy.get('explorationAvailable') is False, policy)

palette = docs(resources['ExplorationMusic'])[0]['MonoBehaviour']
pasture = palette['pastureBattle']
pasture_path = guid_to_path.get(pasture.get('guid'))
check('Pasture music is non-null and resolves to retained track', pasture_path is not None and pasture_path.exists()
      and str(pasture_path.relative_to(CLONE)).replace('\\', '/') in receipt['remainingExplorationDependencies'],
      {'reference': pasture, 'asset': str(pasture_path)})
music_code = read(CLONE / 'Assets/_UDT3/Scripts/UI/DemoCombatFlow.cs')
check('Battle music lookup retains primary field, not just fallback',
      'palette!=null?palette.pastureBattle:demoAudio.battle' in music_code and pasture_path is not None,
      'DemoCombatFlow.cs:351 uses ExplorationMusic.pastureBattle whenever the palette exists; the retained field is non-null.')

encounter = docs(resources['EncounterPresentationMedia'])[0]['MonoBehaviour']
encounter_refs = {'battle': encounter['battle']}
encounter_refs.update({r['eventId']: r['image'] for r in encounter['coreEvents']})
check('Battle and C01 backgrounds resolve', 'EV_CORE_C01' in encounter_refs and all(
    r.get('guid') in guid_to_path and guid_to_path[r['guid']].exists() for r in encounter_refs.values()),
    {k: str(guid_to_path.get(v.get('guid'))) for k, v in encounter_refs.items()})

script_rel = 'Assets/_UDT3/Scripts/UI/'
protected_script_guids = {guid(SOURCE / (script_rel + s + '.cs')) for s in ['PrologueManuscript', 'DialogueSequenceManuscript']}
manuscripts = []
changed_manuscripts = []
for path in (SOURCE / 'Assets/_UDT3').rglob('*.asset'):
    text = read(path)
    if any(re.search(r'm_Script:.*guid: ' + g, text) for g in protected_script_guids):
        rel = path.relative_to(SOURCE)
        manuscripts.append(str(rel).replace('\\', '/'))
        if not (CLONE / rel).exists() or path.read_bytes() != (CLONE / rel).read_bytes():
            changed_manuscripts.append(str(rel))
check('All manuscripts are byte-identical independently of receipt', len(manuscripts) == receipt['manuscriptCount']
      and not changed_manuscripts, {'count': len(manuscripts), 'changed': changed_manuscripts})

catalog_changes = []
unexpected_changes = []
spring_summer_references = []
for name in ['NpcMediaCatalog', 'ActivityMediaCatalog', 'FlowMusicPalette']:
    sg = guid(SOURCE / (script_rel + name + '.cs'))
    for path in (SOURCE / 'Assets/_UDT3').rglob('*.asset'):
        if not re.search(r'm_Script:.*guid: ' + sg, read(path)):
            continue
        rel = path.relative_to(SOURCE)
        source_docs, clone_docs = docs(path), docs(CLONE / rel)
        # Loading/saving legacy catalogs materializes these authored C# defaults.
        # Normalize only fields that were absent, never an existing serialized value.
        if name == 'NpcMediaCatalog':
            for values in [source_docs[0]['MonoBehaviour']['entries'], clone_docs[0]['MonoBehaviour']['entries']]:
                for entry in values:
                    entry.setdefault('expressions', [])
                    entry.setdefault('characterName', None)
                    entry.setdefault('relationshipFaceCrop', {'serializedVersion': 2, 'x': .25, 'y': .035, 'width': .5, 'height': .25})
        changes = list(fields_diff(source_docs, clone_docs))
        invalid = [p for p in changes if not re.search(r'\.seasons\.(autumn|winter)\.', p)
                   and not (name == 'FlowMusicPalette' and re.search(r'\.MonoBehaviour\.(autumn|winter)\.', p))]
        catalog_changes.append({'asset': str(rel).replace('\\', '/'), 'changedLeafFields': len(changes)})
        unexpected_changes += [{'asset': str(rel), 'field': p} for p in invalid]
        owner = clone_docs[0]['MonoBehaviour']
        seasonal_owners = [owner] if name == 'FlowMusicPalette' else [e['seasons'] for e in owner['entries']]
        for index, seasonal in enumerate(seasonal_owners):
            for season in ['spring', 'summer']:
                reference = seasonal.get(season, {})
                target = guid_to_path.get(reference.get('guid'))
                spring_summer_references.append({'owner': str(rel).replace('\\', '/'), 'index': index,
                    'season': season, 'guid': reference.get('guid'), 'authoredNull': reference.get('fileID', 0) == 0,
                    'resolved': reference.get('fileID', 0) == 0 or (target is not None and target.exists())})
check('Catalogs preserve every field except intended autumn/winter references', not unexpected_changes,
      {'catalogs': catalog_changes, 'unexpectedChanges': unexpected_changes})
check('All non-null spring and summer catalog references resolve', all(r['resolved'] for r in spring_summer_references),
      {'count': len(spring_summer_references), 'nonNullCount': sum(not r['authoredNull'] for r in spring_summer_references),
       'authoredNullCount': sum(r['authoredNull'] for r in spring_summer_references),
       'unresolved': [r for r in spring_summer_references if not r['resolved']]})

prologue = docs(resources['Prologue/ReturnDayContent'])[0]['MonoBehaviour']
prologue_backgrounds = prologue.get('backgrounds', [])
check('Every prologue background resolves', len(prologue_backgrounds) > 0 and all(
    r.get('guid') in guid_to_path and guid_to_path[r['guid']].exists() for r in prologue_backgrounds),
    [str(guid_to_path.get(r.get('guid'))) for r in prologue_backgrounds])

source_resource_keys = []
missing_source_resources = []
for path in (SOURCE / 'Assets/_UDT3/Resources').rglob('*'):
    if not path.is_file() or path.suffix == '.meta':
        continue
    rel = path.relative_to(SOURCE / 'Assets/_UDT3/Resources').as_posix()
    if rel.startswith(('Exploration/', 'ManuscriptReview/')):
        continue
    key = str(Path(rel).with_suffix('')).replace('\\', '/')
    source_resource_keys.append(key)
    if key not in resources:
        missing_source_resources.append(key)
check('No other resource paths removed', not missing_source_resources,
      {'checkedResourcePaths': len(source_resource_keys), 'missing': missing_source_resources})

scripts = CLONE / 'Assets/_UDT3/Scripts'
missing_literal_resources = []
for path in scripts.rglob('*.cs'):
    if '/Editor/' in path.as_posix():
        continue
    for key in re.findall(r'Resources\.Load(?:<[^>]+>)?\(\s*"([^"]+)"\s*\)', read(path)):
        if key not in resources:
            missing_literal_resources.append({'source': str(path.relative_to(CLONE)), 'resource': key})
report['missingLiteralResourceLookups'] = missing_literal_resources
check('No new unexpected missing literal resource lookups', all(r['resource'] in
      ['Exploration/WhiteMannequin', 'ManuscriptReview/NpcCatalog'] for r in missing_literal_resources),
      missing_literal_resources)

review_guid = guid(SOURCE / 'Assets/_UDT3/Scripts/Debug/NpcManuscriptBrowser.cs')
preview_guid = guid(SOURCE / 'Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs')
scene_hits = []
for scene in scenes:
    text = read(CLONE / scene)
    if review_guid in text or preview_guid in text:
        scene_hits.append(scene)
check('Excluded review and exploration-preview components absent from build scenes', not scene_hits, scene_hits)

report['notes'] = [
    'Unity saves materialized missing legacy NPC fields as their current C# defaults: expressions=[], characterName=null, relationshipFaceCrop=(.25,.035,.5,.25). These are normalized only when absent in serialized input; no existing value is ignored.',
    'Five remaining Exploration-name dependencies are intentional: traveler artwork, pasture battle BGM, shared sprout actions, the retained music palette, and the required exploration UI host scene.',
    'Exploration/WhiteMannequin is unavailable after pruning. Its only runtime loader belongs to ExplorationTilemapPreview; demo entry points reject EXPLORE. Re-enabling exploration requires restoring excluded themes/shader/music.',
    'ManuscriptReview/NpcCatalog is unavailable after pruning. Its source-reader component is absent from all build scenes and is created by an Editor-only review menu.',
    'Spring and summer references are preserved. C01 begins in May second half; retreat/faint aftermath advances to June first half before ending.',
    'This checks serialized content, GUID resolution and resource paths. Browser rendering, audio playback and final build inclusion still need runtime validation.'
]
report['status'] = 'PASS' if all(c['passed'] for c in report['checks']) else 'FAIL'
report['failedChecks'] = [c['name'] for c in report['checks'] if not c['passed']]
output = REVIEW / 'runtime-media-readonly-verification.json'
output.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({'status': report['status'], 'checks': len(report['checks']),
                  'failedChecks': report['failedChecks'], 'removedGroups': report['removedDependencyGroups'],
                  'report': str(output)}, ensure_ascii=False))
