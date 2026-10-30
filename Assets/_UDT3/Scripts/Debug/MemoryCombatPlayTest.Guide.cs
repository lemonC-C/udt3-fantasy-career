using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.UI;
namespace UDT3.DebugTools {
    public sealed partial class MemoryCombatPlayTest {
        [Serializable] private sealed class CombatGuideContent { public CombatGuidePage[] pages; }
        [Serializable] private sealed class CombatGuidePage { public string title,body; }
        private CombatGuideContent combatGuideContent;
        private bool combatGuideEnabled;
        private int combatGuideStep;
        private double combatGuideReadyAt;
        private Func<int,bool> combatGuideCheckpoint;
        private GUIStyle combatGuideOutline;
        public int CombatGuideStep=>combatGuideStep;
        public bool IsCombatGuideActive=>combatGuideEnabled && combatGuideStep<4 && entranceElapsed<0 &&
            session!=null && !session.IsFinished && session.CompletedTurnCount==0 && !showingIntro && !showingOutcome;
        public bool IsCombatInputBlocked=>IsCombatAnimating || IsCombatGuideActive || ExplorationPresentationInputBlocked || ExplorationEncounterChoiceOpen;
        private Rect TurnTrackerBounds=>new Rect((size.x-314)/2,10,314,46);
        private void ResetCombatGuide(){combatGuideEnabled=false;combatGuideStep=4;combatGuideCheckpoint=null;}
        public void ConfigureCombatGuide(int step,Func<int,bool> checkpoint){
            if(step<0 || step>4)throw new ArgumentOutOfRangeException(nameof(step));
            var source=Resources.Load<TextAsset>("Combat/BattleGuide");
            combatGuideContent=source==null?null:JsonUtility.FromJson<CombatGuideContent>(source.text);
            if(combatGuideContent?.pages==null || combatGuideContent.pages.Length!=4)
                throw new InvalidOperationException("전투 안내 원고는 네 단계가 필요합니다.");
            combatGuideEnabled=true;combatGuideStep=step;combatGuideCheckpoint=checkpoint;
            combatGuideReadyAt=Time.realtimeSinceStartupAsDouble+.25;ResetPointer();
        }
        public bool ContinueCombatGuide(){
            if(!IsCombatGuideActive || Time.realtimeSinceStartupAsDouble<combatGuideReadyAt)return false;
            int next=combatGuideStep+1;
            if(combatGuideCheckpoint!=null && !combatGuideCheckpoint(next))return false;
            combatGuideStep=next;combatGuideReadyAt=Time.realtimeSinceStartupAsDouble+.25;
            ResetPointer();DialogueAdvanceAudio.Play();return true;
        }
        public IReadOnlyList<Rect> CombatGuideHighlightRects=>GuideTargets();
        private List<Rect> GuideTargets(){
            var targets=new List<Rect>();
            if(combatGuideStep==0){targets.Add(BattleEnemyStatus);targets.Add(BattlePlayerStatus);}
            if(combatGuideStep==1){targets.Add(BattleThreatBadge);for(int i=0;i<3;i++)targets.Add(BattleAxisRect(i));}
            if(combatGuideStep==2){targets.Add(BattleEnemyAction);for(int i=0;i<3;i++)targets.Add(BattleAxisRect(i));}
            if(combatGuideStep==3){targets.Add(BattleAxisRect(3));targets.Add(TurnTrackerBounds);}
            return targets;
        }
        private void DrawCombatGuide(){
            if(!IsCombatGuideActive)return;
            // Keep the normal battle visible beneath one dim layer with clear spotlight holes.
            var targets=GuideTargets();var shadows=new List<Rect>{new Rect(0,0,size.x,size.y)};
            foreach(var target in targets){
                var hole=new Rect(target.x-5,target.y-5,target.width+10,target.height+10);
                var next=new List<Rect>();
                foreach(var s in shadows){
                    float l=Mathf.Max(s.xMin,hole.xMin),r=Mathf.Min(s.xMax,hole.xMax),t=Mathf.Max(s.yMin,hole.yMin),b=Mathf.Min(s.yMax,hole.yMax);
                    if(l>=r || t>=b){next.Add(s);continue;}
                    if(t>s.yMin)next.Add(new Rect(s.x,s.y,s.width,t-s.y));
                    if(b<s.yMax)next.Add(new Rect(s.x,b,s.width,s.yMax-b));
                    if(l>s.xMin)next.Add(new Rect(s.x,t,l-s.xMin,b-t));
                    if(r<s.xMax)next.Add(new Rect(r,t,s.xMax-r,b-t));
                }shadows=next;
            }
            var color=GUI.color;GUI.color=new Color(0,0,0,.7f);
            foreach(var rect in shadows)SceneUiDrawing.DrawTexture(rect,Texture2D.whiteTexture,ScaleMode.StretchToFill,"CombatGuideDim");
            GUI.color=color;
            if(combatGuideOutline==null)combatGuideOutline=SurfaceStyle(Color.clear,new Color(1,.87f,.15f),3);
            float pulse=.5f+.5f*Mathf.Sin(Time.unscaledTime*3.2f);
            GUI.color=new Color(1,1,1,.65f+.35f*pulse);
            foreach(var r in targets){float m=5+2*pulse;SceneUiDrawing.Box(new Rect(r.x-m,r.y-m,r.width+2*m,r.height+2*m),GUIContent.none,combatGuideOutline,"CombatGuideNeon");}
            GUI.color=color;
            // Full-screen click target is above disabled battle controls, below popup text.
            bool enabled=GUI.enabled;GUI.enabled=true;
            bool clicked=SceneUiRenderer.Current!=null?
                SceneUiRenderer.Current.Button(new Rect(0,0,size.x,size.y),"",GUIStyle.none,"CombatGuideContinue"):
                GUI.Button(new Rect(0,0,size.x,size.y),GUIContent.none,GUIStyle.none);
            float width=Mathf.Min(760,size.x-80),height=168;
            var popup=new Rect((size.x-width)/2,(size.y-height)/2,width,height);
            IDisposable popupScope=null;
            if(SceneUiRenderer.Current!=null)popupScope=SceneUiRenderer.Current.PanelScope(popup,DialogueVisuals.Surface,"CombatGuidePopup");
            else Panel(popup);
            var page=combatGuideContent.pages[combatGuideStep];
            Label(new Rect(popup.x+24,popup.y+15,width-48,28),(combatGuideStep+1)+" / 4   "+page.title,new GUIStyle(DialogueVisuals.TextStyle(section)){fontSize=21,alignment=TextAnchor.MiddleCenter});
            Label(new Rect(popup.x+26,popup.y+48,width-52,84),page.body,new GUIStyle(DialogueVisuals.TextStyle(body)){fontSize=17,alignment=TextAnchor.MiddleCenter,wordWrap=true});
            Label(new Rect(popup.x+24,popup.yMax-32,width-48,20),combatGuideStep==3?"화면을 눌러 전투 시작":"화면을 눌러 다음",new GUIStyle(small){fontSize=14,alignment=TextAnchor.MiddleCenter});
            popupScope?.Dispose();
            if(clicked)ContinueCombatGuide();GUI.enabled=enabled;
        }
    }
}
