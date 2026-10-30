"""Create isolated Stage1 tests using the already exercised Stage0 audit harness."""
from pathlib import Path
import uuid
ROOT=Path(__file__).resolve().parents[1]
EDITOR=ROOT/'Assets/_UDT3/Scripts/Editor'
def write(p,t):
    p.write_text(t,encoding='utf-8')
    m=Path(str(p)+'.meta')
    if not m.exists():
        m.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
def replace(t,a,b):
    assert a in t,a
    return t.replace(a,b)

t=(EDITOR/'RoutineSituationAudit.cs').read_text(encoding='utf-8')
t=t.replace('RoutineSituationAudit','Stage1RoutineAudit').replace('ROUTINE SITUATION AUDIT','STAGE1 ROUTINE AUDIT')
t=t.replace('RoutineSituationTests/GaiusStage0','Stage1RoutineTests/GaiusStage1').replace('"ABCD"[index]','"BC"[index]')
t=replace(t,'Finish(first,0);','Finish(first,0);\n            Check(state.RelationStates.GetOrCreate(RoutineDialogueAudit.NpcId).SetStageForDebug(1),"Stage1 test setup failed.");')
t=replace(t,'scene<4','scene<2').replace('Scenes:4 | Branches:12','Scenes:2 | Branches:6')
needle='var d=Load(0);var state=NewFixture();string before=JsonUtility.ToJson(state);'
t=replace(t,needle,needle+'''
            foreach(int wrongStage in new[]{0,2,3})
            {
                state.RelationStates.GetOrCreate(d.NpcId).SetStageForDebug(wrongStage);
                string snapshot=JsonUtility.ToJson(state);
                Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,1,0,d.ActivityId,true,true,true,
                    new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText),out _,out _),"Wrong relationship stage accepted.");
                Check(snapshot==JsonUtility.ToJson(state),"Rejected stage changed state.");
            }
            state.RelationStates.GetOrCreate(d.NpcId).SetStageForDebug(1);
''')
t=replace(t,'var noFirst=RoutineDialogueAudit.NewFixture();','var noFirst=RoutineDialogueAudit.NewFixture();\n            noFirst.RelationStates.GetOrCreate(d.NpcId).SetStageForDebug(1);')
t=t.replace('Stage0','Stage1')
write(EDITOR/'Stage1RoutineAudit.cs',t)

t=(EDITOR/'RoutineSituationPlayTestMenu.cs').read_text(encoding='utf-8')
t=t.replace('RoutineSituationPlayTestMenu','Stage1RoutinePlayTestMenu').replace('RoutineSituationPlayTest.unity','Stage1RoutinePlayTest.unity')
t=t.replace('routine_situation_slot0.json','stage1_routine_slot0.json').replace('UDT3.RoutineSituationMenu.','UDT3.Stage1RoutineMenu.')
t=t.replace('가이오 Stage0 재방문 테스트 실행','가이오 Stage1 일반 대화 테스트 실행 (별도 관계 설정)')
t=replace(t,'if (!CanStart()) return;', '''if (!CanStart()) return;
            // Only a fresh, explicitly labelled test slot receives a synthetic fixture.
            // Existing saves are loaded by the normal host; never reset or promote them here.
            string path=System.IO.Path.Combine(UnityEngine.Application.persistentDataPath,
                UDT3.Runtime.RunStateFileStore.DebugFolderName,SaveFileName);
            if(!System.IO.File.Exists(path) && !System.IO.File.Exists(path+".bak") && !System.IO.File.Exists(path+".tmp"))
            {
                if(!UDT3.Runtime.RunStateFileStore.TrySave(Stage1RoutineAudit.NewFixture(),path,out _))
                    throw new System.InvalidOperationException("Stage1 test fixture save failed.");
            }''')
t=t.replace('13 NPC first-visit test scene is missing.','Stage1 routine test scene is missing.')
write(EDITOR/'Stage1RoutinePlayTestMenu.cs',t)

