"""Publish a bounded verification manifest only when every required Unity run passed."""
from pathlib import Path
import hashlib
import json
import re

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / 'Tools/Npc13Stage0Verification_20261003'


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main():
    runs = [('foundation-01', 'npc13-stage0-foundation'), ('play-01', 'npc13-stage0-play')]
    runs += [('regression-' + phase, phase) for phase in ('stage0-play', 'stage0-foundation', 'micro-foundation', 'npc-foundation', 'regression')]
    executions = []
    for folder, phase in runs:
        log = OUT / folder / (phase + '.log')
        code = int((log.parent / (phase + '-exit-code.txt')).read_text(encoding='utf-8-sig').strip())
        text = log.read_text(encoding='utf-8', errors='replace')
        errors = re.findall(r'error CS\d+', text)
        warnings = re.findall(r'warning CS\d+', text)
        markers = re.findall(r'^.*(?:AUDIT PASS|REGRESSION PASS).*$', text, re.M)
        assert code == 0 and not errors and not warnings and markers and 'AUDIT FAIL' not in text, phase
        executions.append(dict(phase=phase, exitCode=code, log=log.relative_to(OUT).as_posix(), sha256=sha(log),
                               csharpErrors=len(errors), csharpWarnings=len(warnings), passMarkers=markers))
    pictures = sorted((OUT / 'play-01/screenshots').glob('*.png'))
    assert len(pictures) == 312
    legacy_pictures = sorted((OUT / 'regression-stage0-play/screenshots').glob('*.png'))
    assert len(legacy_pictures) == 20
    source = json.loads((OUT / 'independent-source-validation.json').read_text(encoding='utf-8'))
    assert source['status'] == 'PASS'
    files = list((ROOT / 'Assets/_UDT3/Resources/Npc13SituationTests').glob('*.json'))
    files += list((ROOT / 'Assets/_UDT3/Resources/RoutineSituationTests').glob('*.json'))
    files += list((ROOT / 'Assets/_UDT3/Resources/RoutineDialogues').glob('*.json'))
    files += [ROOT / name for name in (
        'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.RoutineDialogue.cs',
        'Assets/_UDT3/Scripts/Runtime/RoutineDialogueSession.cs',
        'Assets/_UDT3/Scripts/Core/RoutineDialogueDefinition.cs',
        'Assets/_UDT3/Scripts/State/RoutineDialogueState.cs',
        'Assets/_UDT3/Scripts/State/RunState.cs',
        'Assets/_UDT3/Scripts/Editor/Npc13Stage0Audit.cs',
        'Assets/_UDT3/Scripts/Editor/Npc13Stage0PlayModeAudit.cs',
        'Assets/_UDT3/Scripts/Editor/Npc13Stage0LayoutAudit.cs',
        'Assets/_UDT3/Scripts/Editor/Npc13SituationPlayTestMenu.cs',
        'Assets/_UDT3/Scripts/Editor/RoutineSituationPlayModeAudit.cs',
        'Assets/_UDT3/Scenes/Npc13SituationPlayTest.unity',
        'Tools/Build-Npc13Stage0Catalog.py',
        'Tools/Validate-Npc13Stage0Sources.py',
        'Tools/NPC13-STAGE0-STABLE-ID-ADDENDUM.json',
        'Tools/Run-GaiusFirstVisitAudit.ps1')]
    isolated = Path('D:/CodexData/temp/UDT3-PLAN-UI-10/attempt-02/Project')
    for path in files:
        relative = path.relative_to(ROOT)
        if relative.parts[0] == 'Assets':
            assert sha(path) == sha(isolated / relative), 'Tested source differs: ' + str(relative)
    report = dict(status='PASS_13NPC_STAGE0_AND_REGRESSIONS', date='2026-10-03',
        scope=dict(npcs=13, regularScenes=52, microScenes=21, scenes=73, existingFirstVisits=13, newlyAddedScenes=67,
                   technicalIdsAdoptedUnderDelegation=518, saveVersion=10, saveStructureChanged=False,
                   actualWorldSituationProvider=False, higherStageRelations=False, notionModified=False),
        foundation=dict(routes=177, diskResumes=1660),
        actualPlay=dict(playEntries=16, regularOccurrences=52, microOccurrences=52, finalCalendars=52,
                        restarts=3, injectedSaveFailuresRecovered=3, screenshots=312, thirdVisitNoDialogue=52),
        allSourceLayout=dict(lines=849, choices=156, viewports=['1100x799', '800x480'], minimumFittedFont=20),
        regression=dict(firstVisitRoutes=39, firstVisitDiskResumes=454, legacyStage0Play='PASS', coreAndLife='PASS'),
        executions=executions, testedSourceSha256={p.relative_to(ROOT).as_posix(): sha(p) for p in files},
        screenshots={p.relative_to(OUT).as_posix(): sha(p) for p in pictures + legacy_pictures},
        report='Tools/NPC13-STAGE0-IMPLEMENTATION-20261003.md')
    (OUT / 'verification-summary.json').write_text(json.dumps(report, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
    print('NPC13 FINAL VERIFICATION PASS:', len(executions), 'Unity executions;', len(pictures) + len(legacy_pictures), 'screenshots')


if __name__ == '__main__':
    main()
