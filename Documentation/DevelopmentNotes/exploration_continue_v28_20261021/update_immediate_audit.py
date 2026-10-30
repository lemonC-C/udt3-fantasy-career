from pathlib import Path
c=Path('D:/Temp/UDT3TrustQuestAudit_20261020');p=Path('D:/unity/project/UDT3/UDT3')
for name in ('Debug/HalfMonthPlanPlayTest.ExplorationCombatPresentation.cs','Debug/HalfMonthPlanPlayTest.TrustQuests.cs'):
 (c/'Assets/_UDT3/Scripts'/name).write_bytes((p/'Assets/_UDT3/Scripts'/name).read_bytes())
q=c/'Assets/_UDT3/Scripts/Editor/ExplorationContinueV28Audit.cs'
s=q.read_text(encoding='utf-8').replace('Dialogue(r);if(reload)r=Copy(r);','if(reload)r=Copy(r);Dialogue(r);if(reload)r=Copy(r);')
s=s.replace('Retreat();for(int slot=0;', 'Retreat();using(var h=Fresh(0)){Encounter(h.run,true);Check(h.ui.ChooseExplorationEncounter(true),"Owner immediate rescue");Check(h.run.ExplorationProgress.Phase==ExplorationPhase.RecoveryNotice,"No extra results click");Copy(h.run);}for(int slot=0;')
q.write_text(s,encoding='utf-8');Path(__file__).with_name('ExplorationContinueV28Audit.cs.txt').write_text(s,encoding='utf-8')
