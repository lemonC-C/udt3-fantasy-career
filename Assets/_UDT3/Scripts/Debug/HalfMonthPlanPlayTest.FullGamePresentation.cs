using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;
namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private PrologueScreenView fullStoryReader;
        private DialogueSequenceManuscript fullStoryPage;
        private string fullStoryKey,fullStoryLocation;
        private Sprite fullStoryBackground;
        private bool fullStoryFading;
        private bool fullCalendarPending;
        public bool IsFinalePresentation=>GameReleaseProfile.IsFullAlpha&&lifeRunState?.EndingProgress?.HasPayload==true;
        public string PresentedFullGameStory=>fullStoryReader?.PresentedText??"";
        public string FullGamePresentationKey=>fullStoryKey??"";
        private string OwnedStoryIdentity()=>IsFinalePresentation?"ENDING:"+(lifeRunState.EndingProgress.NodeId??lifeRunState.EndingProgress.Phase.ToString()):
            IsWorldPresentation?"WORLD:"+lifeRunState.WorldProgress.Active.OccurrenceId+":"+lifeRunState.WorldProgress.Active.Phase+":"+lifeRunState.WorldProgress.Active.LineIndex:
            IsMemorySupplyPresentation?MemorySupplyPresentationKey:IsCallbackPresentation?CallbackPresentationKey:"";
        private void QueueOwnedStoryAction(Action action)
        {
            string identity=OwnedStoryIdentity();
            if(string.IsNullOrEmpty(identity)||IsSaveBlocked||fullStoryFading)return;
            pendingUiAction=()=>{if(!IsSaveBlocked&&!fullStoryFading&&FindAnyObjectByType<LifeMenuView>()?.IsOpen!=true&&OwnedStoryIdentity()==identity)action();};
        }
        public Sprite ResolveFullGamePresentationBackground(Sprite fallback)
        {
            if(!IsFinalePresentation)return fallback;
            var view=EndingSequenceService.GetView(lifeRunState);
            if(fullStoryBackground!=null&&(fullStoryFading||fullStoryLocation==view?.LocationId))return fullStoryBackground;
            return view==null?fallback:ResolveFinaleArtwork(view.LocationId)??fallback;
        }

        public bool CompleteFullCalendar()
        {
            if(!GameReleaseProfile.IsFullAlpha||!IsCalendarComplete||!IsResultReviewComplete||IsSaveBlocked||IsBirthdayPresentation)return false;
            if(IsScreenTransitioning||IsLocalPresentationBusy){fullCalendarPending=true;return true;}
            fullCalendarPending=false;
            if(TryOpenBirthdayBeforeNextPlan())return true;
            if(!TryOpenFinalVestedMemory(out bool memoryOpened,out string memoryReason)){if(!string.IsNullOrEmpty(memoryReason))BlockLifeRestore(memoryReason);return false;}
            if(memoryOpened)return true;
            if(!TryOpenWorldAtBoundary(out bool worldOpened))return false;
            if(worldOpened)return true;
            if(lifeRunState.EndingProgress?.HasPayload==true){TickFinalePresentation();return true;}
            if(!EndingSequenceService.TryBeginC19(lifeRunState,out string reason)){feedback=reason;return false;}
            activityPopupOpen=false;
            if(!SaveLifeProgress("FINAL_C19_STARTED"))return false;
            TickFinalePresentation();return true;
        }

        private void TickFinalePresentation()
        {
            if(fullCalendarPending&&!IsOwnedLifeStory&&!IsSaveBlocked&&!IsScreenTransitioning&&!IsLocalPresentationBusy&&!IsGrowthAnimationPlaying)
                CompleteFullCalendar();
            if(!IsFinalePresentation)return;
            if(IsSaveBlocked||FindAnyObjectByType<LifeMenuView>()?.IsOpen==true){ReleaseFullStoryReader();return;}
            var view=EndingSequenceService.GetView(lifeRunState);
            if(view==null){BlockLifeRestore("마지막 이야기의 진행 기록을 확인할 수 없습니다.");return;}
            if(view.CanBeginC20)
            {
                if(!EndingSequenceService.TryBeginC20(lifeRunState,out string reason)){BlockLifeRestore(reason);return;}
                if(!SaveLifeProgress("FINAL_C20_SNAPSHOT_SEALED"))return;
                view=EndingSequenceService.GetView(lifeRunState);
            }
            if(view.IsChoice||view.IsResult){ReleaseFullStoryReader();DialogueReaderUI.PauseAtChoice();return;}
            if(fullStoryFading||fullStoryKey==view.NodeId&&fullStoryReader!=null)return;
            Sprite background=ResolveFinaleArtwork(view.LocationId);
            if(fullStoryLocation!=view.LocationId)
            {
                ReleaseFullStoryReader();fullStoryLocation=view.LocationId;
                StartCoroutine(RevealFullStoryLocation(background));return;
            }
            BuildFullStoryReader(view.NodeId,view.Text,ResolveFullStorySpeaker(view.SpeakerId,view.SpeakerName),view.SpeakerId,background,AdvanceFinaleFromReader);
        }
        private IEnumerator RevealFullStoryLocation(Sprite background)
        {
            fullStoryFading=true;
            var curtain=SceneFlowCurtain.Get();var curve=AnimationCurve.EaseInOut(0,0,1,1);
            yield return curtain.Fade(1,1,curve);
            fullStoryBackground=background;
            yield return new WaitForSecondsRealtime(1);
            yield return curtain.Fade(0,1,curve);
            yield return new WaitForSecondsRealtime(1);
            fullStoryFading=false;TickFinalePresentation();
        }
        private Sprite ResolveFinaleArtwork(string location)
        {
            var media=EncounterBackgroundCatalog.Load();
            if(location=="LOC_OLD_EXPEDITION_SHELTER")return media?.ForCore("EV_CORE_C06")??media?.battle??sceneBackgroundSprite;
            if(location=="LOC_PATHLESS_PLACE")return media?.ForCore("EV_CORE_C18")??media?.battle??sceneBackgroundSprite;
            if(location=="LOC_FINAL_BATTLE")return media?.battle??sceneBackgroundSprite;
            return media?.ForCore("EV_CORE_C01")??sceneBackgroundSprite;
        }
        private string ResolveFullStorySpeaker(string id,string label)
        {
            if(id=="PLAYER")return "PLAYER";
            if(!string.IsNullOrWhiteSpace(label))return label;
            var found=GetComponentInParent<FlowSceneController>()?.npcMedia?.Find(id);
            if(found!=null)return string.IsNullOrEmpty(found.characterName)?found.displayName:found.characterName;
            switch(id){case "FRIEND_URIYA":return "우리야";case "FRIEND_DEBORAH":return "드보라";case "FRIEND_TIMOTHY":return "디모데";case "NPC_ERASED_NAME":return "지워진 이름";case "NPC_HATA":return "하타";default:return "";}
        }
        private void BuildFullStoryReader(string key,string text,string speaker,string npcId,Sprite background,Action complete)
        {
            ReleaseFullStoryReader();fullStoryKey=key;
            fullStoryPage=ScriptableObject.CreateInstance<DialogueSequenceManuscript>();
            fullStoryPage.pages=new[]{new PrologueScreenView.Page{section=1,background=0,text=text??"",dialogue=!string.IsNullOrEmpty(npcId),speaker=speaker??"",npcId=npcId??""}};
            fullStoryPage.font=typography?.StoryFont;fullStoryPage.letterboxHeight=0;
            var holder=new GameObject("본편 이야기 · "+key);holder.transform.SetParent(transform,false);
            FlowSession.Get().playerName=player.PlayerName;
            fullStoryReader=holder.AddComponent<PrologueScreenView>();fullStoryReader.SequenceReaderOwner=this;fullStoryReader.SequenceReaderIdentity=key;
            fullStoryReader.InitializeSequence(fullStoryPage,background,GetComponentInParent<FlowSceneController>()?.npcMedia,complete,
                value=>DialogueTextTokenResolver.Resolve(value,lifeRunState),true);
        }
        private void ReleaseFullStoryReader()
        {
            if(fullStoryReader!=null){DialogueReaderUI.Hold(this);fullStoryReader.gameObject.SetActive(false);Destroy(fullStoryReader.gameObject);fullStoryReader=null;}
            if(fullStoryPage!=null){Destroy(fullStoryPage);fullStoryPage=null;}
            fullStoryKey=null;
        }
        private void DrawFullStoryReaderContent()
        {
            if(fullStoryReader==null||fullStoryFading)return;
            GUI.matrix=Matrix4x4.identity;GUI.color=Color.white;
            BlackOverlay(DialogueScenePresentation.BackgroundDimAlpha);
            GUI.matrix=BaseViewMatrix();GUI.color=Color.white;
            if(fullStoryReader.PresentedPortrait!=null)
                SceneUiDrawing.DrawSprite(DialogueScenePresentation.PortraitRect(new Vector2(viewWidth,viewHeight)),fullStoryReader.PresentedPortrait,ScaleMode.ScaleToFit);
            bool spoken=fullStoryReader.PresentedDialogue;
            Rect panel=DialogueVisuals.Panel(new Vector2(viewWidth,viewHeight),!spoken,fullStoryReader.PresentedText);
            Box(panel,DialogueVisuals.Surface);
            var page=fullStoryPage?.pages?[0];
            if(spoken)DialogueVisuals.Header(panel,fullStoryReader.PresentedSpeaker,section,page?.npcId??"");
            var text=new GUIStyle(DialogueVisuals.TextStyle(body)){font=typography?.StoryFont,wordWrap=true,alignment=TextAnchor.MiddleLeft};
            SceneUiDrawing.Label(DialogueVisuals.Body(panel,spoken),fullStoryReader.RevealedText,text,"FullGameStoryText");
            DialogueVisuals.Next(panel,fullStoryReader.TextComplete);
        }
        private void AdvanceFinaleFromReader()=>AdvanceFinale();
        public bool AdvanceFinale()
        {
            if(!IsFinalePresentation||fullStoryFading||IsSaveBlocked)return false;
            var view=EndingSequenceService.GetView(lifeRunState);
            if(view?.CanAdvance!=true||!EndingSequenceService.TryAdvance(lifeRunState,view.NodeId,out string reason))return false;
            ReleaseFullStoryReader();
            if(!SaveLifeProgress("FINAL_STORY_PAGE_COMMITTED"))return false;
            TickFinalePresentation();return true;
        }
        public void RevealFullGameStory()=>fullStoryReader?.RevealNow();
        public bool ChooseFinaleReflection(string choiceId)
        {
            if(!IsFinalePresentation||IsSaveBlocked||!EndingSequenceService.TryChooseReflection(lifeRunState,choiceId,out string reason))return false;
            DialogueReaderUI.PauseAtChoice();
            if(!SaveLifeProgress("FINAL_REFLECTION_CHOSEN"))return false;
            TickFinalePresentation();return true;
        }
        public bool FinishFinaleToTitle()
        {
            if(!IsFinalePresentation||IsSaveBlocked||lifeRunState.EndingProgress?.C20Completed!=true)return false;
            if(!lifeRunState.EndingProgress.ResultsAcknowledged&&!EndingSequenceService.TryAcknowledgeResult(lifeRunState,out _))return false;
            if(!SaveLifeProgress("FULL_GAME_ENDING_ACKNOWLEDGED"))return false;
            ReleaseFullStoryReader();GetComponentInParent<FlowSceneController>()?.ReturnToTitle();return true;
        }
        private void DrawFinalePresentation()
        {
            var view=EndingSequenceService.GetView(lifeRunState);if(view==null||fullStoryFading)return;
            GUI.matrix=BaseViewMatrix();GUI.color=Color.white;
            if(view.IsChoice)
            {
                if(!DialogueChoiceBackdrop.Draw(new Vector2(viewWidth,viewHeight),view.NodeId.GetHashCode()))return;
                float width=Mathf.Min(760,viewWidth-60),height=52,gap=16,y=(viewHeight-(view.Choices.Length*(height+gap)-gap))*.5f;
                var choiceStyle=FullStoryChoiceStyle();
                foreach(var choice in view.Choices){string id=choice.id;if(Button(new Rect((viewWidth-width)*.5f,y,width,height),choice.text,choiceStyle))QueueOwnedStoryAction(()=>ChooseFinaleReflection(id));y+=height+gap;}
            }
            else if(view.IsResult)
            {
                float w=Mathf.Min(760,viewWidth-64),h=Mathf.Min(500,viewHeight-160);var panel=new Rect((viewWidth-w)*.5f,(viewHeight-h)*.5f-15,w,h);
                SceneUiDrawing.Box(panel,GUIContent.none,DialogueVisuals.Surface);
                var heading=new GUIStyle(section){alignment=TextAnchor.MiddleCenter,wordWrap=true};
                Label(new Rect(panel.x+24,panel.y+18,w-48,42),"당신이 걸어온 길",heading);
                var s=view.Snapshot;
                Label(new Rect(panel.x+30,panel.y+74,w-60,64),(s?.TendencyType??"????")+" 성향 · "+EndingSequenceService.ResultDisplayName(s),heading);
                var copy=new GUIStyle(body){wordWrap=true,alignment=TextAnchor.UpperLeft};var text=new StringBuilder("5년 동안 선택한 책임의 순간들이 당신의 길이 되었습니다.\n\n");
                foreach(var e in EndingSequenceService.RepresentativeEvidence(s))text.Append("• ").Append(EndingEvidenceText(e)).Append('\n');
                Label(new Rect(panel.x+36,panel.y+154,w-72,h-226),text.ToString(),copy);
                Label(new Rect(panel.x+30,panel.yMax-62,w-60,40),"이제 우리가 갈 차례야.",heading);
                if(BottomButton(new Rect(viewWidth*.5f-105,viewHeight-64,210,40),"타이틀로 돌아가기",button))QueueOwnedStoryAction(()=>FinishFinaleToTitle());
            }
            else DrawFullStoryReaderContent();
        }
        private GUIStyle FullStoryChoiceStyle()
        {
            var style=new GUIStyle(button){font=typography.ChoiceFont,alignment=TextAnchor.MiddleCenter,wordWrap=true};
            SetButtonColors(style,button.hover.background,button.normal.background,GameGuiTheme.Ink);
            return style;
        }
        private string EndingEvidenceText(EndingEvidence evidence)
        {
            if(evidence==null)return "";
            // C02-C18 are catalog references, not Resources/CoreEvents assets.
            // C01 must use the content version that owns the saved choice IDs.
            var definition=C01ContentVersionResolver.ForSavedState(CoreHost?.ResolveDefinition(evidence.EventId),lifeRunState);
            if(definition!=null)foreach(var set in definition.ResponsibilityChoiceSets)foreach(var choice in set.Options)
                if(choice.ChoiceId.Value==evidence.ResponsibilityId&&choice.JobId.Value==evidence.JobId)
                {
                    // The live responsibility menu is localized by ChoiceId;
                    // DisplayTextKey is intentionally empty in these definitions.
                    string text=PresentationTextResolver.Resolve(definition,choice.ChoiceId.Value,"");
                    if(!string.IsNullOrWhiteSpace(text))return "《"+definition.DisplayName+"》 "+DialogueTextTokenResolver.Resolve(text,lifeRunState);
                }
            return EndingSequenceService.JobDisplayName(evidence.JobId)+"의 책임을 맡았던 순간";
        }
    }
}
