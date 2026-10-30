using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UDT3.UI;

namespace UDT3.Rework.DirectAbility
{
    /// <summary>Opt-in review scene using the existing game's visuals. Never binds production RunState.</summary>
    public sealed class C01DirectReviewView : MonoBehaviour
    {
        public GameTypography typography;
        public Sprite background, lifeBackground, gaius, uriah, deborah, timothy;
        public DialogueSceneTiming timing = DialogueSceneTiming.Default();
        [Min(1)] public float charactersPerSecond = 28;
        [Min(1)] public float heldSpeedMultiplier = 4;
        public C01ReworkContent Content { get; private set; }
        public C01DirectPresentation Presentation { get; private set; }
        public C01DirectSession Session { get; private set; }
        public bool IsSetup => setup;
        public bool IsTextComplete => revealed >= totalCharacters;
        public bool IsReadyToChoose => !setup && !settings && SaveFailure=="" && SceneReady && IsChoice && Time.realtimeSinceStartupAsDouble-choiceOpened>=ChoicePopupPresentation.RevealDuration;
        public bool CanContinue => !setup && !settings && SaveFailure=="" && SceneReady && !processing && IsTextComplete && completeTextFrame && Session?.CanAdvance==true;
        public bool IsSceneReady => SceneReady && !settings;
        public bool IsLifeScene => life;
        public string CurrentGroupId => group?.id ?? "";
        public string RetainedGroupId => retained?.id ?? "";
        public string PresentedText { get; private set; } = "";
        public string PresentedSpeaker { get; private set; } = "";
        public string RevealedText { get; private set; } = "";
        public Rect[] ChoiceRects { get; private set; } = Array.Empty<Rect>();
        public Rect ChoicePopupRect { get; private set; }
        public bool TextFits { get; private set; } = true;
        public string OverflowDetail { get; private set; } = "";
        public int DrawCount { get; private set; }
        public string SaveFailure { get; private set; } = "";
        public string SavePath => C01DirectSaveStore.DefaultPath;
        public int ReadingGroupCount => Presentation==null||Session==null?0:Presentation.groups.Count(g=>g.phase!="life_return"&&g.phase!="life_prefix"&&(Session.CurrentBeat==null||g.id!=CurrentGroupId)&&g.sourceBeats.All(id=>Session.State.performedBeatIds.Contains(id)));
        const float W=1280,H=720;
        readonly Vector2 viewSize=new Vector2(W,H);
        GameGuiTheme theme;
        C01DirectGroup group,retained;
        string failure="",observedVisual="",playerName="하늘",downGroup;
        int craft=28,stamina=16,totalCharacters;
        float revealed,heldSeconds,stageProgress,visualElapsed,auditSpeed=1;
        double entryStarted,exitStarted=-1,visualStarted,choiceOpened;
        bool setup=true,settings,nameKnown,allowBasic=true,allowDeep=true,worldConfirmed,processing;
        bool stageRendered,completeTextFrame,exitRendered,life,wasHeld,downComplete;
        AudioSource sound;
        DialogueAdvanceAudio soundSettings;
        readonly List<Tuple<Rect,string>> measured=new List<Tuple<Rect,string>>();
        bool IsChoice => Session!=null&&(Session.Phase=="RoleChoice"||Session.Phase=="MethodChoice"||Session.Phase=="AbilityChoice");
        DialogueSceneFrame Frame => exitStarted>=0?DialogueScenePresentation.Exit((Time.realtimeSinceStartupAsDouble-exitStarted)*auditSpeed,timing):DialogueScenePresentation.Entry((Time.realtimeSinceStartupAsDouble-entryStarted)*auditSpeed,timing);
        bool SceneReady => Frame.CanInteract;
        string VisualKey => Session==null?"":Session.Phase=="AbilityExecution"?"ACTION:"+Session.CurrentAbilityAction:Session.Phase+":"+Session.CurrentBeat?.id;
        float VisualDuration => Session?.Phase=="AbilityExecution" ? .8f : Session?.Phase=="Method" ? .5f : .08f;