t=(ROOT/'Assets/_UDT3/Scenes/RoutineSituationPlayTest.unity').read_text(encoding='utf-8')
t=t.replace('RoutineSituationPlayTest','Stage1RoutinePlayTest').replace('routine_situation_slot0.json','stage1_routine_slot0.json')
t=replace(t,'  enableRoutineSituationTest: 1','  enableRoutineSituationTest: 1\n  enableStage1RoutineTest: 1')
write(ROOT/'Assets/_UDT3/Scenes/Stage1RoutinePlayTest.unity',t)

t=(EDITOR/'RoutineSituationPlayModeAudit.cs').read_text(encoding='utf-8')
t=t.replace('RoutineSituationPlayModeAudit','Stage1RoutinePlayModeAudit').replace('RoutineSituationPlayTestMenu','Stage1RoutinePlayTestMenu')
t=t.replace('RoutineSituationAudit','Stage1RoutineAudit').replace('UDT3.SituationPlayAudit.','UDT3.Stage1RoutinePlayAudit.')
t=t.replace('ROUTINE SITUATION PLAY AUDIT','STAGE1 ROUTINE PLAY AUDIT').replace('Fixture==3','Fixture==1')
t=t.replace('ui.SituationCandidates.Count==4','ui.SituationCandidates.Count==2')
t=t.replace('Fixture==2)FailedSave','Fixture==1)FailedSave')
# Stage1 Micro and natural Stage1 entry are not in this slice. The remaining visits
# must cleanly show unavailable instead of dropping to Stage0 or fabricating lines.
a=t.index('                if(ui.ResultActivitySlot==1)')
b=t.index('                Check(!ui.IsAwaitingRoutineSituation',a)
t=t[:a]+t[b:]
t=t.replace('Completed.Count==2||ui.LifeRunState.RoutineDialogue.Completed.Count==3','Completed.Count==2')
t=t.replace('ui.LifeRunState.RoutineDialogue.Completed.Count==3','ui.LifeRunState.RoutineDialogue.Completed.Count==2')
t=t.replace('Stage0','Stage1')
t=t.replace('Npc13Stage1LayoutAudit','Npc13Stage0LayoutAudit')
t=t.replace('Int("Calendars")==4','Int("Calendars")==2').replace('Int("Captures")==20','Int("Captures")==10')
t=t.replace('Situations:4','Situations:2').replace('Screenshots:20','Screenshots:10').replace('FinalCalendars:4 | SecondVisitMicro:4','FinalCalendars:2 | UnconnectedStage1Micro:UNAVAILABLE')
# Preserve central narration and portrait contract on every rendered authored line.
t=replace(t,'string text=ui.RoutineDialogue.CurrentText;', '''string text=ui.RoutineDialogue.CurrentText;
            var line=ui.RoutineDialogue.CurrentLine;
            Check(ui.IsVisitNpcSpeaking==(line.SpeakerKind=="Dialogue" && line.SpeakerId=="NPC_COACHMAN"),"Portrait shown for the wrong speaker.");''')
write(EDITOR/'Stage1RoutinePlayModeAudit.cs',t)

p=ROOT/'Tools/Run-GaiusFirstVisitAudit.ps1'
t=p.read_text(encoding='utf-8')
if "'stage1-foundation'" not in t:
    t=t.replace("'work-foundation','work-play'","'work-foundation','work-play','stage1-foundation','stage1-play'")
    t=t.replace('$methods = @{',"$methods = @{\n    'stage1-foundation' = 'UDT3.EditorTools.Stage1RoutineAudit.Execute'\n    'stage1-play' = 'UDT3.EditorTools.Stage1RoutinePlayModeAudit.Execute'")
    t=t.replace('$markers = @{',"$markers = @{\n    'stage1-foundation' = 'STAGE1 ROUTINE AUDIT PASS'\n    'stage1-play' = 'STAGE1 ROUTINE PLAY AUDIT PASS'")
    t=t.replace("'npc-auto-foundation','work-foundation'))","'npc-auto-foundation','work-foundation','stage1-foundation'))")
    t=t.replace("'absence-play','work-play'))","'absence-play','work-play','stage1-play'))")
    p.write_text(t,encoding='utf-8')
print('Stage1 isolated scene, menu and foundation/play audits prepared.')
