using System;
using UnityEngine;
using UDT3.UI;
namespace UDT3.DebugTools {
    public sealed partial class MemoryCombatPlayTest {
        [Header("전투 등장 연출 · 초")]
        [SerializeField,Min(0)] private float entryBlackHold=1, entryBackgroundFade=1;
        [SerializeField,Min(0)] private float enemyEntranceSeconds=.5f, statusEntranceDelay=.5f, panelEntranceSeconds=.5f;
        [Header("턴 반응 연출 · 초")]
        [SerializeField,Min(.01f)] private float impactSeconds=.5f, gaugeSeconds=.7f, actionFadeOutSeconds=.15f;
        [Header("턴 결과 문구 · 완전히 보이는 시간")]
        [SerializeField,Min(0)] private float resultNoticeHoldSeconds=2;
        private const float ResultNoticeFade=.15f;
        private float ResultNoticeStart=>actionFadeOutSeconds;
        private float ResultNoticeEnd=>ResultNoticeStart+ResultNoticeFade+resultNoticeHoldSeconds+ResultNoticeFade;
        private float ReactionRevealStart=>Mathf.Max(impactSeconds+ReactionGaugeDuration,ResultNoticeEnd);
        private float entranceElapsed=-1, reactionElapsed=-1;
        private bool reactionAdvanced;
        private int reactionDifference;
        private float gaugeFromComposure,gaugeFromVigor;
        private float ReactionGaugeDuration=>reactionDifference==0?0:gaugeSeconds;
        private Texture2D swordsIcon,turnCircle,damageVignette;
        public bool IsCombatAnimating=>entranceElapsed>=0 || reactionElapsed>=0 || boostElapsed>=0 || demoExitElapsed>=0;
        public float CombatEntryElapsed=>entranceElapsed;
        public float CombatReactionElapsed=>reactionElapsed;
        public float DisplayedComposure=>displayedComposure;
        public float DisplayedEnemyVigor=>displayedVigor;
        private float EnemyStart=>entryBlackHold+entryBackgroundFade;
        private float StatusStart=>EnemyStart+statusEntranceDelay;
        private float ActionsStart=>StatusStart+panelEntranceSeconds;
        private float EntryDuration=>Mathf.Max(ActionsStart+panelEntranceSeconds,EnemyStart+enemyEntranceSeconds);
        private static float Ease(float t)=>Mathf.SmoothStep(0,1,Mathf.Clamp01(t));
        private static float Progress(float t,float duration)=>duration<=0 ? (t>=0?1:0) : Mathf.Clamp01(t/duration);
        private float StatusAlpha=>entranceElapsed<0?1:Ease(Progress(entranceElapsed-StatusStart,panelEntranceSeconds));
        private float EnemyAlpha=>entranceElapsed<0?1:Ease(Progress(entranceElapsed-EnemyStart,.12f));
        private float ActionAlpha {
            get {
                if(entranceElapsed>=0)return Ease(Progress(entranceElapsed-ActionsStart,panelEntranceSeconds));
                if(reactionElapsed<0)return 1;
                if(reactionElapsed<impactSeconds)return 1-Ease(Progress(reactionElapsed,actionFadeOutSeconds));
                if(!reactionAdvanced)return 0;
                return Ease(Progress(reactionElapsed-ReactionRevealStart,panelEntranceSeconds));
            }
        }
        public void BeginCombatEntrance(){entranceElapsed=0;reactionElapsed=-1;reactionAdvanced=false;ResetPointer();}
        private void ResetCombatMotion(){entranceElapsed=reactionElapsed=boostElapsed=-1;boostCardIndex=-1;reactionAdvanced=false;demoExitElapsed=-1;demoExitCompleted=null;autoEndDemoAfterSeven=false;}
        private void StartTurnReaction(){
            if(session?.LastReceipt==null)return;
            var receipt=session.LastReceipt;reactionDifference=receipt.Difference;reactionElapsed=0;reactionAdvanced=false;
            displayedComposure=gaugeFromComposure=receipt.ComposureBefore;
            displayedVigor=gaugeFromVigor=receipt.EnemyVigorBefore;
            ResetPointer();
        }
        public void StepCombatMotion(float seconds){
            if(session==null || seconds<0 || float.IsNaN(seconds)||float.IsInfinity(seconds))return;
            if(demoExitElapsed>=0){StepDemoExit(seconds);return;}
            if(boostElapsed>=0){boostElapsed+=seconds;if(boostElapsed>=BoostNumbersStart+BoostNumberFlashSeconds)boostElapsed=-1;return;}
            if(entranceElapsed>=0){
                entranceElapsed+=seconds;
                if(entranceElapsed>=EntryDuration){entranceElapsed=-1;if(session.AwaitingAdvance)StartTurnReaction();}
                return;
            }
            if(reactionElapsed>=0){
                reactionElapsed+=seconds;
                float t=Ease(Progress(reactionElapsed-impactSeconds,ReactionGaugeDuration));
                displayedComposure=Mathf.Lerp(gaugeFromComposure,session.Composure,t);
                displayedVigor=Mathf.Lerp(gaugeFromVigor,session.EnemyVigor,t);
                if(!reactionAdvanced && reactionElapsed>=ReactionRevealStart){
                    displayedComposure=session.Composure;displayedVigor=session.EnemyVigor;
                    reactionAdvanced=true;
                    if(session.IsFinished){reactionElapsed=-1;AdvanceTurnCore();return;}
                    if(!AdvanceTurnCore()){reactionElapsed=-1;return;}
                }
                if(reactionElapsed>=ReactionRevealStart+panelEntranceSeconds)reactionElapsed=-1;
                return;
            }
            float blend=1-Mathf.Exp(-seconds*6);
            displayedComposure=Mathf.Lerp(displayedComposure,session.Composure,blend);
            displayedVigor=Mathf.Lerp(displayedVigor,session.EnemyVigor,blend);
            if(Mathf.Abs(displayedComposure-session.Composure)<.01f)displayedComposure=session.Composure;
            if(Mathf.Abs(displayedVigor-session.EnemyVigor)<.01f)displayedVigor=session.EnemyVigor;
        }
        private Vector2 ScreenShake(){
            if(reactionElapsed<0 || reactionElapsed>=impactSeconds || reactionDifference>0)return Vector2.zero;
            float t=Progress(reactionElapsed,impactSeconds),amplitude=(reactionDifference<0?10:3)*(1-t);
            return new Vector2(Mathf.Sin(t*51),Mathf.Sin(t*67+1)*.6f)*amplitude;
        }
        private Rect JellyArt(Rect art){
            float t=-1;
            if(entranceElapsed>=EnemyStart && entranceElapsed<EnemyStart+enemyEntranceSeconds)t=Progress(entranceElapsed-EnemyStart,enemyEntranceSeconds);
            else if(reactionElapsed>=0 && reactionElapsed<impactSeconds && reactionDifference>0)t=Progress(reactionElapsed,impactSeconds);
            if(t<0)return art;
            float wave=Mathf.Sin(t*Mathf.PI*5)*Mathf.Pow(1-t,2)*.25f;
            float appear=entranceElapsed>=0?Mathf.Lerp(.65f,1,Ease(t)):1;
            Vector2 anchor=new Vector2(art.center.x,art.yMax);
            art.width*=appear*(1+wave);art.height*=appear*(1-wave);
            art.x=anchor.x-art.width/2;art.y=anchor.y-art.height;
            return art;
        }
        private sealed class CombatVisualScope:IDisposable {
            private readonly Matrix4x4 matrix;private readonly Color color;private readonly bool enabled;
            public CombatVisualScope(float alpha,float offset){matrix=GUI.matrix;color=GUI.color;enabled=GUI.enabled;GUI.matrix=matrix*Matrix4x4.Translate(new Vector3(0,offset,0));GUI.color=new Color(color.r,color.g,color.b,color.a*alpha);if(alpha<.999f)GUI.enabled=false;}
            public void Dispose(){GUI.matrix=matrix;GUI.color=color;GUI.enabled=enabled;}
        }
        private IDisposable Visual(float alpha,bool slide=false)=>new CombatVisualScope(alpha,slide?24*(1-alpha):0);
        private void DrawEntranceCurtain(){
            if(entranceElapsed<0)return;
            float alpha=1-Ease(Progress(entranceElapsed-entryBlackHold,entryBackgroundFade));
            if(alpha<=0)return;
            var matrix=GUI.matrix;var color=GUI.color;GUI.matrix=Matrix4x4.identity;GUI.color=new Color(0,0,0,alpha);
            SceneUiDrawing.DrawTexture(GameAspectRatio.Fit(Screen.width,Screen.height),Texture2D.whiteTexture);GUI.matrix=matrix;GUI.color=color;
        }
        private void DrawDamageVignette(){
            if(reactionElapsed<0 || reactionElapsed>=impactSeconds || reactionDifference>=0)return;
            if(damageVignette==null){
                damageVignette=new Texture2D(128,72,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave};
                var pixels=new Color[128*72];
                for(int y=0;y<72;y++)for(int x=0;x<128;x++){
                    float edge=Mathf.Max(Mathf.Abs((x+.5f)/64-1),Mathf.Abs((y+.5f)/36-1));
                    pixels[y*128+x]=new Color(.9f,.08f,.08f,Mathf.Pow(Mathf.Clamp01((edge-.55f)/.45f),2)*.65f);
                }
                damageVignette.SetPixels(pixels);damageVignette.Apply();textures.Add(damageVignette);
            }
            var matrix=GUI.matrix;var color=GUI.color;GUI.matrix=Matrix4x4.identity;
            GUI.color=new Color(1,1,1,Mathf.Sin(Progress(reactionElapsed,impactSeconds)*Mathf.PI));
            SceneUiDrawing.DrawTexture(GameAspectRatio.Fit(Screen.width,Screen.height),damageVignette);GUI.matrix=matrix;GUI.color=color;
        }
        private void EnsureTurnIcons(){
            if(turnCircle!=null)return;
            turnCircle=new Texture2D(48,48,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave};var dots=new Color[48*48];
            for(int y=0;y<48;y++)for(int x=0;x<48;x++){
                float distance=Vector2.Distance(new Vector2(x+.5f,y+.5f),new Vector2(24,24));
                Color color=Color.Lerp(Color.white,new Color(.55f,.6f,.56f),Mathf.Clamp01(distance-21.5f)*.5f);color.a=Mathf.Clamp01(23-distance);dots[y*48+x]=color;
            }
            turnCircle.SetPixels(dots);turnCircle.Apply();textures.Add(turnCircle);
            swordsIcon=new Texture2D(64,64,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave};var pixels=new Color[4096];
            for(int y=0;y<64;y++)for(int x=0;x<64;x++){
                Color c=Color.clear;
                for(int blade=0;blade<2;blade++){
                    float px=blade==0?x:63-x,along=(px+y-16)*.7071f,across=(px-y)*.7071f;
                    if(along>4&&along<57&&Mathf.Abs(across)<3.5f)c=along<16?new Color(.52f,.32f,.13f):new Color(.94f,.96f,.94f);
                    if(along>14&&along<18&&Mathf.Abs(across)<9)c=new Color(.76f,.58f,.23f);
                    if(along>18&&along<54&&Mathf.Abs(across)>2.4f&&Mathf.Abs(across)<3.5f)c=new Color(.35f,.43f,.4f);
                }pixels[y*64+x]=c;
            }
            swordsIcon.SetPixels(pixels);swordsIcon.Apply();textures.Add(swordsIcon);
        }
        private void DrawTurnTracker(){
            EnsureTurnIcons();const float diameter=30,gap=12;float start=(size.x-(diameter*7+gap*6))/2;
            using(Visual(StatusAlpha)) {
            Panel(TurnTrackerBounds);
            for(int i=0;i<7;i++){
                Rect rect=new Rect(start+i*(diameter+gap),18,diameter,diameter);
                bool done=i<session.TurnIndex || (session.IsFinished&&!IsCombatAnimating);
                var receipt=i<session.Receipts.Count?session.Receipts[i]:null;
                if(done&&receipt!=null){
                    Color tint=receipt.Difference>0?new Color32(225,91,91,255):receipt.Difference<0?new Color32(75,148,223,255):new Color32(145,149,149,255);
                    var color=GUI.color;GUI.color*=tint;SceneUiDrawing.DrawTexture(rect,turnCircle);GUI.color=color;
                    Label(rect,receipt.Difference>0?"W":receipt.Difference<0?"L":"D",new GUIStyle(center){fontSize=16,fontStyle=FontStyle.Bold,normal={textColor=Color.white}});
                }else if(i==session.TurnIndex&&!session.IsFinished || i==session.TurnIndex&&IsCombatAnimating){
                    SceneUiDrawing.DrawTexture(new Rect(rect.x-4,rect.y-4,diameter+8,diameter+8),swordsIcon);
                }else SceneUiDrawing.DrawTexture(rect,turnCircle);
            }
        }
        }
        private void DrawReactionNotice(){
            if(reactionElapsed<ResultNoticeStart || reactionElapsed>=ResultNoticeEnd)return;
            float alpha=Ease(Progress(reactionElapsed-ResultNoticeStart,ResultNoticeFade))*(1-Ease(Progress(reactionElapsed-(ResultNoticeEnd-ResultNoticeFade),ResultNoticeFade)));
            using(Visual(alpha)){
                float width=Mathf.Min(680,size.x-64);
                var rect=new Rect((size.x-width)/2,(size.y-80)/2,width,80);
                if(SceneUiRenderer.Current!=null){using(SceneUiRenderer.Current.PanelScope(rect,panelSurface,"TurnReactionNotice"))FitLabel(new Rect(rect.x+16,rect.y+12,rect.width-32,56),ReceiptText(),new GUIStyle(center){fontSize=28});}
                else {Panel(rect);FitLabel(new Rect(rect.x+16,rect.y+12,rect.width-32,56),ReceiptText(),new GUIStyle(center){fontSize=28});}
            }
        }
    }
}
