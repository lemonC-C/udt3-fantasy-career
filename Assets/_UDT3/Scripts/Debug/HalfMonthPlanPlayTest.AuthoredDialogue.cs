using UDT3.Core;
using UDT3.UI;
using UnityEngine;
namespace UDT3.DebugTools {
    public sealed partial class HalfMonthPlanPlayTest {
        private CommonDialoguePlayback authoredDialogue;
        public bool IsAuthoredPageTransitioning => authoredDialogue!=null && authoredDialogue.Active && authoredDialogue.Presentation.IsPageTransitioning;
        private bool TryShowAuthoredDialogue() {
            if(authoredDialogue!=null && authoredDialogue.Active)return true;
            if(!IsVisitPresentation && !IsChiefDialogueLineActive){authoredDialogue?.ResetContext();return false;}
            string identity=CurrentDialoguePointerSnapshot();if(identity==null)return false;
            string key=null,text=null;
            if(IsChiefDialogueLineActive){key="chief:"+chiefNodeId+":"+chiefLine;text=ChiefOnboardingLine;}
            else {
                RoutineDialogueLine line=null;
                if(HasPendingVisitPrelude){line=visitPrelude.CurrentLine;key="prelude:"+visitPrelude.Definition.PreludeId+":"+visitPrelude.Progress.LineIndex;}
                else if(visitGreeting!=null){line=visitGreeting.Lines[VisitDialogueLineIndex];key="greeting:"+visitGreeting.GreetingId+":"+VisitDialogueLineIndex;}
                else if(routineDialogue!=null && routineDialogue.CurrentNode.Kind!="Choice") {
                    line=routineDialogue.CurrentLine;bool opening=false;
                    var special=routineDialogue.CurrentNode.ConditionalOpening;
                    if(special!=null)foreach(var candidate in special.Lines)if(ReferenceEquals(candidate,line))opening=true;
                    key="routine:"+routineDialogue.Definition.SceneId+":"+routineDialogue.Progress.NodeId+":"+(opening?"opening:":"lines:")+routineDialogue.Progress.LineIndex;
                }
                text=line?.Text;
            }
            if(key==null)return false;
            if(authoredDialogue==null)authoredDialogue=gameObject.AddComponent<CommonDialoguePlayback>();
            authoredDialogue.PresentInHost=true;
            var flow=GetComponentInParent<FlowSceneController>();
            return authoredDialogue.Present(key,text,identity,sceneBackgroundSprite,flow?.npcMedia,()=>{
                SyncVisitTextReveal();revealCount=revealElements.Length;
                if(IsChiefDialogueLineActive)AdvanceChiefOnboarding();else FinishVisitPresentation();
            },textValue=>CleanLifeQuote(UDT3.Runtime.DialogueTextTokenResolver.Resolve(textValue,lifeRunState)),TransitionSettings.dialogue);
        }
        private bool HasAuthoredChiefLine()=>IsChiefDialogueLineActive && DialogueSequenceManuscript.Find("chief:"+chiefNodeId+":"+chiefLine,ChiefOnboardingLine)!=null;
        private bool HasAuthoredVisitLine(){
            if(HasPendingVisitPrelude)return DialogueSequenceManuscript.Find("prelude:"+visitPrelude.Definition.PreludeId+":"+visitPrelude.Progress.LineIndex,visitPrelude.CurrentLine.Text)!=null;
            if(visitGreeting!=null)return DialogueSequenceManuscript.Find("greeting:"+visitGreeting.GreetingId+":"+VisitDialogueLineIndex,visitGreeting.Lines[VisitDialogueLineIndex].Text)!=null;
            if(routineDialogue==null||routineDialogue.IsComplete||routineDialogue.CurrentNode.Kind=="Choice")return false;
            var line=routineDialogue.CurrentLine;bool opening=false;var special=routineDialogue.CurrentNode.ConditionalOpening;
            if(special!=null)foreach(var candidate in special.Lines)if(ReferenceEquals(candidate,line))opening=true;
            return DialogueSequenceManuscript.Find("routine:"+routineDialogue.Definition.SceneId+":"+routineDialogue.Progress.NodeId+":"+(opening?"opening:":"lines:")+routineDialogue.Progress.LineIndex,line.Text)!=null;
        }
        private void DrawAuthoredLifeDialogue(){
            var frame=DialogueSceneFrame;ObserveDialogueScene(frame);
            GUI.matrix=Matrix4x4.identity;
            var presentation=authoredDialogue.Presentation;
            if(presentation.PresentedBackground!=null)SceneUiDrawing.DrawSprite(new Rect(0,0,Screen.width,Screen.height),presentation.PresentedBackground,ScaleMode.ScaleAndCrop);
            float dim=visitExitAction!=null ? frame.DimAlpha : presentation.UsesHostPageTransitions ? presentation.PresentedHostDimAlpha : frame.DimAlpha;
            float black=visitExitAction!=null ? frame.BlackAlpha : Mathf.Max(frame.BlackAlpha,presentation.PresentedHostBlackAlpha);
            if(Event.current.type==EventType.Repaint){PresentedDialogueDimAlpha=dim;PresentedDialogueBlackAlpha=black;PresentedDialogueContentAlpha=presentation.IsPageTransitioning ? 0 : frame.ContentAlpha;}
            BlackOverlay(dim);GUI.matrix=BaseViewMatrix();GUI.color=new Color(1,1,1,frame.ContentAlpha);
            var style=new GUIStyle(UDT3.UI.DialogueVisuals.TextStyle(body)){font=typography.StoryFont,fontSize=13,wordWrap=true,alignment=TextAnchor.MiddleLeft};
            authoredDialogue.DrawContent(new Vector2(viewWidth,viewHeight),VisitTextPanel(!presentation.PresentedDialogue),card,style,section,rightSmall);
            GUI.matrix=Matrix4x4.identity;GUI.color=Color.white;BlackOverlay(black);
        }
    }
}
