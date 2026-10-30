"""Create the one-shot entry regression cases and separate Unity play fixture."""
from pathlib import Path
import uuid
ROOT=Path(__file__).resolve().parents[1];ED=ROOT/'Assets/_UDT3/Scripts/Editor'
def write(p,t):
    p.write_text(t,encoding='utf-8');m=Path(str(p)+'.meta')
    if not m.exists():m.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
def replace(t,a,b):
    assert a in t,a
    return t.replace(a,b)
t=(ED/'Stage1RoutineAudit.cs').read_text(encoding='utf-8')
t=t.replace('Stage1RoutineAudit','Stage1EntryAudit').replace('STAGE1 ROUTINE AUDIT','STAGE1 ENTRY AUDIT')
t=replace(t,'"Stage1RoutineTests/GaiusStage1" + "BC"[index]','"Stage1EntryTests/GaiusStage1Entry"')
t=t.replace('scene<2','scene<1').replace('Scenes:2 | Branches:6','Scenes:1 | Branches:3').replace('RepeatAcrossVisits:PASS','OnceAcrossVisits:PASS')
a=t.index('            NextVisit(state);session=Begin(state,d);')
b=t.index('\n        }',a)
t=t[:a]+'''            NextVisit(state);
            string next=JsonUtility.ToJson(state);
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,state.HalfMonthIndex,0,d.ActivityId,true,true,true,
                new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText),out _,out string blocked) && blocked=="SCENE_ALREADY_COMPLETED",
                "Completed Stage1 entry replayed on another visit.");
            Check(next==JsonUtility.ToJson(state),"Rejected entry replay changed state.");
'''+t[b:]
needle='            state.RelationStates.GetOrCreate(d.NpcId).SetStageForDebug(1);'
pos=t.index(needle,t.index('private static void Eligibility()'))+len(needle)
t=t[:pos]+'''
            string originalName=state.PlayerState.PlayerName;
            JsonUtility.FromJsonOverwrite("{\\"playerName\\":\\"\\"}",state.PlayerState);
            string unnamed=JsonUtility.ToJson(state);
            Check(!RoutineDialogueSession.TryBeginWithSituation(d,state,1,0,d.ActivityId,true,true,true,
                new RoutineDialogueSituation(d.SceneId,d.ContentVersion,d.SituationText),out _,out _),"Entry invented a player name.");
            Check(unnamed==JsonUtility.ToJson(state),"Rejected unnamed entry changed state.");
            state.PlayerState.SetPlayerName(originalName);
'''+t[pos:]
# A one-shot explicit context retains repeatable=false; corrupt the context itself instead.
t=t.replace('"{\\"repeatable\\":false}"','"{\\"repeatable\\":true}"')
write(ED/'Stage1EntryAudit.cs',t)
t=(ED/'Stage1RoutinePlayTestMenu.cs').read_text(encoding='utf-8')
t=t.replace('Stage1Routine','Stage1Entry').replace('stage1_routine_slot0.json','stage1_entry_slot0.json')
t=t.replace('가이오 Stage1 일반 대화 테스트 실행 (별도 관계 설정)','가이오 Stage1 첫 인사 테스트 실행 (최초 1회)')
write(ED/'Stage1EntryPlayTestMenu.cs',t)
t=(ROOT/'Assets/_UDT3/Scenes/Stage1RoutinePlayTest.unity').read_text(encoding='utf-8')
t=t.replace('Stage1Routine','Stage1Entry').replace('stage1_routine_slot0.json','stage1_entry_slot0.json').replace('enableStage1RoutineTest: 1','enableStage1EntryTest: 1')
write(ROOT/'Assets/_UDT3/Scenes/Stage1EntryPlayTest.unity',t)
t=(ED/'Stage1RoutinePlayModeAudit.cs').read_text(encoding='utf-8')
t=t.replace('Stage1Routine','Stage1Entry').replace('STAGE1 ROUTINE PLAY AUDIT','STAGE1 ENTRY PLAY AUDIT')
t=replace(t,'if(Fixture==1){Finish(true);return;}','if(Fixture==0){Finish(true);return;}')
t=t.replace('ui.SituationCandidates.Count==2','ui.SituationCandidates.Count==1')
t=t.replace('if(Fixture==1)FailedSave','if(Fixture==0)FailedSave')
t=t.replace('Int("Calendars")==2','Int("Calendars")==1').replace('Int("Captures")==10','Int("Captures")==5')
t=t.replace('Situations:2','Situations:1').replace('Screenshots:10','Screenshots:5').replace('FinalCalendars:2','FinalCalendars:1')
write(ED/'Stage1EntryPlayModeAudit.cs',t)
p=ROOT/'Tools/Run-GaiusFirstVisitAudit.ps1';t=p.read_text(encoding='utf-8')
if "'stage1-entry-foundation'" not in t:
    t=t.replace("'stage1-foundation','stage1-play')","'stage1-foundation','stage1-play','stage1-entry-foundation','stage1-entry-play')")
    t=t.replace('$methods = @{',"$methods = @{\n    'stage1-entry-foundation' = 'UDT3.EditorTools.Stage1EntryAudit.Execute'\n    'stage1-entry-play' = 'UDT3.EditorTools.Stage1EntryPlayModeAudit.Execute'")
    t=t.replace('$markers = @{',"$markers = @{\n    'stage1-entry-foundation' = 'STAGE1 ENTRY AUDIT PASS'\n    'stage1-entry-play' = 'STAGE1 ENTRY PLAY AUDIT PASS'")
    t=t.replace("'work-foundation','stage1-foundation'))","'work-foundation','stage1-foundation','stage1-entry-foundation'))")
    t=t.replace("'work-play','stage1-play'))","'work-play','stage1-play','stage1-entry-play'))")
    p.write_text(t,encoding='utf-8')
print('Entry fixture and audits generated.')