        void Awake()
        {
            try
            {
                typography.Validate();Content=C01DirectPresentation.LoadContent();Presentation=C01DirectPresentation.Load();
                sound=gameObject.AddComponent<AudioSource>();sound.playOnAwake=false;soundSettings=Resources.Load<DialogueAdvanceAudio>("DialogueAdvanceAudio");
            }
            catch(Exception error){failure=error.Message;Debug.LogError("[UDT3 Direct C01] "+error);}
        }
        void OnDestroy(){theme?.Dispose();}
        public void SetReviewConditions(string name,int craftValue,int staminaValue,bool knowsName)
        { if(!setup)throw new InvalidOperationException("진행 중 검토 조건을 바꿀 수 없습니다.");playerName=name;craft=craftValue;stamina=staminaValue;nameKnown=knowsName; }
        public void SetReviewSafety(bool basicAllowed,bool deepAllowed)
        { if(!setup)throw new InvalidOperationException("진행 중 수행 조건을 바꿀 수 없습니다.");allowBasic=basicAllowed;allowDeep=deepAllowed; }
        public void ConfigureAuditTiming(float speed)
        {
            if(!Application.isBatchMode&&!Environment.GetCommandLineArgs().Contains("-c01DirectSmoke"))throw new InvalidOperationException("감사 실행에서만 시간을 조정합니다.");
            auditSpeed=Mathf.Clamp(speed,1,100);
        }
        public void BeginReview()
        {
            if(Content==null)return;
            if(string.IsNullOrWhiteSpace(playerName)){SaveFailure="이름을 입력해 주세요.";return;}
            Session=C01DirectSession.New(Content,playerName,craft,stamina,nameKnown,"fixture",allowBasic,allowDeep);
            StartView(false);SaveReview();
        }
        void StartView(bool resumed)
        {
            setup=settings=processing=false;group=retained=null;life=Session.State.eventCompleted;observedVisual="";
            entryStarted=Time.realtimeSinceStartupAsDouble;exitStarted=-1;exitRendered=false;SaveFailure="";
            downGroup=null;downComplete=false;wasHeld=false;
            if(resumed&&Session.CurrentBeat==null&&Session.State.performedBeatIds.Count>0)
                retained=Presentation.GetGroup(Session.State.performedBeatIds.Last());
            Sync();
            // A cursor inside a group is reachable only after its single user confirmation.
            // Resume the remaining source cues without asking the same question again.
            if(resumed&&Session.CurrentBeat!=null&&group!=null&&Array.IndexOf(group.sourceBeats,Session.CurrentBeat.id)>0)
            {revealed=totalCharacters;processing=true;}
        }
        public bool ResumeReview()
        {
            if(!C01DirectSaveStore.TryLoad(Content,out var restored,out var reason)){SaveFailure=reason;return false;}
            Session=restored;StartView(true);return true;
        }
        public bool SaveReview()
        {
            if(Session==null)return false;
            bool ok=C01DirectSaveStore.Save(Session,out var reason);SaveFailure=ok?"":reason;return ok;
        }
        public void BackToSetup(){setup=true;settings=false;Session=null;group=retained=null;processing=false;SaveFailure="";}
        public bool ChooseRole(string id)=>Decide(()=>Session.ChooseRole(Session.CursorKey,id));
        public bool ChooseMethod(string side)=>Decide(()=>Session.ChooseMethod(Session.CursorKey,side));
        public bool ChooseAbility(bool use)=>Decide(()=>Session.ChooseAbility(Session.CursorKey,use));
        bool Decide(Func<bool> operation)
        { if(!IsReadyToChoose||!operation())return false;SaveReview();Sync();return true; }
        public bool VisitGaius(bool confirmed)
        {
            if(settings||!life||exitStarted>=0||!SceneReady||SaveFailure!=""||Session==null||!Session.BeginLifeVisit(Session.CursorKey,confirmed))return false;
            SaveReview();Sync();return true;
        }
        public bool Next()
        {
            if(!CanContinue)return false;
            processing=true;downGroup=null;downComplete=false;
            if(soundSettings?.clip!=null&&sound!=null)sound.PlayOneShot(soundSettings.clip,soundSettings.volume);
            return true;
        }
        public bool StopAbilityExecution(string reason)
        {
            if(Session==null||SaveFailure!=""||!Session.StopAbilityExecution(Session.CursorKey,reason))return false;
            SaveReview();Sync();return true;
        }
        void Sync()
        {
            if(Session==null)return;
            var next=Presentation.GetGroup(Session.CurrentBeat?.id);
            if(next!=null&&(group==null||next.id!=group.id))
            {
                group=next;retained=next;revealed=0;heldSeconds=0;completeTextFrame=false;downGroup=null;downComplete=false;wasHeld=PointerHeld();
                totalCharacters=next.fragments.Sum(f=>new StringInfo(Presentation.Text(f,Session.State.playerName)).LengthInTextElements);
                processing=false;
            }
            if(VisualKey!=observedVisual)
            {
                observedVisual=VisualKey;visualStarted=Time.realtimeSinceStartupAsDouble;visualElapsed=stageProgress=0;stageRendered=false;
                if(IsChoice){choiceOpened=Time.realtimeSinceStartupAsDouble;processing=false;}
            }
            if(Session.State.eventCompleted&&!life&&exitStarted<0){exitStarted=Time.realtimeSinceStartupAsDouble;exitRendered=false;}
        }
        void Update()
        {
            if(setup||Session==null||Content==null||SaveFailure!="")return;
            if(settings){wasHeld=PointerHeld();downGroup=null;downComplete=false;return;}
            Sync();
            if(Session.State.eventCompleted&&!life&&exitStarted<0){exitStarted=Time.realtimeSinceStartupAsDouble;exitRendered=false;}
            if(exitStarted>=0&&exitRendered&&(Time.realtimeSinceStartupAsDouble-exitStarted)*auditSpeed>=timing.ExitDuration)
            {life=true;exitStarted=-1;entryStarted=Time.realtimeSinceStartupAsDouble;}
            if(!SceneReady){wasHeld=PointerHeld();downComplete=false;downGroup=null;return;}
            visualElapsed+=Mathf.Min(Time.unscaledDeltaTime,.1f)*auditSpeed;
            stageProgress=Mathf.Clamp01(visualElapsed/VisualDuration);
            if(Session.Phase=="AbilityExecution")
            {
                if(stageProgress>=1&&stageRendered&&Session.CompleteAbilityAction(Session.CursorKey,Session.CurrentAbilityAction))
                {SaveReview();Sync();}
                return;
            }
            if(Session.CurrentBeat!=null)
            {
                if(!Session.CanAdvance&&IsTextComplete&&completeTextFrame&&stageProgress>=1&&stageRendered&&Session.PerformCurrentBeat(Session.CursorKey))SaveReview();
                bool held=PointerHeld();heldSeconds=held?heldSeconds+Time.unscaledDeltaTime:0;
                revealed=Mathf.Min(totalCharacters,revealed+Mathf.Min(Time.unscaledDeltaTime,.1f)*auditSpeed*charactersPerSecond*(heldSeconds>=.25f?heldSpeedMultiplier:1));
                bool valid=StoryPointerAllowed();
                if(!valid){downComplete=false;downGroup=null;}
                if(held&&!wasHeld){downComplete=valid&&CanContinue;downGroup=valid?CurrentGroupId:null;}
                if(!held&&wasHeld&&valid&&downComplete&&downGroup==CurrentGroupId)Next();
                wasHeld=held;
                if(Keyboard.current?.spaceKey.wasPressedThisFrame==true||Keyboard.current?.enterKey.wasPressedThisFrame==true)Next();
                if(processing&&Session.CanAdvance)
                {
                    string oldGroup=CurrentGroupId;
                    if(Session.Advance(Session.CursorKey))
                    {
                        SaveReview();var next=Presentation.GetGroup(Session.CurrentBeat?.id);Sync();
                        processing=next!=null&&next.id==oldGroup;
                    }
                }
            }
        }
        bool PointerHeld()
        {
            if(!Application.isFocused)return false;
            var touch=Touchscreen.current?.primaryTouch;
            if(touch!=null&&touch.press.isPressed)return true;
            return Mouse.current!=null&&Mouse.current.leftButton.isPressed;
        }
        bool StoryPointerAllowed()
        {
            if(!Application.isFocused||settings||IsChoice)return false;
            var touch=Touchscreen.current?.primaryTouch;
            bool useTouch=touch!=null&&(touch.press.isPressed||touch.press.wasReleasedThisFrame);
            Vector2 point=useTouch?touch.position.ReadValue():Mouse.current?.position.ReadValue()??new Vector2(-1,-1);
            if(point.x<0||point.y<0||point.x>=Screen.width||point.y>=Screen.height)return false;
            float scale=Mathf.Min(Screen.width/W,Screen.height/H);
            point=new Vector2((point.x-(Screen.width-W*scale)/2)/scale,(Screen.height-point.y-(Screen.height-H*scale)/2)/scale);
            return new Rect(0,0,W,H).Contains(point)&&!new Rect(1140,18,110,36).Contains(point);
        }
        GUIStyle Style(int size,GameTextRole role,TextAnchor anchor=TextAnchor.MiddleLeft,bool muted=false)=>theme.Label(size,role,anchor,muted);
        void Box(Rect rect)=>SceneUiDrawing.Box(rect,GUIContent.none,theme.Panel);
        void Fill(Rect rect,Color color){var prior=GUI.color;GUI.color=prior*color;SceneUiDrawing.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=prior;}
        void Text(Rect rect,string text,GUIStyle style)
        {
            SceneUiDrawing.Label(rect,text,style);
            if(Event.current.type==EventType.Repaint&&style.CalcHeight(new GUIContent(text),rect.width)>rect.height+2)
            {TextFits=false;OverflowDetail=text+" at "+rect;}
        }
        bool Button(Rect rect,string text,bool primary=false)=>theme.Button(rect,text,primary?theme.PrimaryButtonStyle:theme.ButtonStyle);
        void OnGUI()
        {
            if(typography==null)return;
            if(theme==null)theme=new GameGuiTheme(typography);
            var old=GUI.matrix;var color=GUI.color;
            float scale=Mathf.Min(Screen.width/W,Screen.height/H);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-W*scale)*.5f,(Screen.height-H*scale)*.5f,0),Quaternion.identity,new Vector3(scale,scale,1));
            Fill(new Rect(0,0,W,H),GameGuiTheme.PageColor);
            if(Event.current.type==EventType.Repaint){TextFits=true;OverflowDetail="";DrawCount++;PresentedText=PresentedSpeaker="";}
            if(failure!="")Text(new Rect(50,50,1180,180),failure,Style(18,GameTextRole.Interface));
            else if(setup)DrawSetup();else DrawScene();
            GUI.matrix=old;GUI.color=color;
        }
        void DrawSetup()
        {
            if(background!=null)SceneUiDrawing.DrawSprite(new Rect(0,0,W,H),background,ScaleMode.ScaleAndCrop);
            Fill(new Rect(0,0,W,H),new Color(0,0,0,.45f));
            Box(new Rect(270,110,740,500));
            Text(new Rect(310,140,660,40),"물이 넘친 날 · 직접 능력 사용",Style(32,GameTextRole.Title,TextAnchor.MiddleCenter));
            Text(new Rect(310,195,660,44),"능력을 직접 사용한 결과와, 다음 만남에서 남는 기억을 확인합니다.",Style(18,GameTextRole.Interface));
            Text(new Rect(310,265,120,35),"이름",Style(16,GameTextRole.Interface));
            playerName=GUI.TextField(new Rect(440,265,510,35),playerName,16,theme.ButtonStyle);
            string[] labels={"능력 10","재주16 · 체력16","재주28 · 체력16"};
            for(int i=0;i<3;i++)if(Button(new Rect(310+i*220,320,210,42),labels[i])){craft=i==0?10:i==1?16:28;stamina=i==0?10:16;}
            Text(new Rect(310,373,660,30),"재주 "+craft+" / 체력 "+stamina,Style(16,GameTextRole.Interface,TextAnchor.MiddleCenter));
            if(Button(new Rect(310,420,660,40),nameKnown?"가이오가 이름을 아는 사이":"가이오가 아직 이름을 모르는 사이"))nameKnown=!nameKnown;
            Text(new Rect(310,477,660,44),"능력값은 검토용 조건입니다. 실제 육성 결과를 뜻하지 않습니다.\n전용 검토 저장으로 이어집니다.",Style(12,GameTextRole.Interface));
            if(Button(new Rect(310,545,320,40),"직전 검토 이어하기"))ResumeReview();
            if(Button(new Rect(640,545,330,40),"처음부터 시작",true))BeginReview();
            if(SaveFailure!="")Text(new Rect(290,630,700,50),SaveFailure,Style(12,GameTextRole.Interface));
        }
        void DrawScene()
        {
            Sprite bg=life&&lifeBackground!=null?lifeBackground:background;
            if(bg!=null)SceneUiDrawing.DrawSprite(new Rect(0,0,W,H),bg,ScaleMode.ScaleAndCrop);
            var frame=Frame;Fill(new Rect(0,0,W,H),new Color(0,0,0,frame.DimAlpha));
            var before=GUI.color;bool enabledBefore=GUI.enabled;GUI.enabled=SceneReady&&!settings;GUI.color=before*new Color(1,1,1,frame.ContentAlpha);
            if(Session.Phase=="AbilityExecution")DrawExecution();
            else if(Session.CurrentBeat!=null)DrawGroup(group,false);
            else if(IsChoice)
            {
                DrawGroup(retained,true);DrawChoices();
            }
            else DrawFinish();
            GUI.enabled=SceneReady;
            if(Button(new Rect(1140,18,110,36),"검토 메뉴"))settings=!settings;
            if(settings)DrawSettings();
            if(SaveFailure!=""){Box(new Rect(130,25,1020,62));Text(new Rect(150,37,790,38),"전용 검토 저장을 쓰지 못했습니다.",Style(16,GameTextRole.Interface));if(Button(new Rect(980,36,145,38),"저장 재시도"))SaveReview();}
            GUI.color=before;
            GUI.enabled=enabledBefore;
            Fill(new Rect(0,0,W,H),new Color(0,0,0,frame.BlackAlpha));
            if(Event.current.type==EventType.Repaint&&frame.BlackAlpha>=.999f&&exitStarted>=0)exitRendered=true;
            if(Event.current.type==EventType.Repaint&&frame.CanInteract&&!settings)
            {if(stageProgress>=1)stageRendered=true;if(Session.CurrentBeat!=null&&IsTextComplete)completeTextFrame=true;}
        }
        string Visible(C01DirectFragment fragment,ref int remaining,bool full)
        {
            string text=Presentation.Text(fragment,Session.State.playerName);var indices=StringInfo.ParseCombiningCharacters(text);
            int take=full?indices.Length:Mathf.Clamp(remaining,0,indices.Length);remaining-=indices.Length;
            return take>=indices.Length?text:take==0?"":text.Substring(0,indices[take]);
        }
        Rect DrawGroup(C01DirectGroup value,bool full)
        {
            if(value==null)return Rect.zero;
            var talk=value.fragments.Where(f=>f.mode=="dialogue").ToArray();var narr=value.fragments.Where(f=>f.mode!="dialogue").ToArray();
            int remain=Mathf.FloorToInt(revealed);var visible=new Dictionary<C01DirectFragment,string>();
            foreach(var f in value.fragments)visible[f]=Visible(f,ref remain,full);
            string last=talk.LastOrDefault(f=>visible[f].Length>0)?.speaker;
            Sprite portrait=last=="가이오"?gaius:last=="우리야"?uriah:last=="드보라"?deborah:last=="디모데"?timothy:null;
            if(portrait!=null&&!IsChoice)SceneUiDrawing.DrawSprite(DialogueScenePresentation.PortraitRect(viewSize),portrait,ScaleMode.ScaleToFit);
            float talkHeight=talk.Length==0?0:Mathf.Clamp(28+talk.Sum(f=>26+Style(20,GameTextRole.Story).CalcHeight(new GUIContent(Presentation.Text(f,Session.State.playerName)),1100)),110,215);
            Rect panel=talk.Length==0?Rect.zero:new Rect(48,H-42-talkHeight,1184,talkHeight);
            if(narr.Length>0)
            {
                // Mixed reading groups retain narration without covering the speaker's face.
                float y=talk.Length>0?Mathf.Min(330,panel.y-157):170;
                string text=string.Join("\n",narr.Select(f=>visible[f]));var rect=new Rect(240,y,800,145);Box(rect);Text(new Rect(266,y+22,748,100),text,Style(20,GameTextRole.Story));
            }
            if(talk.Length>0)
            {
                Box(panel);float y=panel.y+14;
                foreach(var f in talk)
                {
                    Text(new Rect(70,y,1136,22),f.speaker=="PLAYER"?Session.State.playerName:f.speaker,Style(14,GameTextRole.Interface,TextAnchor.MiddleLeft,true));y+=24;
                    float h=Style(20,GameTextRole.Story).CalcHeight(new GUIContent(Presentation.Text(f,Session.State.playerName)),1100)+5;
                    Text(new Rect(70,y,1136,h),visible[f],Style(20,GameTextRole.Story));y+=h+5;
                }
            }
            if(Event.current.type==EventType.Repaint)
            {PresentedText=string.Join("\n",value.fragments.Select(f=>Presentation.Text(f,Session.State.playerName)));RevealedText=string.Join("\n",value.fragments.Select(f=>visible[f]));PresentedSpeaker=last??"";}
            if(!full&&IsTextComplete&&!processing)
            {
                var nextStyle=new GUIStyle(Style(14,GameTextRole.Interface,TextAnchor.MiddleRight));
                GameGuiTheme.SetTextColors(nextStyle,Color.white);
                Text(new Rect(1105,682,105,25),"다음",nextStyle);
            }
            return panel;
        }
        void DrawChoices()
        {
            var options=new List<ChoicePopupOption>();string prompt;
            if(Session.Phase=="RoleChoice"){prompt=Content.responsibilityPrompt;foreach(var r in Content.roles)options.Add(new ChoicePopupOption(r.button));}
            else if(Session.Phase=="MethodChoice"){prompt=Session.CurrentRole.methodPrompt;foreach(var m in Session.CurrentRole.methods)options.Add(new ChoicePopupOption(m.button));}
            else
            {
                prompt="여기서 어떻게 마무리할까?";bool a=Session.State.roleId=="A";
                options.Add(new ChoicePopupOption(a?(Session.State.eligibleExecutionDepth=="DEEP"?"큰 가지를 빼고 수문 움직임까지 맞춘다":"지렛대로 걸린 큰 가지를 빼낸다"):"돌을 옮겨 길가 밑부분을 더 받친다"));
                options.Add(new ChoicePopupOption(a?"남은 가지에 표시를 남기고 마무리한다":"받침과 표시를 두고 마무리한다"));
            }
            int clicked=ChoicePopupPresentation.Draw(viewSize,new Rect(48,540,1184,138),options,typography,choiceOpened,IsReadyToChoose,out var popup,out bool fit,90);
            ChoicePopupRect=popup;TextFits&=fit;
            Text(new Rect(popup.x,popup.y-34,popup.width,29),prompt,WhiteHeading());
            ChoiceRects=new Rect[options.Count];float rowH=(popup.height-24-6*(options.Count-1))/options.Count;
            for(int i=0;i<options.Count;i++)ChoiceRects[i]=new Rect(popup.x+12,popup.y+12+i*(rowH+6),popup.width-24,rowH);
            if(clicked>=0)
            {
                if(Session.Phase=="RoleChoice")ChooseRole(Content.roles[clicked].id);
                else if(Session.Phase=="MethodChoice")ChooseMethod(Session.CurrentRole.methods[clicked].side);
                else ChooseAbility(clicked==0);
            }
        }
        GUIStyle WhiteHeading(){var s=new GUIStyle(Style(21,GameTextRole.Title,TextAnchor.MiddleCenter));GameGuiTheme.SetTextColors(s,Color.white);return s;}
        void DrawFinish()
        {
            Box(new Rect(280,250,720,220));
            Text(new Rect(310,275,660,42),Session.Phase=="Complete"?"이번 검토를 마쳤습니다.":"맡은 일을 마쳤습니다.",Style(32,GameTextRole.Title,TextAnchor.MiddleCenter));
            Text(new Rect(310,328,660,50),Session.Phase=="Complete"?"완료한 행동이 가이오의 기억으로 이어졌습니다.":"다음 관련 만남에서 가이오가 무엇을 기억하는지 확인할 수 있습니다.",Style(20,GameTextRole.Story,TextAnchor.MiddleCenter));
            if(Session.Phase=="LifeReady"){if(Button(new Rect(340,408,600,36),"가이오의 후속 기억 보기",true)&&SceneReady)VisitGaius(worldConfirmed);}
            else if(Button(new Rect(340,408,600,36),"다른 조건으로 다시 보기"))BackToSetup();
        }
        void DrawSettings()
        {
            Box(new Rect(760,70,490,245));
            if(Button(new Rect(780,92,450,36),"전용 검토 저장"))SaveReview();
            if(Button(new Rect(780,138,450,36),"저장 지점 이어하기"))ResumeReview();
            if(Button(new Rect(780,184,450,36),worldConfirmed?"후속 정비·도착 확인됨":"후속 정비·도착 미확인"))worldConfirmed=!worldConfirmed;
            if(Button(new Rect(780,250,218,36),"조건 선택으로"))BackToSetup();
            if(Button(new Rect(1008,250,222,36),"닫기"))settings=false;
        }
        void Line(Vector2 a,Vector2 b,float width,Color color)
        {
            var matrix=GUI.matrix;Vector2 delta=b-a;GUI.matrix=matrix*Matrix4x4.TRS(new Vector3(a.x,a.y,0),Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg),Vector3.one);
            Fill(new Rect(0,-width/2,delta.magnitude,width),color);GUI.matrix=matrix;
        }
        void DrawExecution()
        {
            // The moving geometry is the completion signal; a rendered final frame precedes the action receipt.
            Box(new Rect(310,180,660,310));string action=Session.CurrentAbilityAction;var actions=Session.State.actualActions;
            if(Session.State.roleId=="A")
            {
                for(int i=0;i<12;i++){float x=365+i*44;Line(new Vector2(x,360+Mathf.Sin(i*.6f)*12),new Vector2(x+46,360+Mathf.Sin((i+1)*.6f)*12),11,new Color(.42f,.68f,.77f));}
                bool removed=actions.Contains("REMOVE_HEAVY_BRANCH_WITH_LEVER_SUPPORT");
                float move=removed?1:action=="REMOVE_HEAVY_BRANCH_WITH_LEVER_SUPPORT"?stageProgress:0;
                Line(new Vector2(600-140*move,290-60*move),new Vector2(640-140*move,410-60*move),10,new Color(.52f,.39f,.24f));
                float align=actions.Contains("ALIGN_EXISTING_GATE_PIN_GUIDE")?1:action=="ALIGN_EXISTING_GATE_PIN_GUIDE"?stageProgress:0;
                float swing=action=="TEST_ONE_GATE_OPEN_CLOSE"?Mathf.Sin(stageProgress*Mathf.PI):0;
                Line(new Vector2(775,280),new Vector2(775+65*swing,420-25*swing),8,new Color(.43f,.58f,.43f));
                Line(new Vector2(745,310+16*(1-align)),new Vector2(805,310),6,new Color(.66f,.55f,.35f));
            }
            else
            {
                Line(new Vector2(370,385),new Vector2(910,385),13,new Color(.52f,.63f,.40f));
                Fill(new Rect(Mathf.Lerp(435,700,stageProgress),Mathf.Lerp(260,350,stageProgress),80,45),new Color(.54f,.56f,.46f));
            }
        }
    }
}
