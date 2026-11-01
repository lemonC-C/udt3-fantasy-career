using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private MemoryCombatPlayTest worldCombatView;
        private string worldBattleBinding;
        private double worldCompetitionTick=-1;
        private string worldBackdropOwner;
        private Sprite worldBackdrop;
        public bool IsWorldPresentation => GameReleaseProfile.IsFullAlpha && lifeRunState?.WorldProgress?.IsActive==true;
        public MemoryCombatPlayTest WorldCombatView=>worldCombatView;
        private bool WorldInputReady=>IsWorldPresentation&&!IsSaveBlocked&&!fullStoryFading&&FindAnyObjectByType<LifeMenuView>()?.IsOpen!=true;
        private bool OwnsWorldCombatPresentation=>WorldInputReady&&WorldEventService.GetView(lifeRunState)?.Phase==WorldEventPhase.Battle&&worldCombatView!=null&&worldCombatView.isActiveAndEnabled;
        public Sprite ResolveWorldPresentationBackground(Sprite fallback)
        {
            if(!IsWorldPresentation)return fallback;
            if(worldBackdropOwner!=null&&worldBackdrop!=null)return worldBackdrop;
            var view=WorldEventService.GetView(lifeRunState);
            if(view?.Kind==WorldCalendarKind.Festival)return EventBackgroundCatalog.SpringFestivalOr(fallback);
            return EncounterBackgroundCatalog.Load()?.ForCore("EV_CORE_C01")??fallback;
        }
        private bool TryOpenWorldAtBoundary(out bool opened)
        {
            opened=false;
            if(!GameReleaseProfile.IsFullAlpha)return true;
            lifeRunState.SetLifeProgress(progression.CaptureState(),HalfMonthOffset,lifeRunState.LifeCoreVisitActive);
            if(!WorldEventService.TryBeginDueAfterPlan(lifeRunState,calendar,out opened,out string reason))
            {BlockLifeRestore("마을 사건의 진행을 확인하지 못했습니다. "+reason);return false;}
            if(!opened)return true;
            activityPopupOpen=false;ReleaseFullStoryReader();
            if(!SaveLifeProgress("WORLD_EVENT_STARTED"))return false;
            TickWorldPresentation();return true;
        }
        private void TickWorldPresentation()
        {
            if(!IsWorldPresentation){ReleaseWorldCombatPresentation();worldCompetitionTick=-1;return;}
            if(!WorldInputReady){ReleaseFullStoryReader();if(worldCombatView!=null)worldCombatView.enabled=false;worldCompetitionTick=-1;return;}
            var view=WorldEventService.GetView(lifeRunState);
            if(view==null){BlockLifeRestore("마을 사건 화면을 복원하지 못했습니다.");return;}
            if(worldBackdropOwner!=view.OccurrenceId)
            {
                worldBackdropOwner=view.OccurrenceId;worldBackdrop=sceneBackgroundSprite;
                Sprite target=view.Kind==WorldCalendarKind.Festival?EventBackgroundCatalog.SpringFestivalOr(sceneBackgroundSprite):EncounterBackgroundCatalog.Load()?.ForCore("EV_CORE_C01")??sceneBackgroundSprite;
                StartCoroutine(RevealWorldBackdrop(target));return;
            }
            if(view.Phase==WorldEventPhase.Battle){ReleaseFullStoryReader();TickWorldCombatPresentation(view);return;}
            ReleaseWorldCombatPresentation();
            if(view.Phase==WorldEventPhase.Dialogue)
            {
                string key="WORLD:"+view.OccurrenceId+":"+view.LineIndex;
                if(fullStoryReader!=null&&fullStoryKey==key)return;
                BuildFullStoryReader(key,view.Text,ResolveFullStorySpeaker(view.SpeakerId,""),view.SpeakerId,
                    ResolveWorldPresentationBackground(sceneBackgroundSprite),AdvanceWorldStoryFromReader);return;
            }
            ReleaseFullStoryReader();DialogueReaderUI.PauseAtChoice();
            if(view.Phase!=WorldEventPhase.CompetitionPlayback){worldCompetitionTick=-1;return;}
            var contest=WorldEventService.GetCompetitionView(lifeRunState);
            if(contest==null){BlockLifeRestore("대회 기록을 복원하지 못했습니다.");return;}
            double now=Time.realtimeSinceStartupAsDouble;
            if(worldCompetitionTick<0){worldCompetitionTick=now;return;}
            if(now-worldCompetitionTick<.18)return;
            worldCompetitionTick=now;
            bool changed=contest.Tick>=contest.MaximumTick?
                WorldEventService.ResolveCompetition(lifeRunState,view.OccurrenceId,out _):
                WorldEventService.TickCompetition(lifeRunState,view.OccurrenceId,contest.Tick,out _);
            if(!changed){BlockLifeRestore("대회의 다음 순서를 기록하지 못했습니다.");return;}
            SaveLifeProgress("WORLD_FESTIVAL_TICK");
        }
        private IEnumerator RevealWorldBackdrop(Sprite target)
        {
            fullStoryFading=true;ReleaseFullStoryReader();
            var curtain=SceneFlowCurtain.Get();var curve=AnimationCurve.EaseInOut(0,0,1,1);
            yield return curtain.Fade(1,1,curve);worldBackdrop=target;
            yield return new WaitForSecondsRealtime(1);
            yield return curtain.Fade(0,1,curve);yield return new WaitForSecondsRealtime(1);
            fullStoryFading=false;TickWorldPresentation();
        }
        private void ResetWorldPresentation(){ReleaseWorldCombatPresentation();worldBackdropOwner=null;worldBackdrop=null;worldCompetitionTick=-1;}
        private void AdvanceWorldStoryFromReader()=>AdvanceWorldStory();
        public bool AdvanceWorldStory()
        {
            var view=WorldEventService.GetView(lifeRunState);
            if(!WorldInputReady||view?.CanAdvance!=true)return false;
            if(!WorldEventService.Advance(lifeRunState,view.OccurrenceId,view.LineIndex,out string reason)){feedback=reason;return false;}
            ReleaseFullStoryReader();if(!SaveLifeProgress("WORLD_STORY_PAGE"))return false;TickWorldPresentation();return true;
        }
        public bool ChooseWorldActivity(string id)
        {
            var view=WorldEventService.GetView(lifeRunState);
            if(!WorldInputReady||view==null)return false;
            if(!WorldEventService.Choose(lifeRunState,view.OccurrenceId,id,out string reason)){feedback=reason;return false;}
            worldCompetitionTick=-1;if(!SaveLifeProgress("WORLD_CHOICE"))return false;TickWorldPresentation();return true;
        }
        public bool CompleteWorldEvent()
        {
            var view=WorldEventService.GetView(lifeRunState);
            if(!WorldInputReady||view==null)return false;
            if(!WorldEventService.TryComplete(lifeRunState,calendar,view.OccurrenceId,out string reason)){feedback=reason;return false;}
            return SaveLifeProgress("WORLD_EVENT_COMPLETED");
        }
        public bool AcknowledgeWorldEvent()
        {
            var view=WorldEventService.GetView(lifeRunState);
            if(!WorldInputReady||view==null||!WorldEventService.TryAcknowledge(lifeRunState,view.OccurrenceId,out _))return false;
            ReleaseFullStoryReader();ResetWorldPresentation();fullStoryLocation=null;
            if(!SaveLifeProgress("WORLD_RESULT_ACKNOWLEDGED"))return false;
            return IsCalendarComplete?CompleteFullCalendar():ContinueAfterResults();
        }
        private void TickWorldCombatPresentation(WorldEventView view)
        {
            if(!WorldEventService.GetBattle(lifeRunState,out var restored,out string reason)){BlockLifeRestore(reason);return;}
            // The match definition identifies a bracket match; turn commands only refresh its session.
            if(!WorldEventService.GetBattleDefinition(lifeRunState,out var definition,out reason)){BlockLifeRestore(reason);return;}
            string key=view.OccurrenceId+":"+JsonUtility.ToJson(definition);
            if(worldCombatView!=null&&worldBattleBinding!=key)ReleaseWorldCombatPresentation();
            if(worldCombatView==null)
            {
                var go=new GameObject("마을 사건 · 공통 전투 화면");go.SetActive(false);go.transform.SetParent(transform,false);
                worldCombatView=go.AddComponent<MemoryCombatPlayTest>();worldBattleBinding=key;
                try
                {
                    worldCombatView.ConfigureForExploration(definition,restored,player.PlayerName,typography,sceneUi,()=>WorldInputReady,
                        RestoreWorldCombat,CommitWorldCombat,AdvanceWorldCombat,CompleteWorldCombat);
                    worldCombatView.ConfigureExplorationControls(()=>false,_=>false,EscapeWorldCombat,view.Kind==WorldCalendarKind.Combat);
                    if(WorldEventService.GetBattlePresentation(lifeRunState,out var info,out _))worldCombatView.ConfigureWorldTeam(info);
                    go.SetActive(true);
                }
                catch(Exception error){ReleaseWorldCombatPresentation();BlockLifeRestore("마을 전투를 열지 못했습니다. "+error.Message);}
                return;
            }
            worldCombatView.enabled=true;
            if(!worldCombatView.SynchronizeExplorationPresentation())BlockLifeRestore("마을 전투 기록과 화면이 일치하지 않습니다.");
        }
        private MemoryCombatSession RestoreWorldCombat()=>WorldEventService.GetBattle(lifeRunState,out var value,out _)?value:null;
        private bool CommitWorldCombat(int turn,CombatAxis axis,int card)
        {
            var view=WorldEventService.GetView(lifeRunState);
            if(!WorldInputReady||view==null||!WorldEventService.DecideBattle(lifeRunState,view.OccurrenceId,turn,axis,card,out _))return false;
            return SaveLifeProgress("WORLD_COMBAT_DECISION");
        }
        private bool AdvanceWorldCombat(int turn)
        {
            var view=WorldEventService.GetView(lifeRunState);var session=RestoreWorldCombat();
            if(!WorldInputReady||view==null||session==null||session.TurnIndex!=turn||!WorldEventService.AdvanceBattleTurn(lifeRunState,view.OccurrenceId,out _))return false;
            return SaveLifeProgress("WORLD_COMBAT_TURN");
        }
        private bool EscapeWorldCombat(int turn)
        {
            var view=WorldEventService.GetView(lifeRunState);
            if(!WorldInputReady||view==null||!WorldEventService.TryEscapeBattleTurn(lifeRunState,view.OccurrenceId,turn,out _,out _))return false;
            return SaveLifeProgress("WORLD_COMBAT_ESCAPE");
        }
        private void CompleteWorldCombat()
        {
            var view=WorldEventService.GetView(lifeRunState);
            if(!WorldInputReady||worldCombatView?.ShowingOutcome!=true||view==null||!WorldEventService.CompleteBattle(lifeRunState,view.OccurrenceId,out string reason))return;
            ReleaseWorldCombatPresentation();SaveLifeProgress("WORLD_COMBAT_COMPLETED");
        }
        private void ReleaseWorldCombatPresentation()
        {
            if(worldCombatView!=null){worldCombatView.gameObject.SetActive(false);Destroy(worldCombatView.gameObject);worldCombatView=null;}
            worldBattleBinding=null;
        }
        private void DrawWorldPresentation()
        {
            if(fullStoryFading)return;
            if(OwnsWorldCombatPresentation)return;
            var view=WorldEventService.GetView(lifeRunState);if(view==null)return;
            GUI.matrix=BaseViewMatrix();GUI.color=Color.white;
            float w=Mathf.Min(850,viewWidth-80),h=Mathf.Min(490,viewHeight-150);
            var p=new Rect((viewWidth-w)*.5f,(viewHeight-h)*.5f-15,w,h);
            if(view.Phase==WorldEventPhase.Dialogue){DrawFullStoryReaderContent();return;}
            SceneUiDrawing.Box(p,GUIContent.none,DialogueVisuals.Surface);
            var centered=new GUIStyle(section){alignment=TextAnchor.MiddleCenter,wordWrap=true};
            Label(new Rect(p.x+22,p.y+16,w-44,40),view.Title,centered);
            if(view.Phase==WorldEventPhase.CompetitionPlayback)
            {
                var c=WorldEventService.GetCompetitionView(lifeRunState);if(c==null)return;
                Label(new Rect(p.x+24,p.y+65,w-48,30),c.Title+"  ·  "+c.Tick+" / "+c.MaximumTick,centered);
                int row=0;foreach(var r in c.Rows)
                {
                    Label(new Rect(p.x+30,p.y+112+row*43,w-60,38),r.Rank+"  "+(r.ActorId=="PLAYER"?"나":r.Label)+"    "+r.Record,new GUIStyle(body){alignment=TextAnchor.MiddleLeft});row++;
                }
                return;
            }
            if(view.Choices.Count>0)
            {
                // SceneUiRenderer retains screen-space controls. Keep each choice in
                // host coordinates rather than an IMGUI scroll group's local clip.
                var picks=view.Choices.Where(c=>c.Id!="TEAM_START").ToArray();
                bool hasStart=view.Choices.Any(c=>c.Id=="TEAM_START");
                int columns=picks.Length>12?3:picks.Length>5?2:1,rows=(picks.Length+columns-1)/columns;
                float gap=10,cw=(w-56-(columns-1)*gap)/columns;
                float available=h-100-(hasStart?50:0),ch=Mathf.Min(50,(available-(rows-1)*gap)/Mathf.Max(1,rows));
                int i=0;foreach(var choice in picks)
                {
                    string id=choice.Id;string text=(choice.Selected?"✓  ":"")+choice.Label.Replace(" · ","\n");
                    var r=new Rect(p.x+28+(i%columns)*(cw+gap),p.y+70+(i/columns)*(ch+gap),cw,ch);
                    var choiceStyle=FullStoryChoiceStyle();choiceStyle.fontSize=columns>1?14:button.fontSize;
                    if(Button(r,text,choiceStyle))QueueOwnedStoryAction(()=>ChooseWorldActivity(id));i++;
                }
                if(hasStart&&Button(new Rect(p.center.x-150,p.yMax-54,300,40),"이 동료들과 함께한다",FullStoryChoiceStyle()))QueueOwnedStoryAction(()=>ChooseWorldActivity("TEAM_START"));
                return;
            }
            var copy=new GUIStyle(body){wordWrap=true,alignment=TextAnchor.MiddleCenter};
            Label(new Rect(p.x+40,p.y+95,w-80,h-215),view.Summary,copy);
            Label(new Rect(p.x+35,p.yMax-100,w-70,60),view.RewardText,copy);
            if(BottomButton(new Rect(viewWidth*.5f-105,viewHeight-65,210,40),view.CanComplete?"결과 확인":"계속하기",button))
                QueueOwnedStoryAction(()=>{if(view.CanComplete)CompleteWorldEvent();else if(view.CanAcknowledge)AcknowledgeWorldEvent();});
        }
    }
}
