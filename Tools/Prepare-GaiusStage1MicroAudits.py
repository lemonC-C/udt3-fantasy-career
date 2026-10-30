"""Create only the separate Micro fixture/menu and reuse the existing Play audit harness."""
from pathlib import Path
import uuid

ROOT=Path(__file__).resolve().parents[1]
ED=ROOT/'Assets/_UDT3/Scripts/Editor'

def write(path,text):
    path.write_text(text,encoding='utf-8')
    meta=Path(str(path)+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')

def replace(text,old,new):
    assert old in text,old
    return text.replace(old,new)

t=(ED/'Stage1RoutinePlayTestMenu.cs').read_text(encoding='utf-8')
t=t.replace('Stage1Routine','Stage1Micro').replace('stage1_routine_slot0.json','stage1_micro_slot0.json')
t=t.replace('가이오 Stage1 일반 대화 테스트 실행 (별도 관계 설정)','가이오 Stage1 짧은 방문 테스트 실행 (별도 상황 설정)')
write(ED/'Stage1MicroPlayTestMenu.cs',t)
t=(ROOT/'Assets/_UDT3/Scenes/Stage1RoutinePlayTest.unity').read_text(encoding='utf-8')
t=t.replace('m_Name: Stage1RoutinePlayTest','m_Name: Stage1MicroPlayTest').replace('stage1_routine_slot0.json','stage1_micro_slot0.json')
t=replace(t,'enableStage1RoutineTest: 1','enableStage1RoutineTest: 1\n  enableStage1MicroTest: 1')
write(ROOT/'Assets/_UDT3/Scenes/Stage1MicroPlayTest.unity',t)
t=(ED/'RoutineMicroPlayModeAudit.cs').read_text(encoding='utf-8')
t=t.replace('RoutineMicroPlayModeAudit','Stage1MicroPlayModeAudit').replace('UDT3.MicroPlayAudit.','UDT3.Stage1MicroPlayAudit.')
t=t.replace('RoutineSituationPlayTestMenu','Stage1MicroPlayTestMenu').replace('RoutineMicroAudit','Stage1MicroAudit')
t=t.replace('ROUTINE MICRO PLAY AUDIT','STAGE1 MICRO PLAY AUDIT').replace('Stage0 Play','Stage1 Micro Play').replace('Separate Stage0 host','Separate Stage1 Micro host')
t=replace(t,'if(Fixture==1){Finish(true);return;}','if(Fixture==2){Finish(true);return;}')
t=replace(t,'ui.SituationCandidates.Count==2','ui.SituationCandidates.Count==5')
t=replace(t,'PlayModeStateChange.EnteredPlayMode)return;Set(', 'PlayModeStateChange.EnteredPlayMode)return;Application.runInBackground=true;Set(')
t=replace(t,'foreach(string key in new[]{"Fixture","Profile","Phase","Entries","Captures","RenderedLines","Calendars","Restarts","ExpectedErrors"})',
          'foreach(string key in new[]{"Fixture","Profile","Phase","Entries","Captures","RenderedLines","Calendars","Restarts","ExpectedErrors","NarrationCapture"})')
t=replace(t,'Set("Phase",0);Set("Profile",0);','Set("Phase",0);Set("Profile",0);Set("NarrationCapture",0);')
t=replace(t,'Read(ui);Check(dialogue.Progress.ChoiceId=="","Micro gained a choice.");', '''Read(ui);Check(dialogue.Progress.ChoiceId=="","Micro gained a choice.");
                    if(dialogue.Progress.LineIndex==0&&Int("NarrationCapture")==0)
                    {if(!CaptureOnce("narration-"+Fixture))return;Set("NarrationCapture",1);}
''')
t=replace(t,'string text=ui.RoutineDialogue.CurrentText;', '''string text=ui.RoutineDialogue.CurrentText;
            var line=ui.RoutineDialogue.CurrentLine;
            Check(ui.IsVisitNpcSpeaking==(line.SpeakerKind=="Dialogue"&&line.SpeakerId=="NPC_COACHMAN"),"Portrait shown for wrong speaker.");''')
t=t.replace('Int("Calendars")==2','Int("Calendars")==3').replace('Int("Captures")==6','Int("Captures")==12')
t=t.replace('Situations:2','Situations:3').replace('Screenshots:6','Screenshots:12').replace('FinalCalendars:2','FinalCalendars:3')
t=replace(t,'Check(ui.AdvanceRoutineDialogue()&&!ui.AdvanceRoutineDialogue(),"Completion exit failed or duplicated.");',
'''Check(ui.AdvanceRoutineDialogue()&&!ui.AdvanceRoutineDialogue(),"Completion exit failed or duplicated.");
                    Check(ui.IsVisitTextComplete,"Exit fade restarted completed text.");''')
write(ED/'Stage1MicroPlayModeAudit.cs',t)
for name in ['Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.Stage1Micro.cs','Assets/_UDT3/Scripts/Editor/Stage1MicroAudit.cs']:
    p=ROOT/name;m=Path(str(p)+'.meta')
    if not m.exists():m.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
print('Separate Stage1 Micro menu/scene/Play audit created. Unity execution remains pending.')
