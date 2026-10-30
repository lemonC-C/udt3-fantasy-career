from pathlib import Path
import hashlib, json, subprocess

review = Path(__file__).resolve().parent
site = Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
production = Path('D:/unity/project/UDT3/UDT3')
clone = Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/Project')
review.mkdir(parents=True, exist_ok=True)

def sha(path):
    with path.open('rb') as stream:
        return hashlib.file_digest(stream, 'sha256').hexdigest()

baseline = []
for directory in ('Assets', 'Packages', 'ProjectSettings'):
    for source in sorted((production / directory).rglob('*')):
        if source.is_file():
            baseline.append(dict(path=source.relative_to(production).as_posix(), sha256=sha(source)))
(review / 'production_before.json').write_text(json.dumps(baseline, ensure_ascii=False, indent=2), encoding='utf-8')
previous = json.loads(Path('D:/unity/project/UDT3/Review/sites_v121_20261027/production_source_manifest.json').read_text(encoding='utf-8'))
old = {r['path']: r['sha256'] for r in previous}
changed = [r['path'] for r in baseline if old.get(r['path']) != r['sha256']]
assert not changed, ('Production changed since the approved v121 browser baseline; review before building', changed)

# Archive exact published v7 host source, rather than in-progress host edits.
manifest = json.loads(subprocess.check_output(['git', 'show', 'HEAD:web-host/build-manifest.json'], cwd=site))
files = ['index.html', 'host.css', 'host.js', 'telemetry-client.js', 'game-sw.js', 'build-manifest.json', 'packaging-report.json', manifest['loaderUrl']]
for name in files:
    target = site / 'retained-host/v121-before-ime' / name
    assert not target.exists(), ('Do not overwrite retained evidence', str(target))
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_bytes(subprocess.check_output(['git', 'show', 'HEAD:web-host/' + name], cwd=site))

original = site / 'tools/unity-adapters/Scripts/Editor/SitesWebDemoBuildV121.cs'
helper = original.read_text(encoding='utf-8-sig')
assert helper.count('D:/unity/project/UDT3/Review/sites_v121_20261027') == 1
helper = helper.replace('D:/unity/project/UDT3/Review/sites_v121_20261027', review.as_posix())
helper = helper.replace('sites-web-v121-build-report.json', 'sites-web-korean-input-build-report.json')
helper = helper.replace('Latest v121 Web build with isolated browser audio, persistence and telemetry adapters;', 'v121 Korean browser name input fix with isolated audio, persistence and telemetry adapters;')
(site / 'tools/unity-adapters/Scripts/Editor/SitesWebDemoBuildKoreanInput.cs').write_text(helper, encoding='utf-8')
(clone / 'Assets/_UDT3/Scripts/Editor/SitesWebDemoBuild.cs').write_text(helper, encoding='utf-8')
print(json.dumps(dict(productionFiles=len(baseline), productionChangedSinceV121=changed, retainedVersion=manifest['version'], buildHelperReady=True)))
