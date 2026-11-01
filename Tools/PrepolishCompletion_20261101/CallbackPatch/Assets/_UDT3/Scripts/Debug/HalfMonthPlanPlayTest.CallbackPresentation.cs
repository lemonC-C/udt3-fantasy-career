using System;
using System.Linq;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.DebugTools
{
    /// <summary>Reward-free remembered dialogue between the settled visit and its existing result.
    /// Background stays in place; a saved active occurrence always wins over a new selector.</summary>
    public sealed partial class HalfMonthPlanPlayTest
    {
        private PrologueScreenView callbackReader;
        private DialogueSequenceManuscript callbackPage;
        private string callbackReaderKey;
        private Sprite callbackBackground;
        public bool IsCallbackPresentation=>CallbackService.IsActive(lifeRunState);
        public string CallbackPresentationKey=>callbackReaderKey??"";
        public string PresentedCallbackText=>callbackReader?.PresentedText??CallbackService.GetView(lifeRunState)?.Text??"";
        public Sprite ResolveCallbackPresentationBackground(Sprite fallback)
        {
            if(!IsCallbackPresentation)return fallback;
            if(callbackBackground==null)callbackBackground=fallback;
            return callbackBackground??fallback;
        }

        // Root inserts this just before BeginVisitResultPresentation changes visitResultReady.
        // Ordinary conversation/purchase completion and their rewards are already committed.
        private bool TryBeginCallbackBeforeVisitResult()
        {
            if(!GameReleaseProfile.IsFullAlpha||IsSaveBlocked||lifeRunState==null||catalog==null||settlement==null||
                resultActivitySlot<0||resultActivitySlot>=settlement.Receipts.Count)return false;
            if(IsCallbackPresentation){TickCallbackPresentation();return true;}
            string activity=ResultActivityId(resultActivitySlot);
            if(!CallbackCatalog.Load().callbacks.Any(c=>c.activityId==activity))return false;
            if(visitGreeting!=null)
            {
                if(!CallbackService.TryRecordCompletedGreetingVisit(lifeRunState,catalog,resultActivitySlot,activity,
                    visitGreeting.GreetingId,VisitDialogueLineIndex,out string greetingReason))
                {
                    // Old histories may lack a positive first meeting. They keep their
                    // ordinary visit result and never gain an invented callback witness.
                    if(greetingReason=="GREETING_FIRST_MEETING_NOT_ATTESTED")return false;
                    BlockLifeRestore("방문 인사 완료 기록을 확인할 수 없습니다: "+greetingReason);return true;
                }
                if(!SaveLifeProgress("CALLBACK_GREETING_WITNESS_RECORDED"))return true;
            }
            var candidate=CallbackService.GetNextForVisit(lifeRunState,catalog,resultActivitySlot,activity,out _);
            if(candidate==null)return false;
            if(!CallbackService.TryBeginForVisit(lifeRunState,catalog,resultActivitySlot,activity,out string reason))
            {BlockLifeRestore("회상 대화 연결을 확인할 수 없습니다: "+reason);return true;}
            callbackBackground=sceneBackgroundSprite;
            authoredDialogue?.ResetContext();dialoguePointerSnapshot=null;
            if(!SaveLifeProgress("NPC_CALLBACK_STARTED"))return true;
            TickCallbackPresentation();return true;
        }

        private void TickCallbackPresentation()
        {
            if(!IsCallbackPresentation)
            {
                ReleaseCallbackReader();
                TryRevealCompletedCallbackResult();
                return;
            }
            if(IsSaveBlocked||FindAnyObjectByType<LifeMenuView>()?.IsOpen==true)
            {ReleaseCallbackReader();return;}
            if(!CallbackService.ValidateState(lifeRunState,out string reason))
            {ReleaseCallbackReader();BlockLifeRestore("회상 대화 진행 기록을 확인할 수 없습니다: "+reason);return;}
            var view=CallbackService.GetView(lifeRunState);
            if(view==null){BlockLifeRestore("회상 대화 원문을 찾을 수 없습니다.");return;}
            string key="callback:"+lifeRunState.RunId+":"+HalfMonthOffset+":"+ResultActivitySlot+":"+view.CallbackId+":"+view.LineIndex;
            if(callbackReader!=null&&callbackReaderKey==key)return;
            // This is an already revealed visit, including after a checkpoint reload.
            // Do not replay the visit's black/background/dim entrance before each line.
            visitEntryStart=Time.realtimeSinceStartupAsDouble-CurrentDialogueTiming.EntryDuration-1;
            visitExitAction=null;visitExitStart=-1;visitExitBlackPresented=false;
            authoredDialogue?.ResetContext();ReleaseCallbackReader();callbackReaderKey=key;
            callbackPage=ScriptableObject.CreateInstance<DialogueSequenceManuscript>();
            string speaker=view.IsNarration?"":view.IsPlayer?"PLAYER":view.SpeakerName;
            // A source's unnamed resident is a non-player even if the player chose
            // the same display name. This is a presentation identity, never a game fact.
            string portraitId=view.IsNarration?"":view.IsPlayer?"PLAYER":string.IsNullOrEmpty(view.SpeakerId)?"CALLBACK_ANONYMOUS_SOURCE_SPEAKER":view.SpeakerId;
            callbackPage.pages=new[]{new PrologueScreenView.Page{section=1,background=0,text=view.Text,
                dialogue=!view.IsNarration,speaker=speaker,npcId=portraitId}};
            callbackPage.font=typography?.StoryFont;callbackPage.letterboxHeight=0;
            var holder=new GameObject("방문 회상 · "+view.CallbackId);holder.transform.SetParent(transform,false);
            FlowSession.Get().playerName=player.PlayerName;
            callbackReader=holder.AddComponent<PrologueScreenView>();
            callbackReader.SequenceReaderOwner=this;callbackReader.SequenceReaderIdentity=key;
            string expectedId=view.CallbackId;int expectedLine=view.LineIndex;
            callbackReader.InitializeSequence(callbackPage,callbackBackground??sceneBackgroundSprite,
                GetComponentInParent<FlowSceneController>()?.npcMedia,
                ()=>AdvanceCallbackPresentation(expectedId,expectedLine),
                value=>DialogueTextTokenResolver.Resolve(value,lifeRunState),true);
        }

        public bool AdvanceCallbackPresentation()
        {
            var view=CallbackService.GetView(lifeRunState);
            return view!=null&&AdvanceCallbackPresentation(view.CallbackId,view.LineIndex);
        }
        private bool AdvanceCallbackPresentation(string expectedId,int expectedLine)
        {
            if(!IsCallbackPresentation||IsSaveBlocked||FindAnyObjectByType<LifeMenuView>()?.IsOpen==true)return false;
            if(callbackReader!=null&&!callbackReader.TextComplete){callbackReader.RevealNow();return false;}
            if(!CallbackService.Advance(lifeRunState,expectedId,expectedLine,out string reason))
            {feedback=reason;return false;}
            ReleaseCallbackReader();dialoguePointerSnapshot=null;
            if(!SaveLifeProgress(IsCallbackPresentation?"NPC_CALLBACK_LINE":"NPC_CALLBACK_COMPLETED"))return false;
            TickCallbackPresentation();return true;
        }
        public void RevealCallbackPresentation()=>callbackReader?.RevealNow();

        private void TryRevealCompletedCallbackResult()
        {
            if(IsSaveBlocked||!GameReleaseProfile.IsFullAlpha||lifeRunState?.CallbackProgress?.Completed==null||
                currentScreen!=PlanScreen.Results||visitResultReady||settlement?.Receipts==null||resultActivitySlot<0||
                resultActivitySlot>=settlement.Receipts.Count||visitPurchaseOpen||visitPurchaseOpening)return;
            string activity=ResultActivityId(resultActivitySlot);
            if(lifeRunState.CallbackProgress.Completed.Any(r=>r.Occurrence!=null&&r.Occurrence.HalfMonthOffset==HalfMonthOffset&&
                r.Occurrence.SlotIndex==resultActivitySlot&&r.Occurrence.ActivityId==activity))BeginVisitResultPresentation();
        }
        private void ReleaseCallbackReader()
        {
            if(callbackReader!=null){DialogueReaderUI.Hold(this);callbackReader.gameObject.SetActive(false);Destroy(callbackReader.gameObject);callbackReader=null;}
            if(callbackPage!=null){Destroy(callbackPage);callbackPage=null;}
            callbackReaderKey=null;
        }
        private void StopCallbackPresentation(){ReleaseCallbackReader();callbackBackground=null;}

        // Root routes its exclusive callback branch here after the ordinary background
        // draw. The Prologue reader supplies typewriter/auto/log/skip and exact callbacks;
        // this host supplies the existing visit panel geometry and keeps the scene still.
        private void DrawCallbackPresentation()
        {
            if(!IsCallbackPresentation||callbackReader==null)return;
            var view=CallbackService.GetView(lifeRunState);if(view==null)return;
            GUI.matrix=Matrix4x4.identity;GUI.color=Color.white;
            if(callbackBackground!=null)SceneUiDrawing.DrawSprite(new Rect(0,0,Screen.width,Screen.height),callbackBackground,ScaleMode.ScaleAndCrop,"DrawCallbackSameVisitBackground");
            BlackOverlay(DialogueSceneFrame.DimAlpha);
            GUI.matrix=BaseViewMatrix();GUI.color=Color.white;
            if(callbackReader.PresentedPortrait!=null)
                SceneUiDrawing.DrawSprite(DialogueScenePresentation.PortraitRect(new Vector2(viewWidth,viewHeight)),callbackReader.PresentedPortrait,ScaleMode.ScaleToFit);
            Rect panel=DialogueVisuals.Panel(new Vector2(viewWidth,viewHeight),view.IsNarration,view.Text);
            Box(panel,DialogueVisuals.Surface);
            if(!view.IsNarration)DialogueVisuals.Header(panel,view.IsPlayer?player.PlayerName:view.SpeakerName,section,view.SpeakerId);
            var text=new GUIStyle(DialogueVisuals.TextStyle(body)){font=typography?.StoryFont,fontSize=13,wordWrap=true,alignment=TextAnchor.MiddleLeft};
            SceneUiDrawing.Label(DialogueVisuals.Body(panel,!view.IsNarration),callbackReader.RevealedText,text,"CallbackExactSourceText");
            DialogueVisuals.Next(panel,callbackReader.TextComplete);
            if(Event.current.type==EventType.Repaint)
            {
                PresentedActivityResultText=callbackReader.PresentedText;
                PresentedDialogueDimAlpha=DialogueSceneFrame.DimAlpha;PresentedDialogueBlackAlpha=0;PresentedDialogueContentAlpha=1;
            }
        }
    }
}
