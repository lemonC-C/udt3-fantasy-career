"""Sync disposable build clones only after the runtime result footer changes are frozen.

This file is a preparation entry, not part of the owner Unity project. It never
starts Unity, edits the owner source, publishes a site, or replaces prior builds.
"""
from pathlib import Path
import hashlib
import json
import re
import shutil
import subprocess
import uuid

review = Path(__file__).resolve().parent
source = Path('D:/unity/project/UDT3/UDT3')
site = Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
windows = Path('D:/Temp/UDT3TrustQuestAudit_20261020')
web = Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/Project')
version = '0.1.3-demo.rc5.v122'
web_output = web.parent / 'WebBuildV122ResultFooter_20261027'
windows_output = Path('D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v122_ResultFooter')
retained = site / 'retained-host/v122-before-result-footer'
web_helper = site / 'tools/unity-adapters/Scripts/Editor/SitesWebDemoBuildResultFooter.cs'
audit_path = source / 'Assets/_UDT3/Scripts/Editor/ActivityDayPresentationAudit.cs'


def sha(path):
    with path.open('rb') as stream:
        return hashlib.file_digest(stream, 'sha256').hexdigest()


def main():
    for clone in (windows, web):
        assert clone.resolve() != source.resolve(), 'Owner source is not a clone'
        assert (clone / 'ProjectSettings/ProjectVersion.txt').is_file(), clone
    for fresh in (retained, web_output, windows_output):
        assert not fresh.exists(), ('Do not overwrite previous release files', str(fresh))
    for name in ('source_manifest.json', 'clone_sync.json'):
        assert not (review / name).exists(), ('Do not overwrite prior preparation evidence', name)
    audit = audit_path.read_text(encoding='utf-8-sig')
    assert 'class ActivityDayPresentationAudit' in audit, 'Existing pure activity presentation audit required'
    day_source = (source / 'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ActivityDays.cs').read_text(encoding='utf-8-sig')
    main_source = (source / 'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs').read_text(encoding='utf-8-sig')
    assert 'if (!CanContinueActivityDay(complete)) return;' in day_source
    assert 'settlement.Receipts.Count > 0 &&' in main_source and '!CanContinueActivityDay(!IsGrowthAnimationPlaying)) return;' in main_source
    helper = web_helper.read_text(encoding='utf-8-sig')
    assert version in helper and 'sites-web-result-footer-build-report.json' in helper
    assert review.as_posix() in helper
    assert (review / 'WindowsResultFooterBuild.cs').is_file()

    # Capture the checked-in preceding host before changing any disposable clone.
    host_names = ['index.html', 'host.css', 'host.js', 'name-input.js',
                  'telemetry-client.js', 'game-sw.js', 'build-manifest.json',
                  'packaging-report.json']
    host_names.extend(path.relative_to(site / 'web-host').as_posix()
                      for path in (site / 'web-host/unity').rglob('*.loader.js'))
    host = {}
    for name in dict.fromkeys(host_names):
        host[name] = subprocess.check_output(['git', 'show', 'HEAD:web-host/' + name], cwd=site)

    manifest = []
    copies = {str(windows): [], str(web): []}
    for directory in ('Assets', 'Packages', 'ProjectSettings'):
        for path in sorted((source / directory).rglob('*')):
            if not path.is_file():
                continue
            relative = path.relative_to(source).as_posix()
            digest = sha(path)
            manifest.append(dict(path=relative, sha256=digest, bytes=path.stat().st_size))
            for clone in (windows, web):
                if directory == 'ProjectSettings' and relative != 'ProjectSettings/EditorBuildSettings.asset':
                    continue
                target = clone / relative
                if not target.exists() or sha(target) != digest:
                    target.parent.mkdir(parents=True, exist_ok=True)
                    shutil.copy2(path, target)
                    assert sha(target) == digest, ('Source changed during preparation', relative)
                    copies[str(clone)].append(relative)

    settings = windows / 'ProjectSettings/ProjectSettings.asset'
    text = settings.read_text(encoding='utf-8-sig')
    text, companies = re.subn(r'(?m)^  companyName:.*$', '  companyName: UDT3_AutomatedAudit', text)
    text, products = re.subn(r'(?m)^  productName:.*$', '  productName: C02ResponsibilityConfirm', text)
    assert companies == products == 1
    settings.write_text(text, encoding='utf-8')

    (web / 'Assets/_UDT3/Scripts/Editor/SitesWebDemoBuild.cs').write_text(helper, encoding='utf-8')
    target = windows / 'Assets/_UDT3/Scripts/Editor/WindowsResultFooterBuild.cs'
    shutil.copy2(review / target.name, target)
    meta = Path(str(target) + '.meta')
    if not meta.exists():
        meta.write_text('fileFormatVersion: 2\nguid: ' +
                        uuid.uuid5(uuid.NAMESPACE_URL, 'udt3-result-footer-' + target.name).hex + '\n',
                        encoding='utf-8')
    for name, data in host.items():
        target = retained / name
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_bytes(data)
    (review / 'source_manifest.json').write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding='utf-8')
    (review / 'clone_sync.json').write_text(json.dumps(copies, ensure_ascii=False, indent=2), encoding='utf-8')
    print(json.dumps(dict(sourceFiles=len(manifest), copied={key: len(value) for key, value in copies.items()},
                          patch=version, auditIdentity=True, webOutput=str(web_output),
                          windowsOutput=str(windows_output))))


if __name__ == '__main__':
    main()
