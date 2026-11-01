"""Seal the current private prepolish baseline only after all required evidence passes.

Does not touch Owner storage, Git refs, Notion, source scenes, or public deployments.
The package target is fresh; there is no delete/overwrite operation on an existing build.
"""
from pathlib import Path
from datetime import datetime, timezone
import argparse
import hashlib
import json
import shutil

PRODUCTION = Path('D:/unity/project/UDT3/UDT3')
CLONE = Path('D:/Temp/UDT3TrustQuestAudit_20261020')
REVIEW = PRODUCTION.parent / 'Review/prepolish_completion_20261101'
HERE = Path(__file__).resolve().parent


def require(value, message):
    if not value:
        raise RuntimeError(message)


def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def write(path, value):
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--ui', required=True, type=Path)
    parser.add_argument('--build', required=True, type=Path)
    parser.add_argument('--smoke', required=True, type=Path)
    parser.add_argument('--destination', required=True, type=Path)
    args = parser.parse_args()
    ui_folder, build_folder, smoke_folder, destination = [p.resolve() for p in (args.ui, args.build, args.smoke, args.destination)]
    require(ui_folder.is_relative_to(REVIEW.resolve()), 'UI evidence must be under this task Review root')
    require(build_folder.is_relative_to(Path('D:/Temp').resolve()) and smoke_folder.is_relative_to(Path('D:/Temp').resolve()), 'Owned temporary build/smoke required')
    require(destination.is_relative_to((PRODUCTION.parent / 'Builds').resolve()) and not destination.exists(), 'Fresh explicitly located private build target required')
    paths = {
        'exploration': 'exploration-policy-api-audit.json', 'legacy': 'compile-legacy-audit.json',
        'core': 'core-growth/grant-paths.json', 'ending': 'ending-domain-audit.json',
        'memory': 'memory-supply-api-audit.json', 'world': 'world-events/domain-audit.json',
        'callback': 'callback-domain-audit.json', 'five_year': 'five-year-models.json',
        'independent': 'five-year-independent-verification.json', 'onboarding': 'onboarding-prepolish-play-audit.json',
        'title_menus': 'title-menus-ui-audit.json',
        'title_menus_visual': 'title-menus-visual-review.json',
        'font_sources': 'font-source-preservation.json',
        'native_memory': 'memory-native-ui-20261101-164358/memory-ui-audit.json',
        'native_full': str((ui_folder / 'ui-audit.json').relative_to(REVIEW)),
    }
    reports = {key: read(REVIEW / path) for key, path in paths.items()}
    for key, report in reports.items():
        require(report.get('status') == 'PASS', key + ' is not PASS')
    require(reports['title_menus'].get('allOwnedPreviewAndThumbnailArtworkVerified') and reports['title_menus'].get('threeWorldArtworkFallbacksVerified') and reports['title_menus'].get('saveBytesUnchanged') and reports['title_menus'].get('auditedPreferencesRestored'), 'Title gallery artwork, read-only save and preference restoration proof required')
    font_sources = reports['font_sources']
    require(font_sources.get('sourceFilesChecked') == 3203 and font_sources.get('restoredFontAssets') == 17 and font_sources.get('postEditorExitGuardPassed') and font_sources.get('productionUnchanged') and font_sources.get('cloneRestoredExactly') and font_sources.get('nativeSemanticEquivalenceVerified') and font_sources.get('temporaryCanonicalSerializationConverged') and not font_sources.get('sourceMutationExceptionWaived'), 'Proven font normalization and exact source restoration required')
    require(digest(REVIEW / 'font-serialization-semantics.json') == font_sources['semanticsEvidenceSha256'], 'Native font semantic proof changed')
    require(len(reports['five_year']['scenarios']) == 9, 'Nine complete controlled runs required')
    visual = read(ui_folder / 'visual-review.json')
    require(visual.get('status') in {'PASS','PASS_STATIC_RENDER_REVIEW_WITH_POLISH_NOTES'} and visual.get('reviewedPngCount') == 21 and visual.get('allPngNamesCoveredExactlyOnce') is True and not visual.get('blockingVisualFindings'), 'Native full UI visual review is not PASS for all21 images')
    ui = reports['native_full']
    require(ui['cases'] >= 16 and ui['screenshots'] >= 21 and ui.get('finalResultVisualPass') and ui.get('finalBirthdayHandoffPassed') and ui.get('finalBirthdayC19NativeTextVisible') and ui.get('endingEvidenceEvents') == 18 and ui.get('endingEvidenceChoices') == 72, 'Final result, exact responsibility text and birthday native proof required')
    require(reports['native_memory'].get('visualPass'), 'Memory visual proof required')
    build = read(build_folder / 'prepolish-windows-build.json')
    smoke = read(smoke_folder / 'prepolish-windows-player-smoke.json')
    require(build['status'].startswith('BUILD_PASS') and build['result'] == 'Succeeded' and build['errors'] == 0 and build['sourceScenesUnchanged'] and build['projectSettingsUnchanged'] and build['settingsRestoredExact'] and build['settingsMutationAllowed'], 'Windows build/source preservation failed')
    require(smoke['status'] == 'PASS' and smoke.get('apiPass') and smoke.get('visualPass') and smoke['errors'] == 0 and smoke['nativeSlotUnchanged'] and smoke['isolatedSaveLoaded'] and smoke.get('prologueReaderReady') and len(smoke.get('screenshots', [])) >= 5 and not smoke['ownerSaveAccess'], 'Windows player API/visual/store/new-menus smoke failed')
    smoke_visual = read(smoke_folder / 'visual-review.json')
    require(smoke_visual.get('status') == 'PASS', 'Windows native offscreen images must be visually reviewed')
    build_inputs = read(REVIEW / 'build-input-source-fingerprints.json')
    require(build_inputs.get('status') == 'PASS' and datetime.fromisoformat(build_inputs['capturedUtc']) <= datetime.fromisoformat(build['startedUtc'].replace('Z','+00:00')), 'Literal source fingerprint must predate the actual final build')
    captured_sources = {p['path']:p['sha256'] for p in build_inputs['sourceFingerprints']}

    # Compare the same literal source scopes copied by prepare_batch.py, not caches or Owner files.
    mirrored = []
    scopes = [('Assets/_UDT3/Scripts', {'.cs','.meta'}), ('Assets/_UDT3/Resources', {'.json','.asset','.meta'}),
              ('Assets/_UDT3/Data/System', {'.asset','.meta'}), ('Assets/_UDT3/Data/CoreEvents', {'.asset','.meta'}),
              ('Assets/_UDT3/UI', {'.asset','.meta'}), ('Assets/_UDT3/Scenes', {'.unity','.meta'})]
    for folder, suffixes in scopes:
        for source in sorted((PRODUCTION / folder).rglob('*')):
            if not source.is_file() or source.suffix not in suffixes:
                continue
            relative = source.relative_to(PRODUCTION)
            require((CLONE / relative).is_file() and digest(source) == digest(CLONE / relative), 'Build clone differs from current source: ' + str(relative))
            require(captured_sources.get(relative.as_posix()) == digest(source), 'Source changed since pre-build capture: ' + str(relative))
            mirrored.append({'path': relative.as_posix(), 'sha256': digest(source)})
    require(len(mirrored) == len(captured_sources), 'Source file set changed since pre-build capture')
    # Include only player runtime files, keeping Unity's explicitly non-shipping debug folder separate.
    names = ['UDT3_FullAlpha.exe', 'UDT3_FullAlpha_Data', 'UnityPlayer.dll', 'UnityCrashHandler64.exe',
             'MonoBleedingEdge', 'D3D12', 'dstorage.dll', 'dstoragecore.dll']
    require(all((build_folder / name).exists() for name in names), 'Player package is incomplete')
    destination.mkdir(parents=True)
    for name in names:
        source, target = build_folder / name, destination / name
        if source.is_dir():
            shutil.copytree(source, target)
        else:
            shutil.copy2(source, target)
    packaged = []
    for target in sorted(destination.rglob('*')):
        if target.is_file():
            relative = target.relative_to(destination)
            require(digest(target) == digest(build_folder / relative), 'Copied player bytes differ: ' + str(relative))
            packaged.append({'path': relative.as_posix(), 'bytes': target.stat().st_size, 'sha256': digest(target)})
    package = {'status':'PASS', 'sourceMirroredExactly':True, 'productionSourcesUnchanged':True, 'cloneMatchesPreBuildSourcesAtSeal':True, 'temporaryFontSerializationsRestored':17, 'fontSourcePreservationEvidence':'font-source-preservation.json', 'preBuildFingerprintEvidence':'build-input-source-fingerprints.json', 'sourceFiles':len(mirrored), 'sourceFingerprints':mirrored,
               'packageFiles':len(packaged), 'packageBytes':sum(p['bytes'] for p in packaged), 'packageFingerprints':packaged,
               'packagePath':str(destination), 'executable':str(destination / 'UDT3_FullAlpha.exe'),
               'buildEvidence':str(build_folder / 'prepolish-windows-build.json'), 'smokeEvidence':str(smoke_folder / 'prepolish-windows-player-smoke.json'),
               'publicDeployment':False, 'ownerSaveAccess':False}
    write(REVIEW / 'source-package-verification.json', package)
    write(REVIEW / 'windows-build-audit.json', build)
    write(REVIEW / 'windows-smoke-audit.json', smoke)
    verification = {key:{'status':'PASS', 'checks':value.get('checks'), 'evidence':paths[key]} for key,value in reports.items()}
    verification['windows_build'] = {'status':'PASS', 'errors':build['errors'], 'warnings':build['warnings'], 'evidence':'windows-build-audit.json'}
    verification['windows_player'] = {'status':'PASS', 'nativeOffscreenScreens':len(smoke['screenshots']), 'prologueVisualVerified':False, 'evidence':'windows-smoke-audit.json'}
    final = {'status':'CURRENT_CANON_FUNCTIONAL_PREPOLISH_COMPLETE', 'completedUtc':datetime.now(timezone.utc).isoformat(),
             'ownerPlayGate':'SKIPPED_BY_OWNER_20261101', 'saveVersion':26, 'controlledRuns':9, 'paidActivities':4320,
             'scope':'Current canon functional baseline. Controlled domain cases, actual native UI and compiled Windows API/offscreen rendering are separately scoped. No human acceptance, physical OS input/IME or natural balance acceptance claim.',
             'verification':verification, 'sourceRoot':str(PRODUCTION), 'executable':package['executable'],
             'callbackSourceBank':{'preserved':96,'currentlyAttestedRuntimeRoutes':8,'unresolvedContextCandidateScenes':88},
             'holds':['seasonal event design','activity cinemagraph production rollout'],
             'remainingReleaseWork':['device/resolution/accessibility QA','scene pacing and presentation polish','dedicated event/combat art','natural long-play balancing','store and release packaging'],
             'publicDemoDeployed':False, 'notionExecutionPage':'https://app.notion.com/p/40b5072731a7811f9e80c148fcf8473e',
             'gitBackupBranch':'feature/prepolish-completion-20261101', 'gitBackupEvidence':'git-backup-receipt.json (created after the source commit)'}
    write(REVIEW / 'completion-report.json', final)
    state = read(HERE / 'execution_state.json')
    state['status'] = 'CURRENT_CANON_FUNCTIONAL_PREPOLISH_COMPLETE'
    state['completedUtc'] = final['completedUtc']
    state['completionReport'] = str(REVIEW / 'completion-report.json')
    for stage in state['stages']:
        stage['status'] = 'APPLIED_INTERNAL_VERIFICATION_PASS'
    write(HERE / 'execution_state.json', state)
    write(destination / 'PRIVATE_BUILD_RECEIPT.json', {'status':'PASS','scope':final['scope'], 'sourcePackageEvidence':str(REVIEW / 'source-package-verification.json'), 'ownerPlayGate':final['ownerPlayGate'], 'publicDeployment':False})
    print(json.dumps({'status':final['status'], 'sourceFiles':len(mirrored),'packageFiles':len(packaged),'packageBytes':package['packageBytes'],'executable':package['executable']},ensure_ascii=False))


if __name__ == '__main__':
    main()
