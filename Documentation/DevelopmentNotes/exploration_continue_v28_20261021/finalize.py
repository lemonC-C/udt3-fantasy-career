from pathlib import Path
import hashlib,json
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020').resolve()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
report=json.loads((R/'runner_result.json').read_text(encoding='utf-8-sig'));assert report['status']=='PASS'
settings=C/'ProjectSettings/ProjectSettings.asset';settings.write_bytes((R/'baseline/CloneProjectSettings.asset').read_bytes())
for ext in ('','.meta'):
 tool=(C/('Assets/_UDT3/Scripts/Editor/ExplorationContinueV28Audit.cs'+ext)).resolve();assert tool.is_relative_to(C)
 if tool.exists():tool.unlink()
before=json.loads((R/'production_manifest.json').read_text(encoding='utf-8'))
changed=[rel.replace('\\','/') for rel,digest in before.items() if sha(P/rel)!=digest]
assert set(changed)=={'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ExplorationCombatPresentation.cs','Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.TrustQuests.cs'},changed
prodChanged=[]
for name in ('Runtime/ExplorationSlotSession.cs','Debug/HalfMonthPlanPlayTest.ExplorationCombatPresentation.cs','Debug/HalfMonthPlanPlayTest.TrustQuests.cs'):
 assert (R/'baseline'/name).read_bytes()!=(P/'Assets/_UDT3/Scripts'/name).read_bytes();prodChanged.append(name)
settingsDiff=[str(p.relative_to(C)) for p in (C/'ProjectSettings').glob('*') if p.is_file() and (P/p.relative_to(C)).exists() and sha(p)!=sha(P/p.relative_to(C))]
assert not settingsDiff,settingsDiff
(R/'final_verification.json').write_text(json.dumps(dict(status='PASS_WITH_DECLARED_UI_LIMIT',unityAssertions=report['assertions'],unityExitCode=0,productionChanged=prodChanged,otherProductionFilesUnchanged=True,cloneSettingsMatchProduction=True,userSaveAccess=False,renderedPlaythrough=False,saveVersion=23),ensure_ascii=False,indent=2),encoding='utf-8')
print('PASS: original production changes limited; clone settings restored; audit tool removed')
