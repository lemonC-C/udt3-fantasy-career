from pathlib import Path
import uuid
root=Path(__file__).resolve().parents[1]
p=root/'Tools/Run-GaiusFirstVisitAudit.ps1'
s=p.read_text(encoding='utf-8-sig')
s=s.replace("'npc13-stage0-play')][string]", "'npc13-stage0-play','npc-auto-foundation','npc-auto-play')][string]")
if "'npc-auto-foundation' = 'UDT3.EditorTools.NpcAutomaticAudit.Execute'" not in s:
    s=s.replace('$methods = @{',"$methods = @{\n    'npc-auto-foundation' = 'UDT3.EditorTools.NpcAutomaticAudit.Execute'\n    'npc-auto-play' = 'UDT3.EditorTools.NpcAutomaticPlayModeAudit.Execute'")
if "'npc-auto-foundation' = 'NPC AUTOMATIC AUDIT PASS'" not in s:
    s=s.replace('$markers = @{',"$markers = @{\n    'npc-auto-foundation' = 'NPC AUTOMATIC AUDIT PASS'\n    'npc-auto-play' = 'NPC AUTOMATIC PLAY AUDIT PASS'")
s=s.replace("'micro-foundation','npc13-stage0-foundation'))", "'micro-foundation','npc13-stage0-foundation','npc-auto-foundation'))")
s=s.replace("@('stage0-play','micro-play','npc13-stage0-play')", "@('stage0-play','micro-play','npc13-stage0-play','npc-auto-play')")
p.write_text(s,encoding='utf-8')
p=root/'Assets/_UDT3/Scripts/Editor/Npc13Stage0PlayModeAudit.cs'
s=p.read_text(encoding='utf-8-sig').replace('Npc13Stage0PlayModeAudit','NpcAutomaticPlayModeAudit').replace('UDT3.Npc13Stage0PlayAudit.','UDT3.NpcAutomaticPlayAudit.').replace('Npc13SituationPlayTestMenu.StartTest()','Npc13AutomaticPlayTestMenu.StartTest()')
s=s.replace('LifePath=>ProtectedPath(5)','LifePath=>ProtectedPath(6)').replace('Npc13SituationPlayTestMenu.SaveFileName}[index]','Npc13SituationPlayTestMenu.SaveFileName,Npc13AutomaticPlayTestMenu.SaveFileName}[index]').replace('f<6','f<7')
start=s.index('                    Check(ui.IsAwaitingRoutineSituation&&')
end=s.index('                    Put("Snapshot"',start)
s=s[:start]+'''                    Check(ui.AutomaticTestEnabled&&!ui.IsAwaitingRoutineSituation&&ui.SituationCandidates.Count==0&&ui.RoutineDialogue?.Definition.SceneId==d.SceneId,"Automatic dialogue not selected.");
                    Check(!ui.ChooseRoutineSituation(d.SceneId)&&!ui.AdvanceActivity()&&!ui.StartNextPlan()&&!ui.ContinueAfterResults(),"Automatic pending dialogue bypassed.");
                    if(Phase==0)
                    {
                        if(!CaptureOnce("automatic-opening-"+Fixture+"-"+Widths[Profile]))return;
                        if(Profile==0){Set("Profile",1);ShowGameView();Mark(ui);return;}
                        Set("Phase",1);if(Fixture==0){Restart();return;}
                    }
                    if(Fixture==0)FailedSave(ui,()=>ui.AdvanceRoutineDialogue());
''' +s[end:]
start=s.index('                if(Round==3)')
end=s.index('\n            }\n            if(ui.IsVisitPresentation)',start)
s=s[:start]+'''                SetStage(12);EditorApplication.isPlaying=false;return;'''+s[end:]
start=s.index('                    if(ui.IsAwaitingRoutineSituation)')
end=s.index('                        Check(ui.RoutineDialogue!=null',start)
s=s[:start]+'''                    Check(!ui.IsAwaitingRoutineSituation,"Automatic Micro exposed manual picker.");
                    {
'''+s[end:]
s=s.replace('==52','==13').replace('==312','==78').replace('NPC13 STAGE0 PLAY AUDIT','NPC AUTOMATIC PLAY AUDIT').replace('UniqueScenes:73 | RegularOccurrences:52 | MicroOccurrences:52','UniqueScenes:26 | RegularOccurrences:13 | MicroOccurrences:13').replace('Screenshots:312','Screenshots:78').replace('FinalCalendars:52 | ThirdVisitNoDialogue:52','FinalCalendars:13 | ThirdVisitNoDialogue:13')
(p.parent/'NpcAutomaticPlayModeAudit.cs').write_text(s,encoding='utf-8')
auto_path=p.parent/'NpcAutomaticPlayModeAudit.cs'
auto_text=auto_path.read_text(encoding='utf-8')
needle='                Check(ui.FinishVisitPresentation(),"Return from unconnected revisit failed.");'
auto_text=auto_text.replace(needle,'                Check(ui.CurrentVisitFacts?.VisitAttemptOrdinal==3 && ui.RoutineUnavailableNotice=="이번 반달의 대화를 모두 나눴어요." &&\n                    Contains(ui.LastActivityResultLabels,ui.RoutineUnavailableNotice),"Third visit notice/facts missing.");\n'+needle)
auto_path.write_text(auto_text,encoding='utf-8')
for name in ['NpcAutomaticAudit.cs','NpcAutomaticPlayModeAudit.cs']:
    meta=p.parent/(name+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
print('Automatic audits prepared.')
