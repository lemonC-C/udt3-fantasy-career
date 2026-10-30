using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        [SerializeField] private bool enableVisitWorkTest;
        private VisitPreludeSession visitPrelude;
        [NonSerialized] private List<VisitPreludeDefinition> visitPreludes;
        public bool VisitWorkTestEnabled=>enableVisitWorkTest;
        public VisitPreludeSession VisitPrelude=>visitPrelude;
        public bool HasPendingVisitPrelude=>visitPrelude!=null&&!visitPrelude.Progress.Completed;
        private Rect VisitTextPanel(bool narration) => UDT3.UI.DialogueVisuals.Panel(new Vector2(viewWidth,viewHeight),narration,FullVisitText());
        public bool IsVisitNpcSpeaking
        {
            get
            {
                if(IsCurrentVisitAbsent||IsRoutineDialogueUnavailable||IsAwaitingRoutineSituation)return false;
                var line=visitGreeting!=null?visitGreeting.Lines[VisitDialogueLineIndex]:HasPendingVisitPrelude?visitPrelude.CurrentLine:
                    routineDialogue!=null && routineDialogue.CurrentNode.Kind!="Choice"?routineDialogue.CurrentLine:null;
                if(line==null)return routineDialogue==null && visitPreview!=null;
                var activity=catalog?.FindCard(ResultActivityId(resultActivitySlot));
                return line.SpeakerKind=="Dialogue" && line.SpeakerId==activity?.OwnerNpcId.Value;
            }
        }

        private void BindVisitPrelude(PlanActivityCard activity,int slot,bool newActivity)
        {
            visitPrelude=null;
            try
            {
                var saved=lifeRunState?.VisitPrelude;
                bool restore=saved!=null&&saved.Matches(HalfMonthOffset,slot,activity.ActivityId.Value);
                if(!restore && (!newActivity||!enableVisitWorkTest||slot!=0||routineDialogue==null||routineDialogue.IsComplete||IsCurrentVisitAbsent))return;
                if(visitPreludes==null)
                {
                    visitPreludes=new List<VisitPreludeDefinition>();var ids=new HashSet<string>();var owners=new HashSet<string>();
                    foreach(var asset in Resources.LoadAll<TextAsset>("VisitPreludes"))
                    {
                        var d=VisitPreludeDefinition.FromJson(asset.text);
                        if(d==null||!ids.Add(d.PreludeId)||!owners.Add(d.NpcId))throw new InvalidOperationException("Duplicate prelude owner or ID.");
                        visitPreludes.Add(d);
                    }
                }
                if(restore)
                {
                    var d=visitPreludes.Find(x=>x.PreludeId==saved.PreludeId);
                    if(!VisitPreludeSession.TryRestore(d,lifeRunState,out visitPrelude,out string reason))
                        throw new InvalidOperationException(reason);
                    return;
                }
                var selected=visitPreludes.Find(x=>x.NpcId==activity.OwnerNpcId.Value&&x.ActivityId==activity.ActivityId.Value);
                if(selected==null)return; // No approved work prelude, including Gaius's auxiliary draft.
                // Explicit isolated test input. Production must supply actual public-work/availability facts.
                if(!VisitPreludeSession.TryBegin(selected,lifeRunState,routineDialogue,true,true,false,true,"",out visitPrelude,out string failure))
                    throw new InvalidOperationException(failure);
            }
            catch(Exception e){BlockLifeRestore("방문 도입 연결 실패: "+e.Message);}
        }

        public bool AdvanceVisitPrelude()
        {
            if(!IsVisitReady||IsCoreInputLocked()||!HasPendingVisitPrelude)return false;
            return AdvanceVisitPrelude(visitPrelude,visitPrelude.Progress.LineIndex);
        }
        private bool AdvanceVisitPrelude(VisitPreludeSession expected,int line)
        {
            if(!IsVisitReady||IsCoreInputLocked()||!ReferenceEquals(expected,visitPrelude)||!HasPendingVisitPrelude)return false;
            if(!expected.TryAdvance(line,out string reason)){feedback=reason;return false;}
            return SaveLifeProgress(expected.Progress.Completed?"VISIT_PRELUDE_FINISHED":"VISIT_PRELUDE_LINE");
        }
        private void DrawVisitPrelude()
        {
            var expected=visitPrelude;int index=expected.Progress.LineIndex;var line=expected.CurrentLine;
            bool narration=line.SpeakerKind=="Narration";
            Rect panel=VisitTextPanel(narration);Box(panel,UDT3.UI.DialogueVisuals.Surface);
            if(!narration)UDT3.UI.DialogueVisuals.Header(panel,line.SpeakerLabel,section);
            float y=panel.y+(narration?22:44);
            var style=new GUIStyle(UDT3.UI.DialogueVisuals.TextStyle(body)){font=typography.StoryFont,fontSize = 13,wordWrap=true};
            if(narration)style.alignment=TextAnchor.MiddleLeft;
            ResultLabel(new Rect(panel.x+20,y,panel.width-78,panel.yMax-y-14),RevealVisitText(line.Text),style);
            bool enabled=GUI.enabled;GUI.enabled=enabled&&IsVisitReady&&!IsCoreInputLocked();
            DrawVisitNextHint(new Rect(panel.xMax-130,panel.yMax-52,110,36));
            GUI.enabled=enabled;
            if(Event.current.type==EventType.Repaint)PresentedActivityResultText=RevealVisitText(line.Text);
        }
    }
}
